using SetupInstaller.Domain.Entities.Resources;

namespace SetupInstaller.Application.Resources;

/// <summary>
/// 모든 리소스 빌드 Step이 성공했을 때 생성되는 불변 플랜 객체.
/// Emit(export) 단계의 입력으로 사용된다.
/// </summary>
public sealed class ResourcePlan
{
    public ResourceA ResourceA { get; }
    public ResourceB ResourceB { get; }
    public ResourceC ResourceC { get; }
    public ResourceD ResourceD { get; }

    public ResourcePlan(ResourceA a, ResourceB b, ResourceC c, ResourceD d)
    {
        ResourceA = a;
        ResourceB = b;
        ResourceC = c;
        ResourceD = d;
    }
}
