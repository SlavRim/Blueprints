namespace Blueprints;

// Picks up the selected things and the floors under them: place the resulting ghost somewhere else and every
// building that can be reinstalled gets a reinstall order; the rest is rebuilt there and removed here.
public class Command_MoveSelected : Command
{
    public Command_MoveSelected()
    {
        icon = TexCommand.Install;
        defaultLabel = Translations.Move;
        defaultDesc = Translations.MoveHelp;
        tutorTag = "Blueprint";
    }

    // Vanilla offers reinstalling a single building already, and a single blueprint has Command_MoveBlueprint.
    public override bool Visible => IsShown;

    public static bool IsShown =>
        Find.Selector.SelectedObjects.OfType<Thing>().Count(thing => thing.IsValidBlueprintThing()) > 1;

    // see Command_MoveBlueprint.GroupsWith
    public override bool GroupsWith(Gizmo other) => other is not Command_MoveBlueprint && base.GroupsWith(other);

    public override void ProcessInput(Event ev)
    {
        base.ProcessInput(ev);
        Blueprint.CreateMove(Find.Selector.SelectedObjects.OfType<Thing>());
    }
}
