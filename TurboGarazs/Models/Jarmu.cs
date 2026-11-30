namespace TurboGarazs.Models
{
    // 1. feladat: az ososztaly.
    public class Jarmu
    {
        public string Nev { get; set; }
        public string Tipus { get; set; }
        public string Ikon { get; set; }
        public int Sebesseg { get; set; }
        public int Allapot { get; set; }
        public int Pont { get; set; }

        public Jarmu(string nev, string tipus, string ikon, int sebesseg)
        {
            Nev = nev;
            Tipus = tipus;
            Ikon = ikon;
            Sebesseg = sebesseg;
            Allapot = 100;
            Pont = 0;
        }

        // 2. feladat: irj alap versenyzest! +10 pont, -10 allapot.
        // Csak akkor lehessen versenyezni, ha az Allapot >= 20.
        public virtual int Versenyez()
        {
            if (Allapot < 20)
            {

                return 0;
            } else
            {
                Pont += 10;
                Allapot -= 10;
                return 10;
            }

            // TODO: vizsgald az allapotot; ha nem eleg, return 0.
            // TODO: csokkentsd Allapot erteket 10-zel.
            // TODO: noveljed Pont erteket 10-zel, es return 10.

            return 0;
        }

        // 3. feladat: +25 allapot, maximum 100.
        public void Javit()
        {
            Allapot += 25;

            if (Allapot > 100)
            {
                Allapot = 100;
            }

            // TODO: Allapot novelese es maximalizalasa 100-ra.
        }
    }
}
