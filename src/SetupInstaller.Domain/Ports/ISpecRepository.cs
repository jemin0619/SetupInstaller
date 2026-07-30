using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface ISpecRepository
{
    SpecData Load();
    void Save(SpecData data);
}
