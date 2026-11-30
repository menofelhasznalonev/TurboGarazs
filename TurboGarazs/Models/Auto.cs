namespace TurboGarazs.Models
{
    // 4. feladat: a class mar oroklik a Jarmu osztalyt.
    public class Auto : Jarmu
    {
        public Auto(string nev) : base(nev, "Autó", "🚗", 150)
        {
        }

        // 4. feladat: Auto: +15 pont, -10 allapot.
        // Ha Allapot < 20, return 0.
        public override int Versenyez()
        {
            if (Allapot >= 20)
            {
                Pont += 15;
                Allapot -= 10;
            }



            // TODO: ird at a metodust az Auto szabalyai szerint!
            return base.Versenyez();
        }
    }
}
