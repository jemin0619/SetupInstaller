using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Presentation.ViewModels;

public class ManualInputDialogViewModel : ViewModelBase
{
    private string _inputValue;

    public ManualInputDialogViewModel(ManualInputDialogRequest request)
    {
        Title = request.Title;
        Prompt = request.Prompt;
        _inputValue = request.InitialValue;
    }

    public string Title { get; }

    public string Prompt { get; }

    public string InputValue
    {
        get => _inputValue;
        set => SetField(ref _inputValue, value);
    }

    public ManualInputDialogResult ToResult() => new()
    {
        InputValue = InputValue
    };
}
