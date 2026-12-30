// Copyright Karel Kroeze, 2020-2021.
// Blueprints/Blueprints/Blueprint.cs

using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Blueprints;
#if RW_1_5_OR_GREATER
public class Blueprint : IExposable, IRenameable
{
#else
    public class Blueprint: IExposable {
#endif
    // regex for valid file names. Should allow all 'normal' characters, where normal (i.e. \w) differs per localization.
    private static readonly Regex ValidNameRegex = new(@"^[\w]+$");

    private List<BuildableInfo>? _availableContents;
    private List<BuildableDef>? _buildables;
    private List<ThingDefCount> _costList;

    private readonly HashSet<FailReason> _failReasonsMentioned = [];
    private Dictionary<BuildableDef, List<BuildableInfo>>? _groupedBuildables;
    private IntVec2 _size;

    public List<BuildableInfo> contents;

    // A temporary blueprint of existing things that are moved: placing it reinstalls what can be reinstalled,
    // and rebuilds everything else (walls, wall-mounted things, floors) while removing the original.
    public bool IsMove;

    // whether the cell holds something that this move picks up, so it will be gone once the move is done
    internal bool IsMoveSource(IntVec3 cell)
    {
        foreach (var item in contents)
        {
            if ((item.reinstall is Building && item.reinstall.Position == cell) || item.removeSource?.Position == cell)
            {
                return true;
            }
        }

        return false;
    }

    // the blueprints and buildings that this move picks up, by the cells they cover: they are replaced or gone
    // once the move is placed, so they do not block it
    private Dictionary<IntVec3, List<Thing>>? _sourceBlueprints;

    private void AddSourceBlueprint(IntVec3 cell, Thing source)
    {
        if (!_sourceBlueprints!.TryGetValue(cell, out var list))
        {
            _sourceBlueprints[cell] = list = [];
        }

        list.Add(source);
    }

    // those among them that are still there and cover (or keep free) any of the cells
    internal IEnumerable<Thing> SourceBlueprintsIn(CellRect rect)
    {
        if (_sourceBlueprints is null)
        {
            _sourceBlueprints = [];
            foreach (var item in contents)
            {
                // what is picked up: blueprints, and also the buildings that are rebuilt or reinstalled elsewhere
                var source = item.removeSource ?? (item.reinstall is Building { Spawned: true } building ? building : null);
                if (source is null)
                {
                    continue;
                }

                foreach (var cell in source.OccupiedRect())
                {
                    AddSourceBlueprint(cell, source);
                }

                // the cells it keeps free count too: vanilla does not let anything be placed on them
                var built = source is RimWorld.Blueprint ? source.def.entityDefToBuild : source.def;
                if (built is ThingDef { hasInteractionCell: true } thingDef && source.Map is not null)
                {
                    AddSourceBlueprint(ThingUtility.InteractionCellWhenAt(thingDef, source.Position, source.Rotation, source.Map), source);
                }
            }
        }

        foreach (var cell in rect)
        {
            if (_sourceBlueprints.TryGetValue(cell, out var list))
            {
                foreach (var source in list)
                {
                    if (source.Spawned)
                    {
                        yield return source;
                    }
                }
            }
        }
    }

    public bool exported;
    public string name;

    public Blueprint()
    {
        // empty for Scribe;
    }

    public Blueprint(List<BuildableInfo> contents, IntVec2 size, string defaultName = null, bool temporary = false)
    {
        // input
        this.contents = contents;
        name = defaultName;
        _size = size;

        // provide reference to this blueprint in all contents
        foreach (var item in contents)
        {
            item.blueprint = this;
        }

        // just created, so not exported yet
        exported = false;

        // 'orrible default name
        if (name is null || !CouldBeValidBlueprintName(name))
        {
            name = Translations.DefaultBlueprintName;
        }

        // increment numeric suffix until we have a unique name
        var i = 1;
        while (BlueprintController.FindBlueprint(name + "_" + i) is not null)
        {
            i++;
        }

        // set name
        name = name + "_" + i;

        // ask for name
        if (!temporary)
        {
            Find.WindowStack.Add(new Dialog_NameBlueprint(this));
        }
    }

    public List<BuildableInfo> AvailableContents
    {
        get
        {
            // Wall-mounted things go last (OrderBy is stable): they can only be placed once the wall they
            // hang on has been placed, so the walls of this blueprint have to be designated first.
            // (parts of a move are existing buildings, whatever has been researched since)
            _availableContents ??= [.. contents.Where(item => item.reinstall is not null || item.Designator.Visible).OrderBy(item => item.NeedsWall)];

            return _availableContents;
        }
    }

