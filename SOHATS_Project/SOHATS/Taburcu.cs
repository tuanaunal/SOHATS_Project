using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SOHATS
{
    public partial class Taburcu : Form
    {
        // Ana sayfadan gelen bilgileri tutacak değişkenler
        public string GelenDosyaNo = "";
        public string GelenSevkTarihi = "";
        public string GelenTutar = "";

        public Taburcu()
        {
            InitializeComponent();
        }

        private void Taburcu_Load(object sender, EventArgs e)
        {
            // Form açılınca bilgileri kutulara yerleştir
            txtDosyaNo.Text = GelenDosyaNo;
            txtToplamTutar.Text = GelenTutar;

            if (GelenSevkTarihi != "")
            {
                dtpSevkTarihi.Value = Convert.ToDateTime(GelenSevkTarihi);
            }

            // Çıkış tarihi otomatik bugün olsun
            dtpCikisTarihi.Value = DateTime.Now;

            // Ödeme şekli varsayılan 'Nakit' olsun
            if (cmbOdemeSekli.Items.Count > 0)
                cmbOdemeSekli.SelectedIndex = 0;
        }

        private void btnVazgec_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbOdemeSekli.Text == "")
            {
                MessageBox.Show("Lütfen ödeme şekli seçiniz.");
                return;
            }

            try
            {
                string cikis = dtpCikisTarihi.Value.ToString("yyyy-MM-dd");
                string sevkTar = dtpSevkTarihi.Value.ToString("yyyy-MM-dd");

                // Veritabanını Güncelleme (UPDATE)

                string sql = "UPDATE sevk SET " +
                             "taburcu=1, " +
                             "cikisTarihi='" + cikis + "', " +
                             "odemeSekli='" + cmbOdemeSekli.Text + "' " +
                             "WHERE dosyaNo=" + txtDosyaNo.Text + " AND sevkTarihi='" + sevkTar + "'";

                SQLHelper.SQLCalistir(sql);

                MessageBox.Show("Hasta taburcu edildi ve ödeme alındı.");
                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}