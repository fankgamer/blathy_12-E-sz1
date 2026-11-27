using futofeladatv2;

namespace futo_feladat
{
    public partial class Form1 : Form
    {
        private List<Futo> futok = new List<Futo>();
        private string mappa = AppContext.BaseDirectory;

        public Form1()
        {
            InitializeComponent();
        }

        private void AdatokBetoltese()
        {
            using (OpenFileDialog ablak = new OpenFileDialog())
            {
                ablak.Title = "Versenyzõk adatainak megnyitása";
                ablak.Filter = "Szövegfájlok (*.txt)|*.txt|Minden fájl (*.*)|*.*";
                ablak.InitialDirectory = mappa;

                if (ablak.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    futok = Futo.Beolvas(ablak.FileName);
                    mappa = Path.GetDirectoryName(ablak.FileName) ?? mappa;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("A fájl beolvasása sikertelen:\n" + ex.Message, "Hiba",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MezokTorlese();
            lstResztvevok.Items.Clear();

            foreach (Futo futo in futok)
            {
                lstResztvevok.Items.Add(futo);
            }

            if (futok.Count == 0)
            {
                MessageBox.Show("A fájlban nem található érvényes versenyzõ adat.", "Figyelem",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MezokTorlese()
        {
            txtRajtszam.Clear();
            txtOrszag.Clear();
            txtIdoeredmeny.Clear();
            txtEletkor.Clear();
        }

        private void megnyitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdatokBetoltese();
        }

        private void btnAdatBe_Click(object sender, EventArgs e)
        {
            AdatokBetoltese();
        }

        private void lstResztvevok_SelectedIndexChanged(object sender, EventArgs e)
        {
            var kivalasztott = lstResztvevok.SelectedItem as Futo;

            if (kivalasztott == null)
            {
                MezokTorlese();
                return;
            }

            txtRajtszam.Text = kivalasztott.Rajtszam;
            txtOrszag.Text = kivalasztott.Orszag;
            txtIdoeredmeny.Text = kivalasztott.IdoSzoveg;
            txtEletkor.Text = kivalasztott.Eletkor + " év";
        }

        private void eredmenylistaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (futok.Count == 0)
            {
                MessageBox.Show("Elõbb olvassa be a versenyzõk adatait (Fájl / Megnyit)!", "Figyelem",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            EredmenyForm ablak = new EredmenyForm(futok, mappa);
            ablak.Show(this);
        }

        private void btnBezar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}