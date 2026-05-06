using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SOHATS
{
    public partial class HastaBilgileri : Form
    {
        // Dışarıdan dosya no gelirse bu değişkene alacağız
        public string GelenDosyaNo = "";

        public HastaBilgileri()
        {
            InitializeComponent();
        }

        private void HastaBilgileri_Load(object sender, EventArgs e)
        {
            // Eğer form açıldığında dosya numarası doluysa, veritabanından bilgileri çek
            if (GelenDosyaNo != "")
            {
                BilgileriGetir(GelenDosyaNo);
                txtDosyaNo.Text = GelenDosyaNo; 
                btnKaydet.Text = "Güncelle";    
            }
        }

        void BilgileriGetir(string dosyaNo)
        {
            string sorgu = "SELECT * FROM hasta WHERE dosyaNo=" + dosyaNo;
            DataTable dt = SQLHelper.VeriGetir(sorgu);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                txtTcKimlik.Text = row["tcno"].ToString();
                txtAd.Text = row["ad"].ToString();
                txtSoyad.Text = row["soyad"].ToString();
                txtDogumYeri.Text = row["dogumyeri"].ToString();
                txtBabaAdi.Text = row["babaadi"].ToString();
                txtAnneAdi.Text = row["anneadi"].ToString();
                txtAdres.Text = row["adres"].ToString();
                txtTel.Text = row["tel"].ToString();
                txtYakinTel.Text = row["yakintel"].ToString();
                txtKurumSicilNo.Text = row["kurumsicilno"].ToString();
                txtKurumAdi.Text = row["kurumadi"].ToString();

                // Tarih ve Combo Hata Vermesin Diye Kontrol Ediyoruz
                if (row["dogumtarihi"] != DBNull.Value)
                    dtpDogumTarihi.Value = Convert.ToDateTime(row["dogumtarihi"]);

                cmbCinsiyet.Text = row["cinsiyet"].ToString();
                cmbMedeniHal.Text = row["medenihal"].ToString();
                cmbKanGrubu.Text = row["kangrubu"].ToString();
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // SQL Tarih Formatı (Yıl-Ay-Gün)
            string tarih = dtpDogumTarihi.Value.ToString("yyyy-MM-dd");

            if (txtDosyaNo.Text == "")
            {
                // --- INSERT (YENİ KAYIT) ---
                string sql = "INSERT INTO hasta (tcno, ad, soyad, dogumyeri, babaadi, anneadi, dogumtarihi, cinsiyet, medenihal, kangrubu, adres, tel, yakintel, kurumsicilno, kurumadi) " +
                             "VALUES ('" + txtTcKimlik.Text + "', '" + txtAd.Text + "', '" + txtSoyad.Text + "', '" + txtDogumYeri.Text + "', '" +
                             txtBabaAdi.Text + "', '" + txtAnneAdi.Text + "', '" + tarih + "', '" + cmbCinsiyet.Text + "', '" +
                             cmbMedeniHal.Text + "', '" + cmbKanGrubu.Text + "', '" + txtAdres.Text + "', '" + txtTel.Text + "', '" +
                             txtYakinTel.Text + "', '" + txtKurumSicilNo.Text + "', '" + txtKurumAdi.Text + "')";

                SQLHelper.SQLCalistir(sql);
                MessageBox.Show("Yeni hasta kaydedildi.");

                // Son eklenen hastanın dosya nosunu bulup kutuya yazalım
                DataTable dt = SQLHelper.VeriGetir("SELECT TOP 1 dosyaNo FROM hasta ORDER BY dosyaNo DESC");
                if (dt.Rows.Count > 0)
                    txtDosyaNo.Text = dt.Rows[0][0].ToString();
            }
            else
            {
                // --- UPDATE (GÜNCELLEME) ---
                string sql = "UPDATE hasta SET " +
                             "tcno='" + txtTcKimlik.Text + "', ad='" + txtAd.Text + "', soyad='" + txtSoyad.Text + "', " +
                             "dogumyeri='" + txtDogumYeri.Text + "', babaadi='" + txtBabaAdi.Text + "', anneadi='" + txtAnneAdi.Text + "', " +
                             "dogumtarihi='" + tarih + "', cinsiyet='" + cmbCinsiyet.Text + "', medenihal='" + cmbMedeniHal.Text + "', " +
                             "kangrubu='" + cmbKanGrubu.Text + "', adres='" + txtAdres.Text + "', tel='" + txtTel.Text + "', " +
                             "yakintel='" + txtYakinTel.Text + "', kurumsicilno='" + txtKurumSicilNo.Text + "', kurumadi='" + txtKurumAdi.Text + "' " +
                             "WHERE dosyaNo=" + txtDosyaNo.Text;

                SQLHelper.SQLCalistir(sql);
                MessageBox.Show("Hasta bilgileri güncellendi.");
            }
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            // Formdaki kutuları temizle
            foreach (Control item in this.Controls)
            {
                if (item is TextBox) item.Text = "";
                if (item is ComboBox) ((ComboBox)item).SelectedIndex = -1;
            }
            dtpDogumTarihi.Value = DateTime.Now;
            btnKaydet.Text = "Kaydet";
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}