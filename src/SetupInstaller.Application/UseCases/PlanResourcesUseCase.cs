using SetupInstaller.Application.Resources;
using SetupInstaller.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.UseCases;

/// <summary>
/// Plan 단계의 결과. Steps 에 각 빌드 단계의 StepResult 가 순서대로 담기며,
/// 모든 Step 이 성공했을 때만 Plan 이 non-null 이다.
/// </summary>
public class PlanResult
{
    public IReadOnlyList<(string Name, StepResult Result)> Steps { get; init; }
        = Array.Empty<(string, StepResult)>();

    /// <summary>모든 Step 이 성공했으면 true.</summary>
    public bool IsAllSucceeded => Steps.All(s => s.Result.Status == StepStatus.Success);

    /// <summary>모든 Step 이 성공한 경우에만 non-null.</summary>
    public ResourcePlan? Plan { get; init; }
}

/// <summary>
/// 리소스 A→B→C→D 를 순서대로 빌드하는 Plan 단계 유즈케이스.
/// 각 Step 의 성공/실패가 StepResult 로 기록되며, 실패 시 이후 Step 은 건너뛴다.
/// 모든 Step 이 성공해야만 ResourcePlan 이 반환된다.
/// </summary>
public class PlanResourcesUseCase
{
    private readonly IBuildResourceA _buildA;
    private readonly IBuildResourceB _buildB;
    private readonly IBuildResourceC _buildC;
    private readonly IBuildResourceD _buildD;
    private readonly ILogger<PlanResourcesUseCase> _logger;

    public PlanResourcesUseCase(
        IBuildResourceA buildA,
        IBuildResourceB buildB,
        IBuildResourceC buildC,
        IBuildResourceD buildD,
        ILogger<PlanResourcesUseCase> logger)
    {
        _buildA = buildA;
        _buildB = buildB;
        _buildC = buildC;
        _buildD = buildD;
        _logger = logger;
    }

    public async Task<PlanResult> ExecuteAsync(
        Domain.Entities.IOMap ioMap,
        CancellationToken cancellationToken = default)
    {
        var steps = new List<(string Name, StepResult Result)>();
        var ctx = new ResourceContext();

        // A
        if (!await RunStepAsync(steps, "Build-A", async () =>
        {
            ctx.A = await _buildA.BuildAsync(ioMap, cancellationToken);
        }))
            return new PlanResult { Steps = steps };

        // B depends on A
        if (!await RunStepAsync(steps, "Build-B", async () =>
        {
            ctx.B = await _buildB.BuildAsync(ioMap, ctx.A!, cancellationToken);
        }))
            return new PlanResult { Steps = steps };

        // C
        if (!await RunStepAsync(steps, "Build-C", async () =>
        {
            ctx.C = await _buildC.BuildAsync(ioMap, cancellationToken);
        }))
            return new PlanResult { Steps = steps };

        // D depends on A and C
        if (!await RunStepAsync(steps, "Build-D", async () =>
        {
            ctx.D = await _buildD.BuildAsync(ioMap, ctx.A!, ctx.C!, cancellationToken);
        }))
            return new PlanResult { Steps = steps };

        return new PlanResult { Steps = steps, Plan = ctx.ToPlan() };
    }

    private async Task<bool> RunStepAsync(
        List<(string Name, StepResult Result)> steps,
        string name,
        Func<Task> action)
    {
        try
        {
            _logger.LogInformation("Plan step started: {Name}", name);
            await action();
            steps.Add((name, StepResult.Success($"{name} completed successfully.")));
            _logger.LogInformation("Plan step succeeded: {Name}", name);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Plan step failed: {Name}", name);
            steps.Add((name, StepResult.Failure($"{name} failed: {ex.Message}", ex)));
            return false;
        }
    }
}
