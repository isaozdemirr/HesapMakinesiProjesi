using System;
using Microsoft.Maui.Controls;

namespace HesapMakinesiProjesi;

public partial class BilimselPage : ContentPage
{
    double oncekiDeger = 0;
    string operatorIsareti = "";
    bool yeniGiris = false;

    public BilimselPage()
    {
        InitializeComponent();
    }

    private void Sayi_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        if (Gosterge.Text == "0" || yeniGiris)
        {
            Gosterge.Text = button.Text;
            yeniGiris = false;
        }
        else
        {
            Gosterge.Text += button.Text;
        }

        if (button.Text == "π")
            Gosterge.Text = Math.PI.ToString();
    }

    private void Operator_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        operatorIsareti = button.Text;
        oncekiDeger = double.Parse(Gosterge.Text);
        yeniGiris = true;
    }

    private void Esittir_Clicked(object sender, EventArgs e)
    {
        double mevcutDeger = double.Parse(Gosterge.Text);
        double sonuc = 0;

        switch (operatorIsareti)
        {
            case "+": sonuc = oncekiDeger + mevcutDeger; break;
            case "-": sonuc = oncekiDeger - mevcutDeger; break;
            case "×": sonuc = oncekiDeger * mevcutDeger; break;
            case "/": sonuc = mevcutDeger != 0 ? oncekiDeger / mevcutDeger : 0; break;
            case "xʸ": sonuc = Math.Pow(oncekiDeger, mevcutDeger); break;
        }

        Gosterge.Text = sonuc.ToString();
        yeniGiris = true;
    }

    private void Fonksiyon_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        double deger = double.Parse(Gosterge.Text);
        double sonuc = 0;

        switch (button.Text)
        {
            case "sin": sonuc = Math.Sin(deger * Math.PI / 180); break;
            case "cos": sonuc = Math.Cos(deger * Math.PI / 180); break;
            case "tan": sonuc = Math.Tan(deger * Math.PI / 180); break;
            case "√": sonuc = Math.Sqrt(deger); break;
            case "log": sonuc = Math.Log10(deger); break;
        }

        Gosterge.Text = sonuc.ToString();
        yeniGiris = true;
    }

    private void Temizle_Clicked(object sender, EventArgs e)
    {
        Gosterge.Text = "0";
        oncekiDeger = 0;
        operatorIsareti = "";
        yeniGiris = false;
    }

    private void Sil_Clicked(object sender, EventArgs e)
    {
        if (Gosterge.Text.Length > 1)
            Gosterge.Text = Gosterge.Text.Remove(Gosterge.Text.Length - 1);
        else
            Gosterge.Text = "0";
    }
}
