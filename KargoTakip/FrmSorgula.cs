using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace KargoTakip
{
    public partial class FrmSorgula : Form
    {
        const string BaglantiCumlesi =
            @"Server=(localdb)\MSSQLLocalDB;Database=KargoTakipDB;Integrated Security=true;";

        public FrmSorgula()
        {
            InitializeComponent();
        }

        private void btnSorgula_Click(object sender, EventArgs e)
        {
            lblBilgi.Text = "";
            dgvHareket.DataSource = null;
            string takipNo = txtTakipNo.Text.Trim();
            if (takipNo == "")
            {
                lblBilgi.Text = "Takip numarasını yaz.";
                return;
            }

            const string sorgu = @"
                SELECT g.AdSoyad AS Gonderen, a.AdSoyad AS Alici, k.TeslimatAdresi,
                       s.SubeAdi, d.DurumAdi, k.Ucret, k.OdemeTipi
                FROM Kargolar k
                JOIN Musteriler g ON g.MusteriID = k.GonderenID
                JOIN Musteriler a ON a.MusteriID = k.AliciID
                JOIN Subeler s ON s.SubeID = k.VarisSubeID
                JOIN KargoDurumlari d ON d.DurumID = k.DurumID
                WHERE k.TakipNo = @takip;

                SELECT h.Tarih, d.DurumAdi AS Durum, s.SubeAdi AS [Şube],
                       u.AdSoyad AS Personel, h.Aciklama AS [Açıklama]
                FROM KargoHareketleri h
                JOIN Kargolar k ON k.KargoID = h.KargoID
                JOIN KargoDurumlari d ON d.DurumID = h.DurumID
                JOIN Subeler s ON s.SubeID = h.SubeID
                JOIN Kullanicilar u ON u.KullaniciID = h.KullaniciID
                WHERE k.TakipNo = @takip
                ORDER BY h.Tarih;";
            try
            {
                using (var baglanti = new SqlConnection(BaglantiCumlesi))
                using (var adaptor = new SqlDataAdapter(sorgu, baglanti))
                {
                    adaptor.SelectCommand.Parameters.AddWithValue("@takip", takipNo);
                    var veri = new DataSet();
                    adaptor.Fill(veri);

                    if (veri.Tables[0].Rows.Count == 0)
                    {
                        lblBilgi.Text = "Bu takip numarasıyla kargo bulunamadı.";
                        return;
                    }

                    DataRow r = veri.Tables[0].Rows[0];
                    lblBilgi.Text =
                        $"Güncel durum: {r["DurumAdi"]}\n" +
                        $"Gönderici: {r["Gonderen"]}\n" +
                        $"Alıcı: {r["Alici"]}\n" +
                        $"Teslimat adresi: {r["TeslimatAdresi"]}\n" +
                        $"Varış şubesi: {r["SubeAdi"]}\n" +
                        $"Ücret: {r["Ucret"]} TL ({r["OdemeTipi"]})";

                    dgvHareket.DataSource = veri.Tables[1];
                    dgvHareket.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
            }
            catch (SqlException ex) { MessageBox.Show("Sorgulama yapılamadı:\n" + ex.Message); }
        }
    }
}