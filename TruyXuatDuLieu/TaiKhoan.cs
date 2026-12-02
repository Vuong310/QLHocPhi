using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using DTO_TaiKhoan = DoiTuong.TaiKhoan;

namespace TruyXuatDuLieu
{
    public class TaiKhoan
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        // 1. Kiểm tra đăng nhập & lấy thông tin tài khoản (kèm thông tin sinh viên nếu có)
        public DataTable DangNhap(string tenDangNhap, string matKhau)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = @"
                    SELECT tk.MaTaiKhoan, tk.TenDangNhap, tk.VaiTro, tk.TrangThai,
                           sv.MaSinhVien, sv.HoTen
                    FROM TAI_KHOAN tk
                    LEFT JOIN SINH_VIEN sv ON tk.MaTaiKhoan = sv.MaTaiKhoan
                    WHERE tk.TenDangNhap = @TenDangNhap
                      AND tk.MatKhau = @MatKhau
                    LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap ?? "");
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau ?? "");
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // 2. Lấy danh sách tài khoản theo từ khóa và vai trò
        public DataTable LayDanhSachTaiKhoan(string tuKhoa = "", string vaiTro = "")
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = @"
                    SELECT tk.MaTaiKhoan, tk.TenDangNhap, tk.VaiTro, tk.TrangThai,
                           CASE WHEN tk.TrangThai = 1 THEN 'Hoạt động' ELSE 'Bị khóa' END AS TrangThaiText,
                           sv.MaSinhVien, sv.HoTen
                    FROM TAI_KHOAN tk
                    LEFT JOIN SINH_VIEN sv ON tk.MaTaiKhoan = sv.MaTaiKhoan
                    WHERE (@tuKhoa = '' OR tk.TenDangNhap LIKE CONCAT('%', @tuKhoa, '%')
                           OR IFNULL(sv.HoTen, '') LIKE CONCAT('%', @tuKhoa, '%')
                           OR IFNULL(sv.MaSinhVien, '') LIKE CONCAT('%', @tuKhoa, '%'))
                      AND (@vaiTro = '' OR @vaiTro = 'Tất cả' OR tk.VaiTro = @vaiTro)
                    ORDER BY tk.MaTaiKhoan ASC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tuKhoa", tuKhoa ?? "");
                    cmd.Parameters.AddWithValue("@vaiTro", vaiTro ?? "");
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // 3. Thêm tài khoản mới
        public bool ThemTaiKhoan(DTO_TaiKhoan tk)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlInsert = @"
                            INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, VaiTro, TrangThai)
                            VALUES (@TenDangNhap, @MatKhau, @VaiTro, @TrangThai)";

                        using (MySqlCommand cmdInsert = new MySqlCommand(sqlInsert, conn, trans))
                        {
                            cmdInsert.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
                            cmdInsert.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
                            cmdInsert.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
                            cmdInsert.Parameters.AddWithValue("@TrangThai", tk.TrangThai);
                            cmdInsert.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // 4. Cập nhật tài khoản (có thể đổi hoặc giữ nguyên mật khẩu)
        public bool CapNhatTaiKhoan(DTO_TaiKhoan tk, bool doiMatKhau = false)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlUpdate = doiMatKhau
                            ? @"UPDATE TAI_KHOAN
                                SET TenDangNhap = @TenDangNhap,
                                    MatKhau = @MatKhau,
                                    VaiTro = @VaiTro,
                                    TrangThai = @TrangThai
                                WHERE MaTaiKhoan = @MaTaiKhoan"
                            : @"UPDATE TAI_KHOAN
                                SET TenDangNhap = @TenDangNhap,
                                    VaiTro = @VaiTro,
                                    TrangThai = @TrangThai
                                WHERE MaTaiKhoan = @MaTaiKhoan";

                        using (MySqlCommand cmdUpdate = new MySqlCommand(sqlUpdate, conn, trans))
                        {
                            cmdUpdate.Parameters.AddWithValue("@MaTaiKhoan", tk.MaTaiKhoan);
                            cmdUpdate.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
                            cmdUpdate.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
                            cmdUpdate.Parameters.AddWithValue("@TrangThai", tk.TrangThai);
                            if (doiMatKhau)
                            {
                                cmdUpdate.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
                            }
                            cmdUpdate.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // 5. Xóa tài khoản theo MaTaiKhoan
        public bool XoaTaiKhoan(int maTaiKhoan)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlDelete = "DELETE FROM TAI_KHOAN WHERE MaTaiKhoan = @MaTaiKhoan";

                        using (MySqlCommand cmdDelete = new MySqlCommand(sqlDelete, conn, trans))
                        {
                            cmdDelete.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                            int rows = cmdDelete.ExecuteNonQuery();
                            trans.Commit();
                            return rows > 0;
                        }
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // 6. Đổi mật khẩu tài khoản
        public bool DoiMatKhau(int maTaiKhoan, string matKhauCu, string matKhauMoi)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = @"
                    UPDATE TAI_KHOAN
                    SET MatKhau = @MatKhauMoi
                    WHERE MaTaiKhoan = @MaTaiKhoan
                      AND MatKhau = @MatKhauCu";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmd.Parameters.AddWithValue("@MatKhauCu", matKhauCu);
                    cmd.Parameters.AddWithValue("@MatKhauMoi", matKhauMoi);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}