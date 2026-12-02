using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace TruyXuatDuLieu
{
    public class TaiKhoanDAL
    {
        public bool DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi, out string errorMsg)
        {
            errorMsg = "";
            try
            {
                // Kiểm tra mật khẩu cũ có đúng không
                string checkSql = "SELECT COUNT(*) FROM TAI_KHOAN WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhauCu";
                MySqlParameter[] pCheck = new MySqlParameter[]
                {
            new MySqlParameter("@TenDangNhap", tenDangNhap),
            new MySqlParameter("@MatKhauCu", matKhauCu)
                };

                object result = DatabaseHelper.ExecuteScalar(checkSql, pCheck);
                if (result == null || Convert.ToInt32(result) == 0)
                {
                    errorMsg = "Mật khẩu cũ không chính xác!";
                    return false;
                }

                // Cập nhật mật khẩu mới
                string updateSql = "UPDATE TAI_KHOAN SET MatKhau = @MatKhauMoi WHERE TenDangNhap = @TenDangNhap";
                MySqlParameter[] pUpdate = new MySqlParameter[]
                {
            new MySqlParameter("@TenDangNhap", tenDangNhap),
            new MySqlParameter("@MatKhauMoi", matKhauMoi)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(updateSql, pUpdate);
                return rows > 0;
            }
            catch (Exception ex)
            {
                errorMsg = "Lỗi khi đổi mật khẩu: " + ex.Message;
                return false;
            }
        }
    }
}
