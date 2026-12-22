namespace Blueprints;

public static class Extensions 
{
    public static bool IsValidBlueprintTerrain(this TerrainDef terrain) {
        return terrain.designationCategory is not null;
    }

    public static bool IsValidBlueprintThing(this Thing thing)
    {
        return thing switch
        {
            RimWorld.Blueprint blueprint => blueprint.def.entityDefToBuild.designationCategory is not null &&
                                            thing.Faction == Faction.OfPlayer,
            Frame frame => frame.def.entityDefToBuild.designationCategory is not null &&
                           thing.Faction == Faction.OfPlayer,
            _ => thing.def.designationCategory is not null && thing.Faction == Faction.OfPlayer
        };
    }
}