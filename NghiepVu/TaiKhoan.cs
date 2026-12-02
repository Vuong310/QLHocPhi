#nullable disable
using System;
using System.Data;
using DAL_TaiKhoan = TruyXuatDuLieu.TaiKhoan;
using DTO_TaiKhoan = DoiTuong.TaiKhoan;

namespace NghiepVu
{
    // Lưu thông tin tài khoản đang đăng nhập trong suốt phiên làm việc
    public static class PhienDangNhap
    {
        public static int MaTaiKhoan { get; set; }
        public static string TenDangNhap { get; set; } = string.Empty;
        public static string VaiTro { get; set; } = string.Empty; // Admin, KeToan, SinhVien
        public static string MaSinhVien { get; set; }
        public static string HoTen { get; set; }

        public static bool DaDangNhap => MaTaiKhoan > 0;
        public static bool LaAdmin => string.Equals(VaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
        public static bool LaKeToan => string.Equals(VaiTro, "KeToan", StringComparison.OrdinalIgnoreCase);
        public static bool LaSinhVien => string.Equals(VaiTro, "SinhVien", StringComparison.OrdinalIgnoreCase);

        public static void DangXuat()
        {
            MaTaiKhoan = 0;
            TenDangNhap = string.Empty;
            VaiTro = string.Empty;
            MaSinhVien = null;
            HoTen = null;
        }
    }

    public class TaiKhoanBLL
    {
        private readonly DAL_TaiKhoan dal = new DAL_TaiKhoan();

        // 1. Xử lý nghiệp vụ đăng nhập
        public bool DangNhap(string tenDangNhap, string matKhau, out string thongBao)
        {
            thongBao = "";
            tenDangNhap = (tenDangNhap ?? "").Trim();
            matKhau = matKhau ?? "";

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!";
                return false;
            }

            DataTable dt = dal.DangNhap(tenDangNhap, matKhau);
            if (dt.Rows.Count == 0)
            {
                thongBao = "Tên đăng nhập hoặc mật khẩu không chính xác!";
                return false;
            }

            DataRow row = dt.Rows[0];
            int trangThai = Convert.ToInt32(row["TrangThai"]);
            if (trangThai == 0)
            {
                thongBao = "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên!";
                return false;
            }

            // Lưu vào phiên đăng nhập
            PhienDangNhap.MaTaiKhoan = Convert.ToInt32(row["MaTaiKhoan"]);
            PhienDangNhap.TenDangNhap = row["TenDangNhap"].ToString() ?? string.Empty;
            PhienDangNhap.VaiTro = row["VaiTro"].ToString() ?? string.Empty;
            PhienDangNhap.MaSinhVien = row["MaSinhVien"] == DBNull.Value ? null : row["MaSinhVien"].ToString();
            PhienDangNhap.HoTen = row["HoTen"] == DBNull.Value ? null : row["HoTen"].ToString();

            thongBao = "Đăng nhập thành công!";
            return true;
        }

        // 2. Lấy danh sách tài khoản (hỗ trợ tìm kiếm + lọc theo vai trò)
        public DataTable LayDanhSachTaiKhoan(string tuKhoa = "", string vaiTro = "")
        {
            return dal.LayDanhSachTaiKhoan((tuKhoa ?? "").Trim(), vaiTro ?? "");
        }

