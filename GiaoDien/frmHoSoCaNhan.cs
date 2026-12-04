using DoiTuong;
using NghiepVu;
using System;
using System.Windows.Forms;
using TruyXuatDuLieu;

namespace GiaoDien
{
    public partial class frmHoSoCaNhan : BaseForm
    {
        private string maSV;
        private readonly SinhVienDAL sinhVienDAL = new SinhVienDAL();
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();

        public frmHoSoCaNhan()
        {
            InitializeComponent();
            this.maSV = string.IsNullOrWhiteSpace(PhienDangNhap.MaSinhVien)
                ? PhienDangNhap.TenDangNhap
                : PhienDangNhap.MaSinhVien;
        }
        public frmHoSoCaNhan(string maSinhVien)
        {
            InitializeComponent();
            this.maSV = maSinhVien;
        }

        private void frmHoSoCaNhan_Load(object sender, EventArgs e)
        {
            btnHuyDoiMK.BackColor = Style.DangerRed;
            pnlDoiMatKhau.Visible = false;
            LoadThongTinCaNhan();
        }

        private void LoadThongTinCaNhan()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maSV))
                {
                    MessageBox.Show("Không xác định được mã sinh viên đang đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SinhVien sv = sinhVienDAL.GetSinhVienByMa(maSV);

                if (sv != null)
                {
                    txtMaSV.Text = sv.MaSinhVien;
                    txtHoTen.Text = sv.HoTen;
                    dtpNgaySinh.Value = sv.NgaySinh;
                    txtGioiTinh.Text = sv.GioiTinh;
                    txtEmail.Text = sv.Email;
                    txtSoDienThoai.Text = sv.SoDienThoai;
                    txtTenLop.Text = sv.MaLop;
                    txtMucMienGiam.Text = string.IsNullOrEmpty(sv.MaMienGiam) ? "Không" : sv.MaMienGiam;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin cá nhân: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            ClearMatKhau();
            pnlDoiMatKhau.Visible = true;
            txtMatKhauCu.Focus();
        }

        private void btnLuuMatKhau_Click(object sender, EventArgs e)
        {
            string mkCu = txtMatKhauCu.Text.Trim();
            string mkMoi = txtMatKhauMoi.Text.Trim();
            string xacNhanMK = txtXacNhanMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi) || string.IsNullOrEmpty(xacNhanMK))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ các trường mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mkMoi != xacNhanMK)
            {
                MessageBox.Show("Mật khẩu mới và Nhập lại mật khẩu không trùng khớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (taiKhoanDAL.DoiMatKhau(maSV, mkCu, mkMoi, out string errorMsg))
            {
                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearMatKhau();
                pnlDoiMatKhau.Visible = false;
            }
            else
            {
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuyDoiMK_Click(object sender, EventArgs e)
        {
            ClearMatKhau();
            pnlDoiMatKhau.Visible = false;
        }

        private void ClearMatKhau()
        {
            txtMatKhauCu.Text = "";
            txtMatKhauMoi.Text = "";
            txtXacNhanMatKhau.Text = "";
        }
    }
}