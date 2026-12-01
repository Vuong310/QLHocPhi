namespace GiaoDien
{
    partial class FrmSinhVien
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 32);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã sinh viên: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 65);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 1;
            label2.Text = "Họ và tên:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(160, 29);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(189, 27);
            txtMaSV.TabIndex = 2;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(160, 62);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(189, 27);
            txtHoTen.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 100);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 4;
            label3.Text = "Ngày sinh:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 131);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 5;
            label4.Text = "Giới tính:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 165);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 6;
            label5.Text = "Email:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 198);
            label6.Name = "label6";
            label6.Size = new Size(100, 20);
            label6.TabIndex = 7;
            label6.Text = "Số điện thoại:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(30, 232);
            label7.Name = "label7";
            label7.Size = new Size(104, 20);
            label7.TabIndex = 8;
            label7.Text = "Chọn lớp học: ";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(160, 95);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(189, 27);
            dtpNgaySinh.TabIndex = 9;
            // 
            // cmbGioiTinh
            // 
            cmbGioiTinh.FormattingEnabled = true;
            cmbGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cmbGioiTinh.Location = new Point(160, 128);
            cmbGioiTinh.Name = "cmbGioiTinh";
            cmbGioiTinh.Size = new Size(189, 28);
            cmbGioiTinh.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(160, 162);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(189, 27);
            txtEmail.TabIndex = 11;
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(160, 195);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(189, 27);
            txtSoDienThoai.TabIndex = 12;
            // 
            // cmbLopHoc
            // 
            cmbLopHoc.FormattingEnabled = true;
            cmbLopHoc.Items.AddRange(new object[] { "Nam", "Nữ" });
            cmbLopHoc.Location = new Point(160, 229);
            cmbLopHoc.Name = "cmbLopHoc";
            cmbLopHoc.Size = new Size(189, 28);
            cmbLopHoc.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(30, 281);
            label8.Name = "label8";
            label8.Size = new Size(77, 20);
            label8.TabIndex = 14;
            label8.Text = "Tìm kiếm: ";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(160, 278);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(189, 27);
            txtTimKiem.TabIndex = 15;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(376, 29);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(292, 193);
            dgvSinhVien.TabIndex = 16;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(376, 243);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(63, 29);
            btnThem.TabIndex = 17;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // button1
            // 
            button1.Location = new Point(445, 242);
            button1.Name = "button1";
            button1.Size = new Size(63, 29);
            button1.TabIndex = 18;
            button1.Text = "Sửa";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnSua_Click;
            // 
            // button2
            // 
            button2.Location = new Point(514, 243);
            button2.Name = "button2";
            button2.Size = new Size(63, 29);
            button2.TabIndex = 19;
            button2.Text = "Xóa";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnXoa_Click;
            // 
            // button3
            // 
            button3.Location = new Point(376, 278);
            button3.Name = "button3";
            button3.Size = new Size(139, 29);
            button3.TabIndex = 20;
            button3.Text = "Phân / Đổi lớp";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnPhanLop_Click;
            // 
            // button4
            // 
            button4.Location = new Point(583, 242);
            button4.Name = "button4";
            button4.Size = new Size(85, 29);
            button4.TabIndex = 21;
            button4.Text = "Tìm kiếm";
            button4.UseVisualStyleBackColor = true;
            button4.Click += btnTimKiem_Click;
            // 
            // button5
            // 
            button5.Location = new Point(529, 278);
            button5.Name = "button5";
            button5.Size = new Size(139, 29);
            button5.TabIndex = 22;
            button5.Text = "Làm mới / Hủy";
            button5.UseVisualStyleBackColor = true;
            button5.Click += btnLamMoi_Click;
            // 
            // FrmSinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(814, 353);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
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
            Name = "FrmSinhVien";
            Text = "Sinh viên";
            Load += FrmSinhVien_Load;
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
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}