using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogrenci.CRUD
{
    public class Baglanti
    {
        public static SqlConnection GetBaglanti()
        {
            return new SqlConnection("Server=.\\SQLEXPRESS;DataBase=OGRENCI_DB;Trusted_connection=True;");
        }
    }
}
