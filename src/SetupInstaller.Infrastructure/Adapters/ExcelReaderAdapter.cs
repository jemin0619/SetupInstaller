using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

/// <summary>
/// IExcelReader 구현체 (스텁).
/// ClosedXML 또는 EPPlus 를 이용해 구현한다.
/// schema.SheetName 시트에서 schema.Columns 에 정의된 컬럼(인덱스 기반)만 읽어
/// RawRow 로 변환한다.
/// </summary>
public class ExcelReaderAdapter : IExcelReader
{
    public IReadOnlyList<RawRow> Read(string filePath, SheetReadingSchema schema)
    {
        // TODO: ClosedXML / EPPlus 패키지를 추가하고 아래 로직을 구현한다.
        //
        // 예시 구현 (ClosedXML):
        //   using var workbook = new XLWorkbook(filePath);
        //   var ws = workbook.Worksheet(schema.SheetName);
        //   var rows = new List<RawRow>();
        //   foreach (var row in ws.RowsUsed().Skip(1))  // 헤더 제외
        //   {
        //       var fields = schema.Columns.ToDictionary(
        //           col => col.FieldName,
        //           col => row.Cell(col.Index).GetString());
        //       rows.Add(new RawRow(fields));
        //   }
        //   return rows;

        throw new NotImplementedException(
            "Excel reading is not yet implemented. Add ClosedXML or EPPlus and implement this adapter.");
    }
}
