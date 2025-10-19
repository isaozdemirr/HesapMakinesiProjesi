namespace HesapMakinesiProjesi;

public partial class StandartPage : ContentPage
{
    double oncekiDeger = 0;
    string operatorIsareti = "";
    bool yeniIslem = false;

    public StandartPage()
    {
        InitializeComponent();
    }

    private void Sayi_Clicked(object sender, EventArgs e)
    {
        var buton = sender as Button;
        string sayi = buton.Text;

        if (Gosterge.Text == "0" || yeniIslem)
        {
            Gosterge.Text = sayi;
            yeniIslem = false;
        }
        else
        {
            Gosterge.Text += sayi;
        }
    }

    private void Operator_Clicked(object sender, EventArgs e)
    {
        var buton = sender as Button;
        operatorIsareti = buton.Text;
        oncekiDeger = double.Parse(Gosterge.Text);
        yeniIslem = true;
    }

    private void Esittir_Clicked(object sender, EventArgs e)
    {
        double simdikiDeger = double.Parse(Gosterge.Text);
        double sonuc = 0;

        switch (operatorIsareti)
        {
            case "+": sonuc = oncekiDeger + simdikiDeger; break;
            case "−": sonuc = oncekiDeger - simdikiDeger; break;
            case "×": sonuc = oncekiDeger * simdikiDeger; break;
            case "÷": sonuc = simdikiDeger != 0 ? oncekiDeger / simdikiDeger : 0; break;
        }

        Gosterge.Text = sonuc.ToString();
        yeniIslem = true;
    }

    private void Temizle_Clicked(object sender, EventArgs e)
    {
        Gosterge.Text = "0";
        oncekiDeger = 0;
        operatorIsareti = "";
    }

    private void Sil_Clicked(object sender, EventArgs e)
    {
        if (Gosterge.Text.Length > 1)
            Gosterge.Text = Gosterge.Text.Remove(Gosterge.Text.Length - 1);
        else
            Gosterge.Text = "0";
    }
}
