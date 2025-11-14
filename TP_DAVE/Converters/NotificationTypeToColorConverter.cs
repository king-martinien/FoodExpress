using System.Globalization;

namespace TP_DAVE.Converters;

public class NotificationTypeToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string type)
        {
            return type switch
            {
                "order" => Color.FromArgb("#008080"), // Teal
                "promotion" => Color.FromArgb("#FFD700"), // Yellow
                "system" => Color.FromArgb("#6E6E6E"), // Gray500
                _ => Color.FromArgb("#008080")
            };
        }
        return Color.FromArgb("#008080");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

