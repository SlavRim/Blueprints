// BuildableInfo.cs
// Copyright Karel Kroeze, 2018-2019

namespace Blueprints;

public enum PlacementReport
{
    CanNotPlace,
    CanPlace,
    AlreadyPlaced
}

public class BuildableInfo : IEquatable<BuildableInfo>, IExposable
{
    private readonly Dictionary<(Color, LinkDirections), Material> _cachedMaterials = [];

    private IntVec3 _position;
    private Rot4 _rotation;
    private ThingDef? _stuff;
    private TerrainDef? _terrainDef;
    private ThingDef? _thingDef;

    public Blueprint blueprint;

    // Set for the parts of a "move" blueprint: the existing building (or minified thing) this part stands for.
    // Placing the part schedules a reinstall of that building, or an install of that minified thing, instead of
    // building a new one.
    public Thing? reinstall;

    // Also for the parts of a move, for what can't be reinstalled: the original, which is removed once this
    // part has been placed elsewhere (deconstructed, or cancelled when it is still a blueprint or frame).
    public Thing? removeSource;

    public BuildableInfo(Blueprint blueprint) => this.blueprint = blueprint;// scribe

    public BuildableInfo(Thing thing, IntVec3 origin)
    {
        if (thing is RimWorld.Blueprint blueprint)
        {
            Init(blueprint, origin);
        }
        else if (thing is Frame frame)
        {
            Init(frame, origin);
        }
        else
        {
            Init(thing, origin);
        }
    }

    public BuildableInfo(TerrainDef terrain, IntVec3 position, IntVec3 origin) => Init(terrain, position, origin);

    public BuildableDef BuildableDef
    {
        get
        {
            if (field is not null)
                return field;

            if (_thingDef is not null)
            {
                field = _thingDef;
            }
            else if (_terrainDef is not null)
            {
                field = _terrainDef;
            }
            else
            {
                Log.ErrorOnce("Blueprints :: No thingDef or terrainDef set!", GetHashCode() * 123);
            }

            return field!;
        }
    }

    public Designator_Build Designator
    {
        get
        {
            field ??= CreateDesignatorCopy();

            return field;
        }
    }

    public IntVec3 Position
    {
        get
        {
            if (BuildableDef is TerrainDef || Rotatable || Centered || !Square)
            {
                return _position;
            }

            // offset position
            return _position - Resources.Offset(_thingDef.Size, Rot4.North, _rotation);
        }
    }

    public ThingDef? Stuff
    {
        get => _stuff;
        set
        {
            _stuff = value;
            Designator.SetStuffDef(value);
        }
    }

    // whether it can be built from scratch (a minifiable thing that nobody can construct only has its reinstall)
    public bool Buildable => BuildableDef is not ThingDef thingDef || thingDef.BuildableByPlayer;

    // whether it can at least get an install blueprint, to be filled by a minified copy
    public bool Ghostable => _thingDef?.installBlueprintDef?.thingClass == typeof(Blueprint_InstallGhost);

    public bool Rotatable => BuildableDef is ThingDef thingDef && thingDef.rotatable;

    public bool Square => BuildableDef is not ThingDef thingDef || thingDef.Size.x == thingDef.Size.z;

    public bool Centered
    {
        get
        {
            if (BuildableDef is null)
            {
                throw new InvalidOperationException("cannot get centered status without a buildable set");
            }

            if (BuildableDef is TerrainDef)
            {
                return true;
            }

            // if width or height are even, the pivot cannot possibly be centered.
            return _thingDef is null || (_thingDef.Size.x % 2 != 0 && _thingDef.Size.z % 2 != 0);
        }
    }

    // should only be used to compare info's in the same blueprint
    public bool Equals(BuildableInfo other) => _thingDef == other._thingDef && _position == other._position;

    public void ExposeData()
    {
        Scribe_Defs.Look(ref _thingDef, "ThingDef");
        Scribe_Defs.Look(ref _stuff, "Stuff");
        Scribe_Defs.Look(ref _terrainDef, "TerrainDef");
        Scribe_Values.Look(ref _position, "Position");
        Scribe_Values.Look(ref _rotation, "Rotation");
    }

