using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Presentation.Converters;

[ValueConversion(typeof(StepStatus), typeof(Brush))]
public class StepStatusToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is StepStatus status)
            return StepStatusToBrushConverter.Convert(status);
        return Brushes.LightGray;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
