using SetupInstaller.Application.Resources;
using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Application.UseCases;

/// <summary>
/// 완성된 ResourcePlan 의 각 리소스에 대해 도메인 Validation 을 실행하고
/// ValidationReport 로 결과를 반환하는 유즈케이스.
/// </summary>
public class ValidateResourcesUseCase
{
    public ValidationReport Execute(ResourcePlan plan)
    {
        return new ValidationReport
        {
            A = plan.ResourceA.Validate(),
            B = plan.ResourceB.Validate(),
            C = plan.ResourceC.Validate(),
            D = plan.ResourceD.Validate()
        };
    }
}
