namespace pjfn;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    async void GoPlaces(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PlacesPage());
    }

    async void GoTransport(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TransportPage());
    }

    async void GoGame(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GamePage());
    }


    async void GoCurrency(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CurrencyPage());
    }
}

