using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using DTO_PhieuThu = DoiTuong.PhieuThu;

namespace TruyXuatDuLieu
{
    public class PhieuThu
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        // 1. Tìm kiếm danh sách công nợ học phí theo Mã SV hoặc Họ tên
        public DataTable TimKiemHocPhi(string tuKhoa)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = @"
                    SELECT hp.MaHocPhi, sv.MaSinhVien, sv.HoTen, hp.HocKy, hp.NamHoc, 
                           hp.ThucPhaiDong,
                           IFNULL(SUM(pt.SoTienThu), 0) AS DaDong,
                           (hp.ThucPhaiDong - IFNULL(SUM(pt.SoTienThu), 0)) AS ConNo,
                           hp.TrangThaiDong
                    FROM HOC_PHI hp
                    INNER JOIN SINH_VIEN sv ON hp.MaSinhVien = sv.MaSinhVien
                    LEFT JOIN PHIEU_THU pt ON hp.MaHocPhi = pt.MaHocPhi
                    WHERE (@tuKhoa = '' OR sv.MaSinhVien LIKE CONCAT('%', @tuKhoa, '%') 
                           OR sv.HoTen LIKE CONCAT('%', @tuKhoa, '%'))
                    GROUP BY hp.MaHocPhi, sv.MaSinhVien, sv.HoTen, hp.HocKy, hp.NamHoc, 
                             hp.ThucPhaiDong, hp.TrangThaiDong
                    ORDER BY ConNo DESC, hp.NamHoc DESC, hp.HocKy DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tuKhoa", tuKhoa ?? "");
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // 2. Lấy lịch sử các phiếu thu của một khoản học phí
        public DataTable LayLichSuPhieuThu(int maHocPhi)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = @"
                    SELECT MaPhieuThu, MaHocPhi, SoTienThu, NgayThu, 
                           HinhThucThanhToan, NguoiThu, GhiChu
                    FROM PHIEU_THU
                    WHERE MaHocPhi = @maHocPhi
                    ORDER BY NgayThu DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@maHocPhi", maHocPhi);
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // 3. Lập phiếu thu & Cập nhật TrangThaiDong trong bảng HOC_PHI
        public bool LapPhieuThu(DTO_PhieuThu pt)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Bước A: Thêm bản ghi vào bảng PHIEU_THU
                        string sqlInsert = @"
                            INSERT INTO PHIEU_THU (MaHocPhi, SoTienThu, NgayThu, HinhThucThanhToan, NguoiThu, GhiChu)
                            VALUES (@MaHocPhi, @SoTienThu, @NgayThu, @HinhThucThanhToan, @NguoiThu, @GhiChu)";

                        using (MySqlCommand cmdInsert = new MySqlCommand(sqlInsert, conn, trans))
                        {
                            cmdInsert.Parameters.AddWithValue("@MaHocPhi", pt.MaHocPhi);
                            cmdInsert.Parameters.AddWithValue("@SoTienThu", pt.SoTienThu);
                            cmdInsert.Parameters.AddWithValue("@NgayThu", pt.NgayThu);
                            cmdInsert.Parameters.AddWithValue("@HinhThucThanhToan", pt.HinhThucThanhToan);
                            cmdInsert.Parameters.AddWithValue("@NguoiThu", pt.NguoiThu);
                            cmdInsert.Parameters.AddWithValue("@GhiChu", string.IsNullOrEmpty(pt.GhiChu) ? (object)DBNull.Value : pt.GhiChu);
                            cmdInsert.ExecuteNonQuery();
                        }

                        // Bước B: Tính lại tổng tiền đã thu và cập nhật TrangThaiDong
                        string sqlUpdate = @"
                            UPDATE HOC_PHI hp
                            SET hp.TrangThaiDong = CASE 
                                WHEN hp.ThucPhaiDong = 0 THEN 'Đã đóng'
                                WHEN IFNULL((SELECT SUM(SoTienThu) FROM PHIEU_THU WHERE MaHocPhi = @MaHocPhi), 0) = 0 THEN 'Chưa đóng'
                                WHEN IFNULL((SELECT SUM(SoTienThu) FROM PHIEU_THU WHERE MaHocPhi = @MaHocPhi), 0) < hp.ThucPhaiDong THEN 'Đóng một phần'
                                ELSE 'Đã đóng'
                            END
                            WHERE hp.MaHocPhi = @MaHocPhi";

                        using (MySqlCommand cmdUpdate = new MySqlCommand(sqlUpdate, conn, trans))
                        {
                            cmdUpdate.Parameters.AddWithValue("@MaHocPhi", pt.MaHocPhi);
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
    }
}