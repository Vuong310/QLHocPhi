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

        // 1. Lấy danh sách học phí
        public DataTable LayDanhSachHocPhi()
        {
            return dal.LayDanhSachHocPhi();
        }

        // 2. Tìm kiếm học phí
        public DataTable TimKiemHocPhi(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return dal.LayDanhSachHocPhi();
            }

            return dal.TimKiemHocPhi(tuKhoa.Trim());
        }

        // 3. Lấy thông tin sinh viên
        public DataTable LayThongTinSinhVien(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                throw new Exception("Vui lòng nhập mã sinh viên!");

            return dal.LayThongTinSinhVien(maSV.Trim());
        }

        // 4. Lấy danh sách miễn giảm
        public DataTable LayDanhSachMienGiam()
        {
            return dal.LayDanhSachMienGiam();
        }

        // 5. Tính học phí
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

        // 6. Thêm học phí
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

        // 7. Sửa học phí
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

        // 8. Xóa học phí
        public int XoaHocPhi(int maHocPhi)
        {
            if (maHocPhi <= 0)
                throw new Exception("Vui lòng chọn học phí cần xóa!");

            return dal.XoaHocPhi(maHocPhi);
        }

        // 9. Kiểm tra dữ liệu đầu vào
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
