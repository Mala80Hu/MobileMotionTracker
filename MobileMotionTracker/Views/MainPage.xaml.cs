//továbbítja a helymeghatározás és szenzoradatok lekérését a MainViewModel-nek,
//valamint kezeli az eseményeket a felhasználói felületen
//oldal elhagyásakor leállítja az összes szenzort a MainViewModel-ben

using MobileMotionTracker.ViewModels;

namespace MobileMotionTracker.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel viewModel = new();

    public MainPage()
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnGetLocationClicked(object? sender, EventArgs e)
    {
        await viewModel.GetLocationAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        viewModel.StopAllSensors();
    }
}