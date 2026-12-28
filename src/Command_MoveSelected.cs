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

    // Vanilla offers reinstalling a single building already.
    public override bool Visible =>
        Find.Selector.SelectedObjects.OfType<Thing>().Count(thing => thing.IsValidBlueprintThing()) > 1;

    public override void ProcessInput(Event ev)
    {
        base.ProcessInput(ev);
        Blueprint.CreateMove(Find.Selector.SelectedObjects.OfType<Thing>());
    }
}
