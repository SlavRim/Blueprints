using HarmonyLib;
using JetBrains.Annotations;
using Verse.AI;

namespace Blueprints;

// When a building stands where something else is to be built, vanilla has colonists deconstruct it. A building that
// is itself waiting to be reinstalled elsewhere (as with a move) is uninstalled instead, so that it survives and
// its own reinstall blueprint carries on with the minified thing.
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(GenConstruct), nameof(GenConstruct.HandleBlockingThingJob))]
public static class Patch_HandleBlockingThingJob
{
    public static bool Prefix(Thing constructible, Pawn worker, bool forced, ref Job? __result)
    {
        if (GenConstruct.FirstBlockingThing(constructible, worker) is not Building { Spawned: true } blocker ||
            !blocker.def.Minifiable ||
            InstallBlueprintUtility.ExistingBlueprintFor(blocker) is null)
        {
            return true;
        }

        if (worker.WorkTypeIsDisabled(WorkTypeDefOf.Construction) ||
            worker.workSettings is { } settings && !settings.WorkIsActive(WorkTypeDefOf.Construction))
        {
            return true;
        }

        if (!forced && blocker.IsForbidden(worker))
        {
            return true;
        }

        if (!worker.CanReserveAndReach(blocker, PathEndMode.Touch, worker.NormalMaxDanger(), 1, -1, null, forced))
        {
            return true;
        }

        // the uninstall job only runs on a designated building
        var designations = blocker.Map.designationManager;
        if (designations.DesignationOn(blocker, DesignationDefOf.Uninstall) is null)
        {
            designations.AddDesignation(new Designation(blocker, DesignationDefOf.Uninstall));
        }

        __result = JobMaker.MakeJob(JobDefOf.Uninstall, blocker);
        return false;
    }
}
