// Copyright Karel Kroeze, 2021-2021.
// Blueprints/Blueprints/Patch_InspectGizmoGrid_DrawInspectGizmoGridFor.cs

using System.Reflection.Emit;
using HarmonyLib;

namespace Blueprints;
#if RW_1_6_OR_GREATER
// 1.6 replaced InspectGizmoGrid with GizmoGridDrawer, which builds its gizmo list the same way.
[HarmonyPatch(typeof(GizmoGridDrawer), nameof(GizmoGridDrawer.DrawGizmoGridFor))]
#else
[HarmonyPatch(typeof(InspectGizmoGrid), nameof(InspectGizmoGrid.DrawInspectGizmoGridFor))]
#endif
public class Patch_InspectGizmoGrid_DrawInspectGizmoGridFor
{
#if RW_1_5_OR_GREATER
    public static MethodInfo clearInfo = AccessTools.Method(typeof(List<Gizmo>), nameof(List<Gizmo>.Clear));
#else
        public static MethodInfo clearInfo = AccessTools.Method(typeof(List<object>), nameof(List<object>.Clear));
        public static FieldInfo  objList   = AccessTools.Field(typeof(InspectGizmoGrid), "objList");
#endif
#if RW_1_6_OR_GREATER
    public static FieldInfo gizmoList = AccessTools.Field(typeof(GizmoGridDrawer), "gizmoList");
#else
        public static FieldInfo  gizmoList = AccessTools.Field(typeof(InspectGizmoGrid), "gizmoList");
#endif

    public static MethodInfo addGizmos = AccessTools.Method(typeof(Patch_InspectGizmoGrid_DrawInspectGizmoGridFor),
        nameof(AddGizmos));

    // Commands decide for themselves whether to show, through Command.Visible.
    public static void AddGizmos(List<Gizmo> gizmos)
    {
        gizmos.Add(new Command_CreateBlueprintCopyFromSelected());
        gizmos.Add(new Command_MoveSelected());
        gizmos.Add(new Command_SelectPlacedBlueprint());
        gizmos.Add(new Command_ChangeMaterial(MaterialChange.Scope.Selected));
        gizmos.Add(new Command_ChangeMaterial(MaterialChange.Scope.SameTypes));
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> _instructions)
    {
        var instructions = _instructions.ToList();


        for (var i = 0; i < instructions.Count; i++)
        {
            yield return instructions[i];

#if RW_1_5_OR_GREATER
            // after gizmoList.Clear()
            if (i > 0 && instructions[i - 1].LoadsField(gizmoList)
                      && instructions[i].Calls(clearInfo))
            {
#else
                // 1.3/1.4: after objList.Clear(), where gizmoList is loaded next (the pattern Blueprints 3.x used)
                if (i > 0 && i + 1 < instructions.Count
                          && instructions[i - 1].LoadsField(objList)
                          && instructions[i].Calls(clearInfo)
                          && instructions[i + 1].LoadsField(gizmoList)) {
#endif
                Debug.Message("injecting blueprint gizmos");
                yield return new CodeInstruction(OpCodes.Ldsfld, gizmoList);
                yield return new CodeInstruction(OpCodes.Call, addGizmos);
            }
        }
    }
}