    public PlacementReport CanPlace(IntVec3 origin)
    {
        // get rotated cell position
        var cell = origin + Position;

        // if out of bounds, we clearly can't place it
        if (!cell.InBounds(Find.CurrentMap))
        {
            return PlacementReport.CanNotPlace;
        }

        if (reinstall is not null)
        {
            return CanReinstall(origin, cell);
        }

        // nothing can build this: it only gets an install blueprint (see Blueprint_InstallGhost), which is allowed
        // wherever the real thing would fit
        if (!Buildable)
        {
            if (!Ghostable)
            {
                return PlacementReport.CanNotPlace;
            }

            var things = cell.GetThingList(Find.CurrentMap);
            for (var i = 0; i < things.Count; i++)
            {
                // what a move picks up is replaced anyway, so it does not count
                if ((things[i].def == _thingDef || things[i].def == _thingDef!.installBlueprintDef) &&
                    !(blueprint.IsMove && blueprint.SourceBlueprintsIn(CellRect.SingleCell(cell)).Contains(things[i])))
                {
                    return AlreadyThere();
                }
            }

            return GenConstruct.CanPlaceBlueprintAt(_thingDef, cell, PlacingRotation, Find.CurrentMap, false, null, null).Accepted ||
                   CanPlaceOverSourceBlueprints(cell)
                ? PlacementReport.CanPlace
                : PlacementReport.CanNotPlace;
        }

        // if the designator's check passes, we can safely assume it's OK to build here
        if (Designator.CanDesignateCell(cell).Accepted || CanPlaceOverSourceBlueprints(cell))
        {
            return PlacementReport.CanPlace;
        }

        // otherwise, check if the same thing (or it's blueprint/frame stages) already exists here
        // terrain and thing both have bluePrint and frame in thinglist, as are things. Terrains are not a thing, and retrieved with GetTerrain().
        var cellDefs = cell.GetThingList(Find.CurrentMap).Select(thing => thing.def).ToList();
        if (cellDefs.Contains(BuildableDef as ThingDef) ||
            cell.GetTerrain(Find.CurrentMap) == (BuildableDef as TerrainDef) ||
            cellDefs.Contains(BuildableDef.blueprintDef) ||
            cellDefs.Contains(BuildableDef.frameDef))
        {
            return AlreadyThere();
        }

        // a wall-mounted thing (wall lamp, wall dresser, ...) can't be placed until its wall exists. If the
        // blueprint builds that wall itself, the attachment is fine: it's placed right after the wall.
        if (NeedsWall && WallComesFromBlueprint(origin, Designator.CanDesignateCell(cell)))
        {
            return PlacementReport.CanPlace;
        }

        // finally, default to returning false.
        return PlacementReport.CanNotPlace;
    }

    // A copy is fine with the thing already being there (grey). A move has to put its thing somewhere new, so an
    // occupied spot is simply blocked (red).
    private PlacementReport AlreadyThere() =>
        blueprint.IsMove ? PlacementReport.CanNotPlace : PlacementReport.AlreadyPlaced;

    // A move replaces the blueprints it picks up, so that a blueprint can be moved just one cell over: they do not
    // block the place where the move is put down, however much it overlaps them.
    private bool CanPlaceOverSourceBlueprints(IntVec3 cell) => CanPlaceOverSourceBlueprints(cell, BuildableDef, null, null);

    private bool CanPlaceOverSourceBlueprints(IntVec3 cell, BuildableDef def, Thing? self, Thing? inner)
    {
        if (!blueprint.IsMove)
        {
            return false;
        }

        var size = (def as ThingDef)?.Size ?? IntVec2.One;
        var map = Find.CurrentMap;

        // Vanilla also refuses to cover the interaction cell of a neighbour (one cell around the footprint), and
        // to put a thing on its own interaction cell, when what is in the way is such a blueprint.
        var footprint = GenAdj.OccupiedRect(cell, PlacingRotation, size);
        var candidates = new HashSet<Thing>(blueprint.SourceBlueprintsIn(footprint.ExpandedBy(1)));
        if (def is ThingDef { hasInteractionCell: true } thingDef)
        {
            candidates.UnionWith(blueprint.SourceBlueprintsIn(CellRect.SingleCell(
                ThingUtility.InteractionCellWhenAt(thingDef, cell, PlacingRotation, map))));
        }

        candidates.Remove(self!);
        if (candidates.Count == 0)
        {
            return false;
        }

        // Vanilla can only ignore one thing, so take every picked-up thing out of the thing grid while checking.
        var removed = new List<(Thing Thing, IntVec3 Cell)>();
        try
        {
            foreach (var source in candidates)
            {
                foreach (var occupied in source.OccupiedRect())
                {
                    if (occupied.InBounds(map) && map.thingGrid.ThingsListAtFast(occupied).Contains(source))
                    {
                        map.thingGrid.DeregisterInCell(source, occupied);
                        removed.Add((source, occupied));
                    }
                }
            }

            return GenConstruct.CanPlaceBlueprintAt(def, cell, PlacingRotation, map, false, self, inner, _stuff).Accepted;
        }
        finally
        {
            foreach (var (thing, occupied) in removed)
            {
                map.thingGrid.RegisterInCell(thing, occupied);
            }
        }
    }

