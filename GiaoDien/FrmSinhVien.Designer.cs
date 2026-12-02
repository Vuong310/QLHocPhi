namespace GiaoDien
{
    partial class frmSinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) 
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtMaSV = new TextBox();
            txtHoTen = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            dtpNgaySinh = new DateTimePicker();
            cmbGioiTinh = new ComboBox();
            txtEmail = new TextBox();
            txtSoDienThoai = new TextBox();
            cmbLopHoc = new ComboBox();
            label8 = new Label();
            txtTimKiem = new TextBox();
            dgvSinhVien = new DataGridView();
            btnThem = new Button();
            btnSua = new Button();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            btnXoa = new Button();
            label9 = new Label();
            cmbMienGiam = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 20);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã sinh viên: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 53);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 1;
            label2.Text = "Họ và tên:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(157, 17);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(262, 27);
            txtMaSV.TabIndex = 2;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(157, 50);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(262, 27);
            txtHoTen.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 88);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 4;
            label3.Text = "Ngày sinh:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 119);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 5;
            label4.Text = "Giới tính:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(496, 20);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 6;
            label5.Text = "Email:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(496, 53);
            label6.Name = "label6";
            label6.Size = new Size(100, 20);
            label6.TabIndex = 7;
            label6.Text = "Số điện thoại:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(496, 87);
            label7.Name = "label7";
            label7.Size = new Size(104, 20);
            label7.TabIndex = 8;
            label7.Text = "Chọn lớp học: ";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(157, 83);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(262, 27);
            dtpNgaySinh.TabIndex = 9;
            // 
            // cmbGioiTinh
            // 
            cmbGioiTinh.FormattingEnabled = true;
            cmbGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cmbGioiTinh.Location = new Point(157, 116);
            cmbGioiTinh.Name = "cmbGioiTinh";
            cmbGioiTinh.Size = new Size(262, 28);
            cmbGioiTinh.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(626, 17);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(262, 27);
            txtEmail.TabIndex = 11;
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(626, 50);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(262, 27);
            txtSoDienThoai.TabIndex = 12;
            // 
            // cmbLopHoc
            // 
            cmbLopHoc.FormattingEnabled = true;
            cmbLopHoc.Location = new Point(626, 84);
            cmbLopHoc.Name = "cmbLopHoc";
            cmbLopHoc.Size = new Size(262, 28);
            cmbLopHoc.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 163);
            label8.Name = "label8";
            label8.Size = new Size(77, 20);
            label8.TabIndex = 14;
            label8.Text = "Tìm kiếm: ";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(157, 160);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(262, 27);
            txtTimKiem.TabIndex = 15;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(27, 228);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(1051, 226);
            dgvSinhVien.TabIndex = 16;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(32, 193);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(63, 29);
            btnThem.TabIndex = 17;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(101, 193);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(63, 29);
            btnSua.TabIndex = 18;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(425, 159);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(85, 29);
            btnTimKiem.TabIndex = 21;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(239, 193);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(90, 29);
            btnLamMoi.TabIndex = 22;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(170, 193);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(63, 29);
            btnXoa.TabIndex = 23;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(496, 121);
            label9.Name = "label9";
            label9.Size = new Size(83, 20);
            label9.TabIndex = 24;
            label9.Text = "Miễn giảm:";
            // 
            // cmbMienGiam
            // 
            cmbMienGiam.FormattingEnabled = true;
            cmbMienGiam.Location = new Point(626, 118);
            cmbMienGiam.Name = "cmbMienGiam";
            cmbMienGiam.Size = new Size(262, 28);
            cmbMienGiam.TabIndex = 25;
            // 
            // frmSinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1123, 489);
            Controls.Add(cmbMienGiam);
            Controls.Add(label9);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnTimKiem);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dgvSinhVien);
            Controls.Add(txtTimKiem);
            Controls.Add(label8);
            Controls.Add(cmbLopHoc);
            Controls.Add(txtSoDienThoai);
            Controls.Add(txtEmail);
            Controls.Add(cmbGioiTinh);
            Controls.Add(dtpNgaySinh);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtHoTen);
            Controls.Add(txtMaSV);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmSinhVien";
            Text = "Sinh viên";
            Load += frmSinhVien_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private DateTimePicker dtpNgaySinh;
        private ComboBox cmbGioiTinh;
        private TextBox txtEmail;
        private TextBox txtSoDienThoai;
        private ComboBox cmbLopHoc;
        private Label label8;
        private TextBox txtTimKiem;
        private DataGridView dgvSinhVien;
        private Button btnThem;
        private Button btnSua;
        private Button button2;
        private Button button3;
        private Button btnTimKiem;
        private Button btnLamMoi;
        private Button btnXoa;
        private Label label9;
        private ComboBox cmbMienGiam;
    }
}