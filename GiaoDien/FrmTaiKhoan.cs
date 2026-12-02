#nullable disable
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DoiTuong;
using NghiepVu;

namespace GiaoDien
{
    public partial class FrmTaiKhoan : Form
    {
        private readonly TaiKhoanBLL _taiKhoanBLL = new TaiKhoanBLL();
        private int _selectedMaTaiKhoan = 0;
        private bool _dangChonSinhVien = false;

        public FrmTaiKhoan()
        {
            InitializeComponent();
            Style.Apply(this);

            // Tô màu đỏ cho nút Xóa sau khi Style.Apply đặt nền PrimaryNavy
            btnXoa.BackColor = Style.DangerRed;
            btnXoa.ForeColor = Color.White;
        }

        private void FrmTaiKhoan_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            LoadDanhSachTaiKhoan();
            LamMoiNhapLieu();
        }

        private void KhoiTaoComboBox()
        {
            cboLocVaiTro.Items.Clear();
            cboLocVaiTro.Items.AddRange(new object[] { "Tất cả", "Admin", "KeToan", "SinhVien" });
            cboLocVaiTro.SelectedIndex = 0;

            // Chỉ cho phép tạo mới tài khoản Admin hoặc KeToan
            cboVaiTro.Items.Clear();
            cboVaiTro.Items.AddRange(new object[] { "Admin", "KeToan" });
            cboVaiTro.SelectedIndex = 0;

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add(new TrangThaiItem { Text = "Hoạt động", Value = 1 });
            cboTrangThai.Items.Add(new TrangThaiItem { Text = "Bị khóa", Value = 0 });
            cboTrangThai.DisplayMember = "Text";
            cboTrangThai.ValueMember = "Value";
            cboTrangThai.SelectedIndex = 0;
        }

        private void LoadDanhSachTaiKhoan()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string vaiTro = cboLocVaiTro.SelectedItem?.ToString() ?? "Tất cả";

            DataTable dt = _taiKhoanBLL.LayDanhSachTaiKhoan(tuKhoa, vaiTro);
            dgvTaiKhoan.DataSource = dt;

