namespace GiaoDien
{
    partial class frmSinhVien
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
            pnlInput = new Panel();
            grpThongTin = new GroupBox();
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            cmbGioiTinh = new ComboBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblSoDienThoai = new Label();
            txtSoDienThoai = new TextBox();
            lblLopHoc = new Label();
            cmbLopHoc = new ComboBox();
            lblMienGiam = new Label();
            cmbMienGiam = new ComboBox();
            pnlToolBar = new Panel();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            pnlGrid = new Panel();
            grpDanhSach = new GroupBox();
            dgvSinhVien = new DataGridView();
            pnlInput.SuspendLayout();
            grpThongTin.SuspendLayout();
            pnlToolBar.SuspendLayout();
            pnlGrid.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // pnlInput
            // 
            pnlInput.Controls.Add(grpThongTin);
            pnlInput.Dock = DockStyle.Top;
            pnlInput.Location = new Point(14, 16);
            pnlInput.Margin = new Padding(4, 5, 4, 5);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(1572, 250);
            pnlInput.TabIndex = 0;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(cmbGioiTinh);
            grpThongTin.Controls.Add(lblEmail);
            grpThongTin.Controls.Add(txtEmail);
            grpThongTin.Controls.Add(lblSoDienThoai);
            grpThongTin.Controls.Add(txtSoDienThoai);
            grpThongTin.Controls.Add(lblLopHoc);
            grpThongTin.Controls.Add(cmbLopHoc);
            grpThongTin.Controls.Add(lblMienGiam);
            grpThongTin.Controls.Add(cmbMienGiam);
            grpThongTin.Dock = DockStyle.Fill;
            grpThongTin.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpThongTin.Location = new Point(0, 0);
            grpThongTin.Margin = new Padding(4, 5, 4, 5);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(4, 5, 4, 5);
            grpThongTin.Size = new Size(1572, 250);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "THÔNG TIN SINH VIÊN";
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Font = new Font("Segoe UI", 9F);
            lblMaSV.Location = new Point(29, 50);
            lblMaSV.Margin = new Padding(4, 0, 4, 0);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(115, 25);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã sinh viên:";
            // 
            // txtMaSV
            // 
            txtMaSV.Font = new Font("Segoe UI", 9F);
            txtMaSV.Location = new Point(171, 45);
            txtMaSV.Margin = new Padding(4, 5, 4, 5);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(542, 31);
            txtMaSV.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F);
            lblHoTen.Location = new Point(29, 100);
            lblHoTen.Margin = new Padding(4, 0, 4, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(93, 25);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ và tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 9F);
            txtHoTen.Location = new Point(171, 95);
            txtHoTen.Margin = new Padding(4, 5, 4, 5);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(542, 31);
            txtHoTen.TabIndex = 3;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9F);
            lblNgaySinh.Location = new Point(29, 150);
            lblNgaySinh.Margin = new Padding(4, 0, 4, 0);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(95, 25);
            lblNgaySinh.TabIndex = 4;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Font = new Font("Segoe UI", 9F);
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(171, 145);
            dtpNgaySinh.Margin = new Padding(4, 5, 4, 5);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(542, 31);
            dtpNgaySinh.TabIndex = 5;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9F);
            lblGioiTinh.Location = new Point(29, 200);
            lblGioiTinh.Margin = new Padding(4, 0, 4, 0);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(82, 25);
            lblGioiTinh.TabIndex = 6;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // cmbGioiTinh
            // 
            cmbGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGioiTinh.Font = new Font("Segoe UI", 9F);
            cmbGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cmbGioiTinh.Location = new Point(171, 195);
            cmbGioiTinh.Margin = new Padding(4, 5, 4, 5);
            cmbGioiTinh.Name = "cmbGioiTinh";
            cmbGioiTinh.Size = new Size(542, 33);
            cmbGioiTinh.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.Location = new Point(772, 50);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 25);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(930, 45);
            txtEmail.Margin = new Padding(4, 5, 4, 5);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(613, 31);
            txtEmail.TabIndex = 9;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Font = new Font("Segoe UI", 9F);
            lblSoDienThoai.Location = new Point(772, 100);
            lblSoDienThoai.Margin = new Padding(4, 0, 4, 0);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(121, 25);
            lblSoDienThoai.TabIndex = 10;
            lblSoDienThoai.Text = "Số điện thoại:";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSoDienThoai.Font = new Font("Segoe UI", 9F);
            txtSoDienThoai.Location = new Point(930, 95);
            txtSoDienThoai.Margin = new Padding(4, 5, 4, 5);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(613, 31);
            txtSoDienThoai.TabIndex = 11;
            // 
            // lblLopHoc
            // 
            lblLopHoc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLopHoc.AutoSize = true;
            lblLopHoc.Font = new Font("Segoe UI", 9F);
            lblLopHoc.Location = new Point(772, 150);
            lblLopHoc.Margin = new Padding(4, 0, 4, 0);
            lblLopHoc.Name = "lblLopHoc";
            lblLopHoc.Size = new Size(123, 25);
            lblLopHoc.TabIndex = 12;
            lblLopHoc.Text = "Chọn lớp học:";
            // 
            // cmbLopHoc
            // 
            cmbLopHoc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbLopHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLopHoc.Font = new Font("Segoe UI", 9F);
            cmbLopHoc.Location = new Point(930, 145);
            cmbLopHoc.Margin = new Padding(4, 5, 4, 5);
            cmbLopHoc.Name = "cmbLopHoc";
            cmbLopHoc.Size = new Size(613, 33);
            cmbLopHoc.TabIndex = 13;
            // 
            // lblMienGiam
            // 
            lblMienGiam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMienGiam.AutoSize = true;
            lblMienGiam.Font = new Font("Segoe UI", 9F);
            lblMienGiam.Location = new Point(772, 200);
            lblMienGiam.Margin = new Padding(4, 0, 4, 0);
            lblMienGiam.Name = "lblMienGiam";
            lblMienGiam.Size = new Size(100, 25);
            lblMienGiam.TabIndex = 14;
            lblMienGiam.Text = "Miễn giảm:";
            // 
            // cmbMienGiam
            // 
            cmbMienGiam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbMienGiam.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMienGiam.Font = new Font("Segoe UI", 9F);
            cmbMienGiam.Location = new Point(930, 195);
            cmbMienGiam.Margin = new Padding(4, 5, 4, 5);
            cmbMienGiam.Name = "cmbMienGiam";
            cmbMienGiam.Size = new Size(613, 33);
            cmbMienGiam.TabIndex = 15;
            // 
            // pnlToolBar
            // 
            pnlToolBar.Controls.Add(btnThem);
            pnlToolBar.Controls.Add(btnSua);
            pnlToolBar.Controls.Add(btnXoa);
            pnlToolBar.Controls.Add(btnLamMoi);
            pnlToolBar.Controls.Add(txtTimKiem);
            pnlToolBar.Controls.Add(btnTimKiem);
            pnlToolBar.Dock = DockStyle.Top;
            pnlToolBar.Location = new Point(14, 266);
            pnlToolBar.Margin = new Padding(4, 5, 4, 5);
            pnlToolBar.Name = "pnlToolBar";
            pnlToolBar.Size = new Size(1572, 75);
            pnlToolBar.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(0, 14);
            btnThem.Margin = new Padding(4, 5, 4, 5);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(121, 50);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(136, 14);
            btnSua.Margin = new Padding(4, 5, 4, 5);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(121, 50);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(271, 14);
            btnXoa.Margin = new Padding(4, 5, 4, 5);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(121, 50);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(408, 14);
            btnLamMoi.Margin = new Padding(4, 5, 4, 5);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(136, 50);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(1059, 15);
            txtTimKiem.Margin = new Padding(4, 5, 4, 5);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(355, 33);
            txtTimKiem.TabIndex = 5;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTimKiem.Location = new Point(1430, 14);
            btnTimKiem.Margin = new Padding(4, 5, 4, 5);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(142, 46);
            btnTimKiem.TabIndex = 6;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(grpDanhSach);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(14, 341);
            pnlGrid.Margin = new Padding(4, 5, 4, 5);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(0, 9, 0, 0);
            pnlGrid.Size = new Size(1572, 727);
            pnlGrid.TabIndex = 2;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Controls.Add(dgvSinhVien);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDanhSach.Location = new Point(0, 9);
            grpDanhSach.Margin = new Padding(4, 5, 4, 5);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Padding = new Padding(4, 5, 4, 5);
            grpDanhSach.Size = new Size(1572, 718);
            grpDanhSach.TabIndex = 0;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "DANH SÁCH SINH VIÊN";
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Dock = DockStyle.Fill;
            dgvSinhVien.Font = new Font("Segoe UI", 9F);
            dgvSinhVien.Location = new Point(4, 28);
            dgvSinhVien.Margin = new Padding(4, 5, 4, 5);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersWidth = 30;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(1564, 685);
            dgvSinhVien.TabIndex = 0;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // frmSinhVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1600, 1084);
            Controls.Add(pnlGrid);
            Controls.Add(pnlToolBar);
            Controls.Add(pnlInput);
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmSinhVien";
            Padding = new Padding(14, 16, 14, 16);
            Text = "Quản lý sinh viên";
            pnlInput.ResumeLayout(false);
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            pnlToolBar.ResumeLayout(false);
            pnlToolBar.PerformLayout();
            pnlGrid.ResumeLayout(false);
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cmbGioiTinh;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblLopHoc;
        private System.Windows.Forms.ComboBox cmbLopHoc;
        private System.Windows.Forms.Label lblMienGiam;
        private System.Windows.Forms.ComboBox cmbMienGiam;

        private System.Windows.Forms.Panel pnlToolBar;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;

        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.DataGridView dgvSinhVien;
    }
}