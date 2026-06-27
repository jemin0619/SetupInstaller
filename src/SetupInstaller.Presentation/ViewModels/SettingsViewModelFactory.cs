using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Presentation.ViewModels;

public class SettingsViewModelFactory : ISettingsViewModelFactory
{
    public SettingsViewModel Create(AppSettings settings) => new(settings);
}