    // Things that hang on a wall: vanilla wall lamps, and modded wall furniture, which all use a
    // (subclass of) Placeworker_AttachedToWall.
    public bool NeedsWall
    {
        get
        {
#if RW_1_5_OR_GREATER
            if (_thingDef?.PlaceWorkers is not { } placeWorkers)
            {
                return false;
            }

            for (var i = 0; i < placeWorkers.Count; i++)
            {
                if (placeWorkers[i] is Placeworker_AttachedToWall)
                {
                    return true;
                }
            }
#endif
            return false;
        }
    }

    // the rotation the thing is actually built with
    private Rot4 PlacingRotation => Rotatable ? _rotation : Rot4.North;

    // whether the thing's footprint, placed at origin, covers the given cell
    internal bool Covers(IntVec3 origin, IntVec3 cell) => _thingDef is not null &&
               GenAdj.OccupiedRect(origin + Position, PlacingRotation, _thingDef.Size).Contains(cell);

    // True when the only thing keeping this attachment from being placed is a missing wall, and every missing
    // wall is one the blueprint places too.
    private bool WallComesFromBlueprint(IntVec3 origin, AcceptanceReport report)
    {
        var map = Find.CurrentMap;
        if (_thingDef is null || report.Accepted || report.Reason != Translations.MustPlaceOnWall.ToString())
        {
            return false;
        }

        var rotation = PlacingRotation;
        var toWall = GenAdj.CardinalDirections[rotation.AsInt];
        foreach (var cell in GenAdj.OccupiedRect(origin + Position, rotation, _thingDef.Size))
        {
            var wallCell = cell + toWall;
            if (!wallCell.InBounds(map))
            {
                return false;
            }

            if (!SupportsAttachments(wallCell, map) && !blueprint.PlacesWallAt(origin, wallCell))
            {
                return false;
            }
        }

        return true;
    }

    // a wall (or the blueprint/frame of one) that attachments can hang on
    private static bool SupportsAttachments(IntVec3 cell, Map map)
    {
#if RW_1_5_OR_GREATER
        var things = cell.GetThingList(map);
        for (var i = 0; i < things.Count; i++)
        {
            if (GenConstruct.BuiltDefOf(things[i].def) is ThingDef { building: not null } def &&
                def.building.supportsWallAttachments &&
                def.Fillage == FillCategory.Full)
            {
                return true;
            }
        }
#endif
        return false;
    }

    // whether this is a wall that attachments can hang on
#if RW_1_5_OR_GREATER
    internal bool IsSupportingWall =>
        _thingDef is { building: not null } && _thingDef.building.supportsWallAttachments &&
        _thingDef.Fillage == FillCategory.Full;
#else
    internal bool IsSupportingWall => false;
#endif

    public Designator_Build CreateDesignatorCopy()
    {
        // create a new copy
        var designator = new Designator_Build(BuildableDef);


        if (_thingDef is null)
            return designator;

        designator.SetStuffDef(_stuff ?? GenStuff.DefaultStuffFor(_thingDef));
        Resources.SetDesignatorRotation(designator, _rotation);

        return designator;
    }

    public void Designate(IntVec3 origin)
    {
        if (reinstall is not null)
        {
            Reinstall(origin + Position);
            return;
        }

        if (!Buildable)
        {
            Blueprint_InstallGhost.Place(_thingDef!, origin + Position, PlacingRotation, Find.CurrentMap);
            RemoveOriginal();
            return;
        }

        Designator.DesignateSingleCell(origin + Position);
        RemoveOriginal();
    }

    // the "move" half of a move: the original goes away, now that its replacement is on its way
    private void RemoveOriginal()
    {
        if (removeSource is { Spawned: true } source)
        {
            if (source is RimWorld.Blueprint or Frame)
            {
                source.Destroy(DestroyMode.Cancel);
            }
            else
            {
                var deconstruct = new Designator_Deconstruct();
                if (deconstruct.CanDesignateThing(source).Accepted)
                {
                    deconstruct.DesignateThing(source);
                }
            }
        }
    }

