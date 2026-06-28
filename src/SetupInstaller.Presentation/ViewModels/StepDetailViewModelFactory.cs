using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Presentation.ViewModels;

public class StepDetailViewModelFactory : IStepDetailViewModelFactory
{
    public StepDetailViewModel Create(
        string stepName,
        string description,
        StepStatus initialStatus,
        string initialMessage,
        Func<Task<StepResult>> runAction)
        => new(stepName, description, initialStatus, initialMessage, runAction);
}
