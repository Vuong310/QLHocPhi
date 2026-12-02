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
            this.pnlInput = new System.Windows.Forms.Panel();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.cmbGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblSoDienThoai = new System.Windows.Forms.Label();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.lblLopHoc = new System.Windows.Forms.Label();
            this.cmbLopHoc = new System.Windows.Forms.ComboBox();
            this.lblMienGiam = new System.Windows.Forms.Label();
            this.cmbMienGiam = new System.Windows.Forms.ComboBox();

            this.pnlToolBar = new System.Windows.Forms.Panel();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnPhanLop = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();

            this.pnlGrid = new System.Windows.Forms.Panel();
            this.grpDanhSach = new System.Windows.Forms.GroupBox();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();

            this.pnlInput.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlToolBar.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            this.SuspendLayout();

            // 
            // pnlInput (Khung nhập thông tin phía trên)
            // 
            this.pnlInput.Controls.Add(this.grpThongTin);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInput.Location = new System.Drawing.Point(10, 10);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(1100, 150);
            this.pnlInput.TabIndex = 0;

            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaSV);
            this.grpThongTin.Controls.Add(this.txtMaSV);
            this.grpThongTin.Controls.Add(this.lblHoTen);
            this.grpThongTin.Controls.Add(this.txtHoTen);
            this.grpThongTin.Controls.Add(this.lblNgaySinh);
            this.grpThongTin.Controls.Add(this.dtpNgaySinh);
            this.grpThongTin.Controls.Add(this.lblGioiTinh);
            this.grpThongTin.Controls.Add(this.cmbGioiTinh);
            this.grpThongTin.Controls.Add(this.lblEmail);
            this.grpThongTin.Controls.Add(this.txtEmail);
            this.grpThongTin.Controls.Add(this.lblSoDienThoai);
            this.grpThongTin.Controls.Add(this.txtSoDienThoai);
            this.grpThongTin.Controls.Add(this.lblLopHoc);
            this.grpThongTin.Controls.Add(this.cmbLopHoc);
            this.grpThongTin.Controls.Add(this.lblMienGiam);
            this.grpThongTin.Controls.Add(this.cmbMienGiam);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpThongTin.Location = new System.Drawing.Point(0, 0);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(1100, 150);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "THÔNG TIN SINH VIÊN";

            // Cột 1
            this.lblMaSV.AutoSize = true;
            this.lblMaSV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaSV.Location = new System.Drawing.Point(20, 30);
            this.lblMaSV.Text = "Mã sinh viên:";

            this.txtMaSV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMaSV.Location = new System.Drawing.Point(120, 27);
            this.txtMaSV.Size = new System.Drawing.Size(380, 25);

            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHoTen.Location = new System.Drawing.Point(20, 60);
            this.lblHoTen.Text = "Họ và tên:";

            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHoTen.Location = new System.Drawing.Point(120, 57);
            this.txtHoTen.Size = new System.Drawing.Size(380, 25);

            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNgaySinh.Location = new System.Drawing.Point(20, 90);
            this.lblNgaySinh.Text = "Ngày sinh:";

            this.dtpNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgaySinh.Location = new System.Drawing.Point(120, 87);
            this.dtpNgaySinh.Size = new System.Drawing.Size(380, 25);

            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGioiTinh.Location = new System.Drawing.Point(20, 120);
            this.lblGioiTinh.Text = "Giới tính:";

            this.cmbGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGioiTinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            this.cmbGioiTinh.Location = new System.Drawing.Point(120, 117);
            this.cmbGioiTinh.Size = new System.Drawing.Size(380, 25);

            // Cột 2 (Giãn theo chiều rộng)
            this.lblEmail.AutoSize = true;
            this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.Location = new System.Drawing.Point(540, 30);
            this.lblEmail.Text = "Email:";

            this.txtEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location = new System.Drawing.Point(650, 27);
            this.txtEmail.Size = new System.Drawing.Size(430, 25);

            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblSoDienThoai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSoDienThoai.Location = new System.Drawing.Point(540, 60);
            this.lblSoDienThoai.Text = "Số điện thoại:";

            this.txtSoDienThoai.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtSoDienThoai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSoDienThoai.Location = new System.Drawing.Point(650, 57);
            this.txtSoDienThoai.Size = new System.Drawing.Size(430, 25);

            this.lblLopHoc.AutoSize = true;
            this.lblLopHoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblLopHoc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLopHoc.Location = new System.Drawing.Point(540, 90);
            this.lblLopHoc.Text = "Chọn lớp học:";

            this.cmbLopHoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.cmbLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLopHoc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbLopHoc.Location = new System.Drawing.Point(650, 87);
            this.cmbLopHoc.Size = new System.Drawing.Size(430, 25);

            this.lblMienGiam.AutoSize = true;
            this.lblMienGiam.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblMienGiam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMienGiam.Location = new System.Drawing.Point(540, 120);
            this.lblMienGiam.Text = "Miễn giảm:";

            this.cmbMienGiam.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.cmbMienGiam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMienGiam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbMienGiam.Location = new System.Drawing.Point(650, 117);
            this.cmbMienGiam.Size = new System.Drawing.Size(430, 25);

            // 
            // pnlToolBar (Thanh công cụ chứa các nút bấm)
            // 
            this.pnlToolBar.Controls.Add(this.btnThem);
            this.pnlToolBar.Controls.Add(this.btnSua);
            this.pnlToolBar.Controls.Add(this.btnXoa);
            this.pnlToolBar.Controls.Add(this.btnLamMoi);
            this.pnlToolBar.Controls.Add(this.btnPhanLop);
            this.pnlToolBar.Controls.Add(this.txtTimKiem);
            this.pnlToolBar.Controls.Add(this.btnTimKiem);
            this.pnlToolBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolBar.Location = new System.Drawing.Point(10, 160);
            this.pnlToolBar.Name = "pnlToolBar";
            this.pnlToolBar.Size = new System.Drawing.Size(1100, 45);
            this.pnlToolBar.TabIndex = 1;

            // Nút bên trái
            this.btnThem.Location = new System.Drawing.Point(0, 8);
            this.btnThem.Size = new System.Drawing.Size(85, 30);
            this.btnThem.Text = "Thêm";

            this.btnSua.Location = new System.Drawing.Point(95, 8);
            this.btnSua.Size = new System.Drawing.Size(85, 30);
            this.btnSua.Text = "Sửa";

            this.btnXoa.Location = new System.Drawing.Point(190, 8);
            this.btnXoa.Size = new System.Drawing.Size(85, 30);
            this.btnXoa.Text = "Xóa";

            this.btnLamMoi.Location = new System.Drawing.Point(285, 8);
            this.btnLamMoi.Size = new System.Drawing.Size(95, 30);
            this.btnLamMoi.Text = "Làm mới";

            this.btnPhanLop.Location = new System.Drawing.Point(390, 8);
            this.btnPhanLop.Size = new System.Drawing.Size(95, 30);
            this.btnPhanLop.Text = "Phân lớp";

            // Ô tìm kiếm bên phải
            this.txtTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimKiem.Location = new System.Drawing.Point(740, 9);
            this.txtTimKiem.Size = new System.Drawing.Size(250, 26);

            this.btnTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnTimKiem.Location = new System.Drawing.Point(1000, 8);
            this.btnTimKiem.Size = new System.Drawing.Size(100, 28);
            this.btnTimKiem.Text = "Tìm kiếm";

            // 
            // pnlGrid (Khung chứa DataGridView lấp đầy phía dưới)
            // 
            this.pnlGrid.Controls.Add(this.grpDanhSach);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(10, 205);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.pnlGrid.Size = new System.Drawing.Size(1100, 435);
            this.pnlGrid.TabIndex = 2;

            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Controls.Add(this.dgvSinhVien);
            this.grpDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDanhSach.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDanhSach.Location = new System.Drawing.Point(0, 5);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new System.Drawing.Size(1100, 430);
            this.grpDanhSach.TabIndex = 0;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "DANH SÁCH SINH VIÊN";

            // 
            // dgvSinhVien
            // 
            this.dgvSinhVien.AllowUserToAddRows = false;
            this.dgvSinhVien.AllowUserToDeleteRows = false;
            this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvSinhVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSinhVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSinhVien.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvSinhVien.Location = new System.Drawing.Point(3, 22);
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.ReadOnly = true;
            this.dgvSinhVien.RowHeadersWidth = 30;
            this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhVien.Size = new System.Drawing.Size(1094, 405);
            this.dgvSinhVien.TabIndex = 0;

            // 
            // frmSinhVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 650);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlToolBar);
            this.Controls.Add(this.pnlInput);
            this.Name = "frmSinhVien";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Text = "Quản lý sinh viên";

            this.pnlInput.ResumeLayout(false);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.pnlToolBar.ResumeLayout(false);
            this.pnlToolBar.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            this.ResumeLayout(false);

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
        private System.Windows.Forms.Button btnPhanLop;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;

        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.DataGridView dgvSinhVien;
    }
}