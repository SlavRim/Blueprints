namespace Blueprints;

// Drag over an area to pick up what's in it, then place it somewhere else: buildings that can be reinstalled are
// reinstalled, everything else (walls, wall-mounted things, floors) is rebuilt there and removed here.
public class Designator_MoveBlueprint : Designator_CreateBlueprint
{
    public Designator_MoveBlueprint()
    {
        icon = TexCommand.Install;
        defaultLabel = Translations.Move;
        defaultDesc = Translations.MoveAreaHelp;
    }

    public override IEnumerable<FloatMenuOption> RightClickFloatMenuOptions => [WithFloorsOption()];

    public override void DesignateMultiCell(IEnumerable<IntVec3> cells) =>
        Blueprint.Create(cells, Map, true, true, WithFloors);
}
