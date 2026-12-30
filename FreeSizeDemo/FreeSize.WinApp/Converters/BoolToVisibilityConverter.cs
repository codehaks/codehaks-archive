using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FreeSize.WinApp.Converters;

/// <summary>
/// Converts boolean or integer values to Visibility enum values.
/// Supports "Inverse" parameter to invert the logic.
/// For integers: 0 = false, non-zero = true
/// </summary>
[ValueConversion(typeof(bool), typeof(Visibility))]
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool boolValue = false;
        
        // Handle boolean values
        if (value is bool b)
        {
            boolValue = b;
        }
        // Handle integer values (for Count properties)
        else if (value is int count)
        {
            boolValue = count > 0;
        }
        // Handle other numeric types
        else if (value != null && int.TryParse(value.ToString(), out int numValue))
        {
            boolValue = numValue > 0;
        }

        bool inverse = parameter is string s && s.Equals("Inverse", StringComparison.OrdinalIgnoreCase);

        if (inverse)
            boolValue = !boolValue;

        return boolValue ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool inverse = parameter is string s && s.Equals("Inverse", StringComparison.OrdinalIgnoreCase);
        bool isVisible = value is Visibility visibility && visibility == Visibility.Visible;

        return inverse ? !isVisible : isVisible;
    }
}
