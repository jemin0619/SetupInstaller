using SetupInstaller.Application.IOMap;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.UseCases;

/// <summary>
/// 엑셀 파일을 읽어 IOMap 도메인 모델로 로드하는 유즈케이스.
/// 1) DB에서 IOMapType에 맞는 시트/컬럼 스키마를 가져온다.
/// 2) IExcelReader로 각 시트의 지정 컬럼만 읽는다.
/// 3) IOMapFactory로 알맞은 IOMap 모델에 데이터를 채운다.
/// </summary>
public class LoadIOMapUseCase
{
    private readonly ISheetSchemaRepository _schemaRepository;
    private readonly IExcelReader _excelReader;
    private readonly IOMapFactory _factory;
    private readonly ILogger<LoadIOMapUseCase> _logger;

    public LoadIOMapUseCase(
        ISheetSchemaRepository schemaRepository,
        IExcelReader excelReader,
        IOMapFactory factory,
        ILogger<LoadIOMapUseCase> logger)
    {
        _schemaRepository = schemaRepository;
        _excelReader = excelReader;
        _factory = factory;
        _logger = logger;
    }

    public async Task<Domain.Entities.IOMap> ExecuteAsync(
        string excelFilePath,
        Specification specification,
        CancellationToken cancellationToken = default)
    {
        var ioMapType = specification.ResolveIOMapType();
        _logger.LogInformation("Loading IO Map of type {Type} from '{Path}'", ioMapType, excelFilePath);

        var schemas = await _schemaRepository.GetSchemasAsync(ioMapType, cancellationToken);

        var allRows = new List<RawRow>();
        foreach (var schema in schemas)
        {
            _logger.LogDebug("Reading sheet '{Sheet}' with {Count} column(s)", schema.SheetName, schema.Columns.Count);
            var rows = _excelReader.Read(excelFilePath, schema);
            allRows.AddRange(rows);
        }

        _logger.LogInformation("Total {Count} row(s) read. Building IOMap...", allRows.Count);
        return _factory.Create(ioMapType, allRows.AsReadOnly());
    }
}
