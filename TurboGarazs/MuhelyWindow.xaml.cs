using System.Windows;
using TurboGarazs.Models;

namespace TurboGarazs
{
    public partial class MuhelyWindow : Window
    {
        private readonly Jarmu jarmu;

        public MuhelyWindow(Jarmu jarmu)
        {
            InitializeComponent();
            this.jarmu = jarmu;

            NevText.Text = "Név: " + jarmu.Nev.ToString();
            AllapotText.Text = "Állapot: " + jarmu.Allapot.ToString();
            // TODO (5. feladat): jelenítsd meg a nevet és az állapotot!
        }

        private void Javit_Click(object sender, RoutedEventArgs e)
        {

            jarmu.Javit();
            DialogResult = true;
            // TODO (5. feladat): hívd meg a Javit() metódust!
            // Ha megtörtént a javítás, jelezd ezt a hívó ablaknak
            // a DialogResult = true; sorral (ez az ablakot is bezárja).
        }

        private void Megse_Click(object sender, RoutedEventArgs e)
        {
            Close();
            // TODO (5. feladat): bezárás javítás nélkül.
        }
    }
}
