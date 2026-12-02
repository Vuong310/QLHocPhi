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
            pnlHeader = new System.Windows.Forms.Panel();
            lblLogo = new System.Windows.Forms.Label();
            btnTaiKhoan = new System.Windows.Forms.Button();
            btnSinhVien = new System.Windows.Forms.Button();
            btnLopHoc = new System.Windows.Forms.Button();
            btnMienGiam = new System.Windows.Forms.Button();
            btnHocPhi = new System.Windows.Forms.Button();
            btnPhieuThu = new System.Windows.Forms.Button();
            btnBaoCao = new System.Windows.Forms.Button();
            btnTraCuuHocPhi = new System.Windows.Forms.Button();
            lblThongTinUser = new System.Windows.Forms.Label();
            btnDangXuat = new System.Windows.Forms.Button();
            pnlContent = new System.Windows.Forms.Panel();
            pnlHeader.SuspendLayout();
            SuspendLayout();

            // pnlHeader (#1A365D)
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(26, 54, 93);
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
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(1280, 56);
            pnlHeader.TabIndex = 0;

            // lblLogo
            lblLogo.AutoSize = true;
            lblLogo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblLogo.ForeColor = System.Drawing.Color.White;
            lblLogo.Location = new System.Drawing.Point(16, 18);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new System.Drawing.Size(185, 19);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "HỆ THỐNG QL HỌC PHÍ";
            lblLogo.Click += lblLogo_Click;

            // btnTaiKhoan
            btnTaiKhoan.BackColor = System.Drawing.Color.FromArgb(26, 54, 93);
            btnTaiKhoan.FlatAppearance.BorderSize = 0;
            btnTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnTaiKhoan.ForeColor = System.Drawing.Color.White;
            btnTaiKhoan.Location = new System.Drawing.Point(215, 11);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new System.Drawing.Size(96, 34);
            btnTaiKhoan.TabIndex = 1;
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.UseVisualStyleBackColor = false;
            btnTaiKhoan.Click += btnTaiKhoan_Click;

            // btnSinhVien
            btnSinhVien.BackColor = System.Drawing.Color.FromArgb(26, 54, 93);
            btnSinhVien.FlatAppearance.BorderSize = 0;
            btnSinhVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSinhVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnSinhVien.ForeColor = System.Drawing.Color.White;
            btnSinhVien.Location = new System.Drawing.Point(317, 11);
            btnSinhVien.Name = "btnSinhVien";
            btnSinhVien.Size = new System.Drawing.Size(96, 34);
            btnSinhVien.TabIndex = 2;
            btnSinhVien.Text = "Sinh viên";
            btnSinhVien.UseVisualStyleBackColor = false;
            btnSinhVien.Click += btnSinhVien_Click;

            // btnLopHoc
            btnLopHoc.BackColor = System.Drawing.Color.FromArgb(26, 54, 93);
            btnLopHoc.FlatAppearance.BorderSize = 0;
            btnLopHoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLopHoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnLopHoc.ForeColor = System.Drawing.Color.White;
            btnLopHoc.Location = new System.Drawing.Point(419, 11);
            btnLopHoc.Name = "btnLopHoc";
            btnLopHoc.Size = new System.Drawing.Size(88, 34);
            btnLopHoc.TabIndex = 3;
            btnLopHoc.Text = "Lớp học";
            btnLopHoc.UseVisualStyleBackColor = false;
            btnLopHoc.Click += btnLopHoc_Click;

            // btnMienGiam
            btnMienGiam.BackColor = System.Drawing.Color.FromArgb(26, 54, 93);
            btnMienGiam.FlatAppearance.BorderSize = 0;
            btnLopHoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMienGiam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMienGiam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnMienGiam.ForeColor = System.Drawing.Color.White;
            btnMienGiam.Location = new System.Drawing.Point(513, 11);
            btnMienGiam.Name = "btnMienGiam";
            btnMienGiam.Size = new System.Drawing.Size(96, 34);
            btnMienGiam.TabIndex = 4;
            btnMienGiam.Text = "Miễn giảm";
            btnMienGiam.UseVisualStyleBackColor = false;
            btnMienGiam.Click += btnMienGiam_Click;

            // btnHocPhi
            btnHocPhi.BackColor = System.Drawing.Color.FromArgb(26, 54, 93);
            btnHocPhi.FlatAppearance.BorderSize = 0;
            btnHocPhi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnHocPhi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnHocPhi.ForeColor = System.Drawing.Color.White;
            btnHocPhi.Location = new System.Drawing.Point(615, 11);
            btnHocPhi.Name = "btnHocPhi";
            btnHocPhi.Size = new System.Drawing.Size(88, 34);
            btnHocPhi.TabIndex = 5;
            btnHocPhi.Text = "Học phí";
            btnHocPhi.UseVisualStyleBackColor = false;
            btnHocPhi.Click += btnHocPhi_Click;

            // btnPhieuThu
            btnPhieuThu.BackColor = System.Drawing.Color.FromArgb(43, 108, 176);
            btnPhieuThu.FlatAppearance.BorderSize = 0;
            btnPhieuThu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPhieuThu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnPhieuThu.ForeColor = System.Drawing.Color.White;
            btnPhieuThu.Location = new System.Drawing.Point(709, 11);
            btnPhieuThu.Name = "btnPhieuThu";
            btnPhieuThu.Size = new System.Drawing.Size(104, 34);
            btnPhieuThu.TabIndex = 6;
            btnPhieuThu.Text = "Thanh toán";
            btnPhieuThu.UseVisualStyleBackColor = false;
            btnPhieuThu.Click += btnPhieuThu_Click;

            // btnBaoCao
            btnBaoCao.BackColor = System.Drawing.Color.FromArgb(26, 54, 93);
            btnBaoCao.FlatAppearance.BorderSize = 0;
            btnBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBaoCao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnBaoCao.ForeColor = System.Drawing.Color.White;
            btnBaoCao.Location = new System.Drawing.Point(819, 11);
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Size = new System.Drawing.Size(92, 34);
            btnBaoCao.TabIndex = 7;
            btnBaoCao.Text = "Báo cáo";
            btnBaoCao.UseVisualStyleBackColor = false;
            btnBaoCao.Click += btnBaoCao_Click;

            // btnTraCuuHocPhi
            btnTraCuuHocPhi.BackColor = System.Drawing.Color.FromArgb(26, 54, 93);
            btnTraCuuHocPhi.FlatAppearance.BorderSize = 0;
            btnTraCuuHocPhi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTraCuuHocPhi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnTraCuuHocPhi.ForeColor = System.Drawing.Color.White;
            btnTraCuuHocPhi.Location = new System.Drawing.Point(215, 11);
            btnTraCuuHocPhi.Name = "btnTraCuuHocPhi";
            btnTraCuuHocPhi.Size = new System.Drawing.Size(120, 34);
            btnTraCuuHocPhi.TabIndex = 8;
            btnTraCuuHocPhi.Text = "Tra cứu HP";
            btnTraCuuHocPhi.UseVisualStyleBackColor = false;
            btnTraCuuHocPhi.Click += btnTraCuuHocPhi_Click;

            // lblThongTinUser
            lblThongTinUser.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblThongTinUser.AutoSize = true;
            lblThongTinUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblThongTinUser.ForeColor = System.Drawing.Color.White;
            lblThongTinUser.Location = new System.Drawing.Point(1010, 19);
            lblThongTinUser.Name = "lblThongTinUser";
            lblThongTinUser.Size = new System.Drawing.Size(130, 17);
            lblThongTinUser.TabIndex = 10;
            lblThongTinUser.Text = "User | Vai trò";

            // btnDangXuat
            btnDangXuat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnDangXuat.BackColor = System.Drawing.Color.FromArgb(197, 48, 48);
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnDangXuat.ForeColor = System.Drawing.Color.White;
            btnDangXuat.Location = new System.Drawing.Point(1168, 11);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new System.Drawing.Size(96, 34);
            btnDangXuat.TabIndex = 11;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;

            // pnlContent (#F8FAFC)
            pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(0, 56);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new System.Drawing.Size(1280, 664);
            pnlContent.TabIndex = 1;

            // FrmMain
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            ClientSize = new System.Drawing.Size(1280, 720);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            MinimumSize = new System.Drawing.Size(1024, 600);
            Name = "FrmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Học phí - Trang chính";
            Load += FrmMain_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }
    }
}