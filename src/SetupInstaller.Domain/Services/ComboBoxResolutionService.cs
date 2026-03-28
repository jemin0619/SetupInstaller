using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.ValueObjects;

namespace SetupInstaller.Domain.Services;

public class ComboBoxResolutionService
{
    /// <summary>
    /// Given an INI config value, resolve which combo box item should be selected
    /// according to the provided mappings.
    /// </summary>
    public string? Resolve(string configValue, IEnumerable<ComboBoxMapping> mappings)
    {
        foreach (var mapping in mappings)
        {
            if (string.Equals(mapping.RecognizedValue, configValue, StringComparison.OrdinalIgnoreCase))
                return mapping.MappedComboItem;
        }
        return null;
    }
}
