using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Presentation.ViewModels;

public interface IStepDetailViewModelFactory
{
    StepDetailViewModel Create(
        string stepName,
        string description,
        StepStatus initialStatus,
        string initialMessage,
        Func<Task<StepResult>> runAction);
}
