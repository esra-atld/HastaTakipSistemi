using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; // SQL kütüphanesini ekledik

namespace HastaTakipSistemi
{
    class SQLBaglantisi
    {
        public SqlConnection baglanti()
        {
            // Senin sunucu adresin: localhost\SQLEXPRESS01
            // Veritabanı adın: SOHATS
            // Güvenlik ayarları: Sertifika hatası almamak için TrustServerCertificate=True ekledik.

            SqlConnection baglan = new SqlConnection("Data Source=localhost\\SQLEXPRESS01;Initial Catalog=SOHATS;Integrated Security=True;TrustServerCertificate=True");
            baglan.Open();
            return baglan;
        }
    }
}