    public List<BuildableDef> Buildables
    {
        get
        {
            _buildables ??= [.. AvailableContents.Select(item => item.BuildableDef)];

            return _buildables;
        }
    }

    public List<ThingDefCount> CostListAdjusted
    {
        get
        {
            _costList ??= CreateCostList();

            return _costList;
        }
    }

    public Dictionary<BuildableDef, List<BuildableInfo>> GroupedBuildables
    {
        get
        {
            // return cached
            if (_groupedBuildables is not null)
            {
                return _groupedBuildables;
            }

            // create and cache list
            var dict = new Dictionary<BuildableDef, List<BuildableInfo>>();

            foreach (var buildable in Buildables.Distinct())
            {
                dict.Add(buildable, [.. AvailableContents.Where(bi => bi.BuildableDef == buildable)]);
            }

            _groupedBuildables = dict;
            return dict;
        }
    }

#if RW_1_5_OR_GREATER
    public string RenamableLabel { get => name; set => name = value; }

    public string BaseLabel => name;

    public string InspectLabel => name;
#endif

    public void ExposeData()
    {
        Scribe_Collections.Look(ref contents, "BuildableThings", LookMode.Deep, this);
        Scribe_Values.Look(ref name, "Name");
        Scribe_Values.Look(ref _size, "Size");
        Scribe_Values.Look(ref exported, "Exported");
    }

    public bool CanPlace(IntVec3 origin) => CanPlace(origin, Rot4.North);

    public bool CanPlace(IntVec3 origin, Rot4 rotation)
    {
        // check each individual element for placement issues
        foreach (var item in AvailableContents)
        {
            if (item.CanPlace(origin) == PlacementReport.CanNotPlace)
            {
                return false;
            }
        }

        return true;
    }

    // whether this blueprint, placed at origin, places a wall at the given cell that attachments can hang on
    internal bool PlacesWallAt(IntVec3 origin, IntVec3 cell)
    {
        foreach (var item in AvailableContents)
        {
            if (item.IsSupportingWall && item.Covers(origin, cell) &&
                item.CanPlace(origin) != PlacementReport.CanNotPlace)
            {
                return true;
            }
        }

        return false;
    }

    public static bool CouldBeValidBlueprintName(string name) => ValidNameRegex.IsMatch(name);

    public static void Create(IEnumerable<IntVec3>? cells, Map map, bool temporary = false, bool move = false, bool withFloors = true)
    {
        // a move is always a one-off
        temporary |= move;

        // bail out if empty
        if (cells is null || !cells.Any())
        {
            Messages.Message(Translations.CannotCreateBlueprintNothingSelected,
                MessageTypeDefOf.RejectInput);
            return;
        }

        // get list of buildings in the cells, note that this includes frames and blueprints, and so _may include floors!_
        var things = new List<Thing>(cells.SelectMany(cell => cell.GetThingList(map)
                .Where(thing => thing.IsValidBlueprintThing()))
            .Distinct());

        // get list of creatable terrains
        var terrains = new List<Pair<TerrainDef, IntVec3>>();
        if (withFloors)
        {
            terrains.AddRange(cells.Select(cell => new Pair<TerrainDef, IntVec3>(cell.GetTerrain(map), cell))
                .Where(p => p.First.IsValidBlueprintTerrain()));
        }

        if (things.Count == 0 && terrains.Count == 0)
        {
            Messages.Message(Translations.CannotCreateBlueprintNothingSelected, MessageTypeDefOf.RejectInput);
            return;
        }

        // get edges of blueprint area
        // (might be bigger than selected region, but never smaller).
        var allCells = cells.Concat(things.SelectMany(thing => thing.OccupiedRect().Cells));

        var left = allCells.Min(cell => cell.x);
        var top = allCells.Max(cell => cell.z);
        var right = allCells.Max(cell => cell.x);
        var bottom = allCells.Min(cell => cell.z);

        // total size ( +1 because x = 2 ... x = 4 => 4 - 2 + 1 cells )
        var size = new IntVec2(right - left + 1, top - bottom + 1);

        // fetch origin for default (North) orientation
        var origin = Resources.CenterPosition(new IntVec3(left, 0, bottom), size, Rot4.North);

        // create list of buildables
        var buildables = new List<BuildableInfo>();
        foreach (var thing in things)
        {
            buildables.Add(NewInfo(thing, origin, move));
        }

        foreach (var terrain in terrains)
        {
            buildables.Add(NewInfo(terrain.First, terrain.Second, origin));
        }

        // try to get a decent default name: get rooms for occupied cells, then see if there is only one type.
        var rooms = allCells.Select(c => c.GetRoom(map))
            .Where(r => r is not null && r.Role != RoomRoleDefOf.None)
            .Distinct()
            .GroupBy(r => r.Role.LabelCap);

#if DEBUG
        foreach (var room in rooms)
        {
            Blueprints.Debug.Message($"{room.Count()}x {room.Key}");
        }
#endif

        // only one type of room
        string defaultName = null;
        if (rooms.Count() == 1)
        {
            var room = rooms.First();
            defaultName = room.Count() > 1
                ? Translations.Plural(room.Key)
                : room.Key;
        }

        // add to controller - controller handles adding to designations
        var blueprint = new Blueprint(buildables, size, defaultName, temporary) { IsMove = move };
        if (temporary)
        {
            Find.DesignatorManager.Select(new Designator_Blueprint(blueprint));
        }
        else
        {
            BlueprintController.Add(blueprint);
        }

        blueprint.Debug();
    }

