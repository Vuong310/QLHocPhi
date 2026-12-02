using DoiTuong;
using NghiepVu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TruyXuatDuLieu;

namespace GiaoDien
{
    public partial class frmHoSoCaNhan : Form
    {
        private string maSV;
        private SinhVienDAL sinhVienDAL = new SinhVienDAL();
        private TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();
        public frmHoSoCaNhan()
        {
            InitializeComponent();
            try
            {
                Style.Apply(this);
            }
            catch { }
        }

        private void FrmHoSoCaNhan_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(maSV))
            {
                LoadThongTinCaNhan();
            }
            pnlDoiMatKhau.Visible = false;
        }

        // Constructor nhận Mã Sinh viên khi Đăng nhập thành công
        public frmHoSoCaNhan(string maSinhVien)
        {
            InitializeComponent();
            this.maSV = maSinhVien;

            try
            {
                Style.Apply(this);
            }
            catch { }
        }

        // 1. Sự kiện khi mở Form
        private void frmHoSoCaNhan_Load(object sender, EventArgs e)
        {
            LoadThongTinCaNhan();
            pnlDoiMatKhau.Visible = false; // Ẩn khung đổi mật khẩu ban đầu
        }

        // 2. Nạp dữ liệu sinh viên lên ô hiển thị
        private void LoadThongTinCaNhan()
        {
            try
            {
                // Gọi hàm cũ của bạn (trả về đối tượng SinhVien)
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

        // 3. Nút "ĐỔI MẬT KHẨU" -> Hiển thị khung nhập mật khẩu
        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            ClearMatKhau();
            pnlDoiMatKhau.Visible = true; // Mở hiện Panel nhập mật khẩu
            txtMatKhauCu.Focus();
        }

        // 4. Nút "LƯU MẬT KHẨU" -> Xử lý lưu mật khẩu mới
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
                pnlDoiMatKhau.Visible = false; // Thu gọn Panel lại
            }
            else
            {
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 5. Nút "HỦY" -> Đóng khung nhập mật khẩu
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
