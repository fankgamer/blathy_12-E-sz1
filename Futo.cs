using System.Globalization;
using System.Text;

namespace futo_feladat
{
    public class Futo
    {
        public string Rajtszam { get; }
        public string Nev { get; }
        public DateTime SzuletesiDatum { get; }
        public string Orszag { get; }
        public TimeSpan Ido { get; }
        public string IdoSzoveg { get; }

        public Futo(string rajtszam, string nev, DateTime szuletesiDatum, string orszag, TimeSpan ido, string idoSzoveg)
        {
            Rajtszam = rajtszam;
            Nev = nev;
            SzuletesiDatum = szuletesiDatum;
            Orszag = orszag;
            Ido = ido;
            IdoSzoveg = idoSzoveg;
        }

        public int Eletkor
        {
            get
            {
                DateTime ma = DateTime.Today;
                int kor = ma.Year - SzuletesiDatum.Year;
                if (SzuletesiDatum.Date > ma.AddYears(-kor))
                {
                    kor--;
                }
                return kor;
            }
        }

        public override string ToString()
        {
            return Nev;
        }

        public static List<Futo> Beolvas(string utvonal)
        {
            List<Futo> lista = new List<Futo>();

            foreach (string sor in File.ReadAllLines(utvonal, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(sor))
                {
                    continue;
                }

                string[] resz = sor.Split(';');
                if (resz.Length < 5)
                {
                    continue;
                }

                if (!DateTime.TryParseExact(resz[2].Trim(), "yyyy.MM.dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime szul))
                {
                    continue;
                }

                if (!IdoFeldolgoz(resz[4], out TimeSpan ido))
                {
                    continue;
                }

                lista.Add(new Futo(resz[0].Trim(), resz[1].Trim(), szul, resz[3].Trim(), ido, resz[4].Trim()));
            }

            return lista;
        }

        // Formátum: perc:másodperc.századmásodperc (pl. 40:05.18)
        private static bool IdoFeldolgoz(string szoveg, out TimeSpan ido)
        {
            ido = TimeSpan.Zero;
            string[] resz = szoveg.Trim().Split(':', '.');
            if (resz.Length != 3)
            {
                return false;
            }

            if (!int.TryParse(resz[0], out int perc) ||
                !int.TryParse(resz[1], out int masodperc) ||
                !int.TryParse(resz[2], out int szazad))
            {
                return false;
            }

            ido = new TimeSpan(0, 0, perc, masodperc, szazad * 10);
            return true;
        }
    }
}