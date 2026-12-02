using System;
using System.Data;
using System.Windows.Forms;

namespace GiaoDien
{
    public partial class BaoCao : BaseForm
    {
        private readonly NghiepVu.BaoCao bll = new NghiepVu.BaoCao();

        public BaoCao()
        {
            InitializeComponent();
            dgvChuaDong.AutoGenerateColumns = false;
            dgvDoanhThu.AutoGenerateColumns = false;
        }

        private void BaoCao_Load(object sender, EventArgs e)
        {
            // Chống xuống dòng tiêu đề cột cho cả 2 bảng
            dgvChuaDong.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvDoanhThu.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            // Nạp danh sách lọc cho Tab 1: Danh sách SV chưa đóng học phí
            cboNamHoc1.Items.Clear();
            cboNamHoc1.Items.AddRange(new object[] { "-- Năm học --", "2023-2024", "2024-2025", "2025-2026", "2026-2027" });
            cboNamHoc1.SelectedIndex = 0;

            cboHocKy1.Items.Clear();
            cboHocKy1.Items.AddRange(new object[] { "-- Học kỳ --", "1", "2" });
            cboHocKy1.SelectedIndex = 0;

            cboLop1.Items.Clear();
            cboLop1.Items.AddRange(new object[] { "-- Lớp --", "DCCTCT68_09", "DCCTCT67_09A", "DCCTCT67_09B", "DCCTCT67_09C", "DCCTCT66_09B" });
            cboLop1.SelectedIndex = 0;

            // Nạp danh sách lọc cho Tab 2: Thống kê thu học phí
            cboNamHoc2.Items.Clear();
            cboNamHoc2.Items.AddRange(new object[] { "-- Năm học --", "2023-2024", "2024-2025", "2025-2026", "2026-2027" });
            cboNamHoc2.SelectedIndex = 0;

            cboHocKy2.Items.Clear();
            cboHocKy2.Items.AddRange(new object[] { "-- Học kỳ --", "1", "2" });
            cboHocKy2.SelectedIndex = 0;

            cboHinhThuc2.Items.Clear();
            cboHinhThuc2.Items.AddRange(new object[] { "-- Hình thức --", "Tiền mặt", "Chuyển khoản" });
            cboHinhThuc2.SelectedIndex = 0;

            // Tự động tải dữ liệu ngay khi mở Form
            LoadDanhSachChuaDong();
            LoadThongKeThu();
        }

        // TAB 1: Danh sách sinh viên chưa đóng / còn nợ học phí
        private void LoadDanhSachChuaDong()
        {
            try
            {
                string namHoc = cboNamHoc1.SelectedIndex <= 0 ? "" : cboNamHoc1.Text;
                string hocKy = cboHocKy1.SelectedIndex <= 0 ? "" : cboHocKy1.Text;
                string maLop = cboLop1.SelectedIndex <= 0 ? "" : cboLop1.Text;

                DataTable dt = bll.LayDanhSachChuaDong(namHoc, hocKy, maLop);
                dgvChuaDong.DataSource = dt;

                decimal tongNo = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["ConNo"] != DBNull.Value)
                        tongNo += Convert.ToDecimal(row["ConNo"]);
                }
                lblTongNo.Text = $"{tongNo:N0} VNĐ";

                // Đếm số sinh viên còn nợ duy nhất (không trùng nếu 1 SV nợ nhiều kỳ)
                int soSinhVienNo = dt.DefaultView.ToTable(true, "MaSinhVien").Rows.Count;
                lblTongSVNo.Text = $"{soSinhVienNo} sinh viên";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê công nợ: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongKeNo_Click(object sender, EventArgs e)
        {
            LoadDanhSachChuaDong();
        }

        // TAB 2: Thống kê tình hình thu học phí
        private void LoadThongKeThu()
        {
            try
            {
                string namHoc = cboNamHoc2.SelectedIndex <= 0 ? "" : cboNamHoc2.Text;
                string hocKy = cboHocKy2.SelectedIndex <= 0 ? "" : cboHocKy2.Text;
                string hinhThuc = cboHinhThuc2.SelectedIndex <= 0 ? "" : cboHinhThuc2.Text;

                DataTable dt = bll.LayThongKeDoanhThu(namHoc, hocKy, hinhThuc);
                dgvDoanhThu.DataSource = dt;

                decimal tongThu = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["SoTienThu"] != DBNull.Value)
                        tongThu += Convert.ToDecimal(row["SoTienThu"]);
                }
                lblTongDoanhThu.Text = $"{tongThu:N0} VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê thu học phí: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            LoadThongKeThu();
        }
    }
}