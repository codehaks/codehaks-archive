using System.Globalization;
using System.Windows.Data;

namespace FreeSize.WinApp.Converters;

/// <summary>
/// Converts byte values to human-readable file size strings (KB, MB, GB, TB).
/// </summary>
[ValueConversion(typeof(long), typeof(string))]
public class FileSizeConverter : IValueConverter
{
    private static readonly string[] SizeSuffixes = { "bytes", "KB", "MB", "GB", "TB", "PB" };

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not long bytes)
            return "0 bytes";

        if (bytes == 0)
            return "0 bytes";

        if (bytes < 0)
            return "Invalid size";

        int magnitude = 0;
        double size = bytes;

        while (size >= 1024 && magnitude < SizeSuffixes.Length - 1)
        {
            size /= 1024;
            magnitude++;
        }

        // Format with appropriate decimal places
        string format = magnitude == 0 ? "0" : "0.##";
        return $"{size.ToString(format, culture)} {SizeSuffixes[magnitude]}";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException("ConvertBack is not supported for FileSizeConverter.");
    }
}
