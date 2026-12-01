using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace orszagok
{
    public partial class OrszagForm1 : Form
    {
        private List<Orszag> orszagok = new List<Orszag>();


        private const int Hatar = 10000;

        public OrszagForm1()
        {
            InitializeComponent();
        }


        private void betoltesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Országok betöltése";
                ofd.Filter = "Szövegfájl (*.txt)|*.txt|Minden fájl (*.*)|*.*";

                if (ofd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    Betolt(ofd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba a betöltésnél: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Betolt(string utvonal)
        {
            string[] sorok = File.ReadAllLines(utvonal);

            List<string> tiszta = new List<string>();
            foreach (string sor in sorok)
            {
                if (sor.Trim() != "")
                {
                    tiszta.Add(sor.Trim());
                }
            }

            if (tiszta.Count % 3 != 0)
            {
                throw new Exception("A fájl sorainak száma nem osztható hárommal (név, népesség, kontinens).");
            }

            List<Orszag> uj = new List<Orszag>();
            for (int i = 0; i < tiszta.Count; i += 3)
            {
                string nev = tiszta[i];
                int nepesseg = int.Parse(tiszta[i + 1]);
                string kontinens = tiszta[i + 2];
                uj.Add(new Orszag(nev, nepesseg, kontinens));
            }

            orszagok = uj;

            listBox1.Items.Clear();
            foreach (Orszag o in orszagok)
            {
                listBox1.Items.Add(o);
            }

            textBox1.Clear();
            labelEredmeny.Text = "";
        }

        private bool VanAdat()
        {
            if (orszagok.Count == 0)
            {
                MessageBox.Show("Elõbb töltsd be az adatokat: Fájl ? Betöltés.", "Nincs adat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }


        private void btnMegszamol_Click(object sender, EventArgs e)
        {
            if (!VanAdat())
            {
                return;
            }

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Válassz a két lehetõség közül!", "Figyelem", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int db = 0;
            foreach (Orszag o in orszagok)
            {
                if (radioButton1.Checked && o.Nepesseg > Hatar)
                {
                    db++;
                }
                else if (radioButton2.Checked && o.Nepesseg <= Hatar)
                {
                    db++;
                }
            }

            textBox1.Text = db + " ország";
        }


        private void btnKiiras_Click(object sender, EventArgs e)
        {
            if (!VanAdat())
            {
                return;
            }

            if (comboBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Válaszd ki a legördülõ listából, hogy a legnagyobbat vagy a legkisebbet kéred!", "Figyelem", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Orszag kivalasztott = orszagok[0];
            foreach (Orszag o in orszagok)
            {
                if (comboBox1.SelectedIndex == 0)
                {
                    if (o.Nepesseg > kivalasztott.Nepesseg)
                    {
                        kivalasztott = o;
                    }
                }
                else
                {
                    if (o.Nepesseg < kivalasztott.Nepesseg)
                    {
                        kivalasztott = o;
                    }
                }
            }

            string szoveg = comboBox1.SelectedIndex == 0 ? "legnagyobb" : "legkisebb";
            labelEredmeny.Text = "A " + szoveg + " népességû ország:\n" + kivalasztott.Nev + " - " + kivalasztott.Nepesseg + " ezer fõ";
        }


        private void btnAtlag_Click(object sender, EventArgs e)
        {
            if (!VanAdat())
            {
                return;
            }

            long osszeg = 0;
            foreach (Orszag o in orszagok)
            {
                osszeg += o.Nepesseg;
            }

            double atlag = (double)osszeg / orszagok.Count;
            labelEredmeny.Text = "A népességek átlaga:\n" + atlag.ToString("N1") + " ezer fõ";
        }


        private void europaiakToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!VanAdat())
            {
                return;
            }

            List<Orszag> europaiak = new List<Orszag>();
            foreach (Orszag o in orszagok)
            {
                if (o.Kontinens == "Európa")
                {
                    europaiak.Add(o);
                }
            }

            using (OrszagForm2 f = new OrszagForm2(europaiak))
            {
                f.ShowDialog();
            }
        }


        private void btnKilepes_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void kilepesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}