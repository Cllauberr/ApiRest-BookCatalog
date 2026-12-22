namespace api_rest.Modules;

public static class ModuleKeys
{
    public const string TestCaseLibrary = "test-case-library";

    public static readonly string[] All = [TestCaseLibrary];

    public static bool IsKnown(string? moduleKey) => moduleKey is not null && All.Contains(moduleKey);
}
