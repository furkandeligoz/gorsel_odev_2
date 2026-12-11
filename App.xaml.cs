using Microsoft.Extensions.DependencyInjection;

namespace gorsel_odev_2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            string kayitliRenk = Preferences.Default.Get("PageColor", "#F5F6FA");
            Resources["PageBackground"] = Color.FromArgb(kayitliRenk);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}