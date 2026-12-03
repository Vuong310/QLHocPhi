using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GiaoDien
{
    public partial class TraCuuHocPhi : BaseForm
    {
        private readonly NghiepVu.TraCuuHocPhi bll = new NghiepVu.TraCuuHocPhi();
        private readonly string _tenDangNhap;
        private string _maSinhVien = "";

        // Constructor nhận TenDangNhap từ FrmMain truyền sang
        public TraCuuHocPhi(string tenDangNhap = "")
        {
            InitializeComponent();
            _tenDangNhap = tenDangNhap;
            dgvHocPhi.AutoGenerateColumns = false;
            dgvLichSu.AutoGenerateColumns = false;
        }

        private void TraCuuHocPhi_Load(object sender, EventArgs e)
        {
            // Tô màu nhấn cho 3 thẻ tổng hợp
            lblTongHocPhiVal.ForeColor = Style.PrimaryNavy;
            lblTongDaThuVal.ForeColor = Color.FromArgb(21, 128, 61); // Xanh lá đậm
            lblConNoVal.ForeColor = Style.DangerRed;                 // Đỏ nổi bật tiền nợ

            // Nạp dữ liệu lọc Năm học & Học kỳ
            cboNamHoc.Items.Clear();
            cboNamHoc.Items.AddRange(new object[] { "-- Năm học --", "2023-2024", "2024-2025", "2025-2026", "2026-2027" });
            cboNamHoc.SelectedIndex = 0;

            cboHocKy.Items.Clear();
            cboHocKy.Items.AddRange(new object[] { "-- Học kỳ --", "1", "2" });
            cboHocKy.SelectedIndex = 0;

            // Xác định sinh viên đang đăng nhập
            if (string.IsNullOrWhiteSpace(_tenDangNhap))
            {
                MessageBox.Show("Không tìm thấy thông tin tài khoản sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dtSV = bll.LayThongTinSinhVien(_tenDangNhap);
                if (dtSV.Rows.Count == 0)
                {
                    MessageBox.Show("Tài khoản này chưa được liên kết với hồ sơ sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _maSinhVien = dtSV.Rows[0]["MaSinhVien"].ToString();
                string hoTen = dtSV.Rows[0]["HoTen"].ToString();
                string maLop = dtSV.Rows[0]["MaLop"].ToString();
                lblThongTinSV.Text = $"Sinh viên: {hoTen}   |   Mã SV: {_maSinhVien}   |   Lớp: {maLop}";

                // 1. Nạp 3 thẻ tổng hợp toàn khóa (Cố định, chỉ chạy 1 lần khi mở Form)
                LoadTongHopToanKhoa();

                // 2. Nạp 2 bảng chi tiết & lịch sử
                TraCuuDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin học phí: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Chỉ tính tổng toàn khóa 1 lần, không thay đổi khi bấm Tra Cứu theo kỳ/năm
        private void LoadTongHopToanKhoa()
        {
            DataTable dtTong = bll.LayTongHopToanKhoa(_maSinhVien);
            if (dtTong.Rows.Count > 0)
            {
                decimal tongHocPhi = Convert.ToDecimal(dtTong.Rows[0]["TongPhaiDong"]);
                decimal tongDaThu = Convert.ToDecimal(dtTong.Rows[0]["TongDaDong"]);
                decimal conNo = Convert.ToDecimal(dtTong.Rows[0]["TongConNo"]);

                lblTongHocPhiVal.Text = $"{tongHocPhi:N0} VNĐ";
                lblTongDaThuVal.Text = $"{tongDaThu:N0} VNĐ";
                lblConNoVal.Text = $"{conNo:N0} VNĐ";
            }
        }

        private void TraCuuDuLieu()
        {
            if (string.IsNullOrEmpty(_maSinhVien)) return;

            try
            {
                string namHoc = cboNamHoc.SelectedIndex <= 0 ? "" : cboNamHoc.Text;
                string hocKy = cboHocKy.SelectedIndex <= 0 ? "" : cboHocKy.Text;

                DataTable dtHocPhi = bll.LayDanhSachHocPhi(_maSinhVien, namHoc, hocKy);
                dgvHocPhi.DataSource = dtHocPhi;

                // Mặc định hiển thị toàn bộ lịch sử phiếu thu của sinh viên (hoặc theo dòng đầu tiên)
                dgvLichSu.DataSource = bll.LayLichSuPhieuThu(_maSinhVien, 0);
                lblBangLichSu.Text = "LỊCH SỬ PHIẾU THU ĐÃ ĐÓNG (TẤT CẢ CÁC KỲ)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu học phí: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            TraCuuDuLieu();
        }

        // Khi sinh viên bấm chọn 1 kỳ học phí ở bảng trên -> lọc lịch sử phiếu thu của đúng kỳ đó
        private void dgvHocPhi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvHocPhi.Rows[e.RowIndex];
                if (row.Cells["colMaHocPhi"].Value != null)
                {
                    int maHocPhi = Convert.ToInt32(row.Cells["colMaHocPhi"].Value);
                    string namHoc = row.Cells["colNamHoc"].Value?.ToString() ?? "";
                    string hocKy = row.Cells["colHocKy"].Value?.ToString() ?? "";

                    dgvLichSu.DataSource = bll.LayLichSuPhieuThu(_maSinhVien, maHocPhi);
                    lblBangLichSu.Text = $"LỊCH SỬ PHIẾU THU ĐÃ ĐÓNG — HỌC KỲ {hocKy} ({namHoc})";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử phiếu thu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}