namespace SetupInstaller.Domain.Entities;

public enum StepStatus
{
    Default,
    Success,
    Failure,
    Warning
}

public class StepResult
{
    public StepStatus Status { get; }
    public string Message { get; }
    public Exception? Exception { get; }
    public object? Data { get; }

    private StepResult(StepStatus status, string message, Exception? exception = null, object? data = null)
    {
        Status = status;
        Message = message;
        Exception = exception;
        Data = data;
    }

    public static StepResult Success(string message, object? data = null)
        => new(StepStatus.Success, message, data: data);

    public static StepResult Failure(string message, Exception? exception = null)
        => new(StepStatus.Failure, message, exception);

    public static StepResult Warning(string message, object? data = null)
        => new(StepStatus.Warning, message, data: data);

    public static StepResult Default()
        => new(StepStatus.Default, string.Empty);
}
