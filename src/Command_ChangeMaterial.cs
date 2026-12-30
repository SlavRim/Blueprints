// Command_ChangeMaterial.cs
// Shown when blueprints that are not being built yet are selected, whoever placed them: picks another material for
// them. With Scope.SameTypes it also covers every other blueprint of the same type that was placed together with a
// selected one (all the walls, all the chairs), and is only shown when that is more than the selection.

namespace Blueprints;

public class Command_ChangeMaterial : Command
{
    private readonly List<Blueprint_Build> _targets;
    private readonly bool _visible;

    public Command_ChangeMaterial(MaterialChange.Scope scope)
    {
        var selected = MaterialChange.Selected();
        var sameTypes = scope == MaterialChange.Scope.SameTypes;
        _targets = sameTypes ? MaterialChange.WithSameTypes(selected) : selected;
        _visible = _targets.Count > (sameTypes ? selected.Count : 0);

        defaultLabel = sameTypes ? Translations.ChangeMaterialAll : Translations.ChangeMaterial;
        defaultDesc = sameTypes ? Translations.ChangeMaterialAllHelp : Translations.ChangeMaterialHelp;

        // after vanilla's copy and change style
#if RW_1_4_OR_GREATER
        Order = sameTypes ? 17f : 16f;
#else
        order = sameTypes ? 17f : 16f;
#endif

        // the material (or floor) of the first one, to see what it is now
        var first = selected.FirstOrDefault();
        BuildableDef? current = first?.def.entityDefToBuild is TerrainDef floor ? floor : first?.stuffToUse;
        icon = current?.uiIcon ?? Resources.Icon_Blueprint;
        defaultIconColor = current?.uiIconColor ?? Color.white;
    }

    public override bool Visible => _visible;

    public override string? TopRightLabel => _targets.Count > 1 ? _targets.Count.ToStringCached() : null;

    public override void ProcessInput(Event ev)
    {
        base.ProcessInput(ev);
        MaterialChange.Choose(_targets);
    }
}
