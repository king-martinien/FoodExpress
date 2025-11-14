using System.Globalization;

namespace TP_DAVE.Converters;

public class OrderStatusToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string status)
        {
            return status switch
            {
                "pending" => Color.FromArgb("#FFD700"), // Yellow
                "preparing" => Color.FromArgb("#008080"), // Teal
                "ready" => Color.FromArgb("#4CAF50"), // Green
                "delivered" => Color.FromArgb("#6E6E6E"), // Gray
                "cancelled" => Color.FromArgb("#F44336"), // Red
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

