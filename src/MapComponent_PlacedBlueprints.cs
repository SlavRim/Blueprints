// MapComponent_PlacedBlueprints.cs
// Remembers which build ghosts (vanilla blueprints, reinstall blueprints and frames) were placed together by one
// Blueprints placement, so that selecting one of them can select the whole placement.
//
// Parts are stored as (cell, def to build) rather than as Thing references: a vanilla
// blueprint is destroyed and replaced by a frame when construction starts, and looking
// the part up by cell and def follows it through that change without any patches.

namespace Blueprints;

public class MapComponent_PlacedBlueprints(Map map) : MapComponent(map)
{
    private const int PruneInterval = GenDate.TicksPerHour;

    private List<PlacedBlueprint> _placements = [];

    // (cell, def) -> placement, rebuilt lazily whenever the placements change
    private Dictionary<(IntVec3, BuildableDef), PlacedBlueprint>? _index;

    public static MapComponent_PlacedBlueprints? For(Map? map) => map?.GetComponent<MapComponent_PlacedBlueprints>();

    public void Register(IEnumerable<(IntVec3 cell, BuildableDef def)> parts)
    {
        // only keep parts that actually left a ghost behind (god mode builds instantly)
        var placement = new PlacedBlueprint(parts.Where(part => GhostAt(part.cell, part.def) is not null));
        if (placement.parts.Count < 2)
        {
            return;
        }

        _placements.Add(placement);
        _index = null;
    }

    // the placement the current selection belongs to, if any
    public static PlacedBlueprint? SelectedPlacement()
    {
        var component = For(Find.CurrentMap);
        if (component is null)
        {
            return null;
        }

        var selected = Find.Selector.SelectedObjectsListForReading;
        for (var i = 0; i < selected.Count; i++)
        {
            if (selected[i] is Thing thing && component.PlacementOf(thing) is { } placement)
            {
                return placement;
            }
        }

        return null;
    }

    public void Forget(PlacedBlueprint placement)
    {
        if (_placements.Remove(placement))
        {
            _index = null;
        }
    }

    public PlacedBlueprint? PlacementOf(Thing thing)
    {
        if (!IsGhost(thing))
        {
            return null;
        }

        _index ??= BuildIndex();
        return _index.TryGetValue((thing.Position, thing.def.entityDefToBuild), out var placement) ? placement : null;
    }

    // a ghost was swapped for one of another type in the same cell (a floor got another kind of floor)
    public void ReplaceDef(IntVec3 cell, BuildableDef oldDef, BuildableDef newDef)
    {
        _index ??= BuildIndex();
        if (!_index.TryGetValue((cell, oldDef), out var placement))
            return;

        placement.parts.Find(part => part.cell == cell && part.def == oldDef)?.SetDef(newDef);
        _index = null;
    }

    // every ghost of the placement still on the map
    public IEnumerable<Thing> GhostsOf(PlacedBlueprint placement)
    {
        foreach (var part in placement.parts)
        {
            var ghost = GhostAt(part.cell, part.def);
            if (ghost is not null)
            {
                yield return ghost;
            }
        }
    }

    public override void MapComponentTick()
    {
        if (Find.TickManager.TicksGame % PruneInterval == 0)
            Prune();
    }

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref _placements, "placements", LookMode.Deep);
        if (Scribe.mode != LoadSaveMode.PostLoadInit)
            return;
        _placements ??= [];
        _placements.RemoveAll(placement => placement.parts.Count == 0);
        _index = null;
    }

    // forget parts that were built, cancelled or destroyed, and placements with nothing left.
    private void Prune()
    {
        var changed = false;
        foreach (var placement in _placements)
        {
            changed |= placement.parts.RemoveAll(part => GhostAt(part.cell, part.def) is null) > 0;
        }

        changed |= _placements.RemoveAll(placement => placement.parts.Count == 0) > 0;
        if (changed)
        {
            _index = null;
        }
    }

    private Dictionary<(IntVec3, BuildableDef), PlacedBlueprint> BuildIndex()
    {
        var index = new Dictionary<(IntVec3, BuildableDef), PlacedBlueprint>();

        // later placements win if an old, stale part shares a cell and def with a newer one
        foreach (var placement in _placements)
        {
            foreach (var part in placement.parts)
            {
                index[(part.cell, part.def)] = placement;
            }
        }

        return index;
    }

    private Thing? GhostAt(IntVec3 cell, BuildableDef def)
    {
        if (!cell.InBounds(map))
        {
            return null;
        }

        var things = cell.GetThingList(map);
        for (var i = 0; i < things.Count; i++)
        {
            var thing = things[i];
            if (IsGhost(thing) && thing.Position == cell && thing.def.entityDefToBuild == def)
            {
                return thing;
            }
        }

        return null;
    }

    private static bool IsGhost(Thing thing) => thing is Blueprint_Build or Blueprint_Install or Frame && thing.Faction == Faction.OfPlayer;
}

public class PlacedBlueprint : IExposable
{
    public List<Part> parts = [];

    public PlacedBlueprint()
    {
        // scribe
    }

    public PlacedBlueprint(IEnumerable<(IntVec3 cell, BuildableDef def)> parts) => this.parts = [.. parts.Select(part => new Part(part.cell, part.def))];

    public void ExposeData()
    {
        Scribe_Collections.Look(ref parts, "parts", LookMode.Deep);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            parts ??= [];
            // drop parts whose def no longer exists (e.g. a removed mod)
            parts.RemoveAll(part => part.def is null);
        }
    }

    public class Part : IExposable
    {
        public IntVec3 cell;
        private ThingDef? _thingDef;
        private TerrainDef? _terrainDef;

        public Part()
        {
            // scribe
        }

        public Part(IntVec3 cell, BuildableDef def)
        {
            this.cell = cell;
            _thingDef = def as ThingDef;
            _terrainDef = def as TerrainDef;
        }

        public BuildableDef def => (BuildableDef?)_thingDef ?? _terrainDef!;

        public void ExposeData()
        {
            Scribe_Values.Look(ref cell, "cell");
            Scribe_Defs.Look(ref _thingDef, "thingDef");
            Scribe_Defs.Look(ref _terrainDef, "terrainDef");
        }

        public void SetDef(BuildableDef def)
        {
            _thingDef = def as ThingDef;
            _terrainDef = def as TerrainDef;
        }
    }
}
