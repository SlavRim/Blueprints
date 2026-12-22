// Mod.cs
// Copyright Karel Kroeze, 2020-2020

namespace Blueprints;

public class Mod: Verse.Mod {
    public static Settings Settings { get; private set; }
    public Mod(ModContentPack content) : base(content) {
        Settings = GetSettings<Settings>();
        Log.Message($"[{BuildMetadata.ModName}] {BuildMetadata.Summary}");
    }

    public override void DoSettingsWindowContents(Rect canvas) {
        Settings.DoWindowContents(canvas);
    }

    public override string SettingsCategory() {
        return Translations.SettingsCategory;
    }
}