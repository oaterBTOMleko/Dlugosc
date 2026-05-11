
namespace Dlugosc;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void klikniety(object sender, EventArgs e)
    {
        if (!double.TryParse(wartosc.Text, out double value))
        {
            Wynik.Text = "Błędna wartość";
            return;
        }

        double metry = 0;

        if (fromMm.IsChecked)
            metry = value / 1000;

        else if (fromCm.IsChecked)
            metry = value / 100;

        else if (fromM.IsChecked)
            metry = value;

        else if (fromKm.IsChecked)
            metry = value * 1000;

        double wynik = 0;

        if (toMm.IsChecked)
            wynik = metry * 1000;

        else if (toCm.IsChecked)
            wynik = metry * 100;

        else if (toM.IsChecked)
            wynik = metry;

        else if (toKm.IsChecked)
            wynik = metry / 1000;

        Wynik.Text = wynik.ToString();
    }
}