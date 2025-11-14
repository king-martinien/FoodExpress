using MauiIcons.Core;

namespace TP_DAVE.Pages;

public partial class OrderPage : ContentPage
{
    public OrderPage()
    {
        InitializeComponent();
        // Temporary Workaround for url styled namespace in xaml
        _ = new MauiIcon();
    }
}

