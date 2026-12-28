// Copyright Karel Kroeze, 2020-2021.
// Blueprints/Blueprints/Command_CreateBlueprintCopyFromSelected.cs

namespace Blueprints;

public class Command_CreateBlueprintCopyFromSelected : Command
{
    public Command_CreateBlueprintCopyFromSelected()
    {
        icon = Resources.Icon_AddBlueprint;
        defaultLabel = Translations.Copy;
        defaultDesc = Translations.CopyHelp;
        tutorTag = "Blueprint";
    }

    public override IEnumerable<FloatMenuOption> RightClickFloatMenuOptions
    {
        get
        {
            List<FloatMenuOption> options =
            [
                FloorsOption.With(() => Blueprint.Create(SelectedThings(), true, withFloors: true)),
                new(Translations.CreateFromSelection, () => Blueprint.Create(SelectedThings()))
            ];
            return options;
        }
    }

    private static IEnumerable<Thing> SelectedThings() =>
        Find.Selector.SelectedObjects.OfType<Thing>().Where(b => b.IsValidBlueprintThing());

    public override bool Visible => MapComponent_Copy.Valid;

    public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
    {
        var result = base.GizmoOnGUI(topLeft, maxWidth, parms);
        var labelRect = new Rect(topLeft.x + 5, topLeft.y + 5, maxWidth, 18);
        Text.Font = GameFont.Tiny;
        var label = Mod.Settings.CopyKey.Label;
        var size = Text.CalcSize(label);
        Widgets.DrawBoxSolid(new Rect(topLeft + new Vector2(3, 3), size + new Vector2(5, 0)),
            new Color(0f, 0f, 0f, .4f));
        Widgets.Label(labelRect, label);
        Text.Font = GameFont.Small;
        return result;
    }

    public override void ProcessInput(Event ev)
    {
        base.ProcessInput(ev);
        Blueprint.Create(SelectedThings(), true, withFloors: false);
    }
}
