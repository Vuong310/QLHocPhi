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

        // 1. Sự kiện khi mở Form (đã gộp chuẩn 1 hàm duy nhất)
        private void frmSinhVien_Load(object sender, EventArgs e)
        {
            LoadComboboxLop();
            LoadComboboxMienGiam();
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

        // 3. Tải danh sách Đối tượng Miễn giảm vào ComboBox cmbMienGiam
        private void LoadComboboxMienGiam()
        {
            try
            {
                SinhVienDAL svDAL = new SinhVienDAL();
                DataTable dtMienGiam = svDAL.GetListMienGiam();

                // 1. Kiểm tra nếu lấy dữ liệu thành công
                if (dtMienGiam != null && dtMienGiam.Rows.Count > 0)
                {
                    cmbMienGiam.DataSource = dtMienGiam;

                    // 2. Tự động kiểm tra và gán đúng tên cột hiển thị trong CSDL
                    if (dtMienGiam.Columns.Contains("TenMienGiam"))
                        cmbMienGiam.DisplayMember = "TenMienGiam";
                    else if (dtMienGiam.Columns.Contains("TenDoiTuong"))
                        cmbMienGiam.DisplayMember = "TenDoiTuong";

                    // 3. Gán tên cột Mã làm giá trị ngầm
                    cmbMienGiam.ValueMember = "MaMienGiam";

                    // 4. Mặc định chưa chọn dòng nào khi mới mở Form
                    cmbMienGiam.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                // 5. Hiện thông báo nếu có lỗi SQL hoặc lỗi kết nối (tránh dùng catch rỗng)
                MessageBox.Show("Lỗi tải danh sách Miễn giảm: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Tải danh sách Sinh viên lên DataGridView
        private void LoadData()
        {
            try
            {
                // 1. Nạp dữ liệu từ BLL
                dgvSinhVien.DataSource = sinhVienBLL.GetListSinhVien();

                // 2. ẨN CỘT MÃ TÀI KHOẢN VÀ MÃ MIỄN GIẢM
                if (dgvSinhVien.Columns["MaTaiKhoan"] != null)
                    dgvSinhVien.Columns["MaTaiKhoan"].Visible = false;

                if (dgvSinhVien.Columns["MaMienGiam"] != null)
                    dgvSinhVien.Columns["MaMienGiam"].Visible = false; // Ẩn Mã miễn giảm

                // 3. HIỂN THỊ CỘT TỶ LỆ MIỄN GIẢM VÀ ĐỔI HEADER THÀNH "Mức miễn giảm học phí"
                if (dgvSinhVien.Columns["TyLeMienGiam"] != null)
                {
                    dgvSinhVien.Columns["TyLeMienGiam"].Visible = true;
                    dgvSinhVien.Columns["TyLeMienGiam"].HeaderText = "Mức miễn giảm học phí"; // Đổi tên hiển thị
                }

                // 4. Đổi tiêu đề các cột còn lại sang Tiếng Việt có dấu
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

                // Căn chỉnh các cột tự dãn đều khung bảng
                dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sinh viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. Xóa trắng các ô nhập liệu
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
            txtMaSV.Enabled = true; // Mở khóa nhập Mã SV
        }

        // 6. Click chọn 1 dòng trên bảng để đẩy thông tin lên các ô nhập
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

                // Đẩy Mã miễn giảm lên ComboBox cmbMienGiam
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

                txtMaSV.Enabled = false; // Khóa Mã SV không cho sửa trực tiếp
            }
        }

        // 7. Nút THÊM SINH VIÊN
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

        // 8. Nút SỬA THÔNG TIN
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

        // 9. Nút XÓA SINH VIÊN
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

        // 10. Nút TÌM KIẾM
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            dgvSinhVien.DataSource = sinhVienBLL.SearchSinhVien(keyword);
        }

        // 11. Nút LÀM MỚI
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            LoadData();
        }

        // 12. Nút PHÂN LỚP / ĐỔI LỚP
        private void btnPhanLop_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string maLopMoi = cmbLopHoc.SelectedValue?.ToString();

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(maLopMoi))
            {
                MessageBox.Show("Vui lòng chọn Sinh viên và Lớp mới cần chuyển sang!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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