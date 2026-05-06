using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SOHATS
{
    public partial class KullaniciTanitma : Form
    {
        public KullaniciTanitma()
        {
            InitializeComponent();
        }

        private void KullaniciTanitma_Load(object sender, EventArgs e)
        {
            Temizle(); 
        }

        // --- TEMİZLEME FONKSİYONU ---
        private void Temizle()
        {
            foreach (Control item in this.Controls)
            {
                if (item is TextBox) item.Text = "";
                if (item is ComboBox) ((ComboBox)item).SelectedIndex = -1;
            }
            chkYetkili.Checked = false;
            dtpDogumTarihi.Value = DateTime.Now;
            dtpIseBaslama.Value = DateTime.Now;

            btnKaydet.Text = "Kaydet";
            btnSil.Enabled = false;
        }

        // --- BUTON: TEMİZLE ---
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        // --- BUTON: ÇIKIŞ ---
        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- ENTER İLE ARAMA (Kullanıcı Kodu veya Adına Göre) ---
        private void txtKullaniciAdi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Kullanıcı adına göre arama yapıyoruz
                string sorgu = "SELECT * FROM kullanici WHERE kullaniciAd = '" + txtKullaniciAdi.Text + "'";
                DataTable dt = SQLHelper.VeriGetir(sorgu);

                if (dt.Rows.Count > 0)
                {
                    // VERİLERİ KUTULARA DOLDUR
                    txtKullaniciKodu.Text = dt.Rows[0]["kullaniciID"].ToString(); 
                    txtAd.Text = dt.Rows[0]["ad"].ToString();
                    txtSoyad.Text = dt.Rows[0]["soyad"].ToString();
                    txtTcNo.Text = dt.Rows[0]["tcno"].ToString();
                    txtTel.Text = dt.Rows[0]["tel"].ToString();
                    txtGsm.Text = dt.Rows[0]["gsm"].ToString();

                    // Tarihler 
                    if (dt.Rows[0]["dogumtarihi"] != DBNull.Value)
                        dtpDogumTarihi.Value = Convert.ToDateTime(dt.Rows[0]["dogumtarihi"]);

                    if (dt.Rows[0]["isebaslama"] != DBNull.Value)
                        dtpIseBaslama.Value = Convert.ToDateTime(dt.Rows[0]["isebaslama"]);

                    // Diğer bilgiler
                    txtBabaAdi.Text = dt.Rows[0]["babaadi"].ToString();
                    txtAnneAdi.Text = dt.Rows[0]["anneadi"].ToString();
                    txtMaas.Text = dt.Rows[0]["maas"].ToString();
                    txtAdres.Text = dt.Rows[0]["adres"].ToString();
                    txtSifre.Text = dt.Rows[0]["sifre"].ToString();

                    // ComboBoxlar
                    cmbUnvan.Text = dt.Rows[0]["unvan"].ToString();
                    cmbCinsiyet.Text = dt.Rows[0]["cinsiyet"].ToString();
                    cmbMedeniHal.Text = dt.Rows[0]["medenihal"].ToString();
                    cmbKanGrubu.Text = dt.Rows[0]["kangrubu"].ToString();

                    // Yetki
                    if (dt.Rows[0]["yetki"].ToString() == "Yönetici") chkYetkili.Checked = true;
                    else chkYetkili.Checked = false;

                    btnKaydet.Text = "Güncelle";
                    btnSil.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Kullanıcı bulunamadı, yeni kayıt yapabilirsiniz.");
                }
            }
        }

        // --- BUTON: KAYDET / GÜNCELLE ---
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string yetki = chkYetkili.Checked ? "Yönetici" : "Personel";
            string dTarih = dtpDogumTarihi.Value.ToString("yyyy-MM-dd");
            string iTarih = dtpIseBaslama.Value.ToString("yyyy-MM-dd");
            string maas = txtMaas.Text == "" ? "0" : txtMaas.Text.Replace(",", "."); 

            if (btnKaydet.Text == "Kaydet")
            {
                // INSERT (YENİ KAYIT)
                string sql = "INSERT INTO kullanici " +
                    "(kullaniciAd, sifre, ad, soyad, tcno, tel, gsm, adres, dogumyeri, babaadi, anneadi, unvan, cinsiyet, medenihal, kangrubu, maas, dogumtarihi, isebaslama, yetki) " +
                    "VALUES " +
                    "('" + txtKullaniciAdi.Text + "', '" + txtSifre.Text + "', '" + txtAd.Text + "', '" + txtSoyad.Text + "', " +
                    "'" + txtTcNo.Text + "', '" + txtTel.Text + "', '" + txtGsm.Text + "', '" + txtAdres.Text + "', '" + txtDogumYeri.Text + "', " +
                    "'" + txtBabaAdi.Text + "', '" + txtAnneAdi.Text + "', '" + cmbUnvan.Text + "', '" + cmbCinsiyet.Text + "', " +
                    "'" + cmbMedeniHal.Text + "', '" + cmbKanGrubu.Text + "', " + maas + ", '" + dTarih + "', '" + iTarih + "', '" + yetki + "')";

                SQLHelper.SQLCalistir(sql);
                MessageBox.Show("Kullanıcı başarıyla kaydedildi.");
            }
            else
            {
                // UPDATE (GÜNCELLEME)
                string id = txtKullaniciKodu.Text;

                string sql = "UPDATE kullanici SET " +
                    "ad='" + txtAd.Text + "', soyad='" + txtSoyad.Text + "', sifre='" + txtSifre.Text + "', " +
                    "tcno='" + txtTcNo.Text + "', tel='" + txtTel.Text + "', gsm='" + txtGsm.Text + "', " +
                    "adres='" + txtAdres.Text + "', dogumyeri='" + txtDogumYeri.Text + "', babaadi='" + txtBabaAdi.Text + "', " +
                    "anneadi='" + txtAnneAdi.Text + "', unvan='" + cmbUnvan.Text + "', cinsiyet='" + cmbCinsiyet.Text + "', " +
                    "medenihal='" + cmbMedeniHal.Text + "', kangrubu='" + cmbKanGrubu.Text + "', maas=" + maas + ", " +
                    "dogumtarihi='" + dTarih + "', isebaslama='" + iTarih + "', yetki='" + yetki + "' " +
                    "WHERE kullaniciID=" + id;

                SQLHelper.SQLCalistir(sql);
                MessageBox.Show("Kullanıcı bilgileri güncellendi.");
            }
            Temizle();
        }

        // --- BUTON: SİL ---
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (txtKullaniciKodu.Text == "") return;

            DialogResult cevap = MessageBox.Show("Bu kullanıcıyı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap == DialogResult.Yes)
            {
                string sql = "DELETE FROM kullanici WHERE kullaniciID=" + txtKullaniciKodu.Text;
                SQLHelper.SQLCalistir(sql);
                MessageBox.Show("Kullanıcı silindi.");
                Temizle();
            }
        }
    }
}