    // Select a temporary blueprint of the given things (and the floors under them), to move them elsewhere.
    public static void CreateMove(IEnumerable<Thing> things, bool withFloors = false)
    {
        var valid = things.Where(thing => thing.IsValidBlueprintThing()).Distinct().ToList();
        if (valid.Count == 0)
        {
            Messages.Message(Translations.CannotCreateBlueprintNothingSelected, MessageTypeDefOf.RejectInput);
            return;
        }

        Create(valid, true, true, withFloors);
    }

    private static BuildableInfo NewInfo(Thing thing, IntVec3 origin, bool move)
    {
        var info = new BuildableInfo(thing, origin);
        if (move)
        {
            if (thing is Blueprint_Install install && !(install is Blueprint_InstallGhost { IsPlaceholder: true }))
            {
                // an install blueprint is moved by installing the same thing somewhere else
                info.reinstall = install.MiniToInstallOrBuildingToReinstall;
            }
            else if (thing.IsReinstallable())
            {
                info.reinstall = thing;
            }
            else
            {
                info.removeSource = thing;
            }
        }

        return info;
    }

    // a moved floor stays where it is: only the new place gets a blueprint
    private static BuildableInfo NewInfo(TerrainDef terrain, IntVec3 cell, IntVec3 origin) => new(terrain, cell, origin);

    public static void Create(IEnumerable<Thing> things, bool temporary = false, bool move = false, bool withFloors = true)
    {
        things = [.. things];

        // get edges of blueprint area
        // (might be bigger than selected region, but never smaller).
        var cells = things.SelectMany(thing => thing.OccupiedRect().Cells);

        var left = cells.Min(cell => cell.x);
        var top = cells.Max(cell => cell.z);
        var right = cells.Max(cell => cell.x);
        var bottom = cells.Min(cell => cell.z);

        // total size ( +1 because x = 2 ... x = 4 => 4 - 2 + 1 cells )
        var size = new IntVec2(right - left + 1, top - bottom + 1);

        // fetch origin for default (North) orientation
        var origin = Resources.CenterPosition(new IntVec3(left, 0, bottom), size, Rot4.North);

        // create list of buildables
        var buildables = new List<BuildableInfo>();
        foreach (var thing in things)
        {
            buildables.Add(NewInfo(thing, origin, move));
        }

        // the floors in that area come along: the ones still to be built (blueprints and frames) as well as the built ones
        var map = things.First().Map ?? Find.CurrentMap;
        foreach (var cell in withFloors ? CellRect.FromLimits(left, bottom, right, top) : CellRect.Empty)
        {
            if (!cell.InBounds(map))
            {
                continue;
            }

            foreach (var thing in cell.GetThingList(map))
            {
                if (thing.def.entityDefToBuild is TerrainDef && thing.IsValidBlueprintThing() && !things.Contains(thing))
                {
                    buildables.Add(NewInfo(thing, origin, move));
                }
            }

            if (cell.InBounds(map) && cell.GetTerrain(map) is { } terrain && terrain.IsValidBlueprintTerrain())
            {
                buildables.Add(NewInfo(terrain, cell, origin));
            }
        }

        // add to controller - controller handles adding to designations
        var blueprint = new Blueprint(buildables, size, "Selection", temporary) { IsMove = move };
        if (temporary)
        {
            Find.DesignatorManager.Select(new Designator_Blueprint(blueprint));
        }
        else
        {
            BlueprintController.Add(blueprint);
        }

        blueprint.Debug();
    }

