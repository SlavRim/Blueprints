// Command_SelectPlacedBlueprint.cs
// Shown when a part (vanilla blueprint or frame) of a placed Blueprints blueprint is selected;
// selects every remaining part of that placement.

namespace Blueprints;

public class Command_SelectPlacedBlueprint : Command
{
    public Command_SelectPlacedBlueprint()
    {
        icon = Resources.Icon_Blueprint;
        defaultLabel = Translations.SelectWhole;
        defaultDesc = Translations.SelectWholeHelp;
    }

    public override bool Visible => MapComponent_PlacedBlueprints.SelectedPlacement() is not null;

    public override void ProcessInput(Event ev)
    {
        base.ProcessInput(ev);

        var placement = MapComponent_PlacedBlueprints.SelectedPlacement();
        var component = MapComponent_PlacedBlueprints.For(Find.CurrentMap);
        if (placement is null || component is null)
        {
            return;
        }

        var selector = Find.Selector;
        selector.ClearSelection();
        foreach (var ghost in component.GhostsOf(placement))
        {
            selector.Select(ghost, false, false);
        }
    }
}
