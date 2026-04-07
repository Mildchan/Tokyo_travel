namespace pjfn;

public partial class PlacesPage : ContentPage
{
    public PlacesPage()
    {
        InitializeComponent();
    }

    private async void GoHome(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
