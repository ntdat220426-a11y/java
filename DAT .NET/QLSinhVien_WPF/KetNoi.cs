using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QLsinhvien
{
    public static class KetNoi
    {
        public static SqlConnection MoKetNoi()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["QLSinhVien"].ConnectionString);
            try
            {
                conn.Open();
                return conn;
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }

        public static DataTable Doc(string sql)
        {
            using (SqlConnection conn = MoKetNoi())
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int Ghi(string sql, params object[] thamSo)
        {
            using (SqlConnection conn = MoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                for (int i = 0; i < thamSo.Length; i += 2)
                {
                    cmd.Parameters.AddWithValue((string)thamSo[i], thamSo[i + 1]);
                }
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
