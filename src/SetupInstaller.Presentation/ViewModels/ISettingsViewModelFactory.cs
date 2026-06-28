using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Presentation.ViewModels;

public interface ISettingsViewModelFactory
{
    SettingsViewModel Create(AppSettings settings);
}
