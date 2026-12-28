// Command_MoveBlueprint.cs
// Shown when a blueprint that is not being built yet is selected: picks up the selected blueprints, to place them
// somewhere else. With several things selected, Command_MoveSelected is shown instead: it takes blueprints as well.

namespace Blueprints;

public class Command_MoveBlueprint : Command
{
    public Command_MoveBlueprint()
    {
        icon = TexCommand.Install;
        defaultLabel = Translations.Move;
        defaultDesc = Translations.MoveBlueprintHelp;
    }

    public override bool Visible => !Command_MoveSelected.IsShown && SelectedBlueprints().Any();

    // The gizmo grid merges gizmos with the same label and icon into one group and draws only its first, which would
    // be Command_MoveSelected: hidden for a single selected thing, so this button would never be drawn.
    public override bool GroupsWith(Gizmo other) => false;

    public override void ProcessInput(Event ev)
    {
        base.ProcessInput(ev);
        Blueprint.CreateMove(SelectedBlueprints());
    }

    private static IEnumerable<Thing> SelectedBlueprints() =>
        Find.Selector.SelectedObjects.OfType<Thing>().Where(thing => thing.IsMovableBlueprint());
}