    private PlacementReport CanReinstall(IntVec3 origin, IntVec3 cell)
    {
        var map = Find.CurrentMap;
        if (reinstall is not { Spawned: true } thing || thing.Map != map)
        {
            return PlacementReport.CanNotPlace;
        }

        var rotation = PlacingRotation;
        if (thing is Building && thing.Position == cell && thing.Rotation == rotation)
        {
            return PlacementReport.AlreadyPlaced;
        }

        // the thing itself is ignored, so that it can be moved to a spot overlapping its current one
        var inner = thing.GetInnerIfMinified();
        var report = GenConstruct.CanPlaceBlueprintAt(inner.def, cell, rotation, map, false, thing, inner);
        if (report.Accepted)
        {
            return PlacementReport.CanPlace;
        }

        // the other things that this move picks up are going away as well
        if (CanPlaceOverSourceBlueprints(cell, inner.def, thing, inner))
        {
            return PlacementReport.CanPlace;
        }

        // a wall-mounted building can be reinstalled before its wall exists, if this move builds that wall
        return NeedsWall && WallComesFromBlueprint(origin, report)
            ? PlacementReport.CanPlace
            : PlacementReport.CanNotPlace;
    }

    // the same as vanilla's Designator_Install: replace a previous reinstall order, then place the new one
    private void Reinstall(IntVec3 cell)
    {
        var thing = reinstall!;
        var def = thing.GetInnerIfMinified().def;
        var map = thing.Map;
        var rotation = PlacingRotation;

        InstallBlueprintUtility.CancelBlueprintsFor(thing);
        GenSpawn.WipeExistingThings(cell, rotation, def.installBlueprintDef, map, DestroyMode.Deconstruct);
        if (thing is MinifiedThing mini)
        {
            GenConstruct.PlaceBlueprintForInstall(mini, cell, map, rotation, Faction.OfPlayer);
        }
        else
        {
            GenConstruct.PlaceBlueprintForReinstall((Building)thing, cell, map, rotation, Faction.OfPlayer);
        }

        FleckMaker.ThrowMetaPuffs(GenAdj.OccupiedRect(cell, rotation, def.Size), map);
    }

    public void DrawGhost(IntVec3 origin)
    {
        var cell = origin + Position;
        if (_thingDef is null)
        {
            var position = cell.ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays);
            Graphics.DrawMesh(MeshPool.plane10, position, Quaternion.identity,
                Resources.GhostFloorMaterial(CanPlace(origin)), 0);

            return;
        }

        // normal thingdef graphic
        if (_thingDef.graphicData.linkFlags == LinkFlags.None)
        {
            GhostDrawer.DrawGhostThing(cell, Rotatable ? _rotation : Rot4.North, _thingDef, null,
                Resources.GhostColor(CanPlace(origin)),
                AltitudeLayer.Blueprint);
        }

