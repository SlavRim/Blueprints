namespace Blueprints;

// The "With floors" entry in the right-click menu of the Copy and Move buttons: the same copy or move as a plain
// click, but taking the floors along.
public static class FloorsOption
{
    public static FloatMenuOption With(Action start) => new(Translations.FloorsOn, start);
}
