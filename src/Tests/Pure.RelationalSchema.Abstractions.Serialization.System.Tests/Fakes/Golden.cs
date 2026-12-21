namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;

internal static class Golden
{
    public static string Json(string name, string options)
    {
        return File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Golden", $"{name}.{options}.json")
        );
    }
}
