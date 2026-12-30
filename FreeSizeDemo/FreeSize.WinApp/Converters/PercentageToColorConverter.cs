using System.Globalization;
using System.Windows.Data;

namespace FreeSize.WinApp.Converters;

/// <summary>
/// Converts a percentage value to a color for visual representation.
/// Higher percentages get more intense colors.
/// </summary>
public class PercentageToColorConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values == null || values.Length < 2)
            return System.Windows.Media.Brushes.Transparent;

        // Handle case where parent is null (root item)
        if (values[1] == null)
            return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(33, 150, 243)); // Blue for 100%

        if (values[0] is not long itemSize)
            return System.Windows.Media.Brushes.Transparent;

        long totalSize = 0;
        if (values[1] is long size)
        {
            totalSize = size;
        }
        else
        {
            return System.Windows.Media.Brushes.Transparent;
        }

        if (totalSize == 0)
            return System.Windows.Media.Brushes.Transparent;

        double percentage = (double)itemSize / totalSize * 100.0;

        // Color scale based on percentage
        if (percentage >= 75)
            return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(33, 150, 243)); // Blue
        else if (percentage >= 50)
            return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80)); // Green
        else if (percentage >= 25)
            return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 193, 7)); // Amber
        else if (percentage >= 10)
            return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 152, 0)); // Orange
        else if (percentage >= 1)
            return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54)); // Red
        else
            return System.Windows.Media.Brushes.Transparent;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

