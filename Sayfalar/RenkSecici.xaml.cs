using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace Odev2_Gorsel.Sayfalar;

public partial class RenkSecici : ContentPage
{
    // Rastgele sayı 
    private readonly Random _random = new();

    public RenkSecici()
    {
        InitializeComponent();

        Color kayitli = Color.FromArgb(Preferences.Default.Get("PageColor", "#F5F6FA"));
        RedSlider.Value = (int)Math.Round(kayitli.Red * 255);     
        GreenSlider.Value = (int)Math.Round(kayitli.Green * 255);
        BlueSlider.Value = (int)Math.Round(kayitli.Blue * 255);

        UpdateColor();         // Açılışta sayfa rengini slider değerlerine göre ayarla.
    }

    // sliderlara göre rengi yeniden oluşturur
    private void OnColorSliderChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateColor();
    }

    // slider değerlerinden rengi üretir
    // etiketleri ve sayfa arka planını günceller.
    private void UpdateColor()
    {
        // tam sayıya yuvarlama
        int red = (int)Math.Round(RedSlider.Value);
        int green = (int)Math.Round(GreenSlider.Value);
        int blue = (int)Math.Round(BlueSlider.Value);

        // sliderkarın yanındaki etiketler
        RedValueLabel.Text = red.ToString();
        GreenValueLabel.Text = green.ToString();
        BlueValueLabel.Text = blue.ToString();

        
        string hexColor = $"#{red:X2}{green:X2}{blue:X2}";
        ColorCodeLabel.Text = $"#{red:X2}{green:X2}{blue:X2}";

        // arka planını seçilen renge boya
        Application.Current!.Resources["PageBackground"] = Color.FromRgb(red, green, blue);

        Preferences.Default.Set("PageColor", hexColor);
    }

    // RASTGELE RENK butonu
    private void OnRandomColorClicked(object sender, EventArgs e)
    {
        RedSlider.Value = _random.Next(0, 256);   
        GreenSlider.Value = _random.Next(0, 256);
        BlueSlider.Value = _random.Next(0, 256);
        UpdateColor(); 
    }

    // kopyala butonu
    private async void OnCopyClicked(object sender, EventArgs e)
    {
        string hexColor = ColorCodeLabel.Text;

        try
        {

            await Clipboard.Default.SetTextAsync(hexColor);
#if WINDOWS
        Windows.ApplicationModel.DataTransfer.Clipboard.Flush();
#endif
            await DisplayAlert("Kopyalandı", $"{hexColor}", "Tamam");
        }
        catch (Exception)
        {
            // kullanıcıya hata mesajı gösterilir.
            await DisplayAlert("Kopyalama başarısız", "Renk kodu panoya kopyalanamadı.", "Tamam");
        }
    }
}
