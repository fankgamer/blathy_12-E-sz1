
namespace orszagok
{
    public class Orszag
    {
        public string Nev { get; set; }
        public int Nepesseg { get; set; }
        public string Kontinens { get; set; }

        public Orszag(string nev, int nepesseg, string kontinens)
        {
            Nev = nev;
            Nepesseg = nepesseg;
            Kontinens = kontinens;
        }

        public override string ToString()
        {
            return Nev + " - " + Nepesseg + " ezer fő - " + Kontinens;
        }
    }
}