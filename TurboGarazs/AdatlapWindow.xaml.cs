using System.Windows;
using TurboGarazs.Models;

namespace TurboGarazs
{
    public partial class AdatlapWindow : Window
    {
        private readonly Jarmu jarmu;

        public AdatlapWindow(Jarmu jarmu)
        {
            InitializeComponent();
            this.jarmu = jarmu;

            // TODO (4. feladat): írd ki a jarmu adatait az
            // általad létrehozott TextBlock vezérlőkbe!
            NevText.Text = jarmu.Nev;
            TipusText.Text = "Típus: " + jarmu.Tipus;
            SebessegText.Text = "Sebesség: " +
                                jarmu.Sebesseg + " km/h";

            AllapotText.Text = "Állapot: " +
                               jarmu.Allapot + " / 100";

            PontText.Text = "Pontszám: " +
                            jarmu.Pont + " pont";
        }

        private void Bezar_Click(object sender, RoutedEventArgs e)
        {
            // TODO (4. feladat): zárd be ezt az ablakot!
            Close();
        }
    }
}
