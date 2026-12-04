using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DoiTuong;
using NghiepVu;
using TruyXuatDuLieu;

namespace GiaoDien
{
    public partial class frmSinhVien : Form
    {
        private SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private LopHocDAL lopHocDAL = new LopHocDAL();

        public frmSinhVien()
        {
            InitializeComponent();
            LoadComboboxLop();
            LoadComboboxMienGiam();
            LoadData();
            try
            {
                Style.Apply(this);
            }
            catch { }
        }

        private void frmSinhVien_Load(object sender, EventArgs e)
        {
            LoadComboboxLop();
            LoadComboboxMienGiam();
            LoadData();
        }

        private void LoadComboboxLop()
        {
            try
            {
                DataTable dtLop = lopHocDAL.GetListLopHoc();
                cmbLopHoc.DataSource = dtLop;
                cmbLopHoc.DisplayMember = "TenLop";
                cmbLopHoc.ValueMember = "MaLop";
                cmbLopHoc.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách lớp học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboboxMienGiam()
        {
            try
            {
                SinhVienDAL svDAL = new SinhVienDAL();
                DataTable dtMienGiam = svDAL.GetListMienGiam();

                if (dtMienGiam != null && dtMienGiam.Rows.Count > 0)
                {
                    cmbMienGiam.DataSource = dtMienGiam;

                    if (dtMienGiam.Columns.Contains("TenMienGiam"))
                        cmbMienGiam.DisplayMember = "TenMienGiam";
                    else if (dtMienGiam.Columns.Contains("TenDoiTuong"))
                        cmbMienGiam.DisplayMember = "TenDoiTuong";

                    cmbMienGiam.ValueMember = "MaMienGiam";

                    cmbMienGiam.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách Miễn giảm: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                dgvSinhVien.DataSource = sinhVienBLL.GetListSinhVien();

                if (dgvSinhVien.Columns["MaTaiKhoan"] != null)
                    dgvSinhVien.Columns["MaTaiKhoan"].Visible = false;

                if (dgvSinhVien.Columns["MaMienGiam"] != null)
                    dgvSinhVien.Columns["MaMienGiam"].Visible = false; // Ẩn Mã miễn giảm

                if (dgvSinhVien.Columns["TyLeMienGiam"] != null)
                {
                    dgvSinhVien.Columns["TyLeMienGiam"].Visible = true;
                    dgvSinhVien.Columns["TyLeMienGiam"].HeaderText = "Mức miễn giảm học phí";
                    dgvSinhVien.Columns["TyLeMienGiam"].DefaultCellStyle.Format = "0.##'%'";
                    dgvSinhVien.Columns["TyLeMienGiam"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvSinhVien.Columns["MaSinhVien"] != null)
                    dgvSinhVien.Columns["MaSinhVien"].HeaderText = "Mã sinh viên";

                if (dgvSinhVien.Columns["HoTen"] != null)
                    dgvSinhVien.Columns["HoTen"].HeaderText = "Họ và tên";

                if (dgvSinhVien.Columns["NgaySinh"] != null)
                    dgvSinhVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";

                if (dgvSinhVien.Columns["GioiTinh"] != null)
                    dgvSinhVien.Columns["GioiTinh"].HeaderText = "Giới tính";

                if (dgvSinhVien.Columns["Email"] != null)
                    dgvSinhVien.Columns["Email"].HeaderText = "Email";

                if (dgvSinhVien.Columns["SoDienThoai"] != null)
                    dgvSinhVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại";

                if (dgvSinhVien.Columns["MaLop"] != null)
                    dgvSinhVien.Columns["MaLop"].HeaderText = "Mã lớp";

                if (dgvSinhVien.Columns["TenLop"] != null)
                    dgvSinhVien.Columns["TenLop"].HeaderText = "Tên lớp";

                dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ClearInput();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sinh viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInput()
        {
            txtMaSV.Text = "";
            txtHoTen.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
            cmbGioiTinh.SelectedIndex = 0;
            txtEmail.Text = "";
            txtSoDienThoai.Text = "";
            cmbLopHoc.SelectedIndex = -1;
            if (cmbMienGiam != null) cmbMienGiam.SelectedIndex = -1;
            txtMaSV.Enabled = true;
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
                txtMaSV.Text = row.Cells["MaSinhVien"].Value?.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();

                if (row.Cells["NgaySinh"].Value != DBNull.Value && row.Cells["NgaySinh"].Value != null)
                {
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                }

                cmbGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString();

                if (row.Cells["MaLop"].Value != null && row.Cells["MaLop"].Value != DBNull.Value)
                {
                    cmbLopHoc.SelectedValue = row.Cells["MaLop"].Value.ToString();
                }
                else
                {
                    cmbLopHoc.SelectedIndex = -1;
                }

                if (cmbMienGiam != null)
                {
                    if (row.Cells["MaMienGiam"].Value != null && row.Cells["MaMienGiam"].Value != DBNull.Value)
                    {
                        cmbMienGiam.SelectedValue = row.Cells["MaMienGiam"].Value;
                    }
                    else
                    {
                        cmbMienGiam.SelectedIndex = -1;
                    }
                }

                txtMaSV.Enabled = false;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maMG = cmbMienGiam?.SelectedValue?.ToString();

            DoiTuong.SinhVien sv = new DoiTuong.SinhVien
            {
                MaSinhVien = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = cmbGioiTinh.Text,
                Email = txtEmail.Text.Trim(),
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                MaLop = cmbLopHoc.SelectedValue?.ToString(),
                MaMienGiam = maMG
            };

            if (sinhVienBLL.InsertSinhVien(sv, out string errorMsg))
            {
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMG = cmbMienGiam?.SelectedValue?.ToString();

            DoiTuong.SinhVien sv = new DoiTuong.SinhVien
            {
                MaSinhVien = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = cmbGioiTinh.Text,
                Email = txtEmail.Text.Trim(),
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                MaLop = cmbLopHoc.SelectedValue?.ToString(),
                MaMienGiam = maMG
            };

            if (sinhVienBLL.UpdateSinhVien(sv, out string errorMsg))
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            if (string.IsNullOrWhiteSpace(maSV))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa sinh viên [{maSV}] không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (sinhVienBLL.DeleteSinhVien(maSV, out string errorMsg))
                {
                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            dgvSinhVien.DataSource = sinhVienBLL.SearchSinhVien(keyword);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            LoadData();
        }

        
    }
}