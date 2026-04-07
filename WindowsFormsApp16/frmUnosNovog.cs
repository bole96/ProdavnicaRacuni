using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp16
{
    public partial class frmUnosNovog : Form
    {
        public Racun racun;
        public frmUnosNovog()
        {
            InitializeComponent();
        }

        private void tbSifra_Validating(object sender, CancelEventArgs e)
        {
            if(String.IsNullOrEmpty(tbSifra.Text))
            {
                errorProvider1.SetError(tbSifra, "Greska!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbSifra, "");
            }
        }

        private void tbVrednost_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(tbVrednost.Text))
            {
                errorProvider1.SetError(tbVrednost, "Greska!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbVrednost, "");
            }
        }

        private void rbKes_CheckedChanged(object sender, EventArgs e)
        {
            if (rbKes.Checked)
            {
                tbPlacanje.Text = (double.Parse(tbVrednost.Text) * 0.9).ToString();
                numRate.Enabled = false;
                tbIznosRate.Text = string.Empty;
            }
            else
            {
                rbOdlozeno.Checked = true;
                tbPlacanje.Text = string.Empty;
                numRate.Enabled = true;
            }

        }

        private void btnPotvrdi_Click(object sender, EventArgs e)
        {
            if(!String.IsNullOrEmpty(tbSifra.Text) && !String.IsNullOrEmpty(tbVrednost.Text))
            {
                racun = new Racun();
                racun.Sifra = tbSifra.Text;
                racun.Vrednost = double.Parse(tbVrednost.Text);
                racun.BrojRata = Convert.ToInt32(numRate.Value);
                if (rbKes.Checked)
                {
                    racun.Iznos = double.Parse(tbPlacanje.Text);
                }
                else
                {
                    racun.Iznos = double.Parse(tbIznosRate.Text);
                }
                MessageBox.Show("Racun je uspesno kreiran", "Obavestenje",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Racun nije kreiran", "Obavestenje",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }

        private void btnOdustani_Click(object sender, EventArgs e)
        {
            tbSifra.Text = string.Empty;
            tbVrednost.Text = string.Empty;
            numRate.Value = numRate.Minimum;
            tbPlacanje.Text = string.Empty;
            tbIznosRate.Text = string.Empty;
            numRate.Enabled = false;
            rbKes.Checked = true;
            rbOdlozeno.Checked = false;
            errorProvider1.Clear();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            tbIznosRate.Text = (Convert.ToDecimal(tbVrednost.Text)/numRate.Value).ToString();
        }
    }
}
