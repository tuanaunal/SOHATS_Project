using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SOHATS
{
    class SQLHelper
    {
        // SENİN BAĞLANTI ADRESİN (Burası aynı kaldı)
        private static string connectionString = @"Data Source=DESKTOP-5B7TSKU\MSSQLSERVER02;Initial Catalog=SOHATS;Integrated Security=True";

        public static SqlConnection Baglanti;

        public static void BaglantiAc()
        {
            if (Baglanti == null)
            {
                Baglanti = new SqlConnection(connectionString);
            }
            if (Baglanti.State == ConnectionState.Closed)
            {
                try
                {
                    Baglanti.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanına bağlanılamadı!\n" + ex.Message);
                }
            }
        }

        public static void BaglantiKapat()
        {
            if (Baglanti != null && Baglanti.State == ConnectionState.Open)
            {
                Baglanti.Close();
            }
        }

        // --- İŞTE EKLENEN YENİ PARÇA BU ---
        // Bu metot sayesinde INSERT, UPDATE, DELETE gibi düz SQL sorgularını çalıştırabileceksin.
        public static int SQLCalistir(string sorgu)
        {
            int etkilenen = 0;
            try
            {
                BaglantiAc();
                SqlCommand komut = new SqlCommand(sorgu, Baglanti);
                etkilenen = komut.ExecuteNonQuery(); // Sorguyu çalıştırır
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem Hatası:\n" + ex.Message);
            }
            finally
            {
                BaglantiKapat();
            }
            return etkilenen;
        }
        // ----------------------------------

        public static int ProsedurCalistir(string prosedurAdi, SqlParameter[] parametreler)
        {
            int etkilenen = 0;
            try
            {
                BaglantiAc();
                SqlCommand komut = new SqlCommand();
                komut.Connection = Baglanti;
                komut.CommandText = prosedurAdi;
                komut.CommandType = CommandType.StoredProcedure;

                if (parametreler != null)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                etkilenen = komut.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem Hatası:\n" + ex.Message);
            }
            finally
            {
                BaglantiKapat();
            }
            return etkilenen;
        }

        public static DataTable VeriGetir(string sorgu)
        {
            DataTable dt = new DataTable();
            try
            {
                BaglantiAc();
                SqlDataAdapter da = new SqlDataAdapter(sorgu, Baglanti);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri Çekme Hatası:\n" + ex.Message);
            }
            finally
            {
                BaglantiKapat();
            }
            return dt;
        }
    }
}