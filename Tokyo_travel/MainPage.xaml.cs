namespace pjfn;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // หน่วงเวลา 3 วินาที
        await Task.Delay(5000);

        // เปลี่ยนไปหน้า HomePage
        Application.Current.MainPage = new NavigationPage(new HomePage());
    }
}

