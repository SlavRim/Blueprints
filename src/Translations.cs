// Translations.cs
// Every translated string the mod uses, so the keyed strings in
// Assets/Languages/*/Keyed/Translations.xml are referenced from one place.

namespace Blueprints;

public static class Translations
{
    // Mod settings
    public static TaggedString SettingsCategory => "Fluffy.Blueprints".Translate();
    public static TaggedString CopyKey => "Fluffy.Blueprints.CopyKey".Translate();

    // Blueprint names
    public static TaggedString DefaultBlueprintName => "Fluffy.Blueprints.DefaultBlueprintName".Translate();

    public static TaggedString Plural(NamedArgument label) => "Fluffy.Blueprints.Plural".Translate(label);

    public static TaggedString NameAlreadyTaken(NamedArgument name) => "Fluffy.Blueprints.NameAlreadyTaken".Translate(name);

    public static TaggedString InvalidBlueprintName(NamedArgument name) => "Fluffy.Blueprints.InvalidBlueprintName".Translate(name);

    public static TaggedString ExportedBlueprintWithThatNameAlreadyExists(NamedArgument name) => "Fluffy.Blueprints.ExportedBlueprintWithThatNameAlreadyExists".Translate(name);

    // Create designator
    public static TaggedString Create => "Fluffy.Blueprints.Create".Translate();
    public static TaggedString CreateHelp => "Fluffy.Blueprints.CreateHelp".Translate();
    public static TaggedString NoStoredBlueprints => "Fluffy.Blueprints.NoStoredBlueprints".Translate();

    public static TaggedString LoadFromXML(NamedArgument name) => "Fluffy.Blueprints.LoadFromXML".Translate(name);

    public static TaggedString CannotCreateBlueprintNothingSelected =>
        "Fluffy.Blueprints.CannotCreateBluePrint_NothingSelected".Translate();

    // Copy command
    public static TaggedString Copy => "Fluffy.Blueprints.Copy".Translate();
    public static TaggedString CopyHelp => "Fluffy.Blueprints.CopyHelp".Translate();
    public static TaggedString CreateFromSelection => "Fluffy.Blueprints.CreateFromSelection".Translate();

    // Move command
    public static TaggedString Move => "Fluffy.Blueprints.Move".Translate();
    public static TaggedString MoveBlueprintHelp => "Fluffy.Blueprints.MoveBlueprintHelp".Translate();
    public static TaggedString MoveHelp => "Fluffy.Blueprints.MoveHelp".Translate();

    // Right-click on copy and move: take the floors along
    public static TaggedString FloorsOn => "Fluffy.Blueprints.FloorsOn".Translate();

    // Architect tab: copy and move an area
    public static TaggedString CopyAreaHelp => "Fluffy.Blueprints.CopyAreaHelp".Translate();
    public static TaggedString MoveAreaHelp => "Fluffy.Blueprints.MoveAreaHelp".Translate();

    // Select placed blueprint command
    public static TaggedString SelectWhole => "Fluffy.Blueprints.SelectWhole".Translate();
    public static TaggedString SelectWholeHelp => "Fluffy.Blueprints.SelectWholeHelp".Translate();
    public static TaggedString RemoveWhole => "Fluffy.Blueprints.RemoveWhole".Translate();
    public static TaggedString RemoveWholeHelp => "Fluffy.Blueprints.RemoveWholeHelp".Translate();

    // Change material commands
    public static TaggedString ChangeMaterial => "Fluffy.Blueprints.ChangeMaterial".Translate();
    public static TaggedString ChangeMaterialHelp => "Fluffy.Blueprints.ChangeMaterialHelp".Translate();
    public static TaggedString ChangeMaterialAll => "Fluffy.Blueprints.ChangeMaterialAll".Translate();
    public static TaggedString ChangeMaterialAllHelp => "Fluffy.Blueprints.ChangeMaterialAllHelp".Translate();

    // Blueprint designator
    public static TaggedString Rename => "Fluffy.Blueprints.Rename".Translate();
    public static TaggedString Remove => "Fluffy.Blueprints.Remove".Translate();
    public static TaggedString RemoveAndDeleteXML => "Fluffy.Blueprints.RemoveAndDeleteXML".Translate();
    public static TaggedString SaveToXML => "Fluffy.Blueprints.SaveToXML".Translate();
    public static TaggedString Cost => "Fluffy.Blueprint.Cost".Translate();

    public static TaggedString NothingAvailableInBlueprint(NamedArgument blueprint) => "Fluffy.Blueprints.NothingAvailableInBlueprint".Translate(blueprint);

    public static TaggedString XNotAvailableInBlueprint(NamedArgument blueprint, NamedArgument unavailable) => "Fluffy.Blueprints.XNotAvailableInBlueprint".Translate(blueprint, unavailable);

    // Rotating and flipping
    public static TaggedString UnRotatableNonSquare(NamedArgument thing) => "Fluffy.Blueprints.UnRotatable.NonSquare".Translate(thing);

    public static TaggedString UnRotatableHasInteractionCell(NamedArgument thing) => "Fluffy.Blueprints.UnRotatable.HasInteractionCell".Translate(thing);

    public static TaggedString UnFlippableHasInteractionCell(NamedArgument thing) => "Fluffy.Blueprints.UnFlippable.HasInteractionCell".Translate(thing);

    // Vanilla keys, translated by the game itself
    public static TaggedString UnchosenStuff => "UnchosenStuff".Translate();
    public static TaggedString MustPlaceOnWall => "MustPlaceOnWall".Translate();
    public static TaggedString NoStuffsToBuildWith => nameof(NoStuffsToBuildWith).Translate();

    public static TaggedString ProblemSavingFile(NamedArgument error) => "ProblemSavingFile".Translate(error);
}
