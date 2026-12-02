using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using DoiTuong;

namespace TruyXuatDuLieu
{
    public class LopHocDAL
    {
        // 1. Lấy toàn bộ danh sách lớp học
        public DataTable GetListLopHoc()
        {
            string query = "SELECT MaLop, TenLop, NienKhoa, Khoa FROM LOP_HOC";
            return DatabaseHelper.ExecuteQuery(query);
        }
         
        // 2. Lấy thông tin 1 lớp học theo Mã Lớp 
        public LopHoc GetLopHocByMa(string maLop)
        {
            string query = "SELECT * FROM LOP_HOC WHERE MaLop = @MaLop";
            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@MaLop", maLop)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new LopHoc
                {
                    MaLop = row["MaLop"].ToString(),
                    TenLop = row["TenLop"] != DBNull.Value ? row["TenLop"].ToString() : "",
                    NienKhoa = row["NienKhoa"] != DBNull.Value ? row["NienKhoa"].ToString() : "",
                    Khoa = row["Khoa"] != DBNull.Value ? row["Khoa"].ToString() : ""
                };
            }
            return null;
        }

        // 3. Thêm mới lớp học
        public bool InsertLopHoc(LopHoc lh)
        {
            string query = @"
                INSERT INTO LOP_HOC (MaLop, TenLop, NienKhoa, Khoa)
                VALUES (@MaLop, @TenLop, @NienKhoa, @Khoa)";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@MaLop", (object)lh.MaLop ?? DBNull.Value),
                new MySqlParameter("@TenLop", (object)lh.TenLop ?? DBNull.Value),
                new MySqlParameter("@NienKhoa", (object)lh.NienKhoa ?? DBNull.Value),
                new MySqlParameter("@Khoa", (object)lh.Khoa ?? DBNull.Value)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        // 4. Cập nhật thông tin lớp học
        public bool UpdateLopHoc(LopHoc lh)
        {
            string query = @"
                UPDATE LOP_HOC
                SET TenLop = @TenLop,
                    NienKhoa = @NienKhoa,
                    Khoa = @Khoa
                WHERE MaLop = @MaLop";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@MaLop", (object)lh.MaLop ?? DBNull.Value),
                new MySqlParameter("@TenLop", (object)lh.TenLop ?? DBNull.Value),
                new MySqlParameter("@NienKhoa", (object)lh.NienKhoa ?? DBNull.Value),
                new MySqlParameter("@Khoa", (object)lh.Khoa ?? DBNull.Value)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        } 

        // 5. Xóa lớp học theo Mã Lớp
        public bool DeleteLopHoc(string maLop)
        {
            string query = "DELETE FROM LOP_HOC WHERE MaLop = @MaLop";
            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@MaLop", maLop)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