        // linked thingdef graphic
        else
        {
            var color = Resources.GhostColor(CanPlace(origin));

            // loop over cardinal directions, and set the correct bits (e.g. 1, 2, 4, 8).
            var linkInt = 0;
            var dirInt = 1;
            for (var i = 0; i < 4; i++)
            {
                if (blueprint.ShouldLinkWith(Position + GenAdj.CardinalDirections[i], _thingDef))
                {
                    linkInt += dirInt;
                }

                dirInt *= 2;
            }

            // translate int to bitmask (flags)
            var linkSet = (LinkDirections)linkInt;

            // The material depends on the ghost colour and on which neighbours it links with. Neither is
            // constant: neighbours change when the blueprint is rotated or flipped, the colour when it
            // becomes (un)placeable, so both are part of the cache key.
            var key = (color, linkSet);
            if (!_cachedMaterials.TryGetValue(key, out var material))
            {
                // get a colored version (ripped from GhostDrawer.DrawGhostThing)
                var graphic = (Graphic_Linked)_thingDef.graphic.GetColoredVersion(ShaderDatabase.Transparent,
                    color,
                    Color.white);

                // atlas contains all possible link graphics
                var atlas = graphic.MatSingle;

                // get and cache the final material
                material = MaterialAtlasPool.SubMaterialFromAtlas(atlas, linkSet);
                _cachedMaterials.Add(key, material);
            }

            // draw the thing.
            var position = cell.ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays);
            Graphics.DrawMesh(MeshPool.plane10, position, Quaternion.identity, material, 0);
        }
    }

    public void Plan(IntVec3 origin)
    {
        // only plan wall (or things that link with walls) designations
        if (_thingDef is null || (_thingDef.graphicData.linkFlags & LinkFlags.Wall) != LinkFlags.Wall)
        {
            return;
        }

        // don't add plan if already there
        if (Find.CurrentMap.designationManager.DesignationAt(origin + Position, DesignationDefOf.Plan) is not null)
        {
            return;
        }

        // add plan designation
        Find.CurrentMap.designationManager.AddDesignation(
            new Designation(origin + Position, DesignationDefOf.Plan));
    }

    public FailReason Rotate(RotationDirection direction)
    {
        // update position within blueprint
        // for a clock wise rotation
        _position = direction is RotationDirection.Clockwise
            ? _position.RotatedBy(Rot4.East)

            // counter clock wise is the reverse
            : _position.RotatedBy(Rot4.West);

        // update rotation of item
        // if there's no thingdef, there's no point.
        if (_thingDef is null)
        {
            return true;
        }

        // always keep track of rotation internally
        _rotation.Rotate(direction);

        // if rotatable or a linked building (e.g. walls, sandbags), rotate.
        if (Rotatable || _thingDef.graphicData.Linked)
        {
            // rotate designator only if it makes sense
            Resources.SetDesignatorRotation(Designator, _rotation);
        }

        if (Rotatable || Centered)
            return true;

        // if the pivot of a non-rotatable thing is not in it's center, try to offset it's position.
        if (!Square)
        {
            // throw message - don't deal.
            return Translations.UnRotatableNonSquare(_thingDef.LabelCap).Resolve();
        }

        // we'll try to offset the location
        if (_thingDef.hasInteractionCell)
        {
            // throw message - interaction cell might become inaccessible.
            return Translations.UnRotatableHasInteractionCell(_thingDef.LabelCap).Resolve();
        }

        return true;
    }

    public FailReason Flip()
    {
        // invert x position
        _position.x = -_position.x;
        if (BuildableDef is not ThingDef thingDef)
            return true;

        // fix relative offset
        if (!Centered)
        {
            IntVec3 offset;
            if (_rotation.AsInt % 2 == 0)
            {
                offset = Resources.Offset(thingDef.Size, new Rot4(_rotation.AsInt + 2), _rotation);
                _position.x += offset.x;
            }
            else
            {
                offset = Resources.Offset(thingDef.Size, new Rot4(_rotation.AsInt + 2), _rotation);
                _position.z -= offset.z;
            }

            Debug.Message($"flip from: {_rotation}, to: {new Rot4(_rotation.AsInt + 2)}, {offset}");
        }

        // swap east/west facings, leave north/south the same.
        if (_rotation.AsInt % 2 == 1) // East/West
        {
            _rotation.AsInt += 2;       // rotate twice.
        }

        // update designator if needed
        if (Rotatable || thingDef.graphicData.Linked)
        {
            Resources.SetDesignatorRotation(Designator, _rotation);
        }

        return !Rotatable && !Centered && thingDef.hasInteractionCell
            ? (FailReason)Translations.UnFlippableHasInteractionCell(thingDef.LabelCap).Resolve()
            : (FailReason)true;
    }

    public override string ToString() => BuildableDef.LabelCap + " _pos: " + _position + ", rot: " + _rotation + ", rotPos: " + Position +
               ", cat: " + BuildableDef.designationCategory;

    private void Init(RimWorld.Blueprint blueprint, IntVec3 origin)
    {
        if (blueprint.def.entityDefToBuild is TerrainDef terrain)
        {
            Init(terrain, blueprint.Position, origin);
        }
        else if (blueprint is Blueprint_Build blueprint_build)
        {
            Init(blueprint.def.entityDefToBuild as ThingDef, blueprint_build.stuffToUse, blueprint.Position,
                 blueprint.Rotation, origin);
        }
        else if (blueprint is Blueprint_Install blueprint_install)
        {
            Init(blueprint.def.entityDefToBuild as ThingDef,
                 blueprint_install.MiniToInstallOrBuildingToReinstall.Stuff,
                 blueprint.Position, blueprint.Rotation, origin);
        }
    }

    private void Init(Frame frame, IntVec3 origin)
    {
        if (frame.def.entityDefToBuild is TerrainDef terrain)
        {
            Init(terrain, frame.Position, origin);
        }
        else
        {
            Init(frame.def.entityDefToBuild as ThingDef, frame.Stuff, frame.Position, frame.Rotation, origin);
        }
    }

    private void Init(Thing thing, IntVec3 origin)
    {
        _thingDef = thing.def;
        _terrainDef = null;
        _position = thing.Position - origin;
        _rotation = thing.Rotation;
        _stuff = thing.Stuff;
    }

    private void Init(ThingDef? thingdef, ThingDef stuffDef, IntVec3 position, Rot4 rotation, IntVec3 origin)
    {
        _thingDef = thingdef;
        _terrainDef = null;
        _position = position - origin;
        _rotation = rotation;
        _stuff = stuffDef;
    }

    private void Init(TerrainDef terrain, IntVec3 position, IntVec3 origin)
    {
        _thingDef = null;
        _terrainDef = terrain;
        _position = position - origin;
        _rotation = Rot4.Invalid;
        _stuff = null;
    }
}
