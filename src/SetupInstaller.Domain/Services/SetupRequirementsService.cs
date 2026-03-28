using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Services;

public class SetupRequirementsService
{
    /// <summary>
    /// Analyse the proprietary file data and return a list of additional keys
    /// that need to be added or modified in the target file.
    /// </summary>
    public IEnumerable<(string Key, string Value)> DetectRequirements(
        Dictionary<string, string> proprietaryData,
        Dictionary<string, string> targetData)
    {
        var required = new List<(string, string)>();

        // Business rule example: if proprietary file has "FeatureX=1"
        // and target does not have that entry, add it.
        foreach (var kvp in proprietaryData)
        {
            if (!targetData.ContainsKey(kvp.Key))
                required.Add((kvp.Key, kvp.Value));
        }

        return required;
    }
}
