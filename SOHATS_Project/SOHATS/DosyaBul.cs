using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SOHATS
{
    public partial class DosyaBul : Form
    {
        // Seçilen dosyayı ana forma taşımak için değişken
        public string SecilenDosyaNo = "";

        public DosyaBul()
        {
            InitializeComponent();
        }

        private void DosyaBul_Load(object sender, EventArgs e)
        {
            // 1. Arama kriteri kutusu boşsa ilkini seç
            if (cmbKriter.Items.Count > 0)
                cmbKriter.SelectedIndex = 0;

            // 2. Sayfa açılınca tüm hastaları listele
            Listele("SELECT * FROM hasta");
        }

        // --- LİSTELEME FONKSİYONU ---
        void Listele(string sql)
        {
            DataTable dt = SQLHelper.VeriGetir(sql);
            dataGridView1.DataSource = dt;
        }

        // --- ARAMA YAPMA MANTIĞI ---
        void AramaYap()
        {
            string kriter = cmbKriter.Text;
            string aranan = txtAranan.Text; 

            string sql = "SELECT * FROM hasta WHERE ";

            if (kriter == "Hasta Adı Soyadı")
            {
                sql += "ad LIKE '%" + aranan + "%' OR soyad LIKE '%" + aranan + "%'";
            }
            else if (kriter == "Kimlik No")
            {
                sql += "tcno LIKE '%" + aranan + "%'";
            }
            else if (kriter == "Kurum Sicil No")
            {
                sql += "kurumsicilno LIKE '%" + aranan + "%'";
            }
            else if (kriter == "Dosya No")
            {
                sql += "dosyaNo LIKE '%" + aranan + "%'";
            }
            else
            {
                sql = "SELECT * FROM hasta";
            }

            Listele(sql);
        }

        // --- BUTON: BUL ---
        private void btnBul_Click(object sender, EventArgs e)
        {
            AramaYap();
        }

        // --- CANLI ARAMA (Yazı yazdıkça) ---
        private void txtAranan_TextChanged(object sender, EventArgs e)
        {
            AramaYap();
        }

        // --- ÇİFT TIKLAYINCA SEÇME ---
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Başlığa tıklanmadıysa
            {
                // Seçilen satırdaki dosya numarasını al
                SecilenDosyaNo = dataGridView1.Rows[e.RowIndex].Cells["dosyaNo"].Value.ToString();

                // Pencereyi kapat (Ana form bu değişkeni okuyacak)
                this.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}