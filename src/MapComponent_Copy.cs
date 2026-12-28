// MapComponent_Copy.cs
// Copyright Karel Kroeze, 2020-2020

namespace Blueprints;

public class MapComponent_Copy(Map map) : MapComponent(map)
{
    public static bool Valid =>
        Find.Selector.SelectedObjects.OfType<Thing>().Count(b => b.IsValidBlueprintThing()) > 2;

    public override void MapComponentOnGUI()
    {
        if (!Mod.Settings.CopyKey.JustPressed || !Valid) return;
        Event.current.Use();
        Blueprint.Create(Find.Selector.SelectedObjects.OfType<Thing>().Where(b => b.IsValidBlueprintThing()),
            true);
    }
}
