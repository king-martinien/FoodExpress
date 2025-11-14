using System.Collections.ObjectModel;
using TP_DAVE.Models;

namespace TP_DAVE.ViewModels;

public class OrderViewModel : BaseViewModel
{
    public ObservableCollection<Order> Orders { get; set; } = new();

    public OrderViewModel()
    {
        LoadOrders();
    }

    private void LoadOrders()
    {
        Orders.Add(new Order
        {
            OrderNumber = "#12345",
            OrderDate = DateTime.Now.AddMinutes(-30),
            TotalPrice = 35.97m,
            Status = "preparing",
            Items = new List<OrderItem>
            {
                new OrderItem { FoodName = "Grilled Salmon Steak", Quantity = 1, Price = 15.99m },
                new OrderItem { FoodName = "Caesar with Chicken", Quantity = 1, Price = 10.99m },
                new OrderItem { FoodName = "Iced Coffee", Quantity = 1, Price = 5.99m },
                new OrderItem { FoodName = "Chocolate Lava Cake", Quantity = 1, Price = 8.99m }
            }
        });

        Orders.Add(new Order
        {
            OrderNumber = "#12340",
            OrderDate = DateTime.Now.AddHours(-5),
            TotalPrice = 24.98m,
            Status = "delivered",
            Items = new List<OrderItem>
            {
                new OrderItem { FoodName = "Margherita Pizza", Quantity = 1, Price = 11.99m },
                new OrderItem { FoodName = "Greek Salad", Quantity = 1, Price = 9.99m },
                new OrderItem { FoodName = "Fresh Orange Juice", Quantity = 2, Price = 4.99m }
            }
        });

        Orders.Add(new Order
        {
            OrderNumber = "#12338",
            OrderDate = DateTime.Now.AddDays(-1),
            TotalPrice = 18.99m,
            Status = "delivered",
            Items = new List<OrderItem>
            {
                new OrderItem { FoodName = "Beef Burger Deluxe", Quantity = 1, Price = 12.99m },
                new OrderItem { FoodName = "French Fries", Quantity = 1, Price = 4.99m },
                new OrderItem { FoodName = "Iced Coffee", Quantity = 1, Price = 5.99m }
            }
        });

        Orders.Add(new Order
        {
            OrderNumber = "#12335",
            OrderDate = DateTime.Now.AddDays(-2),
            TotalPrice = 42.96m,
            Status = "delivered",
            Items = new List<OrderItem>
            {
                new OrderItem { FoodName = "Truffle Pasta", Quantity = 2, Price = 16.99m },
                new OrderItem { FoodName = "Tiramisu", Quantity = 1, Price = 9.99m }
            }
        });
    }
}

