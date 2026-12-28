using HarmonyLib;
using JetBrains.Annotations;
using Verse.AI;

namespace Blueprints;

// The only step vanilla's install work needs help with: an install blueprint of an unbuildable thing
// (Blueprint_InstallGhost) has no minified thing yet, so pick one that colonists can reach. From there on vanilla's
// own job hauls and installs it.
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(WorkGiver_ConstructDeliverResources), nameof(WorkGiver_ConstructDeliverResources.InstallJob))]
public static class Patch_InstallJob
{
    public static bool Prefix(Pawn pawn, Blueprint_Install install, ref Job? __result)
    {
        if (install is not Blueprint_InstallGhost ghost)
        {
            return true;
        }

        if (ghost.AssignedMiniIsGone)
        {
            ghost.Unassign();
        }

        if (!ghost.IsPlaceholder)
        {
            return true;
        }

        var target = (ThingDef)ghost.def.entityDefToBuild;
        var found = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForGroup(ThingRequestGroup.MinifiedThing),
            PathEndMode.ClosestTouch, TraverseParms.For(pawn), 9999f,
            thing => thing is MinifiedThing { Spawned: true } candidate && candidate.InnerThing?.def == target &&
                     !candidate.IsForbidden(pawn) && pawn.CanReserve(candidate) &&
                     InstallBlueprintUtility.ExistingBlueprintFor(candidate) is null);
        if (found is not MinifiedThing mini || !GenConstruct.CanPlaceBlueprintAt(target, ghost.Position, ghost.Rotation, ghost.Map, false, ghost, mini).Accepted)
        {
            __result = null;
            return false;
        }

        ghost.Assign(mini);
        return true;
    }
}
