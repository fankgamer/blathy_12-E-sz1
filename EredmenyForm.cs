using System.Text;

namespace futo_feladat
{
    public partial class EredmenyForm : Form
    {
        private readonly List<string> sorok = new List<string>();
        private readonly string mentesiMappa;

        public EredmenyForm(List<Futo> futok, string mentesiMappa)
        {
            InitializeComponent();
            this.mentesiMappa = mentesiMappa;

            // Eredmény szerint csökkenő sorrend.
            // Ha növekvő (leggyorsabb elöl) kell: cserélje az OrderByDescending-et OrderBy-ra.
            foreach (Futo futo in futok.OrderByDescending(f => f.Ido))
            {
                sorok.Add($"{futo.Nev,-22}{futo.IdoSzoveg}");
            }

            foreach (string sor in sorok)
            {
                lstEredmeny.Items.Add(sor);
            }
        }

        private void lstEredmeny_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
            {
                return;
            }

            try
            {
                string utvonal = Path.Combine(mentesiMappa, "EREDMENYEK.txt");
                File.WriteAllLines(utvonal, sorok, Encoding.UTF8);

                MessageBox.Show("Az eredménylista elmentve:\n" + utvonal, "Mentés",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("A mentés sikertelen:\n" + ex.Message, "Hiba",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}