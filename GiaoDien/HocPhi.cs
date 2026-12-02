
using System;
using System.Data;
using System.Windows.Forms;
using NghiepVu;

namespace GiaoDien
{
    public partial class HocPhi : Form
    {
        private HocPhiBLL bll = new HocPhiBLL();

        private int maHocPhiDangChon = 0;

        private DataTable dtMienGiam;

        public HocPhi()
        {
            InitializeComponent();

            // Đăng ký sự kiện
            this.Load += HocPhi_Load;

            btnTimKiem.Click += btnTimKiem_Click;
            btnTinhHocPhi.Click += btnTinhHocPhi_Click;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvHocPhi.CellClick += dgvHocPhi_CellClick;

            cboMienGiam.SelectedIndexChanged +=
                cboMienGiam_SelectedIndexChanged;
        }

        // =====================================
        // 1. KHỞI TẠO FORM
        // =====================================
        private void HocPhi_Load(object sender, EventArgs e)
        {
            try
            {
                // Thiết lập ComboBox học kỳ
                cboHocKy.Items.Clear();
                cboHocKy.Items.Add("1");
                cboHocKy.Items.Add("2");
                cboHocKy.Items.Add("3");

                // Thiết lập năm học
                cboNamHoc.Items.Clear();
                cboNamHoc.Items.Add("2025-2026");
                cboNamHoc.Items.Add("2026-2027");
                cboNamHoc.Items.Add("2027-2028");

                // Thiết lập trạng thái
                cboTrangThai.Items.Clear();
                cboTrangThai.Items.Add("Chưa đóng");
                cboTrangThai.Items.Add("Đã đóng");

                // Tải danh sách miễn giảm
                LoadMienGiam();

                // Tải danh sách học phí
                LoadDanhSachHocPhi();

                // Không cho sửa thông tin lấy từ sinh viên
                txtHoTen.ReadOnly = true;
                txtLop.ReadOnly = true;
                txtTyLeGiam.ReadOnly = true;
                txtTienGiam.ReadOnly = true;
                txtThucPhaiDong.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khởi tạo giao diện: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================
        // 2. TẢI DANH SÁCH HỌC PHÍ
        // =====================================
        private void LoadDanhSachHocPhi()
        {
            dgvHocPhi.DataSource = bll.LayDanhSachHocPhi();

            dgvHocPhi.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHocPhi.ReadOnly = true;
            dgvHocPhi.AllowUserToAddRows = false;
            dgvHocPhi.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            // Định dạng tiền
            if (dgvHocPhi.Columns["colDonGia"] != null)
                dgvHocPhi.Columns["colDonGia"].DefaultCellStyle.Format = "N0";

            if (dgvHocPhi.Columns["colThucPhaiDong"] != null)
                dgvHocPhi.Columns["colThucPhaiDong"].DefaultCellStyle.Format = "N0";
        }

        // =====================================
        // 3. TẢI DANH SÁCH MIỄN GIẢM
        // =====================================
        private void LoadMienGiam()
        {
            dtMienGiam = bll.LayDanhSachMienGiam();

            cboMienGiam.DataSource = dtMienGiam;
            cboMienGiam.DisplayMember = "TenDoiTuong";
            cboMienGiam.ValueMember = "MaMienGiam";

            cboMienGiam.SelectedIndex = -1;
        }

        // =====================================
        // 4. TÌM KIẾM SINH VIÊN
        // =====================================
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string maSV = txtMaSV.Text.Trim();

                if (string.IsNullOrWhiteSpace(maSV))
                {
                    MessageBox.Show("Vui lòng nhập mã sinh viên!");
                    txtMaSV.Focus();
                    return;
                }

                DataTable dt = bll.LayThongTinSinhVien(maSV);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");

                    txtHoTen.Clear();
                    txtLop.Clear();
                    cboMienGiam.SelectedIndex = -1;
                    txtTyLeGiam.Text = "0";

                    return;
                }

                DataRow row = dt.Rows[0];

                txtHoTen.Text = row["HoTen"].ToString();
                txtLop.Text = row["MaLop"].ToString();

                // Hiển thị đối tượng miễn giảm
                if (row["MaMienGiam"] == DBNull.Value)
                {
                    cboMienGiam.SelectedIndex = -1;
                    txtTyLeGiam.Text = "0";
                }
                else
                {
                    cboMienGiam.SelectedValue =
                        row["MaMienGiam"].ToString();

                    txtTyLeGiam.Text =
                        Convert.ToDecimal(row["TyLeGiam"]).ToString("0.##");
                }

                MessageBox.Show(
                    "Tìm thấy sinh viên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // =====================================
        // 5. THAY ĐỔI ĐỐI TƯỢNG MIỄN GIẢM
        // =====================================
        private void cboMienGiam_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cboMienGiam.SelectedItem is DataRowView row)
            {
                txtTyLeGiam.Text =
                    Convert.ToDecimal(row["TyLeGiam"]).ToString("0.##");
            }
            else
            {
                txtTyLeGiam.Text = "0";
            }
        }

