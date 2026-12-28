using Verse.Sound;

// Command_RemovePlacedBlueprint.cs
// Shown on every part (vanilla blueprint or frame) of a placed Blueprints blueprint (see Patch_Blueprint_GetGizmos);
// cancels every remaining part of that placement, like vanilla's cancel (frames refund materials).

namespace Blueprints;

public class Command_RemovePlacedBlueprint : Command
{
    public Command_RemovePlacedBlueprint()
    {
        icon = Resources.Icon_RemoveBlueprint;
        defaultLabel = Translations.RemoveWhole;
        defaultDesc = Translations.RemoveWholeHelp;
        hotKey = KeyBindingDefOf2.Blueprint_RemovePlaced;
    }

    public override void ProcessInput(Event ev)
    {
        base.ProcessInput(ev);

        var placement = MapComponent_PlacedBlueprints.SelectedPlacement();
        var component = MapComponent_PlacedBlueprints.For(Find.CurrentMap);
        if (placement is null || component is null)
        {
            // a lone ghost of something unbuildable is its own whole blueprint
            RemoveSelectedGhosts();
            return;
        }

        foreach (var ghost in component.GhostsOf(placement).ToList())
        {
            Find.Selector.Deselect(ghost);
            ghost.Destroy(DestroyMode.Cancel);
        }

        component.Forget(placement);
        SoundDefOf.Designate_Cancel.PlayOneShotOnCamera();
    }

    private static void RemoveSelectedGhosts()
    {
        foreach (var ghost in Find.Selector.SelectedObjects.OfType<Blueprint_InstallGhost>().ToList())
        {
            Find.Selector.Deselect(ghost);
            ghost.Destroy(DestroyMode.Cancel);
        }

        SoundDefOf.Designate_Cancel.PlayOneShotOnCamera();
    }
}
