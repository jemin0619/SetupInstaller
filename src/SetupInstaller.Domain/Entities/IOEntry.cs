namespace SetupInstaller.Domain.Entities;

/// <summary>IO 데이터의 최소 단위 필드-값 쌍.</summary>
public record IOEntry(string FieldName, string Value);
