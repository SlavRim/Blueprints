namespace Blueprints;

// Drag over an area to get a temporary blueprint of everything in it, to place somewhere else.
public class Designator_CopyBlueprint : Designator_CreateBlueprint
{
    public Designator_CopyBlueprint()
    {
        defaultLabel = Translations.Copy;
        defaultDesc = Translations.CopyAreaHelp;
    }

    public override IEnumerable<FloatMenuOption> RightClickFloatMenuOptions => [WithFloorsOption()];

    public override void DesignateMultiCell(IEnumerable<IntVec3> cells) =>
        Blueprint.Create(cells, Map, true, withFloors: WithFloors);
}
