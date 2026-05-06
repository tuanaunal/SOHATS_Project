using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient; 

namespace SOHATS
{
    public partial class PoliklinikTanitma : Form
    {
        public PoliklinikTanitma()
        {
            InitializeComponent();
        }

        private void PoliklinikTanitma_Load(object sender, EventArgs e)
        {
            btnSil.Enabled = false; 
            chkGecerli.Checked = true; // Geçerli kutusu işaretli başlasın
        }

        // --- ENTER TUŞU İLE SORGULAMA ---
        private void txtPoliklinikAdi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Boşsa işlem yapma
                if (txtPoliklinikAdi.Text.Trim() == "") return;

                string poliklinikAdi = txtPoliklinikAdi.Text;
                string sorgu = "SELECT * FROM poliklinik WHERE poliklinikAdi='" + poliklinikAdi + "'";

                try
                {
                    DataTable dt = SQLHelper.VeriGetir(sorgu);

                    if (dt.Rows.Count > 0)
                    {
                        // --- KAYIT VARSA (GÜNCELLEME MODU) ---
                        txtAciklama.Text = dt.Rows[0]["aciklama"].ToString();

                        if (dt.Rows[0]["durum"] != DBNull.Value)
                        {
                            chkGecerli.Checked = Convert.ToBoolean(dt.Rows[0]["durum"]);
                        }

                        btnSil.Enabled = true;       
                        btnKaydet.Text = "Güncelle";
                    }
                    else
                    {
                        // --- KAYIT YOKSA (EKLEME MODU) ---
                        DialogResult cevap = MessageBox.Show("Bu poliklinik sistemde kayıtlı değil. Yeni eklemek ister misiniz?",
                                                             "Yeni Kayıt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (cevap == DialogResult.Yes)
                        {
                            txtAciklama.Text = "";
                            chkGecerli.Checked = true;
                            btnSil.Enabled = false;
                            btnKaydet.Text = "Kaydet"; 
                            txtAciklama.Focus();
                        }
                        else
                        {
                            txtPoliklinikAdi.Text = "";
                            txtPoliklinikAdi.Focus();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message);
                }
            }
        }

        // --- KAYDET / GÜNCELLE BUTONU ---
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtPoliklinikAdi.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen bir poliklinik adı giriniz.");
                return;
            }

            string aktiflik = chkGecerli.Checked ? "1" : "0";

            try
            {
                if (btnKaydet.Text == "Kaydet")
                {
                    // --- EKLEME İŞLEMİ (INSERT) ---
                    string sorgu = "INSERT INTO poliklinik (poliklinikAdi, durum, aciklama) " +
                                   "VALUES ('" + txtPoliklinikAdi.Text + "', " + aktiflik + ", '" + txtAciklama.Text + "')";

                    SQLHelper.SQLCalistir(sorgu);
                    MessageBox.Show("Poliklinik başarıyla eklendi.");
                }
                else
                {
                    // --- GÜNCELLEME İŞLEMİ (UPDATE) ---
                    string sorgu = "UPDATE poliklinik SET durum=" + aktiflik + ", aciklama='" + txtAciklama.Text + "' " +
                                   "WHERE poliklinikAdi='" + txtPoliklinikAdi.Text + "'";

                    SQLHelper.SQLCalistir(sorgu);
                    MessageBox.Show("Poliklinik bilgileri güncellendi.");

                    // İşlem bitince ekranı sıfırla
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında hata oluştu: " + ex.Message);
            }
        }

        // --- SİL BUTONU ---
        private void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("'" + txtPoliklinikAdi.Text + "' polikliniğini silmek istediğinize emin misiniz?\nBu işlem geri alınamaz!",
                                                 "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    string sorgu = "DELETE FROM poliklinik WHERE poliklinikAdi='" + txtPoliklinikAdi.Text + "'";
                    SQLHelper.SQLCalistir(sorgu);

                    MessageBox.Show("Poliklinik silindi.");
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme hatası: " + ex.Message);
                }
            }
        }

        // --- TEMİZLEME FONKSİYONU ---
        void Temizle()
        {
            txtPoliklinikAdi.Text = "";
            txtAciklama.Text = "";
            chkGecerli.Checked = true;
            btnSil.Enabled = false;
            btnKaydet.Text = "Kaydet";
            txtPoliklinikAdi.Focus();
        }

        // --- ÇIKIŞ BUTONU ---
        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}