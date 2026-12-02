using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace TruyXuatDuLieu
{
    public class HocPhiDAL
    {
        // 1. Lấy toàn bộ danh sách học phí
        public DataTable LayDanhSachHocPhi()
        {
            string sql = @"
                SELECT 
                    hp.MaHocPhi,
                    hp.MaSinhVien,
                    sv.HoTen,
                    sv.MaLop,
                    hp.HocKy,
                    hp.NamHoc,
                    hp.SoTinChi,
                    hp.DonGiaTinChi,
                    hp.ThucPhaiDong,
                    hp.TrangThaiDong
                FROM HOC_PHI hp
                INNER JOIN SINH_VIEN sv
                    ON hp.MaSinhVien = sv.MaSinhVien
                ORDER BY hp.MaHocPhi DESC";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                using (MySqlDataAdapter adapter =
                    new MySqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        // 2. Tìm kiếm học phí theo mã SV, họ tên hoặc lớp
        public DataTable TimKiemHocPhi(string tuKhoa)
        {
            string sql = @"
                SELECT 
                    hp.MaHocPhi,
                    hp.MaSinhVien,
                    sv.HoTen,
                    sv.MaLop,
                    hp.HocKy,
                    hp.NamHoc,
                    hp.SoTinChi,
                    hp.DonGiaTinChi,
                    hp.ThucPhaiDong,
                    hp.TrangThaiDong
                FROM HOC_PHI hp
                INNER JOIN SINH_VIEN sv
                    ON hp.MaSinhVien = sv.MaSinhVien
                WHERE hp.MaSinhVien LIKE @TuKhoa
                   OR sv.HoTen LIKE @TuKhoa
                   OR sv.MaLop LIKE @TuKhoa
                ORDER BY hp.MaHocPhi DESC";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@TuKhoa", "%" + tuKhoa + "%");

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // 3. Lấy thông tin sinh viên và mức miễn giảm
        public DataTable LayThongTinSinhVien(string maSV)
        {
            string sql = @"
                SELECT
                    sv.MaSinhVien,
                    sv.HoTen,
                    sv.MaLop,
                    sv.MaMienGiam,
                    mg.TenDoiTuong,
                    COALESCE(mg.TyLeGiam, 0) AS TyLeGiam
                FROM SINH_VIEN sv
                LEFT JOIN MIEN_GIAM mg
                    ON sv.MaMienGiam = mg.MaMienGiam
                WHERE sv.MaSinhVien = @MaSV";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSV", maSV);

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // 4. Lấy danh sách đối tượng miễn giảm
        public DataTable LayDanhSachMienGiam()
        {
            string sql = @"
                SELECT
                    MaMienGiam,
                    TenDoiTuong,
                    TyLeGiam
                FROM MIEN_GIAM
                ORDER BY TenDoiTuong";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                using (MySqlDataAdapter adapter =
                    new MySqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        // 5. Thêm học phí
        public int ThemHocPhi(
            string maSV,
            int hocKy,
            string namHoc,
            int soTinChi,
            decimal donGia,
            decimal thucPhaiDong,
            string trangThai)
        {
            string sql = @"
                INSERT INTO HOC_PHI
                (
                    MaSinhVien,
                    HocKy,
                    NamHoc,
                    SoTinChi,
                    DonGiaTinChi,
                    ThucPhaiDong,
                    TrangThaiDong
                )
                VALUES
                (
                    @MaSV,
                    @HocKy,
                    @NamHoc,
                    @SoTinChi,
                    @DonGia,
                    @ThucPhaiDong,
                    @TrangThai
                )";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSV", maSV);
                    cmd.Parameters.AddWithValue("@HocKy", hocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    cmd.Parameters.AddWithValue("@SoTinChi", soTinChi);
                    cmd.Parameters.AddWithValue("@DonGia", donGia);
                    cmd.Parameters.AddWithValue(
                        "@ThucPhaiDong", thucPhaiDong);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // 6. Cập nhật học phí
        public int SuaHocPhi(
            int maHocPhi,
            string maSV,
            int hocKy,
            string namHoc,
            int soTinChi,
            decimal donGia,
            decimal thucPhaiDong,
            string trangThai)
        {
            string sql = @"
                UPDATE HOC_PHI
                SET
                    MaSinhVien = @MaSV,
                    HocKy = @HocKy,
                    NamHoc = @NamHoc,
                    SoTinChi = @SoTinChi,
                    DonGiaTinChi = @DonGia,
                    ThucPhaiDong = @ThucPhaiDong,
                    TrangThaiDong = @TrangThai
                WHERE MaHocPhi = @MaHocPhi";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHocPhi", maHocPhi);
                    cmd.Parameters.AddWithValue("@MaSV", maSV);
                    cmd.Parameters.AddWithValue("@HocKy", hocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    cmd.Parameters.AddWithValue("@SoTinChi", soTinChi);
                    cmd.Parameters.AddWithValue("@DonGia", donGia);
                    cmd.Parameters.AddWithValue(
                        "@ThucPhaiDong", thucPhaiDong);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // 7. Xóa học phí
        public int XoaHocPhi(int maHocPhi)
        {
            string sql = @"
                DELETE FROM HOC_PHI
                WHERE MaHocPhi = @MaHocPhi";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHocPhi", maHocPhi);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
