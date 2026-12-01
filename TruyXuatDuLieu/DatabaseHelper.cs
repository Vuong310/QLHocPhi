using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace TruyXuatDuLieu
{
    public class DatabaseHelper
    {
        private static readonly string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connStr);
        }

        // Dùng cho câu lệnh SELECT trả về bảng dữ liệu (đổ lên DataGridView / ComboBox)
        public static DataTable ExecuteQuery(string query, params MySqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Dùng cho INSERT, UPDATE, DELETE (trả về số dòng bị tác động)
        public static int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Dùng để lấy 1 giá trị đơn lẻ (VD: COUNT(*), SUM(SoTienThu))
        public static object ExecuteScalar(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}