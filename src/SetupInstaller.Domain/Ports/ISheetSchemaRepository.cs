using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

/// <summary>DB에서 IOMapType별 시트 읽기 스키마를 가져오는 포트.</summary>
public interface ISheetSchemaRepository
{
    Task<IReadOnlyList<SheetReadingSchema>> GetSchemasAsync(
        IOMapType ioMapType,
        CancellationToken cancellationToken = default);
}
