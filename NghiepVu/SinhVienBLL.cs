using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using DoiTuong;
using TruyXuatDuLieu;

namespace NghiepVu
{
    public class SinhVienBLL
    {
        private SinhVienDAL sinhVienDAL = new SinhVienDAL();

        public DataTable GetListSinhVien()
        {
            return sinhVienDAL.GetListSinhVien();
        }

        public SinhVien GetSinhVienByMa(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                return null;

            return sinhVienDAL.GetSinhVienByMa(maSV.Trim());
        }

        public bool InsertSinhVien(SinhVien sv, out string errorMsg)
        {
            errorMsg = "";

            if (string.IsNullOrWhiteSpace(sv.MaSinhVien))
            {
                errorMsg = "Mã sinh viên không được để trống!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(sv.HoTen))
            {
                errorMsg = "Họ tên sinh viên không được để trống!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(sv.MaLop))
            {
                errorMsg = "Vui lòng chọn lớp học cho sinh viên!";
                return false;
            }

            SinhVien svExisted = sinhVienDAL.GetSinhVienByMa(sv.MaSinhVien.Trim());
            if (svExisted != null)
            {
                errorMsg = "Mã sinh viên này đã tồn tại trong hệ thống!";
                return false;
            }

            sv.MaSinhVien = sv.MaSinhVien.Trim();
            sv.HoTen = sv.HoTen.Trim();
            if (!string.IsNullOrEmpty(sv.Email)) sv.Email = sv.Email.Trim();
            if (!string.IsNullOrEmpty(sv.SoDienThoai)) sv.SoDienThoai = sv.SoDienThoai.Trim();

            bool result = sinhVienDAL.InsertSinhVien(sv);
            if (!result)
            {
                errorMsg = "Thêm sinh viên thất bại! Vui lòng kiểm tra lại kết nối CSDL.";
            }

            return result;
        }

        public bool UpdateSinhVien(SinhVien sv, out string errorMsg)
        {
            errorMsg = "";

            if (string.IsNullOrWhiteSpace(sv.MaSinhVien))
            {
                errorMsg = "Mã sinh viên không hợp lệ!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(sv.HoTen))
            {
                errorMsg = "Họ tên sinh viên không được để trống!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(sv.MaLop))
            {
                errorMsg = "Vui lòng chọn lớp học cho sinh viên!";
                return false;
            }

            SinhVien svExisted = sinhVienDAL.GetSinhVienByMa(sv.MaSinhVien.Trim());
            if (svExisted == null)
            {
                errorMsg = "Không tìm thấy dữ liệu sinh viên cần cập nhật!";
                return false;
            }

            sv.HoTen = sv.HoTen.Trim();
            if (!string.IsNullOrEmpty(sv.Email)) sv.Email = sv.Email.Trim();
            if (!string.IsNullOrEmpty(sv.SoDienThoai)) sv.SoDienThoai = sv.SoDienThoai.Trim();

            bool result = sinhVienDAL.UpdateSinhVien(sv);
            if (!result)
            {
                errorMsg = "Cập nhật thất bại!";
            }

            return result;
        }

        public bool DeleteSinhVien(string maSV, out string errorMsg)
        {
            errorMsg = "";

            if (string.IsNullOrWhiteSpace(maSV))
            {
                errorMsg = "Mã sinh viên không hợp lệ!";
                return false;
            }

            SinhVien svExisted = sinhVienDAL.GetSinhVienByMa(maSV.Trim());
            if (svExisted == null)
            {
                errorMsg = "Sinh viên cần xóa không tồn tại!";
                return false;
            }

            bool result = sinhVienDAL.DeleteSinhVien(maSV.Trim());
            if (!result)
            {
                errorMsg = "Xóa sinh viên thất bại! Vẫn còn dữ liệu liên quan (học phí, biên lai) của sinh viên này.";
            }

            return result;
        }

        public DataTable SearchSinhVien(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return GetListSinhVien();
            }

            return sinhVienDAL.SearchSinhVien(keyword.Trim());
        }

        public bool PhanLop(string maSV, string maLopMoi, out string errorMsg)
        {
            errorMsg = "";

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(maLopMoi))
            {
                errorMsg = "Thông tin Mã sinh viên hoặc Mã lớp mới không được để trống!";
                return false;
            }

            bool result = sinhVienDAL.PhanLop(maSV.Trim(), maLopMoi.Trim());
            if (!result)
            {
                errorMsg = "Phân lớp thất bại!";
            }

            return result;
        }
    }
}
