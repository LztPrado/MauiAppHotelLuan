using MauiAppHotelLuan.Views;

namespace MauiAppHotelLuan;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnReservaClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ContratacaoHospedagem());
    }

    private async void OnSobreClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Sobre());
    }

    private void OnSairClicked(object sender, EventArgs e)
    {
        Application.Current?.Quit();
    }
}