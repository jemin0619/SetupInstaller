namespace SetupInstaller.Domain.Entities;

/// <summary>엑셀 시트의 특정 컬럼 정의 (DB에서 로드).</summary>
public record ColumnDefinition(int Index, string FieldName);

/// <summary>특정 시트에서 읽어야 할 컬럼들의 스키마.</summary>
public record SheetReadingSchema(string SheetName, IReadOnlyList<ColumnDefinition> Columns);
