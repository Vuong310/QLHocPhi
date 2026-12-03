using System.Data;
using MySql.Data.MySqlClient;

namespace TruyXuatDuLieu
{
    public class TraCuuHocPhi
    {
        // 1. Lấy thông tin sinh viên dựa vào TenDangNhap của tài khoản đang đăng nhập
        public DataTable LayThongTinSinhVien(string tenDangNhap)
        {
            string query = @"
                SELECT sv.MaSinhVien, sv.HoTen, sv.MaLop
                FROM SINH_VIEN sv
                INNER JOIN TAI_KHOAN tk ON sv.MaTaiKhoan = tk.MaTaiKhoan
                WHERE tk.TenDangNhap = @TenDangNhap";

            return DatabaseHelper.ExecuteQuery(query, new MySqlParameter("@TenDangNhap", tenDangNhap));
        }

        // 2. Lấy tổng hợp toàn khóa (Tổng phải đóng, Tổng đã đóng, Tổng còn nợ) - KHÔNG phụ thuộc bộ lọc
        public DataTable LayTongHopToanKhoa(string maSinhVien)
        {
            string query = @"
                SELECT 
                    IFNULL(SUM(hp.ThucPhaiDong), 0) AS TongPhaiDong,
                    IFNULL(SUM(pt.DaDong), 0) AS TongDaDong,
                    IFNULL(SUM(hp.ThucPhaiDong - IFNULL(pt.DaDong, 0)), 0) AS TongConNo
                FROM HOC_PHI hp
                LEFT JOIN (
                    SELECT MaHocPhi, SUM(SoTienThu) AS DaDong
                    FROM PHIEU_THU
                    GROUP BY MaHocPhi
                ) pt ON hp.MaHocPhi = pt.MaHocPhi
                WHERE hp.MaSinhVien = @MaSinhVien";

            return DatabaseHelper.ExecuteQuery(query, new MySqlParameter("@MaSinhVien", maSinhVien));
        }

        // 3. Tra cứu danh sách học phí theo Năm học và Học kỳ (Tính TongTienGoc & TienMienGiam từ SoTinChi * DonGiaTinChi)
        public DataTable LayDanhSachHocPhi(string maSinhVien, string namHoc, string hocKy)
        {
            string query = @"
                SELECT 
                    hp.MaHocPhi,
                    hp.HocKy,
                    hp.NamHoc,
                    (hp.SoTinChi * hp.DonGiaTinChi) AS TongTienGoc,
                    ((hp.SoTinChi * hp.DonGiaTinChi) - hp.ThucPhaiDong) AS TienMienGiam,
                    hp.ThucPhaiDong,
                    IFNULL(pt.DaDong, 0) AS DaDong,
                    (hp.ThucPhaiDong - IFNULL(pt.DaDong, 0)) AS ConNo,
                    CASE 
                        WHEN (hp.ThucPhaiDong - IFNULL(pt.DaDong, 0)) <= 0 THEN 'Đã đóng đủ'
                        WHEN IFNULL(pt.DaDong, 0) > 0 THEN 'Đóng một phần'
                        ELSE 'Chưa đóng'
                    END AS TrangThaiDong
                FROM HOC_PHI hp
                LEFT JOIN (
                    SELECT MaHocPhi, SUM(SoTienThu) AS DaDong
                    FROM PHIEU_THU
                    GROUP BY MaHocPhi
                ) pt ON hp.MaHocPhi = pt.MaHocPhi
                WHERE hp.MaSinhVien = @MaSinhVien
                  AND (@NamHoc = '' OR hp.NamHoc = @NamHoc)
                  AND (@HocKy = '' OR CAST(hp.HocKy AS CHAR) = @HocKy)
                ORDER BY hp.NamHoc DESC, hp.HocKy DESC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@MaSinhVien", maSinhVien),
                new MySqlParameter("@NamHoc", namHoc ?? ""),
                new MySqlParameter("@HocKy", hocKy ?? "")
            };

            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        // 4. Lấy lịch sử phiếu thu của khoản học phí đang chọn (hoặc toàn bộ phiếu thu của SV nếu maHocPhi <= 0)
        public DataTable LayLichSuPhieuThu(string maSinhVien, int maHocPhi)
        {
            string query = @"
                SELECT 
                    pt.MaPhieuThu,
                    hp.NamHoc,
                    hp.HocKy,
                    pt.SoTienThu,
                    pt.NgayThu,
                    pt.HinhThucThanhToan,
                    pt.NguoiThu,
                    pt.GhiChu
                FROM PHIEU_THU pt
                INNER JOIN HOC_PHI hp ON pt.MaHocPhi = hp.MaHocPhi
                WHERE hp.MaSinhVien = @MaSinhVien
                  AND (@MaHocPhi <= 0 OR pt.MaHocPhi = @MaHocPhi)
                ORDER BY pt.NgayThu DESC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@MaSinhVien", maSinhVien),
                new MySqlParameter("@MaHocPhi", maHocPhi)
            };

            return DatabaseHelper.ExecuteQuery(query, parameters);
        }
    }
}