using JetBrains.Annotations;

namespace Blueprints;

// Gives every blueprint def (build and install blueprints) the button that moves a blueprint that is not being built
// yet, through vanilla's own comp gizmos. Added to the defs at startup (see Resources).
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class CompProperties_MoveBlueprint : CompProperties
{
    public CompProperties_MoveBlueprint() => compClass = typeof(CompMoveBlueprint);

    public static void AddToBlueprintDefs()
    {
        foreach (var def in DefDatabase<ThingDef>.AllDefsListForReading)
        {
            if (def.IsBlueprint && def.entityDefToBuild is not null && !def.HasComp(typeof(CompMoveBlueprint)))
            {
                def.comps.Add(new CompProperties_MoveBlueprint());
            }
        }
    }
}

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class CompMoveBlueprint : ThingComp
{
    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        foreach (var gizmo in base.CompGetGizmosExtra())
        {
            yield return gizmo;
        }

        if (parent.IsMovableBlueprint())
        {
            yield return new Command_MoveBlueprint();
        }
    }
}
