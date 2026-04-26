using SetupInstaller.Domain.Entities.Resources;

namespace SetupInstaller.Application.Resources;

/// <summary>
/// Plan 단계에서 각 Step이 생성한 리소스를 누적 보관하는 컨테이너.
/// 모든 Step 이 완료되면 ToPlan() 으로 불변 ResourcePlan 으로 변환한다.
/// </summary>
public class ResourceContext
{
    public ResourceA? A { get; set; }
    public ResourceB? B { get; set; }
    public ResourceC? C { get; set; }
    public ResourceD? D { get; set; }

    /// <summary>모든 리소스가 준비된 경우 ResourcePlan 으로 변환한다.</summary>
    /// <exception cref="InvalidOperationException">하나 이상의 리소스가 null인 경우.</exception>
    public ResourcePlan ToPlan()
    {
        if (A is null || B is null || C is null || D is null)
            throw new InvalidOperationException(
                "Cannot create a ResourcePlan: one or more resources are not ready.");

        return new ResourcePlan(A, B, C, D);
    }
}
