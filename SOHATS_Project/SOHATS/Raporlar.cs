using System;
using System.Data;
using System.Drawing; 
using System.Drawing.Printing; 
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SOHATS
{
    public partial class Raporlar : Form
    {
        // Yazdırma nesnesini kodla oluşturuyoruz
        PrintDocument printDocument1 = new PrintDocument();

        public Raporlar()
        {
            InitializeComponent();
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
        }

        private void Raporlar_Load(object sender, EventArgs e)
        {
            rbHepsi.Checked = true;

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false; 
            dataGridView1.ReadOnly = true; 
        }

        // --- SORGULA BUTONU (EN ÖNEMLİ KISIM) ---
        private void btnSorgula_Click(object sender, EventArgs e)
        {
            // SQL JOIN İŞLEMİ:

            string sql = "SELECT " +
                         "s.dosyaNo AS [Dosya No], " +
                         "h.ad AS [Hasta Ad], " +
                         "h.soyad AS [Hasta Soyad], " +
                         "s.sevkTarihi AS [Sevk Tarihi], " +
                         "s.poliklinik AS [Poliklinik], " +
                         "k.ad + ' ' + k.soyad AS [Doktor], " + 
                         "s.yapilanIslem AS [İşlem], " +
                         "s.toplamTutar AS [Tutar], " +
                         "s.taburcu AS [Durum] " +
                         "FROM sevk s " +
                         "JOIN hasta h ON s.dosyaNo = h.dosyaNo " +
                         "JOIN kullanici k ON s.drKod = k.kullaniciID " + 
                         "WHERE s.sevkTarihi BETWEEN '" + dtpBaslangic.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpBitis.Value.ToString("yyyy-MM-dd") + "'";

            // --- FİLTRELER ---
            if (rbTaburcuOlmus.Checked)
            {
                // Veritabanında bit/boolean olduğu için 'True' arıyoruz
                sql += " AND s.taburcu = 'True'";
            }
            else if (rbTaburcuOlmamis.Checked)
            {
                // Taburcu olmamışsa False'tur veya henüz girilmediği için NULL olabilir
                sql += " AND (s.taburcu = 'False' OR s.taburcu IS NULL)";
            }
            // rbHepsi seçiliyse ekstra bir şart eklemeye gerek yok

            // --- SIRALAMA ---
            sql += " ORDER BY s.sevkTarihi DESC";

            try
            {
                DataTable dt = SQLHelper.VeriGetir(sql);
                dataGridView1.DataSource = dt;

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Eğer hiç kayıt yoksa bilgi verelim
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Kriterlere uygun kayıt bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorgulama Hatası: " + ex.Message);
            }
        }

        // --- TEMİZLE BUTONU ---
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            rbHepsi.Checked = true;
            dtpBaslangic.Value = DateTime.Now;
            dtpBitis.Value = DateTime.Now;
        }

        // --- YAZDIR BUTONU (BASKI ÖNİZLEME AÇAR) ---
        private void btnYazdir_Click(object sender, EventArgs e)
        {
            // Eğer tabloda veri yoksa yazdırma
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Yazdırılacak veri yok. Önce sorgulama yapınız.");
                return;
            }

            PrintPreviewDialog onizleme = new PrintPreviewDialog();
            onizleme.Document = printDocument1;
            onizleme.Text = "SOHATS - Rapor Önizleme";
            onizleme.ShowDialog();
        }

        // --- KAĞIT TASARIMI ---
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font baslikFont = new Font("Arial", 18, FontStyle.Bold);
            Font altBaslikFont = new Font("Arial", 12, FontStyle.Regular);
            Font headerFont = new Font("Arial", 10, FontStyle.Bold); 
            Font hucreFont = new Font("Arial", 9, FontStyle.Regular); 
            SolidBrush firca = new SolidBrush(Color.Black);
            Pen cizgiKalem = new Pen(Color.Black);

            int x = 40; 
            int y = 50; 

            // 1. RAPOR BAŞLIĞI
            e.Graphics.DrawString("SOHATS - GENEL HASTA RAPORU", baslikFont, firca, x + 200, y);
            y += 40;
            e.Graphics.DrawString("Tarih Aralığı: " + dtpBaslangic.Value.ToShortDateString() + " - " + dtpBitis.Value.ToShortDateString(), altBaslikFont, firca, x, y);
            y += 40;

            // 2. TABLO BAŞLIKLARI (Elle çiziyoruz)
            // Sütunlar: DosyaNo, Hasta, Poliklinik, Doktor, İşlem, Tutar
            e.Graphics.DrawString("Dosya No", headerFont, firca, x, y);
            e.Graphics.DrawString("Hasta Adı Soyadı", headerFont, firca, x + 80, y);
            e.Graphics.DrawString("Poliklinik", headerFont, firca, x + 250, y);
            e.Graphics.DrawString("Doktor", headerFont, firca, x + 400, y);
            e.Graphics.DrawString("İşlem", headerFont, firca, x + 550, y);
            e.Graphics.DrawString("Tutar", headerFont, firca, x + 700, y);

            y += 20;
            e.Graphics.DrawLine(cizgiKalem, x, y, 800, y);
            y += 10;

            // 3. TABLO İÇERİĞİ (Döngü ile)
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Eğer satır boş değilse (Veri varsa)
                if (row.Cells["Dosya No"].Value != null)
                {
                    string dosya = row.Cells["Dosya No"].Value.ToString();
                    string hasta = row.Cells["Hasta Ad"].Value.ToString() + " " + row.Cells["Hasta Soyad"].Value.ToString();
                    string pol = row.Cells["Poliklinik"].Value?.ToString() ?? "";
                    string dr = row.Cells["Doktor"].Value?.ToString() ?? "";
                    string islem = row.Cells["İşlem"].Value?.ToString() ?? "";
                    string tutar = row.Cells["Tutar"].Value?.ToString() ?? "";

                    // Kağıda yaz
                    e.Graphics.DrawString(dosya, hucreFont, firca, x, y);
                    e.Graphics.DrawString(hasta, hucreFont, firca, x + 80, y);
                    e.Graphics.DrawString(pol, hucreFont, firca, x + 250, y);

                    if (dr.Length > 18) dr = dr.Substring(0, 15) + "...";
                    e.Graphics.DrawString(dr, hucreFont, firca, x + 400, y);

                    e.Graphics.DrawString(islem, hucreFont, firca, x + 550, y);
                    e.Graphics.DrawString(tutar + " TL", hucreFont, firca, x + 700, y);

                    y += 25; 

                    if (y > 1050) break; 
                }
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}