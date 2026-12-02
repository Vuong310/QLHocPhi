namespace GiaoDien
{
    partial class HocPhi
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
            lblTieuDe = new Label();
            lblMaSV = new Label();
            lblHoTen = new Label();
            lblLop = new Label();
            lblMienGiam = new Label();
            cboMienGiam = new ComboBox();
            txtMaSV = new TextBox();
            txtHoTen = new TextBox();
            txtLop = new TextBox();
            lblHocKy = new Label();
            lblNamHoc = new Label();
            lblSoTinChi = new Label();
            lblDonGia = new Label();
            lblTyLeGiam = new Label();
            lblTienGiam = new Label();
            lblThucPhaiDong = new Label();
            lblTrangThai = new Label();
            cboHocKy = new ComboBox();
            cboNamHoc = new ComboBox();
            txtSoTinChi = new TextBox();
            txtDonGia = new TextBox();
            txtTyLeGiam = new TextBox();
            txtTienGiam = new TextBox();
            txtThucPhaiDong = new TextBox();
            cboTrangThai = new ComboBox();
            lblDanhSachHocPhi = new Label();
            dgvHocPhi = new DataGridView();
            colMaHP = new DataGridViewTextBoxColumn();
            colMaSV = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colHocKy = new DataGridViewTextBoxColumn();
            colNamHoc = new DataGridViewTextBoxColumn();
            colSoTC = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThucPhaiDong = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            btnTimKiem = new Button();
            btnTinhHocPhi = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblThongTinSV = new Label();
            lblThongTinHP = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHocPhi).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTieuDe.ForeColor = Color.FromArgb(30, 58, 95);
            lblTieuDe.Location = new Point(388, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(500, 35);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ HỌC PHÍ";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMaSV
            // 
            lblMaSV.Location = new Point(40, 105);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(100, 25);
            lblMaSV.TabIndex = 17;
            lblMaSV.Text = "Mã sinh viên";
            // 
            // lblHoTen
            // 
            lblHoTen.Location = new Point(585, 107);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(100, 25);
            lblHoTen.TabIndex = 18;
            lblHoTen.Text = "Họ tên";
            // 
            // lblLop
            // 
            lblLop.Location = new Point(944, 105);
            lblLop.Name = "lblLop";
            lblLop.Size = new Size(47, 25);
            lblLop.TabIndex = 19;
            lblLop.Text = "Lớp";
            // 
            // lblMienGiam
            // 
            lblMienGiam.Location = new Point(40, 150);
            lblMienGiam.Name = "lblMienGiam";
            lblMienGiam.Size = new Size(110, 45);
            lblMienGiam.TabIndex = 20;
            lblMienGiam.Text = "Đối tượng miễn giảm";
            // 
            // cboMienGiam
            // 
            cboMienGiam.FormattingEnabled = true;
            cboMienGiam.Location = new Point(155, 147);
            cboMienGiam.Name = "cboMienGiam";
            cboMienGiam.Size = new Size(400, 25);
            cboMienGiam.TabIndex = 21;
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(155, 102);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(250, 25);
            txtMaSV.TabIndex = 22;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(653, 104);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.ReadOnly = true;
            txtHoTen.Size = new Size(241, 25);
            txtHoTen.TabIndex = 23;
            // 
            // txtLop
            // 
            txtLop.Location = new Point(997, 102);
            txtLop.Name = "txtLop";
            txtLop.ReadOnly = true;
            txtLop.Size = new Size(258, 25);
            txtLop.TabIndex = 24;
            // 
            // lblHocKy
            // 
            lblHocKy.Location = new Point(40, 235);
            lblHocKy.Name = "lblHocKy";
            lblHocKy.Size = new Size(100, 25);
            lblHocKy.TabIndex = 25;
            lblHocKy.Text = "Học kỳ";
            // 
            // lblNamHoc
            // 
            lblNamHoc.Location = new Point(360, 235);
            lblNamHoc.Name = "lblNamHoc";
            lblNamHoc.Size = new Size(100, 25);
            lblNamHoc.TabIndex = 26;
            lblNamHoc.Text = "Năm học";
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.Location = new Point(680, 235);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(100, 25);
            lblSoTinChi.TabIndex = 27;
            lblSoTinChi.Text = "Số tín chỉ";
            // 
            // lblDonGia
            // 
            lblDonGia.Location = new Point(980, 235);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(110, 25);
            lblDonGia.TabIndex = 28;
            lblDonGia.Text = "Đơn giá tín chỉ";
            // 
            // lblTyLeGiam
            // 
            lblTyLeGiam.Location = new Point(40, 285);
            lblTyLeGiam.Name = "lblTyLeGiam";
            lblTyLeGiam.Size = new Size(99, 36);
            lblTyLeGiam.TabIndex = 29;
            lblTyLeGiam.Text = "Tỷ lệ miễn giảm (%)";
            // 
            // lblTienGiam
            // 
            lblTienGiam.Location = new Point(360, 285);
            lblTienGiam.Name = "lblTienGiam";
            lblTienGiam.Size = new Size(100, 36);
            lblTienGiam.TabIndex = 30;
            lblTienGiam.Text = "Số tiền miễn giảm";
            // 
            // lblThucPhaiDong
            // 
            lblThucPhaiDong.Location = new Point(680, 285);
            lblThucPhaiDong.Name = "lblThucPhaiDong";
            lblThucPhaiDong.Size = new Size(100, 25);
            lblThucPhaiDong.TabIndex = 31;
            lblThucPhaiDong.Text = "Thực phải đóng";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Location = new Point(980, 285);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(110, 25);
            lblTrangThai.TabIndex = 32;
            lblTrangThai.Text = "Trạng thái đóng";
            // 
            // cboHocKy
            // 
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new Point(145, 232);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new Size(200, 25);
            cboHocKy.TabIndex = 33;
            // 
            // cboNamHoc
            // 
            cboNamHoc.FormattingEnabled = true;
            cboNamHoc.Location = new Point(465, 232);
            cboNamHoc.Name = "cboNamHoc";
            cboNamHoc.Size = new Size(200, 25);
            cboNamHoc.TabIndex = 34;
            // 
            // txtSoTinChi
            // 
            txtSoTinChi.Location = new Point(785, 232);
            txtSoTinChi.Name = "txtSoTinChi";
            txtSoTinChi.Size = new Size(180, 25);
            txtSoTinChi.TabIndex = 35;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(1095, 232);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(160, 25);
            txtDonGia.TabIndex = 36;
            // 
            // txtTyLeGiam
            // 
            txtTyLeGiam.Location = new Point(145, 282);
            txtTyLeGiam.Name = "txtTyLeGiam";
            txtTyLeGiam.Size = new Size(200, 25);
            txtTyLeGiam.TabIndex = 37;
            // 
            // txtTienGiam
            // 
            txtTienGiam.Location = new Point(465, 282);
            txtTienGiam.Name = "txtTienGiam";
            txtTienGiam.Size = new Size(200, 25);
            txtTienGiam.TabIndex = 38;
            // 
            // txtThucPhaiDong
            // 
            txtThucPhaiDong.Location = new Point(785, 282);
            txtThucPhaiDong.Name = "txtThucPhaiDong";
            txtThucPhaiDong.Size = new Size(180, 25);
            txtThucPhaiDong.TabIndex = 39;
            // 
            // cboTrangThai
            // 
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(1095, 282);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(160, 25);
            cboTrangThai.TabIndex = 40;
            // 
            // lblDanhSachHocPhi
            // 
            lblDanhSachHocPhi.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblDanhSachHocPhi.Location = new Point(30, 340);
            lblDanhSachHocPhi.Name = "lblDanhSachHocPhi";
            lblDanhSachHocPhi.Size = new Size(1250, 30);
            lblDanhSachHocPhi.TabIndex = 41;
            lblDanhSachHocPhi.Text = "DANH SÁCH HỌC PHÍ";
            // 
            // dgvHocPhi
            // 
            dgvHocPhi.AllowUserToAddRows = false;
            dgvHocPhi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHocPhi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHocPhi.Columns.AddRange(new DataGridViewColumn[] { colMaHP, colMaSV, colHoTen, colHocKy, colNamHoc, colSoTC, colDonGia, colThucPhaiDong, colTrangThai });
            dgvHocPhi.Location = new Point(40, 373);
            dgvHocPhi.Name = "dgvHocPhi";
            dgvHocPhi.ReadOnly = true;
            dgvHocPhi.RowHeadersVisible = false;
            dgvHocPhi.RowHeadersWidth = 51;
            dgvHocPhi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHocPhi.Size = new Size(1225, 221);
            dgvHocPhi.TabIndex = 43;
            // 
            // colMaHP
            // 
            colMaHP.DataPropertyName = "MaHocPhi";
            colMaHP.HeaderText = "Mã HP";
            colMaHP.MinimumWidth = 6;
            colMaHP.Name = "colMaHP";
            colMaHP.ReadOnly = true;
            // 
            // colMaSV
            // 
            colMaSV.DataPropertyName = "MaSinhVien";
            colMaSV.HeaderText = "Mã SV";
            colMaSV.MinimumWidth = 6;
            colMaSV.Name = "colMaSV";
            colMaSV.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ Tên SV";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colHocKy
            // 
            colHocKy.DataPropertyName = "HocKy";
            colHocKy.HeaderText = "Học kỳ";
            colHocKy.MinimumWidth = 6;
            colHocKy.Name = "colHocKy";
            colHocKy.ReadOnly = true;
            // 
            // colNamHoc
            // 
            colNamHoc.DataPropertyName = "NamHoc";
            colNamHoc.HeaderText = "Năm học";
            colNamHoc.MinimumWidth = 6;
            colNamHoc.Name = "colNamHoc";
            colNamHoc.ReadOnly = true;
            // 
            // colSoTC
            // 
            colSoTC.DataPropertyName = "SoTinChi";
            colSoTC.HeaderText = "Số tín chỉ";
            colSoTC.MinimumWidth = 6;
            colSoTC.Name = "colSoTC";
            colSoTC.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGiaTinChi";
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 6;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colThucPhaiDong
            // 
            colThucPhaiDong.DataPropertyName = "ThucPhaiDong";
            colThucPhaiDong.HeaderText = "Thực phải đóng";
            colThucPhaiDong.MinimumWidth = 6;
            colThucPhaiDong.Name = "colThucPhaiDong";
            colThucPhaiDong.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThaiDong";
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.MinimumWidth = 6;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(30, 58, 95);
            btnTimKiem.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(424, 97);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(120, 35);
            btnTimKiem.TabIndex = 44;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // btnTinhHocPhi
            // 
            btnTinhHocPhi.BackColor = Color.FromArgb(30, 58, 95);
            btnTinhHocPhi.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            btnTinhHocPhi.ForeColor = Color.White;
            btnTinhHocPhi.Location = new Point(315, 607);
            btnTinhHocPhi.Name = "btnTinhHocPhi";
            btnTinhHocPhi.Size = new Size(120, 40);
            btnTinhHocPhi.TabIndex = 45;
            btnTinhHocPhi.Text = "Tính học phí";
            btnTinhHocPhi.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(30, 58, 95);
            btnThem.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(450, 607);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(120, 40);
            btnThem.TabIndex = 46;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(30, 58, 95);
            btnSua.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(585, 607);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(120, 40);
            btnSua.TabIndex = 47;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(30, 58, 95);
            btnXoa.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(720, 607);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(120, 40);
            btnXoa.TabIndex = 48;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(30, 58, 95);
            btnLamMoi.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(855, 607);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(120, 40);
            btnLamMoi.TabIndex = 49;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // lblThongTinSV
            // 
            lblThongTinSV.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblThongTinSV.Location = new Point(30, 65);
            lblThongTinSV.Name = "lblThongTinSV";
            lblThongTinSV.Size = new Size(500, 25);
            lblThongTinSV.TabIndex = 50;
            lblThongTinSV.Text = "THÔNG TIN SINH VIÊN";
            // 
            // lblThongTinHP
            // 
            lblThongTinHP.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblThongTinHP.Location = new Point(30, 195);
            lblThongTinHP.Name = "lblThongTinHP";
            lblThongTinHP.Size = new Size(500, 25);
            lblThongTinHP.TabIndex = 51;
            lblThongTinHP.Text = "THÔNG TIN HỌC PHÍ";
            // 
            // HocPhi
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1293, 653);
            Controls.Add(lblThongTinHP);
            Controls.Add(lblThongTinSV);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(btnTinhHocPhi);
            Controls.Add(btnTimKiem);
            Controls.Add(dgvHocPhi);
            Controls.Add(lblDanhSachHocPhi);
            Controls.Add(cboTrangThai);
            Controls.Add(txtThucPhaiDong);
            Controls.Add(txtTienGiam);
            Controls.Add(txtTyLeGiam);
            Controls.Add(txtDonGia);
            Controls.Add(txtSoTinChi);
            Controls.Add(cboNamHoc);
            Controls.Add(cboHocKy);
            Controls.Add(lblTrangThai);
            Controls.Add(lblThucPhaiDong);
            Controls.Add(lblTienGiam);
            Controls.Add(lblTyLeGiam);
            Controls.Add(lblDonGia);
            Controls.Add(lblSoTinChi);
            Controls.Add(lblNamHoc);
            Controls.Add(lblHocKy);
            Controls.Add(txtLop);
            Controls.Add(txtHoTen);
            Controls.Add(txtMaSV);
            Controls.Add(cboMienGiam);
            Controls.Add(lblMienGiam);
            Controls.Add(lblLop);
            Controls.Add(lblHoTen);
            Controls.Add(lblMaSV);
            Controls.Add(lblTieuDe);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            ForeColor = SystemColors.WindowText;
            Name = "HocPhi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý học phí";
            ((System.ComponentModel.ISupportInitialize)dgvHocPhi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Label lblDanhSachCongNo;
        private Label lblThongTinThu;
        private Label lblSoTien;
        private Label lblHinhThuc;
        private Label lblNguoiThu;
        private Label lblGhiChu;
        private TextBox txtSoTien;
        private TextBox txtNguoiThu;
        private TextBox txtGhiChu;
        private ComboBox cboHinhThuc;
        private Button btnLapPhieu;
        private Label lblMaSV;
        private Label lblHoTen;
        private Label lblLop;
        private Label lblMienGiam;
        private ComboBox cboMienGiam;
        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private TextBox txtLop;
        private Label lblHocKy;
        private Label lblNamHoc;
        private Label lblSoTinChi;
        private Label lblDonGia;
        private Label lblTyLeGiam;
        private Label lblTienGiam;
        private Label lblThucPhaiDong;
        private Label lblTrangThai;
        private ComboBox cboHocKy;
        private ComboBox cboNamHoc;
        private TextBox txtSoTinChi;
        private TextBox txtDonGia;
        private TextBox txtTyLeGiam;
        private TextBox txtTienGiam;
        private TextBox txtThucPhaiDong;
        private ComboBox cboTrangThai;
        private Label lblDanhSachHocPhi;
        private DataGridView dgvHocPhi;
        private DataGridViewTextBoxColumn colMaHP;
        private DataGridViewTextBoxColumn colMaSV;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colHocKy;
        private DataGridViewTextBoxColumn colNamHoc;
        private DataGridViewTextBoxColumn colSoTC;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThucPhaiDong;
        private DataGridViewTextBoxColumn colTrangThai;
        private Button btnTinhHocPhi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblThongTinSV;
        private Label lblThongTinHP;
    }
}