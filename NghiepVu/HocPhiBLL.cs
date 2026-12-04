using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TruyXuatDuLieu;

namespace NghiepVu
{
    public class HocPhiBLL
    {
        private HocPhiDAL dal = new HocPhiDAL();

        public DataTable LayDanhSachHocPhi()
        {
            return dal.LayDanhSachHocPhi();
        }

        public DataTable TimKiemHocPhi(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return dal.LayDanhSachHocPhi();
            }

            return dal.TimKiemHocPhi(tuKhoa.Trim());
        }

        public DataTable LayThongTinSinhVien(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                throw new Exception("Vui lòng nhập mã sinh viên!");

            return dal.LayThongTinSinhVien(maSV.Trim());
        }

        public DataTable LayDanhSachMienGiam()
        {
            return dal.LayDanhSachMienGiam();
        }

        public decimal TinhHocPhi(
            int soTinChi,
            decimal donGia,
            decimal tyLeGiam,
            out decimal tienGiam)
        {
            if (soTinChi <= 0)
                throw new Exception("Số tín chỉ phải lớn hơn 0!");

            if (donGia < 0)
                throw new Exception("Đơn giá tín chỉ không hợp lệ!");

            if (tyLeGiam < 0 || tyLeGiam > 100)
                throw new Exception("Tỷ lệ miễn giảm phải từ 0 đến 100!");

            decimal hocPhiBanDau = soTinChi * donGia;

            tienGiam = decimal.Round(
                hocPhiBanDau * tyLeGiam / 100,
                0,
                MidpointRounding.AwayFromZero
            );

            decimal thucPhaiDong = hocPhiBanDau - tienGiam;

            return thucPhaiDong;
        }

        public int ThemHocPhi(
            string maSV,
            int hocKy,
            string namHoc,
            int soTinChi,
            decimal donGia,
            decimal tyLeGiam,
            string trangThai)
        {
            KiemTraDuLieu(
                maSV, hocKy, namHoc,
                soTinChi, donGia, tyLeGiam, trangThai);

            decimal tienGiam;
            decimal thucPhaiDong = TinhHocPhi(
                soTinChi,
                donGia,
                tyLeGiam,
                out tienGiam);

            return dal.ThemHocPhi(
                maSV.Trim(),
                hocKy,
                namHoc.Trim(),
                soTinChi,
                donGia,
                thucPhaiDong,
                trangThai.Trim());
        }

        public int SuaHocPhi(
            int maHocPhi,
            string maSV,
            int hocKy,
            string namHoc,
            int soTinChi,
            decimal donGia,
            decimal tyLeGiam,
            string trangThai)
        {
            if (maHocPhi <= 0)
                throw new Exception("Mã học phí không hợp lệ!");

            KiemTraDuLieu(
                maSV, hocKy, namHoc,
                soTinChi, donGia, tyLeGiam, trangThai);

            decimal tienGiam;
            decimal thucPhaiDong = TinhHocPhi(
                soTinChi,
                donGia,
                tyLeGiam,
                out tienGiam);

            return dal.SuaHocPhi(
                maHocPhi,
                maSV.Trim(),
                hocKy,
                namHoc.Trim(),
                soTinChi,
                donGia,
                thucPhaiDong,
                trangThai.Trim());
        }

        private void KiemTraDuLieu(
            string maSV,
            int hocKy,
            string namHoc,
            int soTinChi,
            decimal donGia,
            decimal tyLeGiam,
            string trangThai)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                throw new Exception("Mã sinh viên không được để trống!");

            if (hocKy <= 0)
                throw new Exception("Học kỳ không hợp lệ!");

            if (string.IsNullOrWhiteSpace(namHoc))
                throw new Exception("Vui lòng chọn năm học!");

            if (soTinChi <= 0)
                throw new Exception("Số tín chỉ phải lớn hơn 0!");

            if (donGia <= 0)
                throw new Exception("Đơn giá tín chỉ phải lớn hơn 0!");

            if (tyLeGiam < 0 || tyLeGiam > 100)
                throw new Exception("Tỷ lệ miễn giảm không hợp lệ!");

            if (string.IsNullOrWhiteSpace(trangThai))
                throw new Exception("Vui lòng chọn trạng thái đóng!");
        }
    }
}
