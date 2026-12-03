namespace GiaoDien
{
    partial class frmHoSoCaNhan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHoSo = new System.Windows.Forms.Panel();
            this.lblSubHoSo = new System.Windows.Forms.Label();
            this.tlpThongTin = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCot1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtGioiTinh = new System.Windows.Forms.TextBox();
            this.pnlCot2 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMucMienGiam = new System.Windows.Forms.TextBox();
            this.btnDoiMatKhau = new System.Windows.Forms.Button();
            this.pnlDoiMatKhau = new System.Windows.Forms.Panel();
            this.lblSubMatKhau = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMatKhauCu = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtXacNhanMatKhau = new System.Windows.Forms.TextBox();
            this.btnLuuMatKhau = new System.Windows.Forms.Button();
            this.btnHuyDoiMK = new System.Windows.Forms.Button();

            this.tlpChinh.SuspendLayout();
            this.pnlHoSo.SuspendLayout();
            this.tlpThongTin.SuspendLayout();
            this.pnlCot1.SuspendLayout();
            this.pnlCot2.SuspendLayout();
            this.pnlDoiMatKhau.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTieuDe.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1008, 34);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpChinh (Co giãn lấp đầy toàn bộ chiều ngang và chiều cao Form)
            // 
            this.tlpChinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpChinh.ColumnCount = 2;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpChinh.Controls.Add(this.pnlHoSo, 0, 0);
            this.tlpChinh.Controls.Add(this.pnlDoiMatKhau, 1, 0);
            this.tlpChinh.Location = new System.Drawing.Point(24, 58);
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 1;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(960, 425);
            this.tlpChinh.TabIndex = 1;
            // 
            // pnlHoSo (Khung bên trái 60%)
            // 
            this.pnlHoSo.BackColor = System.Drawing.Color.White;
            this.pnlHoSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHoSo.Controls.Add(this.btnDoiMatKhau);
            this.pnlHoSo.Controls.Add(this.tlpThongTin);
            this.pnlHoSo.Controls.Add(this.lblSubHoSo);
            this.pnlHoSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHoSo.Location = new System.Drawing.Point(0, 0);
            this.pnlHoSo.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlHoSo.Name = "pnlHoSo";
            this.pnlHoSo.Padding = new System.Windows.Forms.Padding(20, 14, 20, 18);
            this.pnlHoSo.Size = new System.Drawing.Size(564, 425);
            this.pnlHoSo.TabIndex = 0;
            // 
            // lblSubHoSo
            // 
            this.lblSubHoSo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubHoSo.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold);
            this.lblSubHoSo.Location = new System.Drawing.Point(20, 14);
            this.lblSubHoSo.Name = "lblSubHoSo";
            this.lblSubHoSo.Size = new System.Drawing.Size(522, 30);
            this.lblSubHoSo.TabIndex = 0;
            this.lblSubHoSo.Text = "HỒ SƠ SINH VIÊN";
            this.lblSubHoSo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpThongTin (Chia 2 cột thông tin 50% - 50% tự giãn theo chiều ngang)
            // 
            this.tlpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpThongTin.ColumnCount = 2;
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpThongTin.Controls.Add(this.pnlCot1, 0, 0);
            this.tlpThongTin.Controls.Add(this.pnlCot2, 1, 0);
            this.tlpThongTin.Location = new System.Drawing.Point(20, 52);
            this.tlpThongTin.Name = "tlpThongTin";
            this.tlpThongTin.RowCount = 1;
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThongTin.Size = new System.Drawing.Size(522, 300);
            this.tlpThongTin.TabIndex = 1;
            // 
            // pnlCot1
            // 
            this.pnlCot1.Controls.Add(this.txtGioiTinh);
            this.pnlCot1.Controls.Add(this.label4);
            this.pnlCot1.Controls.Add(this.dtpNgaySinh);
            this.pnlCot1.Controls.Add(this.label3);
            this.pnlCot1.Controls.Add(this.txtHoTen);
            this.pnlCot1.Controls.Add(this.label2);
            this.pnlCot1.Controls.Add(this.txtMaSV);
            this.pnlCot1.Controls.Add(this.label1);
            this.pnlCot1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCot1.Location = new System.Drawing.Point(0, 0);
            this.pnlCot1.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlCot1.Name = "pnlCot1";
            this.pnlCot1.Size = new System.Drawing.Size(249, 300);
            this.pnlCot1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(0, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã sinh viên:";
            // 
            // txtMaSV
            // 
            this.txtMaSV.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMaSV.Location = new System.Drawing.Point(0, 32);
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.ReadOnly = true;
            this.txtMaSV.Size = new System.Drawing.Size(249, 28);
            this.txtMaSV.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(0, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Họ và tên:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHoTen.Location = new System.Drawing.Point(0, 102);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.ReadOnly = true;
            this.txtHoTen.Size = new System.Drawing.Size(249, 28);
            this.txtHoTen.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(0, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgaySinh.Enabled = false;
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgaySinh.Location = new System.Drawing.Point(0, 172);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(249, 28);
            this.dtpNgaySinh.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(0, 216);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Giới tính:";
            // 
            // txtGioiTinh
            // 
            this.txtGioiTinh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGioiTinh.Location = new System.Drawing.Point(0, 242);
            this.txtGioiTinh.Name = "txtGioiTinh";
            this.txtGioiTinh.ReadOnly = true;
            this.txtGioiTinh.Size = new System.Drawing.Size(249, 28);
            this.txtGioiTinh.TabIndex = 7;
            // 
            // pnlCot2
            // 
            this.pnlCot2.Controls.Add(this.txtMucMienGiam);
            this.pnlCot2.Controls.Add(this.label8);
            this.pnlCot2.Controls.Add(this.txtSoDienThoai);
            this.pnlCot2.Controls.Add(this.label6);
            this.pnlCot2.Controls.Add(this.txtEmail);
            this.pnlCot2.Controls.Add(this.label5);
            this.pnlCot2.Controls.Add(this.txtTenLop);
            this.pnlCot2.Controls.Add(this.label7);
            this.pnlCot2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCot2.Location = new System.Drawing.Point(273, 0);
            this.pnlCot2.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.pnlCot2.Name = "pnlCot2";
            this.pnlCot2.Size = new System.Drawing.Size(249, 300);
            this.pnlCot2.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(0, 6);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Lớp học:";
            // 
            // txtTenLop
            // 
            this.txtTenLop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenLop.Location = new System.Drawing.Point(0, 32);
            this.txtTenLop.Name = "txtTenLop";
            this.txtTenLop.ReadOnly = true;
            this.txtTenLop.Size = new System.Drawing.Size(249, 28);
            this.txtTenLop.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(0, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.Location = new System.Drawing.Point(0, 102);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Size = new System.Drawing.Size(249, 28);
            this.txtEmail.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(0, 146);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 20);
            this.label6.TabIndex = 4;
            this.label6.Text = "Số điện thoại:";
            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoDienThoai.Location = new System.Drawing.Point(0, 172);
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.ReadOnly = true;
            this.txtSoDienThoai.Size = new System.Drawing.Size(249, 28);
            this.txtSoDienThoai.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(0, 216);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(116, 20);
            this.label8.TabIndex = 6;
            this.label8.Text = "Mức miễn giảm:";
            // 
            // txtMucMienGiam
            // 
            this.txtMucMienGiam.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMucMienGiam.Location = new System.Drawing.Point(0, 242);
            this.txtMucMienGiam.Name = "txtMucMienGiam";
            this.txtMucMienGiam.ReadOnly = true;
            this.txtMucMienGiam.Size = new System.Drawing.Size(249, 28);
            this.txtMucMienGiam.TabIndex = 7;
            // 
            // btnDoiMatKhau
            // 
            this.btnDoiMatKhau.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnDoiMatKhau.Location = new System.Drawing.Point(190, 360);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(180, 38);
            this.btnDoiMatKhau.TabIndex = 2;
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.UseVisualStyleBackColor = true;
            this.btnDoiMatKhau.Click += new System.EventHandler(this.btnDoiMatKhau_Click);
            // 
            // pnlDoiMatKhau (Khung bên phải 40% tự giãn đồng đều)
            // 
            this.pnlDoiMatKhau.BackColor = System.Drawing.Color.White;
            this.pnlDoiMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDoiMatKhau.Controls.Add(this.btnHuyDoiMK);
            this.pnlDoiMatKhau.Controls.Add(this.btnLuuMatKhau);
            this.pnlDoiMatKhau.Controls.Add(this.txtXacNhanMatKhau);
            this.pnlDoiMatKhau.Controls.Add(this.label11);
            this.pnlDoiMatKhau.Controls.Add(this.txtMatKhauMoi);
            this.pnlDoiMatKhau.Controls.Add(this.label10);
            this.pnlDoiMatKhau.Controls.Add(this.txtMatKhauCu);
            this.pnlDoiMatKhau.Controls.Add(this.label9);
            this.pnlDoiMatKhau.Controls.Add(this.lblSubMatKhau);
            this.pnlDoiMatKhau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDoiMatKhau.Location = new System.Drawing.Point(588, 0);
            this.pnlDoiMatKhau.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.pnlDoiMatKhau.Name = "pnlDoiMatKhau";
            this.pnlDoiMatKhau.Padding = new System.Windows.Forms.Padding(24, 14, 24, 18);
            this.pnlDoiMatKhau.Size = new System.Drawing.Size(372, 425);
            this.pnlDoiMatKhau.TabIndex = 1;
            // 
            // lblSubMatKhau
            // 
            this.lblSubMatKhau.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubMatKhau.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold);
            this.lblSubMatKhau.Location = new System.Drawing.Point(24, 14);
            this.lblSubMatKhau.Name = "lblSubMatKhau";
            this.lblSubMatKhau.Size = new System.Drawing.Size(322, 30);
            this.lblSubMatKhau.TabIndex = 0;
            this.lblSubMatKhau.Text = "ĐỔI MẬT KHẨU TÀI KHOẢN";
            this.lblSubMatKhau.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(24, 58);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(92, 20);
            this.label9.TabIndex = 1;
            this.label9.Text = "Mật khẩu cũ:";
            // 
            // txtMatKhauCu
            // 
            this.txtMatKhauCu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMatKhauCu.Location = new System.Drawing.Point(24, 84);
            this.txtMatKhauCu.Name = "txtMatKhauCu";
            this.txtMatKhauCu.Size = new System.Drawing.Size(322, 28);
            this.txtMatKhauCu.TabIndex = 2;
            this.txtMatKhauCu.UseSystemPasswordChar = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(24, 128);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(103, 20);
            this.label10.TabIndex = 3;
            this.label10.Text = "Mật khẩu mới:";
            // 
            // txtMatKhauMoi
            // 
            this.txtMatKhauMoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMatKhauMoi.Location = new System.Drawing.Point(24, 154);
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(322, 28);
            this.txtMatKhauMoi.TabIndex = 4;
            this.txtMatKhauMoi.UseSystemPasswordChar = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Times New Roman", 9.5F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(24, 198);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(167, 20);
            this.label11.TabIndex = 5;
            this.label11.Text = "Xác nhận mật khẩu mới:";
            // 
            // txtXacNhanMatKhau
            // 
            this.txtXacNhanMatKhau.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXacNhanMatKhau.Location = new System.Drawing.Point(24, 224);
            this.txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            this.txtXacNhanMatKhau.Size = new System.Drawing.Size(322, 28);
            this.txtXacNhanMatKhau.TabIndex = 6;
            this.txtXacNhanMatKhau.UseSystemPasswordChar = true;
            // 
            // btnLuuMatKhau
            // 
            this.btnLuuMatKhau.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnLuuMatKhau.Location = new System.Drawing.Point(34, 294);
            this.btnLuuMatKhau.Name = "btnLuuMatKhau";
            this.btnLuuMatKhau.Size = new System.Drawing.Size(145, 38);
            this.btnLuuMatKhau.TabIndex = 7;
            this.btnLuuMatKhau.Text = "Lưu mật khẩu";
            this.btnLuuMatKhau.UseVisualStyleBackColor = true;
            this.btnLuuMatKhau.Click += new System.EventHandler(this.btnLuuMatKhau_Click);
            // 
            // btnHuyDoiMK
            // 
            this.btnHuyDoiMK.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnHuyDoiMK.Location = new System.Drawing.Point(194, 294);
            this.btnHuyDoiMK.Name = "btnHuyDoiMK";
            this.btnHuyDoiMK.Size = new System.Drawing.Size(145, 38);
            this.btnHuyDoiMK.TabIndex = 8;
            this.btnHuyDoiMK.Text = "Hủy";
            this.btnHuyDoiMK.UseVisualStyleBackColor = true;
            this.btnHuyDoiMK.Click += new System.EventHandler(this.btnHuyDoiMK_Click);
            // 
            // frmHoSoCaNhan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 505);
            this.Controls.Add(this.tlpChinh);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.Name = "frmHoSoCaNhan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin cá nhân";
            this.Load += new System.EventHandler(this.frmHoSoCaNhan_Load);
            this.tlpChinh.ResumeLayout(false);
            this.pnlHoSo.ResumeLayout(false);
            this.tlpThongTin.ResumeLayout(false);
            this.pnlCot1.ResumeLayout(false);
            this.pnlCot1.PerformLayout();
            this.pnlCot2.ResumeLayout(false);
            this.pnlCot2.PerformLayout();
            this.pnlDoiMatKhau.ResumeLayout(false);
            this.pnlDoiMatKhau.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private System.Windows.Forms.Panel pnlHoSo;
        private System.Windows.Forms.Label lblSubHoSo;
        private System.Windows.Forms.TableLayoutPanel tlpThongTin;
        private System.Windows.Forms.Panel pnlCot1;
        private System.Windows.Forms.Panel pnlCot2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtGioiTinh;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.TextBox txtTenLop;
        private System.Windows.Forms.TextBox txtMucMienGiam;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Button btnDoiMatKhau;
        private System.Windows.Forms.Panel pnlDoiMatKhau;
        private System.Windows.Forms.Label lblSubMatKhau;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMatKhauCu;
        private System.Windows.Forms.Button btnHuyDoiMK;
        private System.Windows.Forms.Button btnLuuMatKhau;
        private System.Windows.Forms.TextBox txtXacNhanMatKhau;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
        private System.Windows.Forms.Label label11;
    }
}