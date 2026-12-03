using System;
using System.Data;

namespace NghiepVu
{
    public class TraCuuHocPhi
    {
        private readonly TruyXuatDuLieu.TraCuuHocPhi dal = new TruyXuatDuLieu.TraCuuHocPhi();

        public DataTable LayThongTinSinhVien(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new ArgumentException("Không xác định được tài khoản sinh viên đang đăng nhập.");
            return dal.LayThongTinSinhVien(tenDangNhap.Trim());
        }

        public DataTable LayTongHopToanKhoa(string maSinhVien)
        {
            return dal.LayTongHopToanKhoa(maSinhVien);
        }

        public DataTable LayDanhSachHocPhi(string maSinhVien, string namHoc, string hocKy)
        {
            return dal.LayDanhSachHocPhi(maSinhVien, namHoc, hocKy);
        }

        public DataTable LayLichSuPhieuThu(string maSinhVien, int maHocPhi)
        {
            return dal.LayLichSuPhieuThu(maSinhVien, maHocPhi);
        }
    }
}