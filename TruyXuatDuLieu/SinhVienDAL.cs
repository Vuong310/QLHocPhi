using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Data;
using MySql.Data.MySqlClient;
using DoiTuong;

namespace TruyXuatDuLieu
{
    public class SinhVienDAL
    {
        // 1. Lấy toàn bộ danh sách sinh viên
        public DataTable GetListSinhVien()
        {
            string query = @"
                SELECT 
                    sv.MaSinhVien, 
                    sv.HoTen, 
                    sv.NgaySinh, 
                    sv.GioiTinh,
                    sv.Email, 
                    sv.SoDienThoai, 
                    sv.MaLop, 
                    lh.TenLop,
                    sv.MaMienGiam,
                    mg.TyLeGiam AS TyLeMienGiam
                FROM SINH_VIEN sv
                LEFT JOIN LOP_HOC lh ON sv.MaLop = lh.MaLop
                LEFT JOIN MIEN_GIAM mg ON sv.MaMienGiam = mg.MaMienGiam";

            return DatabaseHelper.ExecuteQuery(query);
        }

        // 2. Lấy thông tin chi tiết 1 sinh viên theo Mã Sinh Viên
        public SinhVien GetSinhVienByMa(string maSV)
        {
            string query = "SELECT * FROM SINH_VIEN WHERE MaSinhVien = @MaSinhVien";
            MySqlParameter[] parameters = new MySqlParameter[]
            {
        new MySqlParameter("@MaSinhVien", maSV)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new SinhVien
                {
                    MaSinhVien = row["MaSinhVien"].ToString(),
                    HoTen = row["HoTen"].ToString(),
                    NgaySinh = Convert.ToDateTime(row["NgaySinh"]),
                    GioiTinh = row["GioiTinh"].ToString(),
                    Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : "",
                    SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : "",
                    MaLop = row["MaLop"] != DBNull.Value ? row["MaLop"].ToString() : "",
                    MaMienGiam = row["MaMienGiam"] != DBNull.Value ? row["MaMienGiam"].ToString() : null,
                    MaTaiKhoan = row["MaTaiKhoan"] != DBNull.Value ? Convert.ToInt32(row["MaTaiKhoan"]) : (int?)null
                };
            }
            return null; 
        }

