using System.Windows.Input;
using System.Windows.Media;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Presentation.Commands;
using SetupInstaller.Presentation.Converters;

namespace SetupInstaller.Presentation.ViewModels;

public class StepDetailViewModel : ViewModelBase
{
    private StepStatus _status;
    private string _message;
    private bool _isRunning;

    public StepDetailViewModel(
        string stepName,
        string description,
        StepStatus initialStatus,
        string initialMessage,
        Func<Task<StepResult>> runAction)
    {
        StepName = stepName;
        Description = description;
        _status = initialStatus;
        _message = initialMessage;

        RunCommand = new RelayCommand(
            async () =>
            {
                IsRunning = true;
                try
                {
                    var result = await runAction();
                    Status = result.Status;
                    Message = result.Message;
                }
                catch (Exception ex)
                {
                    Status = StepStatus.Failure;
                    Message = $"Unexpected error: {ex.Message}";
                }
                finally { IsRunning = false; }
            },
            () => !_isRunning);
    }

    public string StepName { get; }

    public string Description { get; }

    public StepStatus Status
    {
        get => _status;
        private set
        {
            SetField(ref _status, value);
            OnPropertyChanged(nameof(StatusBrush));
            OnPropertyChanged(nameof(DisplayMessage));
        }
    }

    public string Message
    {
        get => _message;
        private set
        {
            SetField(ref _message, value);
            OnPropertyChanged(nameof(DisplayMessage));
        }
    }

    public bool IsRunning
    {
        get => _isRunning;
        private set => SetField(ref _isRunning, value);
    }

    public Brush StatusBrush => StepStatusToBrushConverter.Convert(_status);

    public string DisplayMessage => string.IsNullOrEmpty(_message)
        ? "Not yet executed."
        : _message;

    public ICommand RunCommand { get; }
}
