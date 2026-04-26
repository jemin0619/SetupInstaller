using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SetupInstaller.Application.Resources;
using SetupInstaller.Application.UseCases;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Entities.Resources;
using DomainIOMap = SetupInstaller.Domain.Entities.IOMap;
using Xunit;

namespace SetupInstaller.Tests.Resources;

public class PlanResourcesUseCaseTests
{
    private static ResourceA MakeResourceA() => new ResourceA(new[] { "row1" });
    private static ResourceB MakeResourceB() => new ResourceB(new[] { "line1" });
    private static ResourceC MakeResourceC() => new ResourceC(new[] { "row1" });
    private static ResourceD MakeResourceD() => new ResourceD(new[] { "line1" });
    private static IOMapA EmptyIOMapA() => new IOMapA(Array.Empty<AnalogDataA>(), Array.Empty<IODataA>());

    [Fact]
    public async Task ExecuteAsync_AllStepsSucceed_ReturnsCompletePlan()
    {
        var buildA = new Mock<IBuildResourceA>();
        buildA.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(MakeResourceA());

        var buildB = new Mock<IBuildResourceB>();
        buildB.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<ResourceA>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(MakeResourceB());

        var buildC = new Mock<IBuildResourceC>();
        buildC.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(MakeResourceC());

        var buildD = new Mock<IBuildResourceD>();
        buildD.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<ResourceA>(), It.IsAny<ResourceC>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(MakeResourceD());

        var useCase = new PlanResourcesUseCase(
            buildA.Object, buildB.Object, buildC.Object, buildD.Object,
            NullLogger<PlanResourcesUseCase>.Instance);

        var result = await useCase.ExecuteAsync(EmptyIOMapA());

        result.IsAllSucceeded.Should().BeTrue();
        result.Plan.Should().NotBeNull();
        result.Steps.Should().HaveCount(4);
        result.Steps.All(s => s.Result.Status == StepStatus.Success).Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_BuildAFails_OnlyBuildAStepRecordedAndPlanIsNull()
    {
        var buildA = new Mock<IBuildResourceA>();
        buildA.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<CancellationToken>()))
              .ThrowsAsync(new InvalidOperationException("A failed"));

        var buildB = new Mock<IBuildResourceB>();
        var buildC = new Mock<IBuildResourceC>();
        var buildD = new Mock<IBuildResourceD>();

        var useCase = new PlanResourcesUseCase(
            buildA.Object, buildB.Object, buildC.Object, buildD.Object,
            NullLogger<PlanResourcesUseCase>.Instance);

        var result = await useCase.ExecuteAsync(EmptyIOMapA());

        result.IsAllSucceeded.Should().BeFalse();
        result.Plan.Should().BeNull();
        result.Steps.Should().HaveCount(1);
        result.Steps[0].Name.Should().Be("Build-A");
        result.Steps[0].Result.Status.Should().Be(StepStatus.Failure);

        // B, C, D must never have been called
        buildB.Verify(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<ResourceA>(), It.IsAny<CancellationToken>()), Times.Never);
        buildC.Verify(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<CancellationToken>()), Times.Never);
        buildD.Verify(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<ResourceA>(), It.IsAny<ResourceC>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_BuildCFails_BuildDIsSkipped()
    {
        var buildA = new Mock<IBuildResourceA>();
        buildA.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(MakeResourceA());

        var buildB = new Mock<IBuildResourceB>();
        buildB.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<ResourceA>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(MakeResourceB());

        var buildC = new Mock<IBuildResourceC>();
        buildC.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<CancellationToken>()))
              .ThrowsAsync(new InvalidOperationException("C failed"));

        var buildD = new Mock<IBuildResourceD>();

        var useCase = new PlanResourcesUseCase(
            buildA.Object, buildB.Object, buildC.Object, buildD.Object,
            NullLogger<PlanResourcesUseCase>.Instance);

        var result = await useCase.ExecuteAsync(EmptyIOMapA());

        result.IsAllSucceeded.Should().BeFalse();
        result.Plan.Should().BeNull();
        result.Steps.Should().HaveCount(3);
        result.Steps[0].Result.Status.Should().Be(StepStatus.Success); // A
        result.Steps[1].Result.Status.Should().Be(StepStatus.Success); // B
        result.Steps[2].Result.Status.Should().Be(StepStatus.Failure); // C

        buildD.Verify(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<ResourceA>(), It.IsAny<ResourceC>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_BuildBReceivesResourceA()
    {
        var resourceA = MakeResourceA();

        var buildA = new Mock<IBuildResourceA>();
        buildA.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(resourceA);

        ResourceA? capturedResourceA = null;
        var buildB = new Mock<IBuildResourceB>();
        buildB.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<ResourceA>(), It.IsAny<CancellationToken>()))
              .Callback<DomainIOMap, ResourceA, CancellationToken>((_, a, _) => capturedResourceA = a)
              .ReturnsAsync(MakeResourceB());

        var buildC = new Mock<IBuildResourceC>();
        buildC.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(MakeResourceC());

        var buildD = new Mock<IBuildResourceD>();
        buildD.Setup(b => b.BuildAsync(It.IsAny<DomainIOMap>(), It.IsAny<ResourceA>(), It.IsAny<ResourceC>(), It.IsAny<CancellationToken>()))
              .Callback<DomainIOMap, ResourceA, ResourceC, CancellationToken>((_, a, c, _) => { })
              .ReturnsAsync(MakeResourceD());

        var useCase = new PlanResourcesUseCase(
            buildA.Object, buildB.Object, buildC.Object, buildD.Object,
            NullLogger<PlanResourcesUseCase>.Instance);

        await useCase.ExecuteAsync(EmptyIOMapA());

        capturedResourceA.Should().BeSameAs(resourceA);
    }
}
