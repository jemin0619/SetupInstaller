namespace SetupInstaller.Domain.Entities;

public class SpecItem
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public List<SpecItem> Children { get; set; } = new();
}

public class SpecData
{
    public List<SpecItem> Items { get; set; } = new();
}
