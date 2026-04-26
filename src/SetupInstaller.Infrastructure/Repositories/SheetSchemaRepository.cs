using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Repositories;

/// <summary>
/// ISheetSchemaRepository 구현체 (스텁).
/// DB의 시트/컬럼 정의 테이블을 조회해 SheetReadingSchema 목록을 반환한다.
/// EF Core 또는 Dapper 등의 ORM 으로 구현한다.
/// </summary>
public class SheetSchemaRepository : ISheetSchemaRepository
{
    // TODO: DB 컨텍스트(예: EF Core DbContext)를 생성자로 주입한다.

    public Task<IReadOnlyList<SheetReadingSchema>> GetSchemasAsync(
        IOMapType ioMapType,
        CancellationToken cancellationToken = default)
    {
        // TODO: IOMapType에 해당하는 행을 시트/컬럼 정의 테이블에서 조회한다.
        //
        // 예시 (EF Core):
        //   var entities = await _dbContext.SheetSchemas
        //       .Where(s => s.IOMapType == ioMapType.ToString())
        //       .Include(s => s.Columns)
        //       .ToListAsync(cancellationToken);
        //   return entities.Select(e => new SheetReadingSchema(
        //       e.SheetName,
        //       e.Columns.Select(c => new ColumnDefinition(c.Index, c.FieldName)).ToList()))
        //       .ToList();

        throw new NotImplementedException(
            "DB-backed sheet schema lookup is not yet implemented.");
    }
}
