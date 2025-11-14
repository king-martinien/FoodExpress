using System.Globalization;
using MauiIcons.Material;

namespace TP_DAVE.Converters;

public class NotificationTypeToIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string type)
        {
            return type switch
            {
                "order" => MaterialIcons.ShoppingBag,
                "promotion" => MaterialIcons.LocalOffer,
                "system" => MaterialIcons.Info,
                _ => MaterialIcons.Notifications
            };
        }
        return MaterialIcons.Notifications;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