        // 3. Thêm mới hồ sơ sinh viên
        public bool InsertSinhVien(SinhVien sv)
        {
            string query = @"
                INSERT INTO SINH_VIEN (MaSinhVien, HoTen, NgaySinh, GioiTinh, Email, SoDienThoai, MaLop, MaMienGiam, MaTaiKhoan)
                VALUES (@MaSinhVien, @HoTen, @NgaySinh, @GioiTinh, @Email, @SoDienThoai, @MaLop, @MaMienGiam, @MaTaiKhoan)";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@MaSinhVien", (object)sv.MaSinhVien ?? DBNull.Value),
                new MySqlParameter("@HoTen", (object)sv.HoTen ?? DBNull.Value),
                new MySqlParameter("@NgaySinh", sv.NgaySinh),
                new MySqlParameter("@GioiTinh", (object)sv.GioiTinh ?? DBNull.Value),
                new MySqlParameter("@Email", (object)sv.Email ?? DBNull.Value),
                new MySqlParameter("@SoDienThoai", (object)sv.SoDienThoai ?? DBNull.Value),
                new MySqlParameter("@MaLop", (object)sv.MaLop ?? DBNull.Value),
                new MySqlParameter("@MaMienGiam", (object)sv.MaMienGiam ?? DBNull.Value),
                new MySqlParameter("@MaTaiKhoan", (object)sv.MaTaiKhoan ?? DBNull.Value)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        // 4. Cập nhật thông tin sinh viên
        public bool UpdateSinhVien(SinhVien sv)
        {
            string query = @"
                UPDATE SINH_VIEN
                SET HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    GioiTinh = @GioiTinh,
                    Email = @Email,
                    SoDienThoai = @SoDienThoai,
                    MaLop = @MaLop,
                    MaMienGiam = @MaMienGiam
                WHERE MaSinhVien = @MaSinhVien";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@MaSinhVien", (object)sv.MaSinhVien ?? DBNull.Value),
                new MySqlParameter("@HoTen", (object)sv.HoTen ?? DBNull.Value),
                new MySqlParameter("@NgaySinh", sv.NgaySinh),
                new MySqlParameter("@GioiTinh", (object)sv.GioiTinh ?? DBNull.Value),
                new MySqlParameter("@Email", (object)sv.Email ?? DBNull.Value),
                new MySqlParameter("@SoDienThoai", (object)sv.SoDienThoai ?? DBNull.Value),
                new MySqlParameter("@MaLop", (object)sv.MaLop ?? DBNull.Value),
                new MySqlParameter("@MaMienGiam", (object)sv.MaMienGiam ?? DBNull.Value)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        // 5. Xóa sinh viên theo Mã Sinh Viên
        public bool DeleteSinhVien(string maSV)
        {
            string query = "DELETE FROM SINH_VIEN WHERE MaSinhVien = @MaSinhVien";
            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@MaSinhVien", maSV)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        // 6. Tìm kiếm sinh viên theo Mã SV, Họ Tên hoặc Mã Lớp
        public DataTable SearchSinhVien(string keyword)
        {
            string query = @"
                SELECT 
                    sv.MaSinhVien,
                    sv.HoTen,
                    sv.NgaySinh,
                    sv.GioiTinh,
                    sv.Email,
                    sv.SoDienThoai,
                    sv.MaLop,
                    lh.TenLop,
                    sv.MaMienGiam,
                    mg.TenDoiTuong AS TenMienGiam
                FROM SINH_VIEN sv
                LEFT JOIN LOP_HOC lh ON sv.MaLop = lh.MaLop
                LEFT JOIN MIEN_GIAM mg ON sv.MaMienGiam = mg.MaMienGiam
                WHERE sv.MaSinhVien LIKE @Keyword 
                   OR sv.HoTen LIKE @Keyword 
                   OR sv.MaLop LIKE @Keyword";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@Keyword", "%" + (keyword ?? "") + "%")
            };

            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        // 7. Phân lớp / Đổi lớp cho sinh viên
        public bool PhanLop(string maSV, string maLopMoi)
        {
            string query = "UPDATE SINH_VIEN SET MaLop = @MaLopMoi WHERE MaSinhVien = @MaSinhVien";
            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@MaSinhVien", maSV),
                new MySqlParameter("@MaLopMoi", maLopMoi)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        // Miễn giảm
        public DataTable GetListMienGiam()
        {
            string query = "SELECT * FROM MIEN_GIAM"; // Kiểm tra tên bảng trong CSDL MySQL của bạn
            return DatabaseHelper.ExecuteQuery(query);
        }

        //thêm tài khoản mới cho sinh viên thêm mới 
        public bool InsertSinhVien(SinhVien sv, out string errorMsg)
        {
            errorMsg = "";
            try
            {
                // Bước 1: Thêm tài khoản mới vào bảng TAI_KHOAN để sinh viên có thể đăng nhập
                string sqlAccount = @"
            INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, Quyen) 
            VALUES (@TenDangNhap, @MatKhau, @Quyen)";

                MySqlParameter[] pAccount = new MySqlParameter[]
                {
            new MySqlParameter("@TenDangNhap", sv.MaSinhVien),
            new MySqlParameter("@MatKhau", "123456"), // Mật khẩu mặc định
            new MySqlParameter("@Quyen", "SinhVien")
                };

                DatabaseHelper.ExecuteNonQuery(sqlAccount, pAccount);

                // Bước 2: Thêm thông tin Sinh viên vào bảng SINH_VIEN
                string sqlSV = @"
            INSERT INTO SINH_VIEN (MaSinhVien, HoTen, NgaySinh, GioiTinh, Email, SoDienThoai, MaLop, MaMienGiam, MaTaiKhoan)
            VALUES (@MaSinhVien, @HoTen, @NgaySinh, @GioiTinh, @Email, @SoDienThoai, @MaLop, @MaMienGiam, @MaTaiKhoan)";

                MySqlParameter[] pSV = new MySqlParameter[]
                {
            new MySqlParameter("@MaSinhVien", sv.MaSinhVien),
            new MySqlParameter("@HoTen", sv.HoTen),
            new MySqlParameter("@NgaySinh", sv.NgaySinh),
            new MySqlParameter("@GioiTinh", sv.GioiTinh),
            new MySqlParameter("@Email", sv.Email),
            new MySqlParameter("@SoDienThoai", sv.SoDienThoai),
            new MySqlParameter("@MaLop", (object)sv.MaLop ?? DBNull.Value),
            new MySqlParameter("@MaMienGiam", (object)sv.MaMienGiam ?? DBNull.Value),
            new MySqlParameter("@MaTaiKhoan", sv.MaSinhVien)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(sqlSV, pSV);
                return rows > 0;
            }
            catch (Exception ex)
            {
                errorMsg = "Lỗi thêm sinh viên: " + ex.Message;
                return false;
            }
        }
    }
}
