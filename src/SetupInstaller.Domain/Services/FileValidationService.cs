using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Services;

/// <summary>Business rules for validating generic text-based files.</summary>
public class FileValidationService
{
    public bool IsFileValid(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return false;

        // Generic rule: file should not be empty and should not contain corruption markers.
        return !content.Contains("[CORRUPTED]", StringComparison.OrdinalIgnoreCase);
    }
}
