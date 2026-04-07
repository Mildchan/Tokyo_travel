namespace pjfn;

public partial class CurrencyPage : ContentPage
{
    private const double Rate = 5.03;
    private bool isThbToJpy = true;

    public CurrencyPage()
    {
        InitializeComponent();
        UpdateUI();
    }

    private void OnToggleClicked(object sender, EventArgs e)
    {
        isThbToJpy = !isThbToJpy;
        InputEntry.Text = "";
        ResultLabel.Text = "0";
        UpdateUI();
    }

    private void OnValueChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(InputEntry.Text))
        {
            ResultLabel.Text = "0";
            return;
        }

        var text = InputEntry.Text.Replace(",", "");

        if (!double.TryParse(text, out double value))
        {
            ResultLabel.Text = "0";
            return;
        }

        double result = isThbToJpy
            ? value * Rate
            : value / Rate;

        ResultLabel.Text = result.ToString("N0");
    }

    private void UpdateUI()
    {
        if (isThbToJpy)
        {
            HeaderTitle.Text = "THB to JPY";
            HeaderSubtitle.Text = "Thai Baht to Japanese Yen";
            RateLabel.Text = "1 THB = 5.03 JPY";
            InputLabel.Text = "Amount (THB)";
            ResultLabelTitle.Text = "Converted Amount (JPY)";
        }
        else
        {
            HeaderTitle.Text = "JPY to THB";
            HeaderSubtitle.Text = "Japanese Yen to Thai Baht";
            RateLabel.Text = "1 JPY ≈ 0.20 THB";
            InputLabel.Text = "Amount (JPY)";
            ResultLabelTitle.Text = "Converted Amount (THB)";
        }
    }
}



