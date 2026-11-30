using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using TurboGarazs.Models;

namespace TurboGarazs
{
    public partial class MainWindow : Window
    {
        // A Jarmu listában Auto és Motor típusú objektumok is lehetnek.
        private readonly List<Jarmu> jarmuvek = new List<Jarmu>();

        public MainWindow()
        {
            InitializeComponent();

            jarmuvek.Add(new Auto("Villám"));
            jarmuvek.Add(new Motor("Vihar"));
            jarmuvek.Add(new Auto("Piros Rakéta"));

            JarmuLista.ItemsSource = jarmuvek;
            JarmuLista.SelectedIndex = 0;
        }

        private void JarmuLista_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Frissit();
        }

        private void Verseny_Click(object sender, RoutedEventArgs e)
        {
            if (JarmuLista.SelectedItem == null) return;

            Jarmu jarmu = (Jarmu)JarmuLista.SelectedItem;
            int ujPont = jarmu.Versenyez();

            if (ujPont == 0)
                UzenetText.Text = "Túl rossz az állapot! Nyisd meg a műhelyt!";
            else if (jarmu.Pont >= 100)
                UzenetText.Text = jarmu.Nev + " elérte a 100 pontot! 🏆";
            else
                UzenetText.Text = jarmu.Nev + " szerzett " + ujPont + " pontot.";

            Frissit();
        }

        private void Javitas_Click(object sender, RoutedEventArgs e)
        {

            if (JarmuLista.SelectedItem == null) return;
            Jarmu jarmu = (Jarmu)JarmuLista.SelectedItem;

            MuhelyWindow muhelywindow = new MuhelyWindow(jarmu);
            muhelywindow.Owner = this;
            muhelywindow.ShowDialog();
            Frissit();
            // TODO (3. feladat): a kiválasztott járművel nyisd meg a
            // MuhelyWindow ablakot Owner=this és ShowDialog() használatával!
            // A párbeszédablak bezárása után frissítsd a főablak adatait!
            //MessageBox.Show("TODO: Műhely megnyitása ShowDialog()-gal.");
        }

        // A hozzáadandó Adatlap gomb Click eseményét ehhez a metódushoz kösd.
        private void Adatlap_Click(object sender, RoutedEventArgs e)
        {
            if (JarmuLista.SelectedItem == null) return;
            Jarmu jarmu = (Jarmu)JarmuLista.SelectedItem;

            AdatlapWindow adatlapWindow = new AdatlapWindow(jarmu);
            adatlapWindow.Owner = this;
            adatlapWindow.Show();

            // TODO (2. feladat): új AdatlapWindow(jarmu) példány, Owner, Show().
            //MessageBox.Show("TODO: Adatlap megnyitása Show()-val.");
        }

        private void Frissit()
        {
            if (JarmuLista.SelectedItem == null) return;

            Jarmu jarmu = (Jarmu)JarmuLista.SelectedItem;
            NevText.Text = jarmu.Nev;
            TipusText.Text = jarmu.Tipus;
            IkonText.Text = jarmu.Ikon;
            SebessegText.Text = "Sebesség: " + jarmu.Sebesseg + " km/h";
            AllapotText.Text = jarmu.Allapot + " / 100";
            AllapotBar.Value = jarmu.Allapot;
            PontText.Text = jarmu.Pont + " pont";
            PontBar.Value = jarmu.Pont > 100 ? 100 : jarmu.Pont;
        }
    }
}
