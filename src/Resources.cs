namespace Blueprints;

[StaticConstructorOnStartup]
public class Resources
{
    public static Color ghostBlue = new(.25f, .50f, .50f, .5f);
    public static Color ghostGrey = new(.8f, .8f, .8f, .5f);
    public static Color ghostRed = new(.5f, .08f, .08f, .5f);

    public static Texture2D
        Icon_AddBlueprint,
        Icon_Blueprint,
        Icon_Edit,
        RotLeftTex,
        RotRightTex,
        FlipTex,
        Icon_RemoveBlueprint;

    private static readonly Material _mouseOverBracketMaterial =
        MaterialPool.MatFrom("UI/Overlays/MouseoverBracketTex", ShaderDatabase.MetaOverlay);

    private static readonly Dictionary<Color, Material> _ghostFloors = [];

    static Resources()
    {
        Blueprint_InstallGhost.Setup();
        CompProperties_MoveBlueprint.AddToBlueprintDefs();
        Icon_AddBlueprint = ContentFinder<Texture2D>.Get("Icons/AddBlueprint");
        Icon_Blueprint = ContentFinder<Texture2D>.Get("Icons/Blueprint");
        Icon_Edit = ContentFinder<Texture2D>.Get("Icons/Edit");
        RotLeftTex = ContentFinder<Texture2D>.Get("UI/Widgets/RotLeft");
        RotRightTex = ContentFinder<Texture2D>.Get("UI/Widgets/RotRight");
        FlipTex = ContentFinder<Texture2D>.Get("Icons/Flip");
        // vanilla cancel icon
        Icon_RemoveBlueprint = ContentFinder<Texture2D>.Get("UI/Designators/Cancel");
    }

    public static IntVec3 Offset(IntVec2 size, Rot4 from, Rot4 to)
    {
        var alt = AltitudeLayer.Blueprint.AltitudeFor();
        return (GenThing.TrueCenter(IntVec3.Zero, from, size, alt) -
                GenThing.TrueCenter(IntVec3.Zero, to, size, alt)).ToIntVec3();
    }

    public static IntVec3 CenterPosition(IntVec3 bottomLeft, IntVec2 size, Rot4 rotation) => bottomLeft + new IntVec3((size.x - 1) / 2, 0, (size.z - 1) / 2);

    public static Color GhostColor(PlacementReport placementReport) => placementReport switch
    {
        PlacementReport.CanNotPlace => ghostRed,
        PlacementReport.CanPlace => ghostBlue,
        PlacementReport.AlreadyPlaced => ghostGrey,
        _ => Color.white,
    };

    public static Material GhostFloorMaterial(PlacementReport placementReport)
    {
        var color = GhostColor(placementReport);
        if (_ghostFloors.TryGetValue(color, out var ghost))
        {
            return ghost;
        }

        ghost = new Material(_mouseOverBracketMaterial)
        {
            color = color
        };
        _ghostFloors.Add(color, ghost);
        return ghost;
    }

    public static void SetDesignatorRotation(Designator_Place designator, Rot4 rotation) => designator.placingRot = rotation;
}
