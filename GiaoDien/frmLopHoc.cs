using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DoiTuong;
using TruyXuatDuLieu;

namespace GiaoDien
{
    public partial class frmLopHoc : Form
    {
        private LopHocDAL lopHocDAL = new LopHocDAL();

        public frmLopHoc()
        {
            InitializeComponent();
            LoadData();
            try { Style.Apply(this); } catch { } // Áp dụng giao diện chung
        }

        private void FrmLopHoc_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgvLopHoc.DataSource = lopHocDAL.GetListLopHoc();

                if (dgvLopHoc.Columns["MaLop"] != null)
                    dgvLopHoc.Columns["MaLop"].HeaderText = "Mã lớp";

                if (dgvLopHoc.Columns["TenLop"] != null)
                    dgvLopHoc.Columns["TenLop"].HeaderText = "Tên lớp";

                if (dgvLopHoc.Columns["NienKhoa"] != null)
                    dgvLopHoc.Columns["NienKhoa"].HeaderText = "Niên khóa";

                if (dgvLopHoc.Columns["Khoa"] != null)
                    dgvLopHoc.Columns["Khoa"].HeaderText = "Khoa";

                dgvLopHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu lớp học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInput()
        {
            txtMaLop.Text = "";
            txtTenLop.Text = "";
            txtNienKhoa.Text = "";
            txtKhoa.Text = "";
            txtMaLop.Enabled = true;
        }

        private void dgvLopHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLopHoc.Rows[e.RowIndex];
                txtMaLop.Text = row.Cells["MaLop"].Value?.ToString();
                txtTenLop.Text = row.Cells["TenLop"].Value?.ToString();
                txtNienKhoa.Text = row.Cells["NienKhoa"].Value?.ToString();
                txtKhoa.Text = row.Cells["Khoa"].Value?.ToString();
                txtMaLop.Enabled = false;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text) || string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã lớp và Tên lớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LopHoc lh = new LopHoc
            {
                MaLop = txtMaLop.Text.Trim(),
                TenLop = txtTenLop.Text.Trim(),
                NienKhoa = txtNienKhoa.Text.Trim(),
                Khoa = txtKhoa.Text.Trim()
            };

            if (lopHocDAL.InsertLopHoc(lh))
            {
                MessageBox.Show("Thêm lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else MessageBox.Show("Thêm thất bại! Mã lớp đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LopHoc lh = new LopHoc
            {
                MaLop = txtMaLop.Text.Trim(),
                TenLop = txtTenLop.Text.Trim(),
                NienKhoa = txtNienKhoa.Text.Trim(),
                Khoa = txtKhoa.Text.Trim()
            };

            if (lopHocDAL.UpdateLopHoc(lh))
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maLop = txtMaLop.Text.Trim();
            if (string.IsNullOrWhiteSpace(maLop)) return;

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa lớp [{maLop}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (lopHocDAL.DeleteLopHoc(maLop))
                {
                    MessageBox.Show("Xóa lớp học thành công!");
                    LoadData();
                }
                else MessageBox.Show("Xóa thất bại! Lớp này đang chứa sinh viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
