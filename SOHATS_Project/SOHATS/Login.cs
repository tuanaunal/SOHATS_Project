using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SOHATS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnGiris;
            txtSifre.PasswordChar = '*';
        }

        // --- GİRİŞ BUTONU ---
        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (txtKullaniciAdi.Text.Trim() == "" || txtSifre.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen Kullanıcı Adı ve Şifre giriniz.");
                return;
            }

            try
            {
                string sql = "SELECT * FROM kullanici WHERE kullaniciAd='" + txtKullaniciAdi.Text + "' AND sifre='" + txtSifre.Text + "'";

                DataTable dt = SQLHelper.VeriGetir(sql);

                if (dt.Rows.Count > 0)
                {
                    // Giriş Başarılı!
                    string yetki = dt.Rows[0]["unvan"].ToString();

                    Form1.GirisYapanYetki = yetki;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // --- TEMİZLE BUTONU ---
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKullaniciAdi.Text = "";
            txtSifre.Text = "";
            txtKullaniciAdi.Focus();
        }

        // --- ÇIKIŞ BUTONU ---
        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Login_Load_1(object sender, EventArgs e)
        {

        }
    }
}