using System.Globalization;

namespace Odev2_Gorsel.Sayfalar;

public partial class KrediHesap : ContentPage
{
    public KrediHesap()
    {
        InitializeComponent(); 

        // Picker listesi
        LoanTypePicker.Items.Add("İhtiyaç Kredisi");
        LoanTypePicker.Items.Add("Konut Kredisi");
        LoanTypePicker.Items.Add("Taşıt Kredisi");
        LoanTypePicker.Items.Add("Ticari Kredi");
        LoanTypePicker.SelectedIndex = 0; // Varsayılan: İhtiyaç Kredisi

        // Açılışta vade etiketini ve vergi bilgisini doldur
        UpdateTermLabel(TermSlider.Value);
        UpdateTaxInfo();
    }

    // Vade slider'ı her oynatıldığında değişir
    private void OnTermValueChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateTermLabel(e.NewValue);
    }

    // Slider değerini tam sayıya yuvarlayıp yanındaki etikette gösterir (örnek "36 ay")
    private void UpdateTermLabel(double value)
    {
        TermValueLabel.Text = $"{(int)Math.Round(value)} ay";
    }

    // Kredi türü değişince vergi bilgisini yeniler.
    private void OnLoanTypeChanged(object sender, EventArgs e)
    {
        UpdateTaxInfo();
    }

    // Kredi türüne göre BSMV ve KKDF oranlarını verir
    private (double Bsmv, double Kkdf) GetTaxRates()
    {
        return LoanTypePicker.SelectedIndex switch
        {
            //    BSMV, KKDF
            0 => (0.10, 0.15), // İhtiyaç
            1 => (0.00, 0.00), // Konut  
            2 => (0.05, 0.15), // Taşıt  
            3 => (0.05, 0.00), // Ticari 
            _ => (0.10, 0.15)
        };
    }

    // Seçili kredi türünün vergi oranlarını küçük etikette gösterir.
    private void UpdateTaxInfo()
    {
        var (bsmv, kkdf) = GetTaxRates();
        TaxInfoLabel.Text = $"BSMV: %{bsmv * 100:0}  •  KKDF: %{kkdf * 100:0}";
    }

    // HESAPLA butonuna basılınca çalışır.
    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        // ---------- VALİDASYONLAR: hatalı girişte uyarı verip hesaplamayı durdurur ----------
        if (LoanTypePicker.SelectedIndex < 0)
        {
            await DisplayAlert("Eksik bilgi", "Lütfen kredi türünü seçiniz.", "Tamam");
            return;
        }

        if (!TryParseNumber(AmountEntry.Text, out double anapara) || anapara <= 0)
        {
            await DisplayAlert("Hatalı tutar", "Kredi tutarını sıfırdan büyük bir sayı olarak giriniz.", "Tamam");
            AmountEntry.Focus();
            return;
        }

        if (!TryParseNumber(AnnualRateEntry.Text, out double yıllıkfaiz) || yıllıkfaiz < 0 || yıllıkfaiz > 100)
        {
            await DisplayAlert("Hatalı faiz oranı", "Yıllık faiz oranını 0 ile 100 arasında giriniz.", "Tamam");
            AnnualRateEntry.Focus();
            return;
        }

        int aysayısı = (int)Math.Round(TermSlider.Value); // Vade (ay)
        if (aysayısı < 1)
        {
            await DisplayAlert("Hatalı vade", "Vade en az 1 ay olmalıdır.", "Tamam");
            return;
        }

        //           HESAPLAMA 
        var (bsmv, kkdf) = GetTaxRates();

        // Yıllık faizi aylığa çevirir
        double aylıkfaiz = yıllıkfaiz / 12.0 / 100.0;

        // Brüt faiz = faiz + BSMV + KKDF 
        double aylıkbrutucret = aylıkfaiz * (1.0 + bsmv + kkdf);

        double aylıkodeme;
        // faiz 0 ise ana parayı ay sayısına böler
        if (aylıkbrutucret == 0)
        {
            aylıkodeme = anapara / aysayısı;
        }
        // genel formül
        else
        {
            double power = Math.Pow(1.0 + aylıkbrutucret, aysayısı);
            aylıkodeme = anapara * (power * aylıkbrutucret) / (power - 1.0);
        }

        double toplamodeme = aylıkodeme * aysayısı;  // Toplam ödeme
        double toplamfaiz = toplamodeme - anapara; // Toplam faiz
        var trCulture = CultureInfo.GetCultureInfo("tr-TR");

        // sonucu gösterme 
        MonthlyPaymentLabel.Text = aylıkodeme.ToString("C2", trCulture);
        TotalPaymentLabel.Text = toplamodeme.ToString("C2", trCulture);
        TotalInterestLabel.Text = toplamfaiz.ToString("C2", trCulture);
    }

    // sayı düzeltme metodu
    private static bool TryParseNumber(string? input, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        string normalized = input.Trim().Replace(" ", string.Empty);
        int virgulIndex = normalized.LastIndexOf(',');
        int noktaIndex = normalized.LastIndexOf('.');

        if (virgulIndex >= 0 && noktaIndex >= 0)
        {
            if (virgulIndex > noktaIndex)
                normalized = normalized.Replace(".", string.Empty).Replace(',', '.');
            else
                normalized = normalized.Replace(",", string.Empty);
        }
        else if (virgulIndex >= 0)
        {
            normalized = normalized.Replace(',', '.'); 
        }

        return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
               && double.IsFinite(value);
    }
}
