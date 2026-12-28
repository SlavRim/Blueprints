using System.Reflection;
using HarmonyLib;
using JetBrains.Annotations;

namespace Blueprints;

// Every ghost (blueprint, reinstall blueprint, frame) of a placed Blueprints blueprint, but not a plain vanilla one, gets the red X button that removes
// the whole placement (vanilla's own cancel button removes just the one). Added to the ghosts themselves rather than to the gizmo grid, so it is always offered.
// Only the ghost classes are patched (their subclasses call these), not Thing.GetGizmos, which runs for every thing in the game.
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch]
public static class Patch_Blueprint_GetGizmos
{
    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.DeclaredMethod(typeof(RimWorld.Blueprint), nameof(Thing.GetGizmos));
        yield return AccessTools.DeclaredMethod(typeof(Frame), nameof(Thing.GetGizmos));
    }

    public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result, Thing __instance)
    {
        foreach (var gizmo in __result)
        {
            yield return gizmo;
        }

        if (!__instance.Spawned)
        {
            yield break;
        }

        var inPlacement = MapComponent_PlacedBlueprints.For(__instance.Map)?.PlacementOf(__instance) is not null;

        if (inPlacement || __instance is Blueprint_InstallGhost { PlacedByMod: true })
        {
            yield return new Command_RemovePlacedBlueprint();
        }
    }
}
