using System.Globalization;

namespace Odev2_Gorsel.Sayfalar;

public partial class Vki : ContentPage
{
    public Vki()
    {
        InitializeComponent(); 
        UpdateBmi();           
    }

    // Kilo veya boy slider'ı oynayınca çalışır, VKİ anlık yeniden hesaplanır
    private void OnMeasurementChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateBmi();
    }

    // VKİ hesaplar ve etiketleri günceller
    private void UpdateBmi()
    {
        double weight = WeightSlider.Value;               // Kilo (kg)
        double heightInMeters = HeightSlider.Value / 100.0; // Boy cm -> metre
        double bmi = weight / (heightInMeters * heightInMeters); // VKİ = Kilo / (Boy x Boy)

        var trCulture = CultureInfo.GetCultureInfo("tr-TR");

        // Slider yanındaki değer etiketleri
        WeightValueLabel.Text = $"{weight.ToString("0.0", trCulture)} kg";
        HeightValueLabel.Text = $"{HeightSlider.Value.ToString("0.0", trCulture)} cm";

        // Sonuç etiketleri
        BmiValueLabel.Text = bmi.ToString("0.00", trCulture);
        BmiCategoryLabel.Text = GetBmiCategory(bmi);
    }

    // VKİ değerine göre kategori adını döndürür 
    private static string GetBmiCategory(double bmi)
    {
        if (bmi < 16) return "İleri Düzeyde Zayıf";
        if (bmi < 17) return "Orta Düzeyde Zayıf";
        if (bmi < 18.5) return "Hafif Düzeyde Zayıf";
        if (bmi < 25) return "Normal Kilolu";
        if (bmi < 30) return "Hafif Şişman / Fazla Kilolu";
        if (bmi < 35) return "1. Derecede Obez";
        if (bmi < 40) return "2. Derecede Obez";
        return "3. Derecede Obez / Morbid Obez";
    }
}
