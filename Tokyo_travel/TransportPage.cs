namespace pjfn;

public class TransportPage : TabbedPage
{
    public TransportPage()
    {
        Title = "การเดินทางด้วยรถไฟ";

        var jr = new JR { Title = "JR" };
        var metro = new MetroPage { Title = "Metro" };
        var toei = new ToeiPage { Title = "Toei" };
        var ic = new ICPage { Title = "IC Card" };

        Children.Add(jr);
        Children.Add(metro);
        Children.Add(toei);
        Children.Add(ic);
    }
}
