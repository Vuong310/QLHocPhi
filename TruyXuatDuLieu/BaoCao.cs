using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace TruyXuatDuLieu
{
    public class BaoCao
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        // 1. Thống kê danh sách sinh viên chưa đóng / còn nợ học phí
        public DataTable LayDanhSachChuaDong(string namHoc, string hocKy, string maLop)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = @"
                    SELECT sv.MaSinhVien, sv.HoTen, sv.MaLop, hp.HocKy, hp.NamHoc,
                           hp.ThucPhaiDong,
                           IFNULL(SUM(pt.SoTienThu), 0) AS DaDong,
                           (hp.ThucPhaiDong - IFNULL(SUM(pt.SoTienThu), 0)) AS ConNo,
                           hp.TrangThaiDong
                    FROM HOC_PHI hp
                    INNER JOIN SINH_VIEN sv ON hp.MaSinhVien = sv.MaSinhVien
                    LEFT JOIN PHIEU_THU pt ON hp.MaHocPhi = pt.MaHocPhi
                    WHERE (@namHoc = '' OR hp.NamHoc = @namHoc)
                      AND (@hocKy = '' OR hp.HocKy = @hocKy)
                      AND (@maLop = '' OR sv.MaLop = @maLop)
                    GROUP BY hp.MaHocPhi, sv.MaSinhVien, sv.HoTen, sv.MaLop, hp.HocKy, 
                             hp.NamHoc, hp.ThucPhaiDong, hp.TrangThaiDong
                    HAVING ConNo > 0
                    ORDER BY sv.MaLop ASC, sv.MaSinhVien ASC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@namHoc", namHoc ?? "");
                    cmd.Parameters.AddWithValue("@hocKy", hocKy ?? "");
                    cmd.Parameters.AddWithValue("@maLop", maLop ?? "");
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // 2. Thống kê tổng hợp tình hình thu học phí
        public DataTable LayThongKeDoanhThu(string namHoc, string hocKy, string hinhThuc)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = @"
                    SELECT pt.MaPhieuThu, sv.MaSinhVien, sv.HoTen, sv.MaLop,
                           hp.HocKy, hp.NamHoc, pt.SoTienThu, pt.NgayThu, 
                           pt.HinhThucThanhToan, pt.NguoiThu
                    FROM PHIEU_THU pt
                    INNER JOIN HOC_PHI hp ON pt.MaHocPhi = hp.MaHocPhi
                    INNER JOIN SINH_VIEN sv ON hp.MaSinhVien = sv.MaSinhVien
                    WHERE (@namHoc = '' OR hp.NamHoc = @namHoc)
                      AND (@hocKy = '' OR hp.HocKy = @hocKy)
                      AND (@hinhThuc = '' OR pt.HinhThucThanhToan = @hinhThuc)
                    ORDER BY pt.NgayThu DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@namHoc", namHoc ?? "");
                    cmd.Parameters.AddWithValue("@hocKy", hocKy ?? "");
                    cmd.Parameters.AddWithValue("@hinhThuc", hinhThuc ?? "");
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}