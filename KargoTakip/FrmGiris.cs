using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace KargoTakip
{
    public partial class FrmGiris : Form
    {
        const string BaglantiCumlesi =
            @"Server=(localdb)\MSSQLLocalDB;Database=KargoTakipDB;Integrated Security=true;";

        public FrmGiris()
        {
            InitializeComponent();
        }

        void chkGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkGoster.Checked;
        }

        void GirisYap(object sender, EventArgs e)
        {
            lblHata.Text = "";
            string kullaniciAdi = txtKullanici.Text.Trim();
            if (kullaniciAdi == "" || txtSifre.Text == "")
            {
                lblHata.Text = "Kullanıcı adını ve şifreni yaz.";
                return;
            }

            const string sorgu = @"SELECT KullaniciID, SubeID, AdSoyad, Rol FROM Kullanicilar
                                   WHERE KullaniciAdi = @kadi AND SifreHash = @hash AND AktifMi = 1";
            try
            {
                using (var baglanti = new SqlConnection(BaglantiCumlesi))
                using (var komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.Add("@kadi", SqlDbType.NVarChar, 50).Value = kullaniciAdi;
                    komut.Parameters.Add("@hash", SqlDbType.NVarChar, 256).Value = Hashle(txtSifre.Text);
                    baglanti.Open();

                    using (var okuyucu = komut.ExecuteReader())
                    {
                        if (!okuyucu.Read())
                        {
                            lblHata.Text = "Kullanıcı adı veya şifre hatalı.";
                            return;
                        }
                        Oturum.KullaniciID = okuyucu.GetInt32(0);
                        Oturum.SubeID = okuyucu.GetInt32(1);
                        Oturum.AdSoyad = okuyucu.GetString(2);
                        Oturum.Rol = okuyucu.GetString(3);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı:\n" + ex.Message);
                return;
            }

            Hide();
            new FrmAnaMenu().ShowDialog();
            Close();
        }

        static string Hashle(string metin)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(metin)))
                                   .Replace("-", "");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }

}