using System.Globalization;

namespace TP_DAVE.Converters;

public class RatingToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int rating && parameter is string paramStr && int.TryParse(paramStr, out int starNumber))
        {
            return starNumber <= rating ? Color.FromArgb("#FFD700") : Color.FromArgb("#E0E0E0");
        }
        return Color.FromArgb("#E0E0E0");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

