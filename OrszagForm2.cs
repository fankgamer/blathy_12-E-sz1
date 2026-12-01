#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace orszagok
{
    public partial class OrszagForm2 : Form
    {
        public OrszagForm2(List<Orszag> europaiak)
        {
            InitializeComponent();
            foreach (Orszag o in europaiak)
            {
                listBox1.Items.Add(o);
            }
        }

        private void listBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
            {
                return;
            }

            try
            {
                List<string> sorok = new List<string>();
                foreach (object elem in listBox1.Items)
                {
                    sorok.Add(elem.ToString());
                }

                string utvonal = Path.Combine(AppContext.BaseDirectory, "Európaiak.txt");
                File.WriteAllLines(utvonal, sorok);

                MessageBox.Show("Elmentve ide:\n" + utvonal, "Mentés", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a mentésnél: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}