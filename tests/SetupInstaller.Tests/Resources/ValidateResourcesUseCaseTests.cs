using FluentAssertions;
using SetupInstaller.Application.Resources;
using SetupInstaller.Application.UseCases;
using SetupInstaller.Domain.Entities.Resources;
using Xunit;

namespace SetupInstaller.Tests.Resources;

public class ValidateResourcesUseCaseTests
{
    private static ResourcePlan MakePlan(
        ResourceA? a = null,
        ResourceB? b = null,
        ResourceC? c = null,
        ResourceD? d = null)
    {
        return new ResourcePlan(
            a ?? new ResourceA(new[] { "row1" }),
            b ?? new ResourceB(new[] { "line1" }),
            c ?? new ResourceC(new[] { "row1" }),
            d ?? new ResourceD(new[] { "line1" }));
    }

    [Fact]
    public void Execute_AllResourcesValid_ReturnsAllValidReport()
    {
        var plan = MakePlan();
        var useCase = new ValidateResourcesUseCase();

        var report = useCase.Execute(plan);

        report.IsAllValid.Should().BeTrue();
        report.A.Should().AllSatisfy(r => r.IsValid.Should().BeTrue());
        report.B.Should().AllSatisfy(r => r.IsValid.Should().BeTrue());
        report.C.Should().AllSatisfy(r => r.IsValid.Should().BeTrue());
        report.D.Should().AllSatisfy(r => r.IsValid.Should().BeTrue());
    }

    [Fact]
    public void Execute_ResourceAEmpty_ReportsAFailure()
    {
        var plan = MakePlan(a: new ResourceA(Array.Empty<string>()));
        var useCase = new ValidateResourcesUseCase();

        var report = useCase.Execute(plan);

        report.IsAllValid.Should().BeFalse();
        report.A.Should().Contain(r => !r.IsValid && r.RuleName == "NotEmpty");
    }

    [Fact]
    public void Execute_ResourceBHasBlankLine_ReportsLineFormatFailure()
    {
        var plan = MakePlan(b: new ResourceB(new[] { "good", "" }));
        var useCase = new ValidateResourcesUseCase();

        var report = useCase.Execute(plan);

        report.IsAllValid.Should().BeFalse();
        report.B.Should().Contain(r => !r.IsValid && r.RuleName == "LineFormat");
    }

    [Fact]
    public void Execute_ResourceDEmpty_ReportsDFailure()
    {
        var plan = MakePlan(d: new ResourceD(Array.Empty<string>()));
        var useCase = new ValidateResourcesUseCase();

        var report = useCase.Execute(plan);

        report.IsAllValid.Should().BeFalse();
        report.D.Should().Contain(r => !r.IsValid && r.RuleName == "NotEmpty");
        // A, B, C should still be valid
        report.A.Should().AllSatisfy(r => r.IsValid.Should().BeTrue());
        report.B.Should().AllSatisfy(r => r.IsValid.Should().BeTrue());
        report.C.Should().AllSatisfy(r => r.IsValid.Should().BeTrue());
    }

    [Fact]
    public void Execute_ReportContainsBothAAndBValidationResults()
    {
        var plan = MakePlan();
        var useCase = new ValidateResourcesUseCase();

        var report = useCase.Execute(plan);

        report.A.Should().NotBeEmpty();
        report.B.Should().NotBeEmpty();
        report.C.Should().NotBeEmpty();
        report.D.Should().NotBeEmpty();
    }
}