        // 3. Thêm tài khoản mới
        public bool ThemTaiKhoan(DTO_TaiKhoan tk, out string thongBao)
        {
            thongBao = "";
            if (tk == null)
            {
                thongBao = "Dữ liệu tài khoản không hợp lệ!";
                return false;
            }

            tk.TenDangNhap = (tk.TenDangNhap ?? "").Trim();

            if (string.IsNullOrEmpty(tk.TenDangNhap))
            {
                thongBao = "Tên đăng nhập không được để trống!";
                return false;
            }
            if (string.IsNullOrEmpty(tk.MatKhau) || tk.MatKhau.Length < 4)
            {
                thongBao = "Mật khẩu không được để trống và phải từ 4 ký tự trở lên!";
                return false;
            }
            if (string.IsNullOrEmpty(tk.VaiTro))
            {
                thongBao = "Vui lòng chọn vai trò cho tài khoản!";
                return false;
            }

            // Kiểm tra trùng tên đăng nhập trên danh sách hiện có
            DataTable dt = dal.LayDanhSachTaiKhoan(tk.TenDangNhap, "");
            foreach (DataRow r in dt.Rows)
            {
                if (string.Equals(r["TenDangNhap"].ToString(), tk.TenDangNhap, StringComparison.OrdinalIgnoreCase))
                {
                    thongBao = "Tên đăng nhập đã tồn tại trong hệ thống!";
                    return false;
                }
            }

            try
            {
                bool kq = dal.ThemTaiKhoan(tk);
                thongBao = kq ? "Thêm tài khoản thành công!" : "Thêm tài khoản thất bại!";
                return kq;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi khi thêm tài khoản: " + ex.Message;
                return false;
            }
        }

        // 4. Cập nhật thông tin tài khoản
        public bool CapNhatTaiKhoan(DTO_TaiKhoan tk, bool doiMatKhau, out string thongBao)
        {
            thongBao = "";
            if (tk == null || tk.MaTaiKhoan <= 0)
            {
                thongBao = "Vui lòng chọn tài khoản cần sửa!";
                return false;
            }

            tk.TenDangNhap = (tk.TenDangNhap ?? "").Trim();

            if (string.IsNullOrEmpty(tk.TenDangNhap))
            {
                thongBao = "Tên đăng nhập không được để trống!";
                return false;
            }
            if (doiMatKhau && (string.IsNullOrEmpty(tk.MatKhau) || tk.MatKhau.Length < 4))
            {
                thongBao = "Mật khẩu mới phải từ 4 ký tự trở lên!";
                return false;
            }

            // Hỗ trợ cả trường hợp DTO_TaiKhoan.TrangThai là int hoặc bool
            bool biKhoa = Convert.ToInt32(tk.TrangThai) == 0;
            if (tk.MaTaiKhoan == PhienDangNhap.MaTaiKhoan && biKhoa)
            {
                thongBao = "Không thể tự khóa tài khoản đang đăng nhập!";
                return false;
            }

            // Kiểm tra trùng tên đăng nhập với tài khoản khác
            DataTable dt = dal.LayDanhSachTaiKhoan(tk.TenDangNhap, "");
            foreach (DataRow r in dt.Rows)
            {
                int maTK = Convert.ToInt32(r["MaTaiKhoan"]);
                if (maTK != tk.MaTaiKhoan &&
                    string.Equals(r["TenDangNhap"].ToString(), tk.TenDangNhap, StringComparison.OrdinalIgnoreCase))
                {
                    thongBao = "Tên đăng nhập này đã thuộc về tài khoản khác!";
                    return false;
                }
            }

            try
            {
                bool kq = dal.CapNhatTaiKhoan(tk, doiMatKhau);
                thongBao = kq ? "Cập nhật tài khoản thành công!" : "Cập nhật tài khoản thất bại!";
                return kq;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi khi cập nhật tài khoản: " + ex.Message;
                return false;
            }
        }

        // 5. Xóa tài khoản
        public bool XoaTaiKhoan(int maTaiKhoan, out string thongBao)
        {
            thongBao = "";
            if (maTaiKhoan <= 0)
            {
                thongBao = "Vui lòng chọn tài khoản cần xóa!";
                return false;
            }
            if (maTaiKhoan == PhienDangNhap.MaTaiKhoan)
            {
                thongBao = "Không thể xóa tài khoản đang đăng nhập!";
                return false;
            }

            try
            {
                bool kq = dal.XoaTaiKhoan(maTaiKhoan);
                thongBao = kq ? "Xóa tài khoản thành công!" : "Xóa tài khoản thất bại!";
                return kq;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi khi xóa tài khoản: " + ex.Message;
                return false;
            }
        }
    }
}