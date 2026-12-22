// Translations.cs
// Every translated string the mod uses, so the keyed strings in
// Assets/Languages/*/Keyed/Translations.xml are referenced from one place.

namespace Blueprints;

public static class Translations {
    // Mod settings
    public static TaggedString SettingsCategory => "Fluffy.Blueprints".Translate();
    public static TaggedString CopyKey          => "Fluffy.Blueprints.CopyKey".Translate();

    // Blueprint names
    public static TaggedString DefaultBlueprintName => "Fluffy.Blueprints.DefaultBlueprintName".Translate();

    public static TaggedString Plural(NamedArgument label) {
        return "Fluffy.Blueprints.Plural".Translate(label);
    }

    public static TaggedString NameAlreadyTaken(NamedArgument name) {
        return "Fluffy.Blueprints.NameAlreadyTaken".Translate(name);
    }

    public static TaggedString InvalidBlueprintName(NamedArgument name) {
        return "Fluffy.Blueprints.InvalidBlueprintName".Translate(name);
    }

    public static TaggedString ExportedBlueprintWithThatNameAlreadyExists(NamedArgument name) {
        return "Fluffy.Blueprints.ExportedBlueprintWithThatNameAlreadyExists".Translate(name);
    }

    // Create designator
    public static TaggedString Create             => "Fluffy.Blueprints.Create".Translate();
    public static TaggedString CreateHelp         => "Fluffy.Blueprints.CreateHelp".Translate();
    public static TaggedString NoStoredBlueprints => "Fluffy.Blueprints.NoStoredBlueprints".Translate();

    public static TaggedString LoadFromXML(NamedArgument name) {
        return "Fluffy.Blueprints.LoadFromXML".Translate(name);
    }

    public static TaggedString CannotCreateBlueprintNothingSelected =>
        "Fluffy.Blueprints.CannotCreateBluePrint_NothingSelected".Translate();

    // Copy command
    public static TaggedString Copy                => "Fluffy.Blueprints.Copy".Translate();
    public static TaggedString CopyHelp            => "Fluffy.Blueprints.CopyHelp".Translate();
    public static TaggedString CreateFromSelection => "Fluffy.Blueprints.CreateFromSelection".Translate();

    // Select placed blueprint command
    public static TaggedString SelectWhole     => "Fluffy.Blueprints.SelectWhole".Translate();
    public static TaggedString SelectWholeHelp => "Fluffy.Blueprints.SelectWholeHelp".Translate();
    public static TaggedString RemoveWhole     => "Fluffy.Blueprints.RemoveWhole".Translate();
    public static TaggedString RemoveWholeHelp => "Fluffy.Blueprints.RemoveWholeHelp".Translate();

    // Blueprint designator
    public static TaggedString Rename             => "Fluffy.Blueprints.Rename".Translate();
    public static TaggedString Remove             => "Fluffy.Blueprints.Remove".Translate();
    public static TaggedString RemoveAndDeleteXML => "Fluffy.Blueprints.RemoveAndDeleteXML".Translate();
    public static TaggedString SaveToXML          => "Fluffy.Blueprints.SaveToXML".Translate();
    public static TaggedString Cost               => "Fluffy.Blueprint.Cost".Translate();

    public static TaggedString NothingAvailableInBlueprint(NamedArgument blueprint) {
        return "Fluffy.Blueprints.NothingAvailableInBlueprint".Translate(blueprint);
    }

    public static TaggedString XNotAvailableInBlueprint(NamedArgument blueprint, NamedArgument unavailable) {
        return "Fluffy.Blueprints.XNotAvailableInBlueprint".Translate(blueprint, unavailable);
    }

    // Rotating and flipping
    public static TaggedString UnRotatableNonSquare(NamedArgument thing) {
        return "Fluffy.Blueprints.UnRotatable.NonSquare".Translate(thing);
    }

    public static TaggedString UnRotatableHasInteractionCell(NamedArgument thing) {
        return "Fluffy.Blueprints.UnRotatable.HasInteractionCell".Translate(thing);
    }

    public static TaggedString UnFlippableHasInteractionCell(NamedArgument thing) {
        return "Fluffy.Blueprints.UnFlippable.HasInteractionCell".Translate(thing);
    }

    // Vanilla keys, translated by the game itself
    public static TaggedString UnchosenStuff => "UnchosenStuff".Translate();

    public static TaggedString ProblemSavingFile(NamedArgument error) {
        return "ProblemSavingFile".Translate(error);
    }
}
