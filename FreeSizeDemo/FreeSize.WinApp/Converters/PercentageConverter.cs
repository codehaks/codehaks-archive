using System.Globalization;
using System.Windows.Data;

namespace FreeSize.WinApp.Converters;

/// <summary>
/// Converts a size value to a percentage string based on the total size parameter.
/// </summary>
public class PercentageConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values == null || values.Length < 2)
            return "100%";

        // Handle case where parent is null (root item)
        if (values[1] == null)
            return "100%";

        if (values[0] is not long itemSize)
            return "0%";

        long totalSize = 0;
        if (values[1] is long size)
        {
            totalSize = size;
        }
        else
        {
            return "0%";
        }

        if (totalSize == 0)
            return "0%";

        double percentage = (double)itemSize / totalSize * 100.0;

        // Format with appropriate decimal places
        if (percentage < 0.01 && percentage > 0)
            return "<0.01%";

        return $"{percentage:F1}%";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException("ConvertBack is not supported for PercentageConverter.");
    }
}
