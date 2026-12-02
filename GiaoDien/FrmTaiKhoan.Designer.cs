#nullable disable
namespace GiaoDien
{
    partial class FrmTaiKhoan
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocVaiTro;
        private System.Windows.Forms.ComboBox cboLocVaiTro;
        private System.Windows.Forms.DataGridView dgvTaiKhoan;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            pnlTimKiem = new Panel();
            cboLocVaiTro = new ComboBox();
            lblLocVaiTro = new Label();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            dgvTaiKhoan = new DataGridView();
            grpThongTin = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cboTrangThai = new ComboBox();
            lblTrangThai = new Label();
            cboVaiTro = new ComboBox();
            lblVaiTro = new Label();
            txtMatKhau = new TextBox();
            lblMatKhau = new Label();
            txtTenDangNhap = new TextBox();
            lblTenDangNhap = new Label();
            pnlTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            grpThongTin.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            lblTieuDe.Location = new Point(719, 21);
            lblTieuDe.Margin = new Padding(5, 0, 5, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(310, 32);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN";
            lblTieuDe.Click += lblTieuDe_Click;
            // 
            // pnlTimKiem
            // 
            pnlTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTimKiem.Controls.Add(cboLocVaiTro);
            pnlTimKiem.Controls.Add(lblLocVaiTro);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(lblTimKiem);
            pnlTimKiem.Location = new Point(30, 85);
            pnlTimKiem.Margin = new Padding(5, 6, 5, 6);
            pnlTimKiem.Name = "pnlTimKiem";
            pnlTimKiem.Size = new Size(1327, 69);
            pnlTimKiem.TabIndex = 1;
            // 
            // cboLocVaiTro
            // 
            cboLocVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocVaiTro.Location = new Point(893, 13);
            cboLocVaiTro.Margin = new Padding(5, 6, 5, 6);
            cboLocVaiTro.Name = "cboLocVaiTro";
            cboLocVaiTro.Size = new Size(247, 33);
            cboLocVaiTro.TabIndex = 3;
            cboLocVaiTro.SelectedIndexChanged += cboLocVaiTro_SelectedIndexChanged;
            // 
            // lblLocVaiTro
            // 
            lblLocVaiTro.AutoSize = true;
            lblLocVaiTro.Font = new Font("Times New Roman", 10F);
            lblLocVaiTro.Location = new Point(814, 19);
            lblLocVaiTro.Margin = new Padding(5, 0, 5, 0);
            lblLocVaiTro.Name = "lblLocVaiTro";
            lblLocVaiTro.Size = new Size(69, 22);
            lblLocVaiTro.TabIndex = 2;
            lblLocVaiTro.Text = "Vai trò:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(336, 15);
            txtTimKiem.Margin = new Padding(5, 6, 5, 6);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(397, 31);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Times New Roman", 10F);
            lblTimKiem.Location = new Point(235, 19);
            lblTimKiem.Margin = new Padding(5, 0, 5, 0);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(91, 22);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // dgvTaiKhoan
            // 
            dgvTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTaiKhoan.ColumnHeadersHeight = 34;
            dgvTaiKhoan.Location = new Point(30, 165);
            dgvTaiKhoan.Margin = new Padding(5, 6, 5, 6);
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.RowHeadersWidth = 62;
            dgvTaiKhoan.Size = new Size(839, 885);
            dgvTaiKhoan.TabIndex = 2;
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(cboTrangThai);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(cboVaiTro);
            grpThongTin.Controls.Add(lblVaiTro);
            grpThongTin.Controls.Add(txtMatKhau);
            grpThongTin.Controls.Add(lblMatKhau);
            grpThongTin.Controls.Add(txtTenDangNhap);
            grpThongTin.Controls.Add(lblTenDangNhap);
            grpThongTin.Font = new Font("Times New Roman", 10F);
            grpThongTin.Location = new Point(893, 165);
            grpThongTin.Margin = new Padding(5, 6, 5, 6);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(5, 6, 5, 6);
            grpThongTin.Size = new Size(464, 885);
            grpThongTin.TabIndex = 3;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin tài khoản";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(252, 568);
            btnLamMoi.Margin = new Padding(5, 6, 5, 6);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(150, 34);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(65, 568);
            btnXoa.Margin = new Padding(5, 6, 5, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(150, 34);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(252, 508);
            btnSua.Margin = new Padding(5, 6, 5, 6);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(150, 34);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(65, 508);
            btnThem.Margin = new Padding(5, 6, 5, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 34);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Location = new Point(30, 415);
            cboTrangThai.Margin = new Padding(5, 6, 5, 6);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(400, 30);
            cboTrangThai.TabIndex = 7;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(30, 377);
            lblTrangThai.Margin = new Padding(5, 0, 5, 0);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(95, 22);
            lblTrangThai.TabIndex = 6;
            lblTrangThai.Text = "Trạng thái:";
            // 
            // cboVaiTro
            // 
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Location = new Point(30, 312);
            cboVaiTro.Margin = new Padding(5, 6, 5, 6);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(400, 30);
            cboVaiTro.TabIndex = 5;
            // 
            // lblVaiTro
            // 
            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(30, 273);
            lblVaiTro.Margin = new Padding(5, 0, 5, 0);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Size = new Size(69, 22);
            lblVaiTro.TabIndex = 4;
            lblVaiTro.Text = "Vai trò:";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(30, 208);
            txtMatKhau.Margin = new Padding(5, 6, 5, 6);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(400, 30);
            txtMatKhau.TabIndex = 3;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(30, 169);
            lblMatKhau.Margin = new Padding(5, 0, 5, 0);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(235, 22);
            lblMatKhau.TabIndex = 2;
            lblMatKhau.Text = "Mật khẩu (bỏ trống nếu giữ):";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(30, 104);
            txtTenDangNhap.Margin = new Padding(5, 6, 5, 6);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(400, 30);
            txtTenDangNhap.TabIndex = 1;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(30, 65);
            lblTenDangNhap.Margin = new Padding(5, 0, 5, 0);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(130, 22);
            lblTenDangNhap.TabIndex = 0;
            lblTenDangNhap.Text = "Tên đăng nhập:";
            // 
            // FrmTaiKhoan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1433, 1050);
            Controls.Add(grpThongTin);
            Controls.Add(dgvTaiKhoan);
            Controls.Add(pnlTimKiem);
            Controls.Add(lblTieuDe);
            Margin = new Padding(5, 6, 5, 6);
            Name = "FrmTaiKhoan";
            Text = "Quản lý Tài khoản";
            Load += FrmTaiKhoan_Load;
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).EndInit();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}