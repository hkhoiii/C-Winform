using System.Data;
using System.Data.SqlClient;

namespace PhoneStore
{
    public class DataProvider
    {
        public static string connStr =
    @"Server=.\SQLEXPRESS;
      Database=PhoneStore;
      Trusted_Connection=True;";
    

        public static DataTable Query(string sql)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void Execute(string sql, params SqlParameter[] p)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);

                if (p != null)
                    cmd.Parameters.AddRange(p);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
