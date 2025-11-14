using MauiIcons.Core;
using TP_DAVE.ViewModels;
using TP_DAVE.Models;

namespace TP_DAVE.Pages;

public partial class FoodDetailPage : ContentPage
{
    public FoodDetailPage()
    {
        InitializeComponent();
        // Temporary Workaround for url styled namespace in xaml
        _ = new MauiIcon();
    }

    public FoodDetailPage(FoodItem foodItem) : this()
    {
        BindingContext = new FoodDetailViewModel(foodItem);
    }

    private async void OnAddToCartClicked(object? sender, EventArgs e)
    {
        await DisplayAlertAsync("Success", "Item added to cart!", "OK");
    }
}

