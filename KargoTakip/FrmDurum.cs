using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace KargoTakip
{
    public partial class FrmDurum : Form
    {
        const string BaglantiCumlesi =
            @"Server=(localdb)\MSSQLLocalDB;Database=KargoTakipDB;Integrated Security=true;";

        public FrmDurum()
        {
            InitializeComponent();
            Load += (s, e) => ListeleriYukle();
        }

        void ListeleriYukle()
        {
            const string sorgu = @"
                SELECT DurumID, DurumAdi FROM KargoDurumlari WHERE DurumID > 1 ORDER BY DurumID;
                SELECT SubeID, SubeAdi FROM Subeler ORDER BY SubeAdi;";
            try
            {
                using (var baglanti = new SqlConnection(BaglantiCumlesi))
                using (var adaptor = new SqlDataAdapter(sorgu, baglanti))
                {
                    var veri = new DataSet();
                    adaptor.Fill(veri);
                    cmbDurum.DisplayMember = "DurumAdi";
                    cmbDurum.ValueMember = "DurumID";
                    cmbDurum.DataSource = veri.Tables[0];
                    cmbSube.DisplayMember = "SubeAdi";
                    cmbSube.ValueMember = "SubeID";
                    cmbSube.DataSource = veri.Tables[1];
                    cmbSube.SelectedValue = Oturum.SubeID;
                }
            }
            catch (SqlException ex) { MessageBox.Show("Listeler yüklenemedi:\n" + ex.Message); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            string takipNo = txtTakipNo.Text.Trim();
            if (takipNo == "" || cmbDurum.SelectedValue == null || cmbSube.SelectedValue == null)
            {
                MessageBox.Show("Takip numarasını yaz, durum ve şube seç.");
                return;
            }

            // 5 = Teslim Edildi, 6 = İade Edildi: bu kargolar artık değişmez
            const string sorgu = @"
                UPDATE Kargolar
                SET DurumID = @durum,
                    TeslimTarihi = CASE WHEN @durum = 5 THEN SYSDATETIME() END
                WHERE TakipNo = @takip AND DurumID NOT IN (5, 6);
                IF @@ROWCOUNT = 1
                    INSERT INTO KargoHareketleri (KargoID, DurumID, SubeID, KullaniciID, Aciklama)
                    SELECT KargoID, @durum, @sube, @kullanici, @aciklama
                    FROM Kargolar WHERE TakipNo = @takip;";
            try
            {
                using (var baglanti = new SqlConnection(BaglantiCumlesi))
                {
                    baglanti.Open();
                    using (var islem = baglanti.BeginTransaction())
                    using (var komut = new SqlCommand(sorgu, baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@takip", takipNo);
                        komut.Parameters.AddWithValue("@durum", cmbDurum.SelectedValue);
                        komut.Parameters.AddWithValue("@sube", cmbSube.SelectedValue);
                        komut.Parameters.AddWithValue("@kullanici", Oturum.KullaniciID);
                        komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());

                        if (komut.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Kargo bulunamadı ya da zaten teslim/iade edilmiş.");
                            return;
                        }
                        islem.Commit();
                    }
                }
                MessageBox.Show("Durum güncellendi.");
                txtAciklama.Clear();
            }
            catch (SqlException ex) { MessageBox.Show("Güncelleme yapılamadı:\n" + ex.Message); }
        }
    }
}