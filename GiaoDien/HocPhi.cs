using System;
using System.Data;
using System.Windows.Forms;
using NghiepVu;

namespace GiaoDien
{
    public partial class HocPhi : BaseForm
    {
        private readonly HocPhiBLL bll = new HocPhiBLL();
        private int maHocPhiDangChon = 0;
        private string trangThaiDangChon = "Chưa đóng";
        private DataTable dtMienGiam;
        private DataTable dtDanhSachHocPhi;

        public HocPhi()
        {
            InitializeComponent();

            this.Load += HocPhi_Load;

            btnTimKiem.Click += btnTimKiem_Click;
            btnTinhHocPhi.Click += btnTinhHocPhi_Click;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvHocPhi.CellClick += dgvHocPhi_CellClick;
            cboMienGiam.SelectedIndexChanged += cboMienGiam_SelectedIndexChanged;

            txtLocMaSV.TextChanged += (s, e) => ApDungLocNhanh();
            cboLocHocKy.SelectedIndexChanged += (s, e) => ApDungLocNhanh();
            cboLocTrangThai.SelectedIndexChanged += (s, e) => ApDungLocNhanh();
            btnBoLoc.Click += btnBoLoc_Click;
        }

        private void HocPhi_Load(object sender, EventArgs e)
        {
            try
            {
                cboHocKy.Items.Clear();
                cboHocKy.Items.AddRange(new object[] { "1", "2", "3" });

                cboNamHoc.Items.Clear();
                cboNamHoc.Items.AddRange(new object[] { "2024-2025", "2025-2026", "2026-2027", "2027-2028" });

                cboLocHocKy.Items.Clear();
                cboLocHocKy.Items.AddRange(new object[] { "-- Học kỳ --", "1", "2", "3" });
                cboLocHocKy.SelectedIndex = 0;

                cboLocTrangThai.Items.Clear();
                cboLocTrangThai.Items.AddRange(new object[] { "-- Trạng thái --", "Chưa đóng", "Đóng một phần", "Đã đóng" });
                cboLocTrangThai.SelectedIndex = 0;

                LoadMienGiam();
                LoadDanhSachHocPhi();

                cboMienGiam.Enabled = false;
                txtHoTen.ReadOnly = true;
                txtLop.ReadOnly = true;
                txtTyLeGiam.ReadOnly = true;
                txtTienGiam.ReadOnly = true;
                txtThucPhaiDong.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo giao diện: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachHocPhi()
        {
            dtDanhSachHocPhi = bll.LayDanhSachHocPhi();
            dgvHocPhi.AutoGenerateColumns = false;
            dgvHocPhi.DataSource = dtDanhSachHocPhi;

            if (dgvHocPhi.Columns["colDonGia"] != null)
                dgvHocPhi.Columns["colDonGia"].DefaultCellStyle.Format = "N0";

            if (dgvHocPhi.Columns["colThucPhaiDong"] != null)
                dgvHocPhi.Columns["colThucPhaiDong"].DefaultCellStyle.Format = "N0";

            Style.ApplyGrid(dgvHocPhi);
            ApDungLocNhanh();
        }

        private void ApDungLocNhanh()
        {
            if (dtDanhSachHocPhi == null) return;

            string tuKhoa = txtLocMaSV.Text.Trim().Replace("'", "''");
            string filter = "1=1";

            if (!string.IsNullOrEmpty(tuKhoa))
                filter += $" AND (MaSinhVien LIKE '%{tuKhoa}%' OR HoTen LIKE '%{tuKhoa}%')";

            if (cboLocHocKy.SelectedIndex > 0)
                filter += $" AND HocKy = {cboLocHocKy.Text}";

            if (cboLocTrangThai.SelectedIndex > 0)
            {
                string tt = cboLocTrangThai.Text.Replace("'", "''");
                filter += $" AND TrangThaiDong = '{tt}'";
            }

            dtDanhSachHocPhi.DefaultView.RowFilter = filter;
        }

        private void btnBoLoc_Click(object sender, EventArgs e)
        {
            txtLocMaSV.Clear();
            cboLocHocKy.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            ApDungLocNhanh();
        }

        private void LoadMienGiam()
        {
            dtMienGiam = bll.LayDanhSachMienGiam();
            cboMienGiam.DataSource = dtMienGiam;
            cboMienGiam.DisplayMember = "TenDoiTuong";
            cboMienGiam.ValueMember = "MaMienGiam";
            cboMienGiam.SelectedIndex = -1;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimThongTinSinhVien(hienThongBaoThanhCong: true);
        }

        private void TimThongTinSinhVien(bool hienThongBaoThanhCong)
        {
            try
            {
                string maSV = txtMaSV.Text.Trim();
                if (string.IsNullOrWhiteSpace(maSV))
                {
                    MessageBox.Show("Vui lòng nhập mã sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaSV.Focus();
                    return;
                }

                DataTable dt = bll.LayThongTinSinhVien(maSV);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHoTen.Clear();
                    txtLop.Clear();
                    cboMienGiam.SelectedIndex = -1;
                    txtTyLeGiam.Text = "0";
                    return;
                }

                DataRow row = dt.Rows[0];
                txtHoTen.Text = row["HoTen"].ToString();
                txtLop.Text = row["MaLop"].ToString();

                if (row["MaMienGiam"] == DBNull.Value)
                {
                    cboMienGiam.SelectedIndex = -1;
                    txtTyLeGiam.Text = "0";
                }
                else
                {
                    cboMienGiam.SelectedValue = row["MaMienGiam"].ToString();
                    txtTyLeGiam.Text = Convert.ToDecimal(row["TyLeGiam"]).ToString("0.##");
                }

                if (hienThongBaoThanhCong)
                    MessageBox.Show("Đã tải thông tin sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboMienGiam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMienGiam.SelectedItem is DataRowView row)
                txtTyLeGiam.Text = Convert.ToDecimal(row["TyLeGiam"]).ToString("0.##");
            else
                txtTyLeGiam.Text = "0";
        }

        private void btnTinhHocPhi_Click(object sender, EventArgs e)
        {
            TinhToanHocPhi(hienCanhBao: true);
        }

        private void TinhToanHocPhi(bool hienCanhBao)
        {
            try
            {
                if (!int.TryParse(txtSoTinChi.Text, out int soTinChi))
                {
                    if (hienCanhBao)
                    {
                        MessageBox.Show("Số tín chỉ không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtSoTinChi.Focus();
                    }
                    return;
                }

                if (!decimal.TryParse(txtDonGia.Text, out decimal donGia))
                {
                    if (hienCanhBao)
                    {
                        MessageBox.Show("Đơn giá tín chỉ không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtDonGia.Focus();
                    }
                    return;
                }

                decimal.TryParse(txtTyLeGiam.Text, out decimal tyLeGiam);

                decimal thucPhaiDong = bll.TinhHocPhi(soTinChi, donGia, tyLeGiam, out decimal tienGiam);
                txtTienGiam.Text = tienGiam.ToString("N0");
                txtThucPhaiDong.Text = thucPhaiDong.ToString("N0");
            }
            catch (Exception ex)
            {
                if (hienCanhBao)
                    MessageBox.Show("Không thể tính học phí: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraDuLieu()) return;

                // Mặc định khi tạo mới khoản học phí là "Chưa đóng"
                int ketQua = bll.ThemHocPhi(
                    txtMaSV.Text.Trim(),
                    int.Parse(cboHocKy.Text),
                    cboNamHoc.Text,
                    int.Parse(txtSoTinChi.Text),
                    decimal.Parse(txtDonGia.Text),
                    decimal.Parse(txtTyLeGiam.Text),
                    "Chưa đóng");

                if (ketQua > 0)
                {
                    MessageBox.Show("Thêm học phí thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachHocPhi();
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm học phí: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (maHocPhiDangChon == 0)
                {
                    MessageBox.Show("Vui lòng chọn khoản học phí cần sửa trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!KiemTraDuLieu()) return;

                string trangThaiLuu = string.IsNullOrWhiteSpace(trangThaiDangChon) ? "Chưa đóng" : trangThaiDangChon;

                int ketQua = bll.SuaHocPhi(
                    maHocPhiDangChon,
                    txtMaSV.Text.Trim(),
                    int.Parse(cboHocKy.Text),
                    cboNamHoc.Text,
                    int.Parse(txtSoTinChi.Text),
                    decimal.Parse(txtDonGia.Text),
                    decimal.Parse(txtTyLeGiam.Text),
                    trangThaiLuu);

                if (ketQua > 0)
                {
                    MessageBox.Show("Cập nhật học phí thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachHocPhi();
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể sửa học phí: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (maHocPhiDangChon == 0)
                {
                    MessageBox.Show("Vui lòng chọn khoản học phí cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (trangThaiDangChon == "Đã đóng" || trangThaiDangChon == "Đóng một phần")
                {
                    MessageBox.Show(
                        "Không thể xóa khoản học phí đã phát sinh giao dịch thu tiền (Đã đóng / Đóng một phần) để bảo toàn chứng từ phiếu thu!",
                        "Cảnh báo nghiệp vụ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa khoản học phí chưa đóng này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int ketQua = bll.XoaHocPhi(maHocPhiDangChon);
                    if (ketQua > 0)
                    {
                        MessageBox.Show("Xóa học phí thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachHocPhi();
                        LamMoi();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa học phí (có thể đã phát sinh phiếu thu liên quan): " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvHocPhi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvHocPhi.Rows[e.RowIndex];

            maHocPhiDangChon = Convert.ToInt32(row.Cells["colMaHP"].Value);
            txtMaSV.Text = row.Cells["colMaSV"].Value.ToString();
            txtHoTen.Text = row.Cells["colHoTen"].Value.ToString();
            txtLop.Text = row.Cells["colMaLop"].Value.ToString();
            cboHocKy.Text = row.Cells["colHocKy"].Value.ToString();
            cboNamHoc.Text = row.Cells["colNamHoc"].Value.ToString();
            txtSoTinChi.Text = row.Cells["colSoTC"].Value.ToString();
            txtDonGia.Text = Convert.ToDecimal(row.Cells["colDonGia"].Value).ToString("0");
            trangThaiDangChon = row.Cells["colTrangThai"].Value.ToString();

            TimThongTinSinhVien(hienThongBaoThanhCong: false);
            TinhToanHocPhi(hienCanhBao: false);
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng bấm Tìm sinh viên trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cboHocKy.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn học kỳ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboNamHoc.Text))
            {
                MessageBox.Show("Vui lòng chọn năm học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoTinChi.Text) || string.IsNullOrWhiteSpace(txtDonGia.Text))
            {
                MessageBox.Show("Vui lòng nhập số tín chỉ và đơn giá!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtThucPhaiDong.Text))
            {
                MessageBox.Show("Vui lòng bấm Tính học phí trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            maHocPhiDangChon = 0;
            trangThaiDangChon = "Chưa đóng";

            txtMaSV.Clear();
            txtHoTen.Clear();
            txtLop.Clear();

            cboMienGiam.SelectedIndex = -1;
            cboHocKy.SelectedIndex = -1;
            cboNamHoc.SelectedIndex = -1;

            txtSoTinChi.Clear();
            txtDonGia.Clear();
            txtTyLeGiam.Text = "0";
            txtTienGiam.Clear();
            txtThucPhaiDong.Clear();

            dgvHocPhi.ClearSelection();
        }
    }
}