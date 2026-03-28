namespace SetupInstaller.Domain.ValueObjects;

public class ComboBoxMapping
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ConfigKey { get; set; } = string.Empty;
    public string RecognizedValue { get; set; } = string.Empty;
    public string MappedComboItem { get; set; } = string.Empty;
}
