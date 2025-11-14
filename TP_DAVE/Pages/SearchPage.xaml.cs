using MauiIcons.Core;
using TP_DAVE.Models;

namespace TP_DAVE.Pages;

public partial class SearchPage : ContentPage
{
    public SearchPage()
    {
        InitializeComponent();
        // Temporary Workaround for url styled namespace in xaml
        _ = new MauiIcon();
    }

    private async void OnItemTapped(object? sender, EventArgs e)
    {
        if (sender is Frame frame && frame.BindingContext is FoodItem foodItem)
        {
            var detailPage = new FoodDetailPage(foodItem);
            await Navigation.PushAsync(detailPage);
        }
    }
}

