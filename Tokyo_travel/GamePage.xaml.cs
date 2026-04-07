namespace pjfn;

public partial class GamePage : ContentPage
{
    Random rnd = new Random();

    List<Area> areas = new();

    public GamePage()
    {
        InitializeComponent();
        LoadAreas();
    }

    void LoadAreas()
    {
        areas = new List<Area>
        {
            new("Shibuya","🚦","สายช้อป วัยรุ่น แฟชั่น"),
            new("Shinjuku","🌃","แสงสี คาเฟ่ กลางคืน"),
            new("Asakusa","⛩️","วัฒนธรรม วัดเก่า"),
            new("Akihabara","🎮","อนิเมะ เกม"),
            new("Ikebukuro","🦉","อนิเมะ Pokémon"),
            new("Ginza","💎","หรู ร้านแบรนด์"),
            new("Ueno","🦕","พิพิธภัณฑ์ สวน"),
            new("Harajuku","🎀","แฟชั่น คาเฟ่"),
            new("Roppongi","🍸","กลางคืน ศิลปะ"),
            new("Odaiba","🌊","ทะเล ช้อป"),
            new("Meguro","🌸","ซากุระ สงบ"),
            new("Ebisu","🍽️","ร้านอาหาร"),
            new("Shimokitazawa","🎸","ฮิป เสื้อผ้ามือสอง"),
            new("Daikanyama","📚","คาเฟ่ เท่"),
            new("Nakano","📀","ของสะสม อนิเมะ")
        };
    }

    void RandomArea(object sender, EventArgs e)
    {
        var a = areas[rnd.Next(areas.Count)];

        AreaEmoji.Text = a.Emoji;
        AreaName.Text = a.Name;
        AreaDesc.Text = a.Desc;
    }

    async void GoHome(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}

class Area
{
    public string Name { get; }
    public string Emoji { get; }
    public string Desc { get; }

    public Area(string name, string emoji, string desc)
    {
        Name = name;
        Emoji = emoji;
        Desc = desc;
    }
}


