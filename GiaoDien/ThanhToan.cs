using System;
using System.Data;
using System.Windows.Forms;
using DoiTuong;
using BLL_PhieuThu = NghiepVu.PhieuThu;

namespace GiaoDien
{
    public partial class ThanhToan : BaseForm
    {
        private readonly BLL_PhieuThu bll = new BLL_PhieuThu();
        private int selectedMaHocPhi = 0;
        private decimal selectedConNo = 0;

        public ThanhToan()
        {
            InitializeComponent();
            dgvHocPhi.AutoGenerateColumns = false;
            dgvLichSuPhieuThu.AutoGenerateColumns = false;
        }

        private void ThanhToan_Load(object sender, EventArgs e)
        {
            if (cboHinhThuc.Items.Count > 0)
                cboHinhThuc.SelectedIndex = 0;

            LoadDanhSachCongNo("");
        }

        private void LoadDanhSachCongNo(string tuKhoa)
        {
            try
            {
                DataTable dt = bll.TimKiemHocPhi(tuKhoa);
                dgvHocPhi.DataSource = dt;
                dgvLichSuPhieuThu.DataSource = null;
                selectedMaHocPhi = 0;
                selectedConNo = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách công nợ: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 1. Nút Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSachCongNo(txtTimKiem.Text.Trim());
        }

        // 2. Click chọn 1 dòng công nợ ở bảng trên -> Hiện lịch sử phiếu thu ở bảng dưới
        private void dgvHocPhi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView row = dgvHocPhi.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row != null)
            {
                selectedMaHocPhi = Convert.ToInt32(row["MaHocPhi"]);
                selectedConNo = Convert.ToDecimal(row["ConNo"]);

                // Gợi ý sẵn số tiền còn nợ vào ô nhập liệu
                txtSoTienThu.Text = selectedConNo > 0 ? selectedConNo.ToString("N0") : "0";

                // Tải lịch sử các lần đã đóng của khoản học phí này
                dgvLichSuPhieuThu.DataSource = bll.LayLichSuPhieuThu(selectedMaHocPhi);
            }
        }

        // 3. Nút Lập phiếu thu
        private void btnLapPhieuThu_Click(object sender, EventArgs e)
        {
            if (selectedMaHocPhi <= 0)
            {
                MessageBox.Show("Vui lòng chọn một khoản học phí trong danh sách trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedConNo <= 0)
            {
                MessageBox.Show("Khoản học phí này đã hoàn thành, không còn dư nợ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string chuoiSoTien = txtSoTienThu.Text.Trim().Replace(",", "").Replace(".", "");
            if (!decimal.TryParse(txtSoTienThu.Text.Trim(), out decimal soTienThu) || soTienThu <= 0)
            {
                MessageBox.Show("Số tiền thu không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoTienThu.Focus();
                return;
            }

            if (soTienThu > selectedConNo)
            {
                MessageBox.Show($"Số tiền thu không được vượt quá số tiền còn nợ ({selectedConNo:N0} VNĐ)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNguoiThu.Text))
            {
                MessageBox.Show("Vui lòng nhập tên người thu tiền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNguoiThu.Focus();
                return;
            }

            try
            {
                PhieuThu pt = new PhieuThu
                {
                    MaHocPhi = selectedMaHocPhi,
                    SoTienThu = soTienThu,
                    NgayThu = DateTime.Now,
                    HinhThucThanhToan = cboHinhThuc.Text,
                    NguoiThu = txtNguoiThu.Text.Trim(),
                    GhiChu = txtGhiChu.Text.Trim()
                };

                if (bll.LapPhieuThu(pt))
                {
                    MessageBox.Show("Lập phiếu thu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSoTienThu.Clear();
                    txtGhiChu.Clear();
                    LoadDanhSachCongNo(txtTimKiem.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lập phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSoTienThu_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoTienThu.Text)) return;

            // Lọc bỏ dấu phẩy hoặc ký tự không phải số
            string raw = System.Text.RegularExpressions.Regex.Replace(txtSoTienThu.Text, @"[^\d]", "");
            if (string.IsNullOrEmpty(raw))
            {
                txtSoTienThu.Text = "";
                return;
            }

            if (decimal.TryParse(raw, out decimal value))
            {
                string formatted = value.ToString("N0");
                if (txtSoTienThu.Text != formatted)
                {
                    txtSoTienThu.Text = formatted;
                    // Đưa con trỏ gõ về cuối dòng để không bị nhảy ngược chữ
                    txtSoTienThu.SelectionStart = txtSoTienThu.Text.Length;
                }
            }
        }
    }
}