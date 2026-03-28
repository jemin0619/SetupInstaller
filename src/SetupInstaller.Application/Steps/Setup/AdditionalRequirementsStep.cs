using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Domain.Services;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Setup;

public class AdditionalRequirementsStep : ISetupStep
{
    private readonly IProprietaryFileEditor _proprietaryEditor;
    private readonly IFileSystemService _fileSystem;
    private readonly SetupRequirementsService _requirementsService;
    private readonly ILogger<AdditionalRequirementsStep> _logger;

    public string StepName => "Additional Requirements";

    public string GetDescription(AppSettings settings)
        => $"Detects and applies additional configuration requirements.\n\nReads from:\n{settings.ProprietaryFilePath}\n\nWrites requirements to:\n{settings.TargetFilePath}";

    public AdditionalRequirementsStep(
        IProprietaryFileEditor proprietaryEditor,
        IFileSystemService fileSystem,
        SetupRequirementsService requirementsService,
        ILogger<AdditionalRequirementsStep> logger)
    {
        _proprietaryEditor = proprietaryEditor;
        _fileSystem = fileSystem;
        _requirementsService = requirementsService;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}", StepName);

            var proprietaryData = _proprietaryEditor.Read(settings.ProprietaryFilePath);
            var targetContent = _fileSystem.FileExists(settings.TargetFilePath)
                ? ParseSimpleKeyValue(_fileSystem.ReadAllText(settings.TargetFilePath))
                : new Dictionary<string, string>();

            var requirements = _requirementsService.DetectRequirements(proprietaryData, targetContent).ToList();

            if (!requirements.Any())
                return Task.FromResult(StepResult.Success("No additional requirements detected."));

            foreach (var (key, value) in requirements)
                targetContent[key] = value;

            _fileSystem.WriteAllText(settings.TargetFilePath, SerializeKeyValue(targetContent));

            return Task.FromResult(StepResult.Success($"Applied {requirements.Count} additional requirement(s) to '{settings.TargetFilePath}'."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"Additional requirements error: {ex.Message}", ex));
        }
    }

    private static Dictionary<string, string> ParseSimpleKeyValue(string content)
    {
        var result = new Dictionary<string, string>();
        foreach (var line in content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None))
        {
            var parts = line.Split('=', 2);
            if (parts.Length == 2)
                result[parts[0].Trim()] = parts[1].Trim();
        }
        return result;
    }

    private static string SerializeKeyValue(Dictionary<string, string> data)
        => string.Join(Environment.NewLine, data.Select(kvp => $"{kvp.Key}={kvp.Value}"));
}
