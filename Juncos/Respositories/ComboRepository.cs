using Juncos.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Controllers
{
    public class ComboRepository
    {
        public DataTable GetIvaCombo()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT IvaID, Name FROM IVA ORDER BY Name";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt); 
                    }
                }
            }
            return dt;
        }

        public DataTable GetSuppliersCombo()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT SupplierID, SupplierName FROM SUPPLIERS ORDER BY SupplierName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}
