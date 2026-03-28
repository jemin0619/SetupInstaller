using System.Windows.Media;
using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Presentation.Converters;

public static class StepStatusToBrushConverter
{
    public static Brush Convert(StepStatus status) => status switch
    {
        StepStatus.Success => Brushes.LimeGreen,
        StepStatus.Failure => Brushes.Red,
        StepStatus.Warning => Brushes.Orange,
        _ => Brushes.LightGray
    };
}
