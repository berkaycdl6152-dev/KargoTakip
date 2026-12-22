using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace KargoTakip
{
    public partial class FrmYeniKargo : Form
    {
        const string BaglantiCumlesi =
            @"Server=(localdb)\MSSQLLocalDB;Database=KargoTakipDB;Integrated Security=true;";

        public FrmYeniKargo()
        {
            InitializeComponent();
            cmbOdeme.SelectedIndex = 0;
            SubeleriYukle();
        }

        void SubeleriYukle()
        {
            try
            {
                using (var baglanti = new SqlConnection(BaglantiCumlesi))
                using (var adaptor = new SqlDataAdapter(
                    "SELECT SubeID, SubeAdi FROM Subeler ORDER BY SubeAdi", baglanti))
                {
                    var tablo = new DataTable();
                    adaptor.Fill(tablo);
                    cmbSube.DisplayMember = "SubeAdi";
                    cmbSube.ValueMember = "SubeID";
                    cmbSube.DataSource = tablo;
                }
            }
            catch (SqlException ex) { MessageBox.Show("Şubeler yüklenemedi:\n" + ex.Message); }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            TextBox[] zorunlu = { txtGAd, txtGTel, txtGIl, txtGIlce, txtGAdres,
                                  txtAAd, txtATel, txtAIl, txtAIlce, txtAAdres };
            foreach (var kutu in zorunlu)
            {
                if (kutu.Text.Trim() == "")
                {
                    MessageBox.Show("Gönderici ve alıcı alanlarının hepsini doldur.");
                    kutu.Focus();
                    return;
                }
            }
            if (cmbSube.SelectedValue == null || numAgirlik.Value <= 0)
            {
                MessageBox.Show("Varış şubesini seç ve ağırlığı gir.");
                return;
            }

            const string sorgu = @"
                INSERT INTO Kargolar (GonderenID, AliciID, CikisSubeID, VarisSubeID, KaydedenID,
                    TeslimatAdresi, AgirlikKg, Desi, Ucret, OdemeTipi)
                VALUES (@gonderen, @alici, @cikis, @varis, @kullanici,
                    @adres, @agirlik, @desi, @ucret, @odeme);
                DECLARE @id INT = SCOPE_IDENTITY();
                INSERT INTO KargoHareketleri (KargoID, DurumID, SubeID, KullaniciID, Aciklama)
                VALUES (@id, 1, @cikis, @kullanici, N'Kargo kabul edildi');
                SELECT TakipNo FROM Kargolar WHERE KargoID = @id;";
            try
            {
                using (var baglanti = new SqlConnection(BaglantiCumlesi))
                {
                    baglanti.Open();
                    // Hata olursa hiçbir kayıt yarım kalmaz
                    using (var islem = baglanti.BeginTransaction())
                    {
                        int gonderen = MusteriKaydet(baglanti, islem, txtGAd, txtGTel, txtGIl, txtGIlce, txtGAdres);
                        int alici = MusteriKaydet(baglanti, islem, txtAAd, txtATel, txtAIl, txtAIlce, txtAAdres);
                        string takipNo;

                        using (var komut = new SqlCommand(sorgu, baglanti, islem))
                        {
                            komut.Parameters.AddWithValue("@gonderen", gonderen);
                            komut.Parameters.AddWithValue("@alici", alici);
                            komut.Parameters.AddWithValue("@cikis", Oturum.SubeID);
                            komut.Parameters.AddWithValue("@varis", cmbSube.SelectedValue);
                            komut.Parameters.AddWithValue("@kullanici", Oturum.KullaniciID);
                            komut.Parameters.AddWithValue("@adres", txtAAdres.Text.Trim());
                            komut.Parameters.AddWithValue("@agirlik", numAgirlik.Value);
                            komut.Parameters.AddWithValue("@desi", numDesi.Value);
                            komut.Parameters.AddWithValue("@ucret", numUcret.Value);
                            komut.Parameters.AddWithValue("@odeme", cmbOdeme.Text);
                            takipNo = (string)komut.ExecuteScalar();
                        }
                        islem.Commit();
                        MessageBox.Show("Kargo kaydedildi.\nTakip no: " + takipNo);
                        Close();
                    }
                }
            }
            catch (SqlException ex) { MessageBox.Show("Kayıt yapılamadı:\n" + ex.Message); }
        }

        // Aynı ad ve telefon varsa o müşteriyi kullanır, yoksa ekler
        int MusteriKaydet(SqlConnection baglanti, SqlTransaction islem,
                          TextBox ad, TextBox tel, TextBox il, TextBox ilce, TextBox adres)
        {
            const string sorgu = @"
                DECLARE @id INT = (SELECT TOP 1 MusteriID FROM Musteriler
                                   WHERE Telefon = @tel AND AdSoyad = @ad);
                IF @id IS NULL
                BEGIN
                    INSERT INTO Musteriler (AdSoyad, Telefon, Il, Ilce, Adres)
                    VALUES (@ad, @tel, @il, @ilce, @adres);
                    SET @id = SCOPE_IDENTITY();
                END
                SELECT @id;";
            using (var komut = new SqlCommand(sorgu, baglanti, islem))
            {
                komut.Parameters.AddWithValue("@ad", ad.Text.Trim());
                komut.Parameters.AddWithValue("@tel", tel.Text.Trim());
                komut.Parameters.AddWithValue("@il", il.Text.Trim());
                komut.Parameters.AddWithValue("@ilce", ilce.Text.Trim());
                komut.Parameters.AddWithValue("@adres", adres.Text.Trim());
                return (int)komut.ExecuteScalar();
            }
        }
    }
}