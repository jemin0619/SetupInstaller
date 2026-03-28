using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Setup;

public class XmlModificationStep : ISetupStep
{
    private readonly IXmlEditor _xmlEditor;
    private readonly ILogger<XmlModificationStep> _logger;

    public string StepName => "XML Modification";

    public string GetDescription(AppSettings settings)
        => $"Modifies the XML configuration file at:\n{settings.XmlFilePath}\n\nSets element at XPath '{XPath}' to '{NewValue}'.";

    // These are the XPath + value pairs this step applies.
    // In a real scenario you might store them in settings; here they are hard-coded
    // for the current installer type and can be overridden via subclassing / decoration.
    public string XPath { get; set; } = "/root/config";
    public string NewValue { get; set; } = "configured";

    public XmlModificationStep(IXmlEditor xmlEditor, ILogger<XmlModificationStep> logger)
    {
        _xmlEditor = xmlEditor;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: modifying '{Path}'", StepName, settings.XmlFilePath);

            _xmlEditor.ModifyElement(settings.XmlFilePath, XPath, NewValue);
            return Task.FromResult(StepResult.Success($"XML file modified: '{settings.XmlFilePath}'."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"XML modification error: {ex.Message}", ex));
        }
    }
}
