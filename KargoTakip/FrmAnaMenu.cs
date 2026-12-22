using System;
using System.Windows.Forms;

namespace KargoTakip
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
            lblKullanici.Text = Oturum.AdSoyad + " (" + Oturum.Rol + ")";
        }

        private void btnYeniKargo_Click(object sender, EventArgs e)
        {
            new FrmYeniKargo().ShowDialog();
        }

        private void btnSorgula_Click(object sender, EventArgs e)
        {
            new FrmSorgula().ShowDialog();
        }

        private void btnDurum_Click(object sender, EventArgs e)
        {
            new FrmDurum().ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}