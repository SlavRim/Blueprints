using System.IO;

namespace Blueprints;

public class Designator_CreateBlueprint : Designator
{
    public Designator_CreateBlueprint()
    {
        icon = Resources.Icon_AddBlueprint;
        defaultLabel = Translations.Create;
        defaultDesc = Translations.CreateHelp;
        useMouseIcon = true;
        soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
        soundDragSustain = SoundDefOf.Designate_DragStandard;
        soundSucceeded = SoundDefOf.Designate_PlanAdd;
        tutorTag = "Blueprint";
    }

#if RW_1_6_OR_GREATER
    public override DrawStyleCategoryDef DrawStyleCategory => DrawStyleCategoryDefOf.FilledRectangle;
#else
        public override int DraggableDimensions => 2;
#endif

    public override IEnumerable<FloatMenuOption> RightClickFloatMenuOptions
    {
        get
        {
            var options = new List<FloatMenuOption>();

            foreach (var file in BlueprintController.GetSavedFilesList())
            {
                var name = Path.GetFileNameWithoutExtension(file.Name);
                if (BlueprintController.FindBlueprint(name) is null)
                {
                    options.Add(new FloatMenuOption(Translations.LoadFromXML(name),
                        delegate
                        {
                            BlueprintController.Add(BlueprintController.LoadFromXML(file.Name));
                        }));
                }
            }

            if (options.NullOrEmpty())
            {
                Messages.Message(Translations.NoStoredBlueprints,
                    MessageTypeDefOf.RejectInput);
            }

            return options;
        }
    }

    // whether the area being dragged takes the floors along: only when started from the "With floors" menu entry
    protected bool WithFloors { get; private set; }

    private bool _floorsNext;

    protected FloatMenuOption WithFloorsOption() => FloorsOption.With(() =>
    {
        _floorsNext = true;
        Find.DesignatorManager.Select(this);
    });

    public override void Selected()
    {
        base.Selected();
        WithFloors = _floorsNext;
        _floorsNext = false;
    }

    public override AcceptanceReport CanDesignateCell(IntVec3 loc)
    {
        var things = loc.GetThingList(Map);
        return loc.InBounds(Map) &&
               !loc.Fogged(Map) &&
               (loc.GetTerrain(Map).IsValidBlueprintTerrain() ||
                (!things.NullOrEmpty() &&
                 things.Any(thing => thing.IsValidBlueprintThing())));
    }

    public override void RenderHighlight(List<IntVec3> dragCells) => DesignatorUtility.RenderHighlightOverSelectableCells(this, dragCells);

    public override void DesignateMultiCell(IEnumerable<IntVec3> cells) => Blueprint.Create(cells, Map);
}
