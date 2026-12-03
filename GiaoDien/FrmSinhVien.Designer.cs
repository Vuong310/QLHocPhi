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
            pnlInput.Location = new Point(11, 13);
            pnlInput.Margin = new Padding(3, 4, 3, 4);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(1258, 200);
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
            grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTin.Location = new Point(0, 0);
            grpThongTin.Margin = new Padding(3, 4, 3, 4);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(3, 4, 3, 4);
            grpThongTin.Size = new Size(1258, 200);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "THÔNG TIN SINH VIÊN";
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Font = new Font("Segoe UI", 9F);
            lblMaSV.Location = new Point(23, 40);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(94, 20);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã sinh viên:";
            // 
            // txtMaSV
            // 
            txtMaSV.Font = new Font("Segoe UI", 9F);
            txtMaSV.Location = new Point(137, 36);
            txtMaSV.Margin = new Padding(3, 4, 3, 4);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(434, 27);
            txtMaSV.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F);
            lblHoTen.Location = new Point(23, 80);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(76, 20);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ và tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 9F);
            txtHoTen.Location = new Point(137, 76);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(434, 27);
            txtHoTen.TabIndex = 3;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9F);
            lblNgaySinh.Location = new Point(23, 120);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(77, 20);
            lblNgaySinh.TabIndex = 4;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Font = new Font("Segoe UI", 9F);
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(137, 116);
            dtpNgaySinh.Margin = new Padding(3, 4, 3, 4);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(434, 27);
            dtpNgaySinh.TabIndex = 5;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9F);
            lblGioiTinh.Location = new Point(23, 160);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(68, 20);
            lblGioiTinh.TabIndex = 6;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // cmbGioiTinh
            // 
            cmbGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGioiTinh.Font = new Font("Segoe UI", 9F);
            cmbGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cmbGioiTinh.Location = new Point(137, 156);
            cmbGioiTinh.Margin = new Padding(3, 4, 3, 4);
            cmbGioiTinh.Name = "cmbGioiTinh";
            cmbGioiTinh.Size = new Size(434, 28);
            cmbGioiTinh.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.Location = new Point(618, 40);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(744, 36);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(491, 27);
            txtEmail.TabIndex = 9;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Font = new Font("Segoe UI", 9F);
            lblSoDienThoai.Location = new Point(618, 80);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(100, 20);
            lblSoDienThoai.TabIndex = 10;
            lblSoDienThoai.Text = "Số điện thoại:";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSoDienThoai.Font = new Font("Segoe UI", 9F);
            txtSoDienThoai.Location = new Point(744, 76);
            txtSoDienThoai.Margin = new Padding(3, 4, 3, 4);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(491, 27);
            txtSoDienThoai.TabIndex = 11;
            // 
            // lblLopHoc
            // 
            lblLopHoc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLopHoc.AutoSize = true;
            lblLopHoc.Font = new Font("Segoe UI", 9F);
            lblLopHoc.Location = new Point(618, 120);
            lblLopHoc.Name = "lblLopHoc";
            lblLopHoc.Size = new Size(100, 20);
            lblLopHoc.TabIndex = 12;
            lblLopHoc.Text = "Chọn lớp học:";
            // 
            // cmbLopHoc
            // 
            cmbLopHoc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbLopHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLopHoc.Font = new Font("Segoe UI", 9F);
            cmbLopHoc.Location = new Point(744, 116);
            cmbLopHoc.Margin = new Padding(3, 4, 3, 4);
            cmbLopHoc.Name = "cmbLopHoc";
            cmbLopHoc.Size = new Size(491, 28);
            cmbLopHoc.TabIndex = 13;
            // 
            // lblMienGiam
            // 
            lblMienGiam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMienGiam.AutoSize = true;
            lblMienGiam.Font = new Font("Segoe UI", 9F);
            lblMienGiam.Location = new Point(618, 160);
            lblMienGiam.Name = "lblMienGiam";
            lblMienGiam.Size = new Size(83, 20);
            lblMienGiam.TabIndex = 14;
            lblMienGiam.Text = "Miễn giảm:";
            // 
            // cmbMienGiam
            // 
            cmbMienGiam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbMienGiam.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMienGiam.Font = new Font("Segoe UI", 9F);
            cmbMienGiam.Location = new Point(744, 156);
            cmbMienGiam.Margin = new Padding(3, 4, 3, 4);
            cmbMienGiam.Name = "cmbMienGiam";
            cmbMienGiam.Size = new Size(491, 28);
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
            pnlToolBar.Location = new Point(11, 213);
            pnlToolBar.Margin = new Padding(3, 4, 3, 4);
            pnlToolBar.Name = "pnlToolBar";
            pnlToolBar.Size = new Size(1258, 60);
            pnlToolBar.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(0, 11);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(97, 40);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(109, 11);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(97, 40);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(217, 11);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(97, 40);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(326, 11);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(109, 40);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(847, 12);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(285, 29);
            txtTimKiem.TabIndex = 5;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTimKiem.Location = new Point(1144, 11);
            btnTimKiem.Margin = new Padding(3, 4, 3, 4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(114, 37);
            btnTimKiem.TabIndex = 6;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(grpDanhSach);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(11, 273);
            pnlGrid.Margin = new Padding(3, 4, 3, 4);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(0, 7, 0, 0);
            pnlGrid.Size = new Size(1258, 581);
            pnlGrid.TabIndex = 2;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Controls.Add(dgvSinhVien);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpDanhSach.Location = new Point(0, 7);
            grpDanhSach.Margin = new Padding(3, 4, 3, 4);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Padding = new Padding(3, 4, 3, 4);
            grpDanhSach.Size = new Size(1258, 574);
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
            dgvSinhVien.Location = new Point(3, 26);
            dgvSinhVien.Margin = new Padding(3, 4, 3, 4);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersWidth = 30;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(1252, 544);
            dgvSinhVien.TabIndex = 0;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // frmSinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 867);
            Controls.Add(pnlGrid);
            Controls.Add(pnlToolBar);
            Controls.Add(pnlInput);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmSinhVien";
            Padding = new Padding(11, 13, 11, 13);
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