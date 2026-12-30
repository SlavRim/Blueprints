// MaterialChange.cs
// Changes the material of blueprints that are not being built yet, whoever placed them: vanilla's ghosts only
// remember their material in Blueprint_Build.stuffToUse, which is read again whenever construction starts.

using Verse.Sound;

namespace Blueprints;

public static class MaterialChange
{
    public enum Scope
    {
        // the selected blueprints
        Selected,

        // the selected blueprints and every other blueprint of the same type that was placed together with them
        SameTypes
    }

    // how floors are told apart, from the broadest: the material they are paid in (granite blocks, steel, cloth), then
    // the architect dropdown they are in (a mod's shapes of floor, the patterns of carpet)
    private static readonly Func<TerrainDef, Def?>[] FloorGroupings =
        [FloorMaterial, floor => floor.designatorDropdown];

    // the selected blueprints that can still get another material
    public static List<Blueprint_Build> Selected() =>
        [.. Find.Selector.SelectedObjects.OfType<Blueprint_Build>().Where(blueprint => blueprint.CanChangeMaterial())];

    // the given blueprints and every other blueprint of the same type that was placed together with one of them
    // (all the walls of a placed blueprint when one of its walls is selected)
    public static List<Blueprint_Build> WithSameTypes(List<Blueprint_Build> blueprints)
    {
        if (blueprints.Count == 0) return blueprints;

        var component = MapComponent_PlacedBlueprints.For(blueprints[0].Map);
        if (component is null) return blueprints;

        var placed = new List<(PlacedBlueprint placement, BuildableDef type)>();
        foreach (var blueprint in blueprints)
            if (component.PlacementOf(blueprint) is { } placement)
                placed.Add((placement, blueprint.def.entityDefToBuild));

        var sameTypes = new List<Blueprint_Build>();
        foreach (var types in placed.GroupBy(pair => pair.placement, pair => pair.type))
        foreach (var ghost in component.GhostsOf(types.Key).OfType<Blueprint_Build>())
            if (ghost.CanChangeMaterial() && types.Contains(ghost.def.entityDefToBuild))
                sameTypes.Add(ghost);

        return [.. blueprints, .. sameTypes.Except(blueprints)];
    }

    // lets the player pick a material (or another floor, for floors), then gives it to every blueprint that can be
    // made from it
    public static void Choose(List<Blueprint_Build> blueprints)
    {
        var map = blueprints[0].Map;
        var types = blueprints.Select(blueprint => blueprint.def.entityDefToBuild).Distinct().ToList();
        List<FloatMenuOption> options =
        [
            .. Materials(map, types)
                .Select(stuff => new FloatMenuOption($"{stuff.LabelCap} ({map.resourceCounter.GetCount(stuff)})",
                                                     () => ApplyStuff(blueprints, stuff), stuff)),
            .. FloorOptions([.. Floors(types)], 0, floor => ApplyFloor(blueprints, floor))
        ];
        if (options.Count == 0)
        {
            Messages.Message(Translations.NoStuffsToBuildWith, MessageTypeDefOf.RejectInput, false);
            return;
        }

        Find.WindowStack.Add(new FloatMenu(options));
    }

    // the materials vanilla offers when placing a blueprint: one of the types can be made from it and the map has
    // some (god mode offers them all), most common first
    private static IEnumerable<ThingDef> Materials(Map map, List<BuildableDef> types) =>
        map.resourceCounter.AllCountedAmounts.Keys
            .Where(stuff => stuff.IsStuff && types.OfType<ThingDef>().Any(type => stuff.stuffProps.CanMake(type)) &&
                            (DebugSettings.godMode || map.listerThings.ThingsOfDef(stuff).Count > 0))
            .OrderByDescending(stuff => stuff.stuffProps.commonality)
            .ThenBy(stuff => stuff.BaseMarketValue);

    // the floors vanilla offers in the architect menu of the floors' category, once researched
    private static IEnumerable<TerrainDef> Floors(List<BuildableDef> types) =>
        DefDatabase<TerrainDef>.AllDefs
            .Where(floor => floor.BuildableByPlayer && (DebugSettings.godMode || floor.IsResearchFinished) &&
                            types.OfType<TerrainDef>()
                                .Any(type => type.designationCategory == floor.designationCategory));

