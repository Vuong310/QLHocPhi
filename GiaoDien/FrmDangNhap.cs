#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using NghiepVu;

namespace GiaoDien
{
    public partial class FrmDangNhap : Form
    {
        private readonly TaiKhoanBLL _taiKhoanBLL = new TaiKhoanBLL();

        public FrmDangNhap()
        {
            InitializeComponent();
            Style.Apply(this);

            // Tô màu đỏ cho nút Thoát sau khi Style.Apply đặt nền PrimaryNavy
            btnThoat.BackColor = Style.DangerRed;
            btnThoat.ForeColor = Color.White;

            this.AcceptButton = btnDangNhap;
            this.CancelButton = btnThoat;
            txtMatKhau.UseSystemPasswordChar = true;
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (_taiKhoanBLL.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text, out string thongBao))
            {
                this.Hide();

                using (var frmMain = new FrmMain())
                {
                    frmMain.ShowDialog();
                }

                // Khi đóng hoặc đăng xuất khỏi FrmMain thì quay lại form đăng nhập
                PhienDangNhap.DangXuat();
                txtMatKhau.Clear();
                txtTenDangNhap.Focus();
                this.Show();
            }
            else
            {
                MessageBox.Show(thongBao, "Thông báo đăng nhập",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.SelectAll();
                txtMatKhau.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblPhuDe_Click(object sender, EventArgs e)
        {

        }
    }
}