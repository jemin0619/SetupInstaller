using System.Windows;
using System.Windows.Controls;

namespace SetupInstaller.Presentation.Controls;

public partial class ToggleSwitchControl : UserControl
{
    public static readonly DependencyProperty IsOnProperty =
        DependencyProperty.Register(
            nameof(IsOn), typeof(bool), typeof(ToggleSwitchControl),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty OnLabelProperty =
        DependencyProperty.Register(
            nameof(OnLabel), typeof(string), typeof(ToggleSwitchControl),
            new PropertyMetadata("On"));

    public static readonly DependencyProperty OffLabelProperty =
        DependencyProperty.Register(
            nameof(OffLabel), typeof(string), typeof(ToggleSwitchControl),
            new PropertyMetadata("Off"));

    public bool IsOn
    {
        get => (bool)GetValue(IsOnProperty);
        set => SetValue(IsOnProperty, value);
    }

    public string OnLabel
    {
        get => (string)GetValue(OnLabelProperty);
        set => SetValue(OnLabelProperty, value);
    }

    public string OffLabel
    {
        get => (string)GetValue(OffLabelProperty);
        set => SetValue(OffLabelProperty, value);
    }

    public ToggleSwitchControl()
    {
        InitializeComponent();
    }
}