        // =====================================
        // 6. TÍNH HỌC PHÍ
        // =====================================
        private void btnTinhHocPhi_Click(object sender, EventArgs e)
        {
            try
            {
                int soTinChi;
                decimal donGia;
                decimal tyLeGiam;

                if (!int.TryParse(txtSoTinChi.Text, out soTinChi))
                {
                    MessageBox.Show("Số tín chỉ không hợp lệ!");
                    txtSoTinChi.Focus();
                    return;
                }

                if (!decimal.TryParse(txtDonGia.Text, out donGia))
                {
                    MessageBox.Show("Đơn giá tín chỉ không hợp lệ!");
                    txtDonGia.Focus();
                    return;
                }

                if (!decimal.TryParse(txtTyLeGiam.Text, out tyLeGiam))
                {
                    MessageBox.Show("Tỷ lệ miễn giảm không hợp lệ!");
                    return;
                }

                decimal tienGiam;

                decimal thucPhaiDong = bll.TinhHocPhi(
                    soTinChi,
                    donGia,
                    tyLeGiam,
                    out tienGiam);

                txtTienGiam.Text = tienGiam.ToString("N0");
                txtThucPhaiDong.Text = thucPhaiDong.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tính học phí: " + ex.Message);
            }
        }

        // =====================================
        // 7. THÊM HỌC PHÍ
        // =====================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraDuLieu())
                    return;

                int soTinChi = int.Parse(txtSoTinChi.Text);
                decimal donGia = decimal.Parse(txtDonGia.Text);
                decimal tyLeGiam = decimal.Parse(txtTyLeGiam.Text);

                int ketQua = bll.ThemHocPhi(
                    txtMaSV.Text.Trim(),
                    int.Parse(cboHocKy.Text),
                    cboNamHoc.Text,
                    soTinChi,
                    donGia,
                    tyLeGiam,
                    cboTrangThai.Text);

                if (ketQua > 0)
                {
                    MessageBox.Show("Thêm học phí thành công!");

                    LoadDanhSachHocPhi();
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể thêm học phí: " + ex.Message);
            }
        }

        // =====================================
        // 8. SỬA HỌC PHÍ
        // =====================================
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (maHocPhiDangChon == 0)
                {
                    MessageBox.Show("Vui lòng chọn học phí cần sửa!");
                    return;
                }

                if (!KiemTraDuLieu())
                    return;

                int ketQua = bll.SuaHocPhi(
                    maHocPhiDangChon,
                    txtMaSV.Text.Trim(),
                    int.Parse(cboHocKy.Text),
                    cboNamHoc.Text,
                    int.Parse(txtSoTinChi.Text),
                    decimal.Parse(txtDonGia.Text),
                    decimal.Parse(txtTyLeGiam.Text),
                    cboTrangThai.Text);

                if (ketQua > 0)
                {
                    MessageBox.Show("Cập nhật học phí thành công!");

                    LoadDanhSachHocPhi();
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể sửa học phí: " + ex.Message);
            }
        }

        // =====================================
        // 9. XÓA HỌC PHÍ
        // =====================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (maHocPhiDangChon == 0)
                {
                    MessageBox.Show("Vui lòng chọn học phí cần xóa!");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa học phí này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int ketQua = bll.XoaHocPhi(maHocPhiDangChon);

                    if (ketQua > 0)
                    {
                        MessageBox.Show("Xóa học phí thành công!");

                        LoadDanhSachHocPhi();
                        LamMoi();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa học phí: " + ex.Message);
            }
        }

        // =====================================
        // 10. CHỌN DÒNG TRÊN DATAGRIDVIEW
        // =====================================
        private void dgvHocPhi_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvHocPhi.Rows[e.RowIndex];

            maHocPhiDangChon =
                Convert.ToInt32(row.Cells["colMaHP"].Value);

            txtMaSV.Text =
                row.Cells["colMaSV"].Value.ToString();

            txtHoTen.Text =
                row.Cells["colHoTen"].Value.ToString();

            txtLop.Text =
                row.Cells["colMaLop"].Value.ToString();

            cboHocKy.Text =
                row.Cells["colHocKy"].Value.ToString();

            cboNamHoc.Text =
                row.Cells["colNamHoc"].Value.ToString();

            txtSoTinChi.Text =
                row.Cells["colSoTC"].Value.ToString();

            txtDonGia.Text =
                Convert.ToDecimal(
                    row.Cells["colDonGia"].Value).ToString("0");

            cboTrangThai.Text =
                row.Cells["colTrangThai"].Value.ToString();

            // Lấy lại tỷ lệ miễn giảm hiện tại của sinh viên
            btnTimKiem_Click(sender, EventArgs.Empty);
        }

        // =====================================
        // 11. KIỂM TRA DỮ LIỆU
        // =====================================
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng tìm kiếm sinh viên trước!");
                return false;
            }

            if (cboHocKy.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn học kỳ!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboNamHoc.Text))
            {
                MessageBox.Show("Vui lòng chọn năm học!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoTinChi.Text) ||
                string.IsNullOrWhiteSpace(txtDonGia.Text))
            {
                MessageBox.Show("Vui lòng nhập số tín chỉ và đơn giá!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtThucPhaiDong.Text))
            {
                MessageBox.Show("Vui lòng tính học phí trước!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboTrangThai.Text))
            {
                MessageBox.Show("Vui lòng chọn trạng thái đóng!");
                return false;
            }

            return true;
        }

        // =====================================
        // 12. LÀM MỚI
        // =====================================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            maHocPhiDangChon = 0;

            txtMaSV.Clear();
            txtHoTen.Clear();
            txtLop.Clear();

            cboMienGiam.SelectedIndex = -1;
            cboHocKy.SelectedIndex = -1;
            cboNamHoc.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;

            txtSoTinChi.Clear();
            txtDonGia.Clear();
            txtTyLeGiam.Text = "0";
            txtTienGiam.Clear();
            txtThucPhaiDong.Clear();

            dgvHocPhi.ClearSelection();
        }
    }
}
