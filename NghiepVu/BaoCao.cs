using System.Data;
using DAL_BaoCao = TruyXuatDuLieu.BaoCao;

namespace NghiepVu
{
    public class BaoCao
    {
        private readonly DAL_BaoCao dal = new DAL_BaoCao();

        public DataTable LayDanhSachChuaDong(string namHoc, string hocKy, string maLop)
        {
            return dal.LayDanhSachChuaDong(namHoc?.Trim() ?? "", hocKy?.Trim() ?? "", maLop?.Trim() ?? "");
        }

        public DataTable LayThongKeDoanhThu(string namHoc, string hocKy, string hinhThuc)
        {
            return dal.LayThongKeDoanhThu(namHoc?.Trim() ?? "", hocKy?.Trim() ?? "", hinhThuc?.Trim() ?? "");
        }
    }
}