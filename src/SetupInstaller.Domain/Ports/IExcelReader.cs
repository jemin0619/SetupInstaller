using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

/// <summary>엑셀 파일에서 지정된 시트/컬럼 스키마에 따라 행 데이터를 읽어오는 포트.</summary>
public interface IExcelReader
{
    IReadOnlyList<RawRow> Read(string filePath, SheetReadingSchema schema);
}
