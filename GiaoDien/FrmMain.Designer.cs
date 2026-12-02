#nullable disable
namespace GiaoDien
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnTaiKhoan;
        private System.Windows.Forms.Button btnSinhVien;
        private System.Windows.Forms.Button btnLopHoc;
        private System.Windows.Forms.Button btnMienGiam;
        private System.Windows.Forms.Button btnHocPhi;
        private System.Windows.Forms.Button btnPhieuThu;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Button btnTraCuuHocPhi;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Label lblThongTinUser;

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
            pnlHeader = new Panel();
            lblLogo = new Label();
            btnTaiKhoan = new Button();
            btnSinhVien = new Button();
            btnLopHoc = new Button();
            btnMienGiam = new Button();
            btnHocPhi = new Button();
            btnPhieuThu = new Button();
            btnBaoCao = new Button();
            btnTraCuuHocPhi = new Button();
            lblThongTinUser = new Label();
            btnDangXuat = new Button();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(26, 54, 93);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Controls.Add(btnTaiKhoan);
            pnlHeader.Controls.Add(btnSinhVien);
            pnlHeader.Controls.Add(btnLopHoc);
            pnlHeader.Controls.Add(btnMienGiam);
            pnlHeader.Controls.Add(btnHocPhi);
            pnlHeader.Controls.Add(btnPhieuThu);
            pnlHeader.Controls.Add(btnBaoCao);
            pnlHeader.Controls.Add(btnTraCuuHocPhi);
            pnlHeader.Controls.Add(lblThongTinUser);
            pnlHeader.Controls.Add(btnDangXuat);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(5, 6, 5, 6);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1924, 108);
            pnlHeader.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(28, 40);
            lblLogo.Margin = new Padding(5, 0, 5, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(291, 26);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "HỆ THỐNG QL HỌC PHÍ";
            lblLogo.Click += lblLogo_Click;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.BackColor = Color.FromArgb(26, 54, 93);
            btnTaiKhoan.FlatAppearance.BorderSize = 0;
            btnTaiKhoan.FlatStyle = FlatStyle.Flat;
            btnTaiKhoan.Font = new Font("Times New Roman", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Location = new Point(358, 21);
            btnTaiKhoan.Margin = new Padding(5, 6, 5, 6);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(160, 65);
            btnTaiKhoan.TabIndex = 1;
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.UseVisualStyleBackColor = false;
            btnTaiKhoan.Click += btnTaiKhoan_Click;
            // 
            // btnSinhVien
            // 
            btnSinhVien.BackColor = Color.FromArgb(26, 54, 93);
            btnSinhVien.FlatAppearance.BorderSize = 0;
            btnSinhVien.FlatStyle = FlatStyle.Flat;
            btnSinhVien.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnSinhVien.ForeColor = Color.White;
            btnSinhVien.Location = new Point(528, 21);
            btnSinhVien.Margin = new Padding(5, 6, 5, 6);
            btnSinhVien.Name = "btnSinhVien";
            btnSinhVien.Size = new Size(160, 65);
            btnSinhVien.TabIndex = 2;
            btnSinhVien.Text = "Sinh viên";
            btnSinhVien.UseVisualStyleBackColor = false;
            btnSinhVien.Click += btnSinhVien_Click;
            // 
            // btnLopHoc
            // 
            btnLopHoc.BackColor = Color.FromArgb(26, 54, 93);
            btnLopHoc.FlatAppearance.BorderSize = 0;
            btnLopHoc.FlatStyle = FlatStyle.Flat;
            btnLopHoc.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnLopHoc.ForeColor = Color.White;
            btnLopHoc.Location = new Point(698, 21);
            btnLopHoc.Margin = new Padding(5, 6, 5, 6);
            btnLopHoc.Name = "btnLopHoc";
            btnLopHoc.Size = new Size(147, 65);
            btnLopHoc.TabIndex = 3;
            btnLopHoc.Text = "Lớp học";
            btnLopHoc.UseVisualStyleBackColor = false;
            btnLopHoc.Click += btnLopHoc_Click;
            // 
            // btnMienGiam
            // 
            btnMienGiam.BackColor = Color.FromArgb(26, 54, 93);
            btnMienGiam.FlatAppearance.BorderSize = 0;
            btnMienGiam.FlatStyle = FlatStyle.Flat;
            btnMienGiam.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnMienGiam.ForeColor = Color.White;
            btnMienGiam.Location = new Point(855, 21);
            btnMienGiam.Margin = new Padding(5, 6, 5, 6);
            btnMienGiam.Name = "btnMienGiam";
            btnMienGiam.Size = new Size(160, 65);
            btnMienGiam.TabIndex = 4;
            btnMienGiam.Text = "Miễn giảm";
            btnMienGiam.UseVisualStyleBackColor = false;
            btnMienGiam.Click += btnMienGiam_Click;
            // 
            // btnHocPhi
            // 
            btnHocPhi.BackColor = Color.FromArgb(26, 54, 93);
            btnHocPhi.FlatAppearance.BorderSize = 0;
            btnHocPhi.FlatStyle = FlatStyle.Flat;
            btnHocPhi.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnHocPhi.ForeColor = Color.White;
            btnHocPhi.Location = new Point(1025, 21);
            btnHocPhi.Margin = new Padding(5, 6, 5, 6);
            btnHocPhi.Name = "btnHocPhi";
            btnHocPhi.Size = new Size(147, 65);
            btnHocPhi.TabIndex = 5;
            btnHocPhi.Text = "Học phí";
            btnHocPhi.UseVisualStyleBackColor = false;
            btnHocPhi.Click += btnHocPhi_Click;
            // 
            // btnPhieuThu
            // 
            btnPhieuThu.BackColor = Color.FromArgb(26, 54, 93);
            btnPhieuThu.FlatAppearance.BorderSize = 0;
            btnPhieuThu.FlatStyle = FlatStyle.Flat;
            btnPhieuThu.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnPhieuThu.ForeColor = Color.White;
            btnPhieuThu.Location = new Point(1182, 21);
            btnPhieuThu.Margin = new Padding(5, 6, 5, 6);
            btnPhieuThu.Name = "btnPhieuThu";
            btnPhieuThu.Size = new Size(173, 65);
            btnPhieuThu.TabIndex = 6;
            btnPhieuThu.Text = "Thanh toán";
            btnPhieuThu.UseVisualStyleBackColor = false;
            btnPhieuThu.Click += btnPhieuThu_Click;
            // 
            // btnBaoCao
            // 
            btnBaoCao.BackColor = Color.FromArgb(26, 54, 93);
            btnBaoCao.FlatAppearance.BorderSize = 0;
            btnBaoCao.FlatStyle = FlatStyle.Flat;
            btnBaoCao.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnBaoCao.ForeColor = Color.White;
            btnBaoCao.Location = new Point(1365, 21);
            btnBaoCao.Margin = new Padding(5, 6, 5, 6);
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Size = new Size(153, 65);
            btnBaoCao.TabIndex = 7;
            btnBaoCao.Text = "Báo cáo";
            btnBaoCao.UseVisualStyleBackColor = false;
            btnBaoCao.Click += btnBaoCao_Click;
            // 
            // btnTraCuuHocPhi
            // 
            btnTraCuuHocPhi.BackColor = Color.FromArgb(26, 54, 93);
            btnTraCuuHocPhi.FlatAppearance.BorderSize = 0;
            btnTraCuuHocPhi.FlatStyle = FlatStyle.Flat;
            btnTraCuuHocPhi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTraCuuHocPhi.ForeColor = Color.White;
            btnTraCuuHocPhi.Location = new Point(358, 21);
            btnTraCuuHocPhi.Margin = new Padding(5, 6, 5, 6);
            btnTraCuuHocPhi.Name = "btnTraCuuHocPhi";
            btnTraCuuHocPhi.Size = new Size(200, 65);
            btnTraCuuHocPhi.TabIndex = 8;
            btnTraCuuHocPhi.Text = "Tra cứu HP";
            btnTraCuuHocPhi.UseVisualStyleBackColor = false;
            btnTraCuuHocPhi.Click += btnTraCuuHocPhi_Click;
            // 
            // lblThongTinUser
            // 
            lblThongTinUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblThongTinUser.AutoSize = true;
            lblThongTinUser.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            lblThongTinUser.ForeColor = Color.White;
            lblThongTinUser.Location = new Point(1474, 37);
            lblThongTinUser.Margin = new Padding(5, 0, 5, 0);
            lblThongTinUser.Name = "lblThongTinUser";
            lblThongTinUser.Size = new Size(136, 25);
            lblThongTinUser.TabIndex = 10;
            lblThongTinUser.Text = "User | Vai trò";
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangXuat.BackColor = Color.FromArgb(197, 48, 48);
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Location = new Point(1738, 21);
            btnDangXuat.Margin = new Padding(5, 6, 5, 6);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(160, 65);
            btnDangXuat.TabIndex = 11;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 108);
            pnlContent.Margin = new Padding(5, 6, 5, 6);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1924, 942);
            pnlContent.TabIndex = 1;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1924, 1050);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Margin = new Padding(5, 6, 5, 6);
            MinimumSize = new Size(1692, 1032);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Học phí - Trang chính";
            Load += FrmMain_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }
    }
}