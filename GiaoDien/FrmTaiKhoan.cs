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

            cboVaiTro.Items.Clear();
            cboVaiTro.Items.AddRange(new object[] { "Admin", "KeToan", "SinhVien" });
            cboVaiTro.SelectedIndex = 2;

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
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedItem = "SinhVien";
            cboTrangThai.SelectedIndex = 0;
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

            string vaiTro = row.Cells["VaiTro"].Value?.ToString();
            if (!string.IsNullOrEmpty(vaiTro) && cboVaiTro.Items.Contains(vaiTro))
            {
                cboVaiTro.SelectedItem = vaiTro;
            }

            object rawTrangThai = row.Cells["TrangThai"].Value;
            bool hoatDong = rawTrangThai is bool b ? b : Convert.ToInt32(rawTrangThai) == 1;
            cboTrangThai.SelectedIndex = hoatDong ? 0 : 1;

            // Để trống mật khẩu khi chọn sửa; nếu có nhập thì mới cập nhật mật khẩu mới
            txtMatKhau.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var tk = new DoiTuong.TaiKhoan
            {
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                MatKhau = txtMatKhau.Text,
                VaiTro = cboVaiTro.SelectedItem?.ToString() ?? "SinhVien",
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

            bool doiMatKhau = !string.IsNullOrWhiteSpace(txtMatKhau.Text);
            var tk = new DoiTuong.TaiKhoan
            {
                MaTaiKhoan = _selectedMaTaiKhoan,
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                MatKhau = txtMatKhau.Text,
                VaiTro = cboVaiTro.SelectedItem?.ToString() ?? "SinhVien",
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
    }
}