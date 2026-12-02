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

            // Áp dụng Style giao diện chung của dự án ngay sau InitializeComponent()
            try
            {
                Style.Apply(this);
            }
            catch { }
        }

        // 1. Sự kiện khi mở Form
        private void frmSinhVien_Load(object sender, EventArgs e)
        {
            LoadComboboxLop();
            LoadData();
        }

        // 2. Tải danh sách Lớp vào ComboBox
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

        // 3. Tải danh sách Sinh viên lên DataGridView
        private void LoadData()
        {
            try
            {
                dgvSinhVien.DataSource = sinhVienBLL.GetListSinhVien();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sinh viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Xóa trắng các ô nhập liệu
        private void ClearInput()
        {
            txtMaSV.Text = "";
            txtHoTen.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
            cmbGioiTinh.SelectedIndex = 0;
            txtEmail.Text = "";
            txtSoDienThoai.Text = "";
            cmbLopHoc.SelectedIndex = -1;
            txtMaSV.Enabled = true; // Mở khóa nhập Mã SV
        }

        // 5. Click chọn 1 dòng trên bảng để đẩy thông tin lên các ô nhập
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

                txtMaSV.Enabled = false; // Khóa Mã SV không cho sửa trực tiếp
            }
        }

        // 6. Nút THÊM SINH VIÊN
        private void btnThem_Click(object sender, EventArgs e)
        {
            DoiTuong.SinhVien sv = new DoiTuong.SinhVien
            {
                MaSinhVien = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = cmbGioiTinh.Text,
                Email = txtEmail.Text.Trim(),
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                MaLop = cmbLopHoc.SelectedValue?.ToString()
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

        // 7. Nút SỬA THÔNG TIN
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DoiTuong.SinhVien sv = new DoiTuong.SinhVien
            {
                MaSinhVien = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = cmbGioiTinh.Text,
                Email = txtEmail.Text.Trim(),
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                MaLop = cmbLopHoc.SelectedValue?.ToString()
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

        // 8. Nút XÓA SINH VIÊN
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

        // 9. Nút TÌM KIẾM
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            dgvSinhVien.DataSource = sinhVienBLL.SearchSinhVien(keyword);
        }

        // 10. Nút LÀM MỚI
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = ""; 
            LoadData();
        }

        // 11. Nút PHÂN LỚP
        private void btnPhanLop_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string maLopMoi = cmbLopHoc.SelectedValue?.ToString();

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(maLopMoi))
            {
                MessageBox.Show("Vui lòng chọn Sinh viên và Lớp mới cần phân!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sinhVienBLL.PhanLop(maSV, maLopMoi, out string errorMsg))
            {
                MessageBox.Show("Phân lớp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
