using System;
using System.Windows.Forms;

namespace SOHATS
{
    public partial class Form1 : Form
    {
        public static string GirisYapanYetki = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.IsMdiContainer = true;

            Login frmLogin = new Login();

            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                this.Text = "SOHATS - Hoşgeldiniz: " + GirisYapanYetki;

                // --- YETKİ KONTROLÜ (GÜNCELLEME) ---

                if (menuReferanslar != null)
                {
                    menuReferanslar.Visible = true;
                }
            }
            else
            {
                Application.Exit();
            }
        }

        // --- 1. REFERANSLAR MENÜSÜ ---

        private void poliklinikTanıtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PoliklinikTanitma frm = new PoliklinikTanitma();
            frm.MdiParent = this;
            frm.Show();
        }

        private void kullanıcıTanıtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KullaniciTanitma frm = new KullaniciTanitma();
            frm.MdiParent = this;
            frm.Show();
        }

        private void çıkışYapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // --- 3. RAPORLAR MENÜSÜ ---

        private void menuRaporlar_Click(object sender, EventArgs e)
        {

        }

        // Alttaki alt başlığa ("Rapor Detayları") basınca form açılsın.
        private void raporDetaylarıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Raporlar frm = new Raporlar();
            frm.MdiParent = this;
            frm.Show();
        }

        private void hastaİşlemleriToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            HastaIslemleri frm = new HastaIslemleri();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}