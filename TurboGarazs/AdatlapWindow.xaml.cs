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

            NevText.Text = "Név: " + jarmu.Nev.ToString();
            TipusText.Text = "Típus: " + jarmu.Tipus.ToString();
            SebessegText.Text = "Sebesség: " + jarmu.Sebesseg.ToString();
            AllapotText.Text = "Állapot: " + jarmu.Allapot.ToString();
            PontText.Text = "Pont: " + jarmu.Pont.ToString();

            // TODO (4. feladat): írd ki a jarmu adatait az
            // általad létrehozott TextBlock vezérlőkbe!
        }

        private void Bezar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
