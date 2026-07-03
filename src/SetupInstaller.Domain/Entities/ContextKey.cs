namespace SetupInstaller.Domain.Entities;

public abstract record ContextKey(string Name);

public sealed record ContextKey<T>(string Name) : ContextKey(Name);

public static class ContextKeys
{
    public static readonly ContextKey<string> ControllerName = new("ControllerName");
    public static readonly ContextKey<string> CsvPath = new("CsvPath");
    public static readonly ContextKey<string> ResolvedName = new("ResolvedName");
    public static readonly ContextKey<string> ResolvedCombo = new("ResolvedCombo");
    public static readonly ContextKey<string> SummaryText = new("SummaryText");
    public static readonly ContextKey<List<string>> Warnings = new("Warnings");
}