            if (dgvTaiKhoan.Columns["MaTaiKhoan"] != null)
                dgvTaiKhoan.Columns["MaTaiKhoan"].HeaderText = "Mã TK";
            if (dgvTaiKhoan.Columns["TenDangNhap"] != null)
                dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            if (dgvTaiKhoan.Columns["VaiTro"] != null)
                dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai trò";
            if (dgvTaiKhoan.Columns["TrangThai"] != null)
                dgvTaiKhoan.Columns["TrangThai"].Visible = false;
            if (dgvTaiKhoan.Columns["TrangThaiText"] != null)
                dgvTaiKhoan.Columns["TrangThaiText"].HeaderText = "Trạng thái";
            if (dgvTaiKhoan.Columns["MaSinhVien"] != null)
                dgvTaiKhoan.Columns["MaSinhVien"].HeaderText = "Mã SV";
            if (dgvTaiKhoan.Columns["HoTen"] != null)
                dgvTaiKhoan.Columns["HoTen"].HeaderText = "Họ tên SV";
        }

        private void LamMoiNhapLieu()
        {
            _selectedMaTaiKhoan = 0;
            _dangChonSinhVien = false;

            txtTenDangNhap.Clear();
            txtTenDangNhap.Enabled = true;

            txtMatKhau.Clear();
            txtMatKhau.Enabled = true;

            cboVaiTro.Items.Clear();
            cboVaiTro.Items.AddRange(new object[] { "Admin", "KeToan" });
            cboVaiTro.Enabled = true;
            cboVaiTro.SelectedIndex = 0;

            cboTrangThai.SelectedIndex = 0;
            btnThem.Enabled = true;
            txtTenDangNhap.Focus();
        }

        private bool LayTrangThaiDangChon()
        {
            int val = (cboTrangThai.SelectedItem as TrangThaiItem)?.Value ?? 1;
            return val == 1;
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];
            _selectedMaTaiKhoan = Convert.ToInt32(row.Cells["MaTaiKhoan"].Value);
            txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value?.ToString() ?? "";

            string vaiTro = row.Cells["VaiTro"].Value?.ToString() ?? "";
            _dangChonSinhVien = string.Equals(vaiTro, "SinhVien", StringComparison.OrdinalIgnoreCase);

            if (_dangChonSinhVien)
            {
                if (!cboVaiTro.Items.Contains("SinhVien"))
                {
                    cboVaiTro.Items.Add("SinhVien");
                }
                cboVaiTro.SelectedItem = "SinhVien";
                cboVaiTro.Enabled = false;

                // Không cho sửa mật khẩu của tài khoản SinhVien
                txtMatKhau.Clear();
                txtMatKhau.Enabled = false;
                btnThem.Enabled = false;
            }
            else
            {
                cboVaiTro.Items.Clear();
                cboVaiTro.Items.AddRange(new object[] { "Admin", "KeToan" });
                cboVaiTro.Enabled = true;
                if (!string.IsNullOrEmpty(vaiTro) && cboVaiTro.Items.Contains(vaiTro))
                {
                    cboVaiTro.SelectedItem = vaiTro;
                }
                else
                {
                    cboVaiTro.SelectedIndex = 0;
                }

                txtMatKhau.Clear();
                txtMatKhau.Enabled = true;
                btnThem.Enabled = true;
            }

            object rawTrangThai = row.Cells["TrangThai"].Value;
            bool hoatDong = rawTrangThai is bool b ? b : Convert.ToInt32(rawTrangThai) == 1;
            cboTrangThai.SelectedIndex = hoatDong ? 0 : 1;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string vaiTroChon = cboVaiTro.SelectedItem?.ToString() ?? "Admin";
            if (string.Equals(vaiTroChon, "SinhVien", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Chỉ được tạo mới tài khoản Admin hoặc Kế toán tại đây!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tk = new DoiTuong.TaiKhoan
            {
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                MatKhau = txtMatKhau.Text,
                VaiTro = vaiTroChon,
                TrangThai = LayTrangThaiDangChon()
            };

            if (_taiKhoanBLL.ThemTaiKhoan(tk, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachTaiKhoan();
                LamMoiNhapLieu();
            }
            else
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedMaTaiKhoan <= 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trên danh sách để cập nhật!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Nếu là SinhVien thì tuyệt đối không đổi mật khẩu tại màn hình này
            bool doiMatKhau = !_dangChonSinhVien && !string.IsNullOrWhiteSpace(txtMatKhau.Text);

            var tk = new DoiTuong.TaiKhoan
            {
                MaTaiKhoan = _selectedMaTaiKhoan,
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                MatKhau = _dangChonSinhVien ? "" : txtMatKhau.Text,
                VaiTro = cboVaiTro.SelectedItem?.ToString() ?? (_dangChonSinhVien ? "SinhVien" : "Admin"),
                TrangThai = LayTrangThaiDangChon()
            };

            if (_taiKhoanBLL.CapNhatTaiKhoan(tk, doiMatKhau, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachTaiKhoan();
                LamMoiNhapLieu();
            }
            else
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedMaTaiKhoan <= 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trên danh sách để xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var dr = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản đã chọn không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr != DialogResult.Yes) return;

            if (_taiKhoanBLL.XoaTaiKhoan(_selectedMaTaiKhoan, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachTaiKhoan();
                LamMoiNhapLieu();
            }
            else
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            cboLocVaiTro.SelectedIndex = 0;
            LamMoiNhapLieu();
            LoadDanhSachTaiKhoan();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LoadDanhSachTaiKhoan();
        }

        private void cboLocVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachTaiKhoan();
        }

        private class TrangThaiItem
        {
            public string Text { get; set; }
            public int Value { get; set; }
            public override string ToString() => Text;
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }
    }
}