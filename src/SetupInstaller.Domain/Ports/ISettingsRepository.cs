using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface ISettingsRepository
{
    AppSettings Load();
    void Save(AppSettings settings);
}
