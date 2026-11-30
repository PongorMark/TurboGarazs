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
            // TODO: ird at a metodust az Auto szabalyai szerint!
            if (Allapot<20)
            {
                return 0;
            }
            Pont += 15;
            Allapot -= 10;
            return 15;
            return base.Versenyez();
        }
    }
}
