namespace Blueprints;

public static class Extensions
{
    public static bool IsValidBlueprintTerrain(this TerrainDef terrain) => terrain.designationCategory is not null;

    // a building that can be picked up and put down somewhere else (vanilla's "Reinstall")
    public static bool IsReinstallable(this Thing thing) => thing is Building { Spawned: true } building && building.def.Minifiable &&
               building.Faction == Faction.OfPlayer;

    // a blueprint that is not being built yet, so that it can be picked up and placed somewhere else
    public static bool IsMovableBlueprint(this Thing thing) =>
        thing is Blueprint_Build or Blueprint_Install && thing.Spawned && thing.Faction == Faction.OfPlayer;

    // a blueprint that is not being built yet and is made from a material (walls, furniture) or is a floor, which
    // gets another kind of floor instead
    public static bool CanChangeMaterial(this Thing thing) =>
        thing is Blueprint_Build { Spawned: true } blueprint && blueprint.Faction == Faction.OfPlayer &&
        blueprint.def.entityDefToBuild is ThingDef { MadeFromStuff: true } or TerrainDef { BuildableByPlayer: true };

    public static bool IsValidBlueprintThing(this Thing thing) => thing switch
    {
        RimWorld.Blueprint blueprint => (blueprint.def.entityDefToBuild.designationCategory is not null || blueprint is Blueprint_Install) &&
                                        thing.Faction == Faction.OfPlayer,
        Frame frame => frame.def.entityDefToBuild.designationCategory is not null &&
                       thing.Faction == Faction.OfPlayer,
        // a building that cannot be built (an ancient casket made minifiable by a mod, say) still comes along:
        // a move reinstalls it, and a copy shows it without ever placing it
        _ => (thing.def.designationCategory is not null || thing is Building { def.Minifiable: true }) &&
             thing.Faction == Faction.OfPlayer
    };
}
