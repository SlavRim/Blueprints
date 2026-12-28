namespace Blueprints;

public static class Extensions
{
    public static bool IsValidBlueprintTerrain(this TerrainDef terrain) => terrain.designationCategory is not null;

    // a building that can be picked up and put down somewhere else (vanilla's "Reinstall")
    public static bool IsReinstallable(this Thing thing) => thing is Building { Spawned: true } building && building.def.Minifiable &&
               building.Faction == Faction.OfPlayer;

    public static bool IsValidBlueprintThing(this Thing thing) => thing switch
    {
        RimWorld.Blueprint blueprint => blueprint.def.entityDefToBuild.designationCategory is not null &&
                                        thing.Faction == Faction.OfPlayer,
        Frame frame => frame.def.entityDefToBuild.designationCategory is not null &&
                       thing.Faction == Faction.OfPlayer,
        _ => thing.def.designationCategory is not null && thing.Faction == Faction.OfPlayer
    };
}
