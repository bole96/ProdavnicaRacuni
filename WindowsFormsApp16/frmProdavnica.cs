using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp16
{
    public partial class frmProdavnica : Form
    {
        List<Racun> listaRacuna;
        public frmUnosNovog frm;
        public frmProdavnica()
        {
            InitializeComponent();
            listaRacuna = new List<Racun>();
        }

        private void frmProdavnica_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult rez = MessageBox.Show("Da li je to kraj radnog vremena?","Zatvaranje prodavnice",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if(rez != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void btnUnos_Click(object sender, EventArgs e)
        {
            frm = new frmUnosNovog();
            if(frm.ShowDialog() == DialogResult.OK)
            {
                listaRacuna.Add(frm.racun);
            }
        }

        private void btnPrikaz_Click(object sender, EventArgs e)
        {
            Prikaz();
        }

        public void Prikaz()
        {
            listBox1.Items.Clear();
            double UkupnaVrednost = 0;
            if (listaRacuna.Count > 0)
            {
                foreach (Racun r in listaRacuna)
                {
                    listBox1.Items.Add(r);
                    UkupnaVrednost += r.Vrednost;
                }
                listBox1.Items.Add($"\nUkupno racuna: {listaRacuna.Count}");
                listBox1.Items.Add($"\nUkupna vrednost: {UkupnaVrednost}");
            }
            else
            {
                MessageBox.Show("Ne postoji nijedan racun", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBrisi_Click(object sender, EventArgs e)
        {
            if(listaRacuna.Count > 0)
            {
                listaRacuna.RemoveAt(listaRacuna.Count - 1);
                MessageBox.Show("Izbrisan je poslednji racun", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Prikaz();
            }
            else
            {
                MessageBox.Show("Ne postoji nijedan racun", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSnimi_Click(object sender, EventArgs e)
        {
            saveFileDialog1.InitialDirectory = Environment.CurrentDirectory;
            saveFileDialog1.Filter = "Tekstualni fajl(*.txt)|*.txt";
            if(saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog1.FileName))
                    {
                        foreach(var s in listaRacuna) 
                        { 
                            sw.WriteLine(s);
                        }
                    }
                    MessageBox.Show("Uspesno snimljeno u fajlu " + saveFileDialog1.FileName);
                }
                catch(Exception ex) 
                {
                    MessageBox.Show("Greska: " + ex.Message);
                }
                
            }
        }
    }
}