    private List<ThingDefCount> CreateCostList()
    {
        // set up a temporary dictionary to make adding costs easier
        var costdict = new Dictionary<ThingDef, int>();

        // loop over all buildables
        foreach (var item in AvailableContents)
        {
            // reinstalling is free
            if (item.reinstall is not null || !item.Buildable)
            {
                continue;
            }

            foreach (var cost in item.BuildableDef.CostListAdjusted(item.Stuff, false))
            {
                if (cost?.thingDef is null)
                {
                    continue;
                }

                // add up all construction costs
                if (costdict.ContainsKey(cost.thingDef))
                {
                    costdict[cost.thingDef] += cost.count;
                }
                else
                {
                    costdict.Add(cost.thingDef, cost.count);
                }
            }
        }

        // return a list of thingcounts, in descending cost order.
        return [.. costdict.Select(pair => new ThingDefCount(pair.Key, pair.Value)).OrderByDescending(tc => tc.Count)];
    }

    [Conditional("DEBUG")]
    public void Debug()
    {
        Log.Message(_size.ToString());

        foreach (var thing in contents)
        {
            Log.Message(thing.ToString());
            Log.Message($"Available: {AvailableContents.Contains(thing)}");
        }
    }

    public void DrawGhost(IntVec3 origin)
    {
        foreach (var item in AvailableContents)
        {
            item.DrawGhost(origin);
        }
    }

    public void DrawStuffMenu(BuildableDef buildable)
    {
        if (buildable is not ThingDef thing || thing.costStuffCount <= 0 || thing.stuffCategories.NullOrEmpty())
        {
            return;
        }

        var stuffOptions = DefDatabase<ThingDef>.AllDefsListForReading.Where(def => def.IsStuff &&
            thing.stuffCategories.Any(
                cat =>
                    def.stuffProps
                        .categories
                        .Contains(
                            cat)));

        var options = new List<FloatMenuOption>();
        foreach (var stuff in stuffOptions)
        {
            options.Add(new FloatMenuOption(
                stuff.LabelCap + " (" + Find.CurrentMap.resourceCounter.GetCount(stuff) + ")",
                delegate { SetStuffFor(buildable, stuff); }));
        }

        Find.WindowStack.Add(new FloatMenu(options));
    }

    public void Flip()
    {
        foreach (var item in contents)
        {
            var success = item.Flip();
            if (!success && !_failReasonsMentioned.Contains(success))
            {
                Messages.Message(success.reason, MessageTypeDefOf.RejectInput, false);
                _failReasonsMentioned.Add(success);
            }
        }
    }

    public static AcceptanceReport IsValidBlueprintName(string name)
    {
        if (!CouldBeValidBlueprintName(name))
        {
            return new AcceptanceReport(Translations.InvalidBlueprintName(name));
        }

        // TODO: figure out why this doesn't work
        return BlueprintController.FindBlueprint(name) is not null ? new AcceptanceReport(Translations.NameAlreadyTaken(name)) : (AcceptanceReport)true;
    }

    // called when the parent designator is selected, this resets the buildables cache
    // so that newly unlocked research can be properly applied.
    public void RecacheBuildables()
    {
        _availableContents = null;
        _buildables = null;
        _groupedBuildables = null;
        _costList = null;
    }

    public void Rotate(RotationDirection direction)
    {
        _size = _size.Rotated();
        foreach (var item in contents)
        {
            var success = item.Rotate(direction);
            if (!success && !_failReasonsMentioned.Contains(success))
            {
                Messages.Message(success.reason, MessageTypeDefOf.RejectInput, false);
                _failReasonsMentioned.Add(success);
            }
        }
    }

    private void SetStuffFor(BuildableDef buildableDef, ThingDef stuff)
    {
        // get all buildables of this type
        var buildables = contents.Where(bi => bi.BuildableDef == buildableDef);

        // set them to use the new stuff def
        foreach (var buildable in buildables)
        {
            buildable.Stuff = stuff;
        }

        // reset caches
        RecacheBuildables();
    }

    protected internal bool ShouldLinkWith(IntVec3 position, ThingDef thingDef)
    {
        // get things at neighbouring position
        var thingsAtPosition = AvailableContents
            .Where(item => item.Position == position && item.BuildableDef is ThingDef)
            .Select(item => item.BuildableDef as ThingDef);

        // if there's nothing there, there's nothing to link with
        if (!thingsAtPosition.Any())
        {
            return false;
        }

        // loop over things to see if any of the things at the neighbouring location share a linkFlag with the thingDef we're looking at
        foreach (var thing in thingsAtPosition)
        {
            if ((thing.graphicData.linkFlags & thingDef.graphicData.linkFlags) != LinkFlags.None)
            {
                return true;
            }
        }

        // nothing stuck, return false
        return false;
    }
}
