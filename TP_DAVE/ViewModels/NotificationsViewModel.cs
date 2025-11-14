using System.Collections.ObjectModel;
using TP_DAVE.Models;

namespace TP_DAVE.ViewModels;

public class NotificationsViewModel : BaseViewModel
{
    public ObservableCollection<Notification> Notifications { get; set; } = new();

    public NotificationsViewModel()
    {
        LoadNotifications();
    }

    private void LoadNotifications()
    {
        Notifications.Add(new Notification
        {
            Title = "Order Confirmed",
            Message = "Your order #12345 has been confirmed and is being prepared.",
            Date = DateTime.Now.AddMinutes(-30),
            IsRead = false,
            Type = "order"
        });

        Notifications.Add(new Notification
        {
            Title = "Special Offer",
            Message = "Get 20% off on all pasta dishes today only! Use code PASTA20.",
            Date = DateTime.Now.AddHours(-2),
            IsRead = false,
            Type = "promotion"
        });

        Notifications.Add(new Notification
        {
            Title = "Order Delivered",
            Message = "Your order #12340 has been delivered. Enjoy your meal!",
            Date = DateTime.Now.AddHours(-5),
            IsRead = true,
            Type = "order"
        });

        Notifications.Add(new Notification
        {
            Title = "New Menu Items",
            Message = "Check out our new seasonal menu items now available!",
            Date = DateTime.Now.AddDays(-1),
            IsRead = true,
            Type = "promotion"
        });

        Notifications.Add(new Notification
        {
            Title = "System Update",
            Message = "We've improved our app with new features. Update now!",
            Date = DateTime.Now.AddDays(-2),
            IsRead = true,
            Type = "system"
        });

        Notifications.Add(new Notification
        {
            Title = "Order Status",
            Message = "Your order #12338 is out for delivery. Expected arrival: 15 minutes.",
            Date = DateTime.Now.AddDays(-3),
            IsRead = true,
            Type = "order"
        });
    }
}

