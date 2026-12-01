using System;
using System.Data;
using DTO_PhieuThu = DoiTuong.PhieuThu;
using DAL_PhieuThu = TruyXuatDuLieu.PhieuThu;

namespace NghiepVu
{
    public class PhieuThu
    {
        private readonly DAL_PhieuThu dal = new DAL_PhieuThu();

        public DataTable TimKiemHocPhi(string tuKhoa)
        {
            return dal.TimKiemHocPhi(tuKhoa?.Trim() ?? "");
        }

        public DataTable LayLichSuPhieuThu(int maHocPhi)
        {
            if (maHocPhi <= 0) return new DataTable();
            return dal.LayLichSuPhieuThu(maHocPhi);
        }

        public bool LapPhieuThu(DTO_PhieuThu pt)
        {
            if (pt == null)
                throw new ArgumentException("Dữ liệu phiếu thu không hợp lệ.");
            if (pt.MaHocPhi <= 0)
                throw new ArgumentException("Chưa chọn khoản học phí cần thanh toán.");
            if (pt.SoTienThu <= 0)
                throw new ArgumentException("Số tiền thu phải lớn hơn 0.");
            if (string.IsNullOrWhiteSpace(pt.NguoiThu))
                throw new ArgumentException("Vui lòng nhập tên người thu tiền.");

            return dal.LapPhieuThu(pt);
        }
    }
}