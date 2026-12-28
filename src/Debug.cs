using System.Diagnostics;

namespace Blueprints;

public static class Debug
{
    private static string Decorate(string message) => $"Blueprints :: {message}";

    [Conditional("DEBUG")]
    public static void Message(string message) => Log.Message(Decorate(message));
}
