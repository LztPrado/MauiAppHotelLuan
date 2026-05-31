using MauiAppHotelLuan.Views;

namespace MauiAppHotelLuan.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    private readonly Dictionary<string, decimal> quartos = new()
    {
        { "Suite Standard - R$ 180,00", 180m },
        { "Suite Luxo - R$ 260,00", 260m },
        { "Suite Familia - R$ 320,00", 320m }
    };

    public ContratacaoHospedagem()
    {
        InitializeComponent();

        pckQuarto.ItemsSource = quartos.Keys.ToList();
        pckQuarto.SelectedIndex = 0;

        dtpckCheckin.MinimumDate = DateTime.Today;
        dtpckCheckin.Date = DateTime.Today;

        dtpckCheckout.MinimumDate = DateTime.Today.AddDays(1);
        dtpckCheckout.Date = DateTime.Today.AddDays(1);

        dtpckCheckin.DateSelected += (s, e) =>
        {
            DateTime dataCheckin = e.NewDate ?? DateTime.Today;

            dtpckCheckout.MinimumDate = dataCheckin.AddDays(1);

            if ((dtpckCheckout.Date ?? DateTime.Today) <= dataCheckin)
            {
                dtpckCheckout.Date = dataCheckin.AddDays(1);
            }
        };
    }

    private async void OnCalcularHospedagemClicked(object? sender, EventArgs e)
    {
        DateTime checkin = dtpckCheckin.Date ?? DateTime.Today;
        DateTime checkout = dtpckCheckout.Date ?? DateTime.Today.AddDays(1);

        if (checkout <= checkin)
        {
            await DisplayAlert(
                "Período inválido",
                "A data de check-out deve ser posterior ao check-in.",
                "OK");

            return;
        }

        if (pckQuarto.SelectedItem is not string quartoSelecionado)
        {
            await DisplayAlert(
                "Acomodação",
                "Selecione uma suíte para continuar.",
                "OK");

            return;
        }

        int adultos = (int)stpAdultos.Value;
        int criancas = (int)stpCriancas.Value;

        int diarias = (checkout - checkin).Days;

        decimal valorDiaria = quartos[quartoSelecionado];
        decimal adicionalCriancas = criancas * 45m;
        decimal total = (valorDiaria + adicionalCriancas) * diarias;

        bool continuar = await DisplayAlert(
            "Resumo da Reserva",
            $"Suíte: {quartoSelecionado}\n" +
            $"Adultos: {adultos}\n" +
            $"Crianças: {criancas}\n" +
            $"Diárias: {diarias}\n" +
            $"Total: R$ {total:N2}",
            "Confirmar",
            "Cancelar");

        if (!continuar)
            return;

        await Navigation.PushAsync(
            new HospedagemContratada(
                adultos,
                criancas,
                quartoSelecionado,
                checkin,
                checkout,
                diarias,
                valorDiaria,
                total));
    }
}