    private static Def? FloorMaterial(TerrainDef floor) =>
        floor.costList?.Where(cost => cost.thingDef.IsStuff).OrderByDescending(cost => cost.count)
            .FirstOrDefault()?.thingDef;

    // the floors as menu options, in submenus by material and then by dropdown so that a mod with hundreds of floors
    // does not fill the screen: a grouping that tells nothing apart is skipped and a group of one floor is not a group
    private static List<FloatMenuOption> FloorOptions(List<TerrainDef> floors, int level, Action<TerrainDef> apply)
    {
        if (level == FloorGroupings.Length)
            return
            [
                .. floors.OrderBy(floor => floor.label)
                    .Select(floor => new FloatMenuOption(floor.LabelCap, () => apply(floor), floor.uiIcon,
                                                         floor.uiIconColor))
            ];

        var groups = floors.GroupBy(FloorGroupings[level]).ToList();
        if (groups.Count == 1)
            return FloorOptions(floors, level + 1, apply);

        var options = new List<FloatMenuOption>();
        foreach (var group in groups)
        {
            var members = group.OrderBy(floor => floor.label).ToList();
            var inner = FloorOptions(members, level + 1, apply);
            if (group.Key is null || inner.Count == 1)
            {
                options.AddRange(inner);
                continue;
            }

            // the first floor stands in for the group so that the menu shows what the floors look like
            var icon = members[0];
            var name = group.Key.label.NullOrEmpty() ? group.Key.defName : group.Key.LabelCap.Resolve();
            options.Add(new FloatMenuOption($"{name}…", () => Find.WindowStack.Add(new FloatMenu(inner)), icon.uiIcon,
                                            icon.uiIconColor));
        }

        return [.. options.OrderBy(option => option.Label)];
    }

    private static void ApplyStuff(List<Blueprint_Build> blueprints, ThingDef stuff)
    {
        var changed = false;
        foreach (var blueprint in blueprints)
        {
            // the player may have taken a while: a blueprint can be started, cancelled or changed by now, and
            // some of the selected types may not be made from this material
            if (blueprint.stuffToUse == stuff || !blueprint.CanChangeMaterial() ||
                blueprint.def.entityDefToBuild is not ThingDef type || !stuff.stuffProps.CanMake(type))
                continue;

            blueprint.stuffToUse = stuff;
            FleckMaker.ThrowMetaPuffs(blueprint.OccupiedRect(), blueprint.Map);
            changed = true;
        }

        if (changed)
            SoundDefOf.Designate_PlaceBuilding.PlayOneShotOnCamera();
    }

    // a floor blueprint only knows which floor it is, so it is swapped for a new blueprint of the other floor
    private static void ApplyFloor(List<Blueprint_Build> blueprints, TerrainDef floor)
    {
        var changed = false;
        foreach (var blueprint in blueprints)
        {
            var map = blueprint.Map;
            var cell = blueprint.Position;
            if (!blueprint.CanChangeMaterial() || blueprint.def.entityDefToBuild is not TerrainDef old ||
                old == floor || old.designationCategory != floor.designationCategory ||
                !GenConstruct.CanPlaceBlueprintAt(floor, cell, blueprint.Rotation, map, DebugSettings.godMode,
                                                  blueprint).Accepted)
                continue;

            var selected = Find.Selector.IsSelected(blueprint);
            var faction = blueprint.Faction;
            var rotation = blueprint.Rotation;
            Find.Selector.Deselect(blueprint);
            blueprint.Destroy(DestroyMode.Cancel);
#if RW_1_4_OR_GREATER
            var replacement = GenConstruct.PlaceBlueprintForBuild(floor, cell, map, rotation, faction, null);
#else
            var replacement = GenConstruct.PlaceBlueprintForBuild_NewTemp(floor, cell, map, rotation, faction, null);
#endif
            MapComponent_PlacedBlueprints.For(map)?.ReplaceDef(cell, old, floor);
            if (selected)
                Find.Selector.Select(replacement, false, false);

            FleckMaker.ThrowMetaPuffs(replacement.OccupiedRect(), map);
            changed = true;
        }

        if (changed)
            SoundDefOf.Designate_PlaceBuilding.PlayOneShotOnCamera();
    }
}
