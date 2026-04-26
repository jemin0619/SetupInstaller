using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Application.IOMap;

/// <summary>
/// 엑셀에서 읽어온 RawRow 목록을 특정 IOMap 도메인 모델로 변환하는 전략 인터페이스.
/// IOMapType별로 구현체가 하나씩 존재하며, DI 컨테이너에서 타입을 키로 등록·선택한다.
/// </summary>
public interface IRawDataTransformer<TMap> where TMap : Domain.Entities.IOMap
{
    TMap Transform(IReadOnlyList<RawRow> rows);
}
