namespace Blueprints;

// A reinstall blueprint is where a building is about to appear. Pawns standing on it keep it from being built, and
// get stuck once it is, so make them walk around such blueprints when they can.
[StaticConstructorOnStartup]
public static class PathCosts
{
    // below 25, so that neighbouring blueprints add up instead of counting once
    private const int InstallBlueprintPathCost = 20;

    static PathCosts()
    {
        foreach (var def in DefDatabase<ThingDef>.AllDefs)
        {
            var blueprintDef = def.installBlueprintDef;
            if (blueprintDef is not null && blueprintDef.pathCost < InstallBlueprintPathCost)
            {
                blueprintDef.pathCost = InstallBlueprintPathCost;
            }
        }
    }
}
