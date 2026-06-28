using Microsoft.Extensions.Logging;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Application.Steps.Check;

/// <summary>
/// Sample step demonstrating dialog-based user input and repository persistence.
/// </summary>
public class ManualInputAndPersistStep : ICheckStep
{
    private readonly IDialogService _dialogService;
    private readonly IMyRepository _myRepository;
    private readonly ILogger<ManualInputAndPersistStep> _logger;

    public string StepName => "Manual Input And Persist";

    public ManualInputAndPersistStep(
        IDialogService dialogService,
        IMyRepository myRepository,
        ILogger<ManualInputAndPersistStep> logger)
    {
        _dialogService = dialogService;
        _myRepository = myRepository;
        _logger = logger;
    }

    public string GetDescription(AppSettings settings)
        => "Opens a dialog during step execution, receives user input when the dialog closes, and persists the value through IMyRepository.";

    public async Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: opening manual input dialog", StepName);

            var dialogResult = await _dialogService.ShowManualInputDialogAsync(
                new ManualInputDialogRequest
                {
                    Title = "Sample Input",
                    Prompt = "Enter a value to persist through IMyRepository.",
                    InitialValue = string.Empty
                },
                cancellationToken);

            if (dialogResult is null)
            {
                return StepResult.Warning("Manual input dialog was canceled.");
            }

            await _myRepository.SaveSelectedValueAsync(dialogResult.InputValue, cancellationToken);

            return StepResult.Success(
                $"Input '{dialogResult.InputValue}' was received and sent to repository.",
                data: dialogResult);
        }
        catch (NotImplementedException ex)
        {
            _logger.LogWarning(ex, "Repository implementation is not provided for {StepName}", StepName);
            return StepResult.Warning("Repository adapter is intentionally not implemented for this sample step.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return StepResult.Failure($"Manual input step error: {ex.Message}", ex);
        }
    }
}
