using System;
using System.Data;
using System.Drawing; 
using System.Drawing.Printing; 
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SOHATS
{
    public partial class HastaIslemleri : Form
    {
        // Yazdırma nesnesini kod ile oluşturuyoruz (Toolbox hatası olmasın diye)
        PrintDocument printDocument1 = new PrintDocument();

        public HastaIslemleri()
        {
            InitializeComponent();
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
        }

        private void HastaIslemleri_Load(object sender, EventArgs e)
        {
            PoliklinikDoldur();
            IslemDoldur();

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            txtMiktar.Text = "1";
            txtBirimFiyat.Text = "0";
            lblToplamTutar.Text = "0 TL";
            dtpSevkTarihi.Value = DateTime.Now;
        }

        // --- YARDIMCI METOTLAR: Veri Doldurma ---
        void PoliklinikDoldur()
        {
            cmbPoliklinik.Items.Clear();
            DataTable dt = SQLHelper.VeriGetir("SELECT * FROM poliklinik WHERE durum='True'");

            cmbPoliklinik.DisplayMember = "poliklinikAdi";
            cmbPoliklinik.ValueMember = "poliklinikID";
            cmbPoliklinik.DataSource = dt;
            cmbPoliklinik.SelectedIndex = -1;
        }

        void IslemDoldur()
        {
            try
            {
                DataTable dt = SQLHelper.VeriGetir("SELECT * FROM islem");
                cmbYapilanIslem.DisplayMember = "islemAdi";
                cmbYapilanIslem.DataSource = dt;
                cmbYapilanIslem.SelectedIndex = -1;
            }
            catch
            {
                // Veritabanı boşsa manuel ekle
                cmbYapilanIslem.Items.Add("Muayene");
            }
        }

        // --- POLİKLİNİK SEÇİLİNCE DOKTORLARI GETİR ---
        private void cmbPoliklinik_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPoliklinik.SelectedIndex == -1) return;

            // Unvanı 'Doktor' olan kullanıcıları getir
            string sorgu = "SELECT kullaniciID, (ad + ' ' + soyad) AS AdSoyad FROM kullanici WHERE unvan='Doktor'";
            DataTable dt = SQLHelper.VeriGetir(sorgu);

            cmbDoktor.DataSource = dt;
            cmbDoktor.DisplayMember = "AdSoyad";
            cmbDoktor.ValueMember = "kullaniciID";
            cmbDoktor.SelectedIndex = -1;

            // Rastgele Sıra Numarası 
            Random rnd = new Random();
            txtSiraNo.Text = rnd.Next(1, 100).ToString();
        }

        // --- İŞLEM SEÇİLİNCE FİYATI GETİR ---
        private void cmbYapilanIslem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbYapilanIslem.SelectedIndex == -1) return;

            DataRowView secilen = cmbYapilanIslem.SelectedItem as DataRowView;
            if (secilen != null)
                txtBirimFiyat.Text = secilen["birimFiyat"].ToString();
            else
                txtBirimFiyat.Text = "0";
        }

        // --- BUTON: BUL (Dosya Bul Entegrasyonu) ---
        private void btnBul_Click(object sender, EventArgs e)
        {
            if (txtDosyaNo.Text != "")
            {
                // Kutu doluysa direkt getir
                HastaGetir();
            }
            else
            {
                // Kutu boşsa 'Dosya Bul' penceresini aç
                DosyaBul frm = new DosyaBul();
                frm.ShowDialog();

                // Pencere kapandıktan sonra seçim yapılmış mı bak
                if (frm.SecilenDosyaNo != "")
                {
                    txtDosyaNo.Text = frm.SecilenDosyaNo;
                    HastaGetir();
                }
            }
        }

        void HastaGetir()
        {
            string sorgu = "SELECT * FROM hasta WHERE dosyaNo=" + txtDosyaNo.Text;
            DataTable dt = SQLHelper.VeriGetir(sorgu);

            if (dt.Rows.Count > 0)
            {
                txtHastaAd.Text = dt.Rows[0]["ad"].ToString();
                txtSoyad.Text = dt.Rows[0]["soyad"].ToString();
                txtKurumAdi.Text = dt.Rows[0]["kurumadi"].ToString();

                // Önceki işlemleri (tarihleri) getir
                GecmisIslemleriYukle(txtDosyaNo.Text);
            }
            else
            {
                MessageBox.Show("Bu numaraya ait hasta bulunamadı.");
            }
        }

        void GecmisIslemleriYukle(string dosyaNo)
        {
            cmbOncekiIslemler.Items.Clear();
            string sql = "SELECT DISTINCT sevkTarihi FROM sevk WHERE dosyaNo=" + dosyaNo + " ORDER BY sevkTarihi DESC";
            DataTable dt = SQLHelper.VeriGetir(sql);
            foreach (DataRow row in dt.Rows)
                cmbOncekiIslemler.Items.Add(Convert.ToDateTime(row["sevkTarihi"]).ToShortDateString());
        }

        // --- BUTON: EKLE (İşlem Girişi) ---
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtDosyaNo.Text == "" || cmbPoliklinik.Text == "" || cmbDoktor.Text == "")
            {
                MessageBox.Show("Lütfen Hasta, Poliklinik ve Doktor seçiniz.");
                return;
            }

            try
            {
                string dosyaNo = txtDosyaNo.Text;
                string poliklinik = cmbPoliklinik.Text;
                string saat = DateTime.Now.ToShortTimeString();
                string siraNo = txtSiraNo.Text;
                string islem = cmbYapilanIslem.Text;
                string drKod = cmbDoktor.SelectedValue.ToString();
                string miktar = txtMiktar.Text;
                string birimFiyat = txtBirimFiyat.Text;

                // Tutar Hesapla
                decimal toplam = Convert.ToDecimal(miktar) * Convert.ToDecimal(birimFiyat.Replace(".", ",")); 

                string sql = "INSERT INTO sevk (sevkTarihi, dosyaNo, poliklinik, saat, siraNo, yapilanIslem, drKod, miktar, birimFiyat, toplamTutar, taburcu) " +
                             "VALUES ('" + dtpSevkTarihi.Value.ToString("yyyy-MM-dd") + "', " + dosyaNo + ", '" + poliklinik + "', '" + saat + "', " +
                             siraNo + ", '" + islem + "', " + drKod + ", " + miktar + ", " + birimFiyat.Replace(",", ".") + ", " + toplam.ToString().Replace(",", ".") + ", 0)";

                SQLHelper.SQLCalistir(sql);

                // Gride Ekle
                dataGridView1.Rows.Add(poliklinik, siraNo, saat, islem, drKod, miktar, birimFiyat);

                // Toplamı Güncelle
                GuncelToplamHesapla();
                MessageBox.Show("İşlem başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        void GuncelToplamHesapla()
        {
            decimal genelToplam = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Gridde miktar(5. sütun) ve fiyat(6. sütun) doluysa topla
                if (row.Cells[5].Value != null && row.Cells[6].Value != null)
                {
                    decimal miktar = Convert.ToDecimal(row.Cells[5].Value);
                    decimal fiyat = Convert.ToDecimal(row.Cells[6].Value);
                    genelToplam += (miktar * fiyat);
                }
            }
            lblToplamTutar.Text = genelToplam.ToString("0.00") + " TL";
        }

        // --- BUTON: HASTA BİLGİLERİ ---
        private void btnHastaBilgileri_Click(object sender, EventArgs e)
        {
            HastaBilgileri frm = new HastaBilgileri();
            if (txtDosyaNo.Text != "")
                frm.GelenDosyaNo = txtDosyaNo.Text; 
            frm.ShowDialog();
        }

        // --- BUTON: TABURCU ---
        private void btnTaburcu_Click(object sender, EventArgs e)
        {
            if (txtDosyaNo.Text == "")
            {
                MessageBox.Show("Lütfen önce bir hasta seçiniz.");
                return;
            }

            Taburcu frm = new Taburcu();
            frm.GelenDosyaNo = txtDosyaNo.Text;
            frm.GelenSevkTarihi = dtpSevkTarihi.Value.ToString();
            frm.GelenTutar = lblToplamTutar.Text.Replace(" TL", "").Trim();

            frm.ShowDialog();

            // Taburcu işlemi bittiyse ekranı temizle
            btnYeni_Click(null, null);
        }

        // --- BUTON: SEÇ - SİL ---
        private void btnSecSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Sadece ekrandan siliyoruz 
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                GuncelToplamHesapla();
            }
            else
            {
                MessageBox.Show("Silinecek satırı seçiniz.");
            }
        }

        // --- BUTON: YENİ (TEMİZLE) ---
        private void btnYeni_Click(object sender, EventArgs e)
        {
            txtDosyaNo.Text = "";
            txtHastaAd.Text = "";
            txtSoyad.Text = "";
            txtKurumAdi.Text = "";
            cmbPoliklinik.SelectedIndex = -1;
            cmbDoktor.DataSource = null;
            dataGridView1.Rows.Clear();
            lblToplamTutar.Text = "0 TL";
            txtDosyaNo.Focus();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //         RAPORLAMA BÖLÜMÜ 
        // 1. BASKI ÖNİZLEME BUTONU (Ekranda Gösterir)
        private void btnOnizleme_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog onizleme = new PrintPreviewDialog();
            onizleme.Document = printDocument1;
            onizleme.Text = "SOHATS - Baskı Önizleme"; 
            onizleme.ShowDialog();
        }

        // 2. YAZDIR BUTONU (Yazıcı Seçtirir ve Basar)
        private void btnYazdir_Click(object sender, EventArgs e)
        {
            PrintDialog yaziciSec = new PrintDialog();
            yaziciSec.Document = printDocument1;
            yaziciSec.UseEXDialog = true;

            if (yaziciSec.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print(); 
            }
        }

        // 3. KAĞIT TASARIMI (PrintPage Olayı)
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Yazı Tipleri ve Fırça
            Font baslikFont = new Font("Arial", 20, FontStyle.Bold);
            Font normalFont = new Font("Arial", 12, FontStyle.Regular);
            Font kalinFont = new Font("Arial", 12, FontStyle.Bold);
            SolidBrush firca = new SolidBrush(Color.Black);

            // Konumlar (x: yatay, y: dikey)
            int x = 50;
            int y = 50;

            // --- BAŞLIK ---
            e.Graphics.DrawString("SOHATS - HASTA İŞLEM FİŞİ", baslikFont, firca, x + 50, y);
            y += 50;
            e.Graphics.DrawLine(new Pen(Color.Black, 2), x, y, 750, y); 
            y += 30;

            // --- HASTA BİLGİLERİ ---
            e.Graphics.DrawString("Dosya No: " + txtDosyaNo.Text, kalinFont, firca, x, y);
            y += 30;
            e.Graphics.DrawString("Ad Soyad: " + txtHastaAd.Text + " " + txtSoyad.Text, normalFont, firca, x, y);
            y += 30;
            e.Graphics.DrawString("Kurum: " + txtKurumAdi.Text, normalFont, firca, x, y);
            y += 30;
            e.Graphics.DrawString("Tarih: " + dtpSevkTarihi.Value.ToShortDateString(), normalFont, firca, x, y);
            y += 50;

            // --- TABLO BAŞLIKLARI ---
            e.Graphics.DrawString("YAPILAN İŞLEMLER", kalinFont, firca, x, y);
            y += 30;
            e.Graphics.DrawLine(new Pen(Color.Black, 1), x, y, 750, y); 
            y += 10;

            e.Graphics.DrawString("İşlem Adı", kalinFont, firca, x, y);
            e.Graphics.DrawString("Miktar", kalinFont, firca, x + 400, y);
            e.Graphics.DrawString("Fiyat", kalinFont, firca, x + 500, y);
            y += 30;

            // --- TABLO İÇERİĞİ (Döngü ile) ---
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Boş satır değilse yazdır
                if (row.Cells[0].Value != null)
                {
                    string islem = row.Cells[3].Value?.ToString() ?? "";
                    string miktar = row.Cells[5].Value?.ToString() ?? "";
                    string fiyat = row.Cells[6].Value?.ToString() ?? "";

                    e.Graphics.DrawString(islem, normalFont, firca, x, y);
                    e.Graphics.DrawString(miktar, normalFont, firca, x + 400, y);
                    e.Graphics.DrawString(fiyat + " TL", normalFont, firca, x + 500, y);
                    y += 30; 
                }
            }

            // --- TOPLAM TUTAR ---
            y += 20;
            e.Graphics.DrawLine(new Pen(Color.Black, 2), x, y, 750, y);
            y += 20;
            e.Graphics.DrawString("GENEL TOPLAM: " + lblToplamTutar.Text, baslikFont, firca, x + 300, y);
        }
    }
}