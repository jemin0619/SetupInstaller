namespace SetupInstaller.Domain.Entities;

public sealed class ManualInputDialogRequest
{
    public string Title { get; init; } = string.Empty;
    public string Prompt { get; init; } = string.Empty;
    public string InitialValue { get; init; } = string.Empty;
}
