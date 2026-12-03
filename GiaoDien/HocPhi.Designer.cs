namespace GiaoDien
{
    partial class HocPhi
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
            lblTieuDe = new Label();
            lblThongTinSV = new Label();
            tlpSinhVien = new TableLayoutPanel();
            pnlSV1 = new Panel();
            btnTimKiem = new Button();
            txtMaSV = new TextBox();
            lblMaSV = new Label();
            pnlSV2 = new Panel();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            pnlSV3 = new Panel();
            txtLop = new TextBox();
            lblLop = new Label();
            pnlSV4 = new Panel();
            cboMienGiam = new ComboBox();
            lblMienGiam = new Label();
            lblThongTinHP = new Label();
            tlpHocPhi = new TableLayoutPanel();
            pnlHP1 = new Panel();
            txtTyLeGiam = new TextBox();
            lblTyLeGiam = new Label();
            cboHocKy = new ComboBox();
            lblHocKy = new Label();
            pnlHP2 = new Panel();
            txtTienGiam = new TextBox();
            lblTienGiam = new Label();
            cboNamHoc = new ComboBox();
            lblNamHoc = new Label();
            pnlHP3 = new Panel();
            txtThucPhaiDong = new TextBox();
            lblThucPhaiDong = new Label();
            txtSoTinChi = new TextBox();
            lblSoTinChi = new Label();
            pnlHP4 = new Panel();
            txtDonGia = new TextBox();
            lblDonGia = new Label();
            pnlThanhLoc = new Panel();
            btnBoLoc = new Button();
            cboLocTrangThai = new ComboBox();
            cboLocHocKy = new ComboBox();
            txtLocMaSV = new TextBox();
            lblLocNhanh = new Label();
            lblDanhSachHocPhi = new Label();
            dgvHocPhi = new DataGridView();
            colMaHP = new DataGridViewTextBoxColumn();
            colMaSV = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colMaLop = new DataGridViewTextBoxColumn();
            colHocKy = new DataGridViewTextBoxColumn();
            colNamHoc = new DataGridViewTextBoxColumn();
            colSoTC = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThucPhaiDong = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            pnlNutChucNang = new Panel();
            btnLamMoi = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnTinhHocPhi = new Button();
            tlpSinhVien.SuspendLayout();
            pnlSV1.SuspendLayout();
            pnlSV2.SuspendLayout();
            pnlSV3.SuspendLayout();
            pnlSV4.SuspendLayout();
            tlpHocPhi.SuspendLayout();
            pnlHP1.SuspendLayout();
            pnlHP2.SuspendLayout();
            pnlHP3.SuspendLayout();
            pnlHP4.SuspendLayout();
            pnlThanhLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHocPhi).BeginInit();
            pnlNutChucNang.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDe.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(0, 8);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1008, 28);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ HỌC PHÍ";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblThongTinSV
            // 
            lblThongTinSV.AutoSize = true;
            lblThongTinSV.Font = new Font("Times New Roman", 9.5F, FontStyle.Bold);
            lblThongTinSV.Location = new Point(20, 40);
            lblThongTinSV.Name = "lblThongTinSV";
            lblThongTinSV.Size = new Size(185, 19);
            lblThongTinSV.TabIndex = 1;
            lblThongTinSV.Text = "THÔNG TIN SINH VIÊN";
            // 
            // tlpSinhVien
            // 
            tlpSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpSinhVien.ColumnCount = 4;
            tlpSinhVien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpSinhVien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tlpSinhVien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpSinhVien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpSinhVien.Controls.Add(pnlSV1, 0, 0);
            tlpSinhVien.Controls.Add(pnlSV2, 1, 0);
            tlpSinhVien.Controls.Add(pnlSV3, 2, 0);
            tlpSinhVien.Controls.Add(pnlSV4, 3, 0);
            tlpSinhVien.Location = new Point(20, 62);
            tlpSinhVien.Name = "tlpSinhVien";
            tlpSinhVien.RowCount = 1;
            tlpSinhVien.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSinhVien.Size = new Size(968, 54);
            tlpSinhVien.TabIndex = 2;
            // 
            // pnlSV1
            // 
            pnlSV1.Controls.Add(btnTimKiem);
            pnlSV1.Controls.Add(txtMaSV);
            pnlSV1.Controls.Add(lblMaSV);
            pnlSV1.Dock = DockStyle.Fill;
            pnlSV1.Location = new Point(0, 0);
            pnlSV1.Margin = new Padding(0, 0, 8, 0);
            pnlSV1.Name = "pnlSV1";
            pnlSV1.Size = new Size(263, 54);
            pnlSV1.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTimKiem.Location = new Point(178, 23);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(85, 30);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // txtMaSV
            // 
            txtMaSV.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMaSV.Location = new Point(0, 24);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(172, 25);
            txtMaSV.TabIndex = 1;
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(0, 2);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(86, 17);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã sinh viên:";
            // 
            // pnlSV2
            // 
            pnlSV2.Controls.Add(txtHoTen);
            pnlSV2.Controls.Add(lblHoTen);
            pnlSV2.Dock = DockStyle.Fill;
            pnlSV2.Location = new Point(279, 0);
            pnlSV2.Margin = new Padding(8, 0, 8, 0);
            pnlSV2.Name = "pnlSV2";
            pnlSV2.Size = new Size(216, 54);
            pnlSV2.TabIndex = 1;
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHoTen.Location = new Point(0, 24);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.ReadOnly = true;
            txtHoTen.Size = new Size(216, 25);
            txtHoTen.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(0, 2);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(51, 17);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ tên:";
            // 
            // pnlSV3
            // 
            pnlSV3.Controls.Add(txtLop);
            pnlSV3.Controls.Add(lblLop);
            pnlSV3.Dock = DockStyle.Fill;
            pnlSV3.Location = new Point(511, 0);
            pnlSV3.Margin = new Padding(8, 0, 8, 0);
            pnlSV3.Name = "pnlSV3";
            pnlSV3.Size = new Size(177, 54);
            pnlSV3.TabIndex = 2;
            // 
            // txtLop
            // 
            txtLop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtLop.Location = new Point(0, 24);
            txtLop.Name = "txtLop";
            txtLop.ReadOnly = true;
            txtLop.Size = new Size(177, 25);
            txtLop.TabIndex = 1;
            // 
            // lblLop
            // 
            lblLop.AutoSize = true;
            lblLop.Location = new Point(0, 2);
            lblLop.Name = "lblLop";
            lblLop.Size = new Size(35, 17);
            lblLop.TabIndex = 0;
            lblLop.Text = "Lớp:";
            // 
            // pnlSV4
            // 
            pnlSV4.Controls.Add(cboMienGiam);
            pnlSV4.Controls.Add(lblMienGiam);
            pnlSV4.Dock = DockStyle.Fill;
            pnlSV4.Location = new Point(704, 0);
            pnlSV4.Margin = new Padding(8, 0, 0, 0);
            pnlSV4.Name = "pnlSV4";
            pnlSV4.Size = new Size(264, 54);
            pnlSV4.TabIndex = 3;
            // 
            // cboMienGiam
            // 
            cboMienGiam.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboMienGiam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMienGiam.Enabled = false;
            cboMienGiam.FormattingEnabled = true;
            cboMienGiam.Location = new Point(0, 24);
            cboMienGiam.Name = "cboMienGiam";
            cboMienGiam.Size = new Size(264, 25);
            cboMienGiam.TabIndex = 1;
            // 
            // lblMienGiam
            // 
            lblMienGiam.AutoSize = true;
            lblMienGiam.Location = new Point(0, 2);
            lblMienGiam.Name = "lblMienGiam";
            lblMienGiam.Size = new Size(134, 17);
            lblMienGiam.TabIndex = 0;
            lblMienGiam.Text = "Đối tượng miễn giảm:";
            // 
            // lblThongTinHP
            // 
            lblThongTinHP.AutoSize = true;
            lblThongTinHP.Font = new Font("Times New Roman", 9.5F, FontStyle.Bold);
            lblThongTinHP.Location = new Point(20, 122);
            lblThongTinHP.Name = "lblThongTinHP";
            lblThongTinHP.Size = new Size(169, 19);
            lblThongTinHP.TabIndex = 3;
            lblThongTinHP.Text = "THÔNG TIN HỌC PHÍ";
            // 
            // tlpHocPhi
            // 
            tlpHocPhi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpHocPhi.ColumnCount = 4;
            tlpHocPhi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpHocPhi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpHocPhi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpHocPhi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpHocPhi.Controls.Add(pnlHP1, 0, 0);
            tlpHocPhi.Controls.Add(pnlHP2, 1, 0);
            tlpHocPhi.Controls.Add(pnlHP3, 2, 0);
            tlpHocPhi.Controls.Add(pnlHP4, 3, 0);
            tlpHocPhi.Location = new Point(20, 144);
            tlpHocPhi.Name = "tlpHocPhi";
            tlpHocPhi.RowCount = 1;
            tlpHocPhi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHocPhi.Size = new Size(968, 110);
            tlpHocPhi.TabIndex = 4;
            // 
            // pnlHP1
            // 
            pnlHP1.Controls.Add(txtTyLeGiam);
            pnlHP1.Controls.Add(lblTyLeGiam);
            pnlHP1.Controls.Add(cboHocKy);
            pnlHP1.Controls.Add(lblHocKy);
            pnlHP1.Dock = DockStyle.Fill;
            pnlHP1.Location = new Point(0, 0);
            pnlHP1.Margin = new Padding(0, 0, 8, 0);
            pnlHP1.Name = "pnlHP1";
            pnlHP1.Size = new Size(234, 110);
            pnlHP1.TabIndex = 0;
            // 
            // txtTyLeGiam
            // 
            txtTyLeGiam.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTyLeGiam.Location = new Point(0, 80);
            txtTyLeGiam.Name = "txtTyLeGiam";
            txtTyLeGiam.ReadOnly = true;
            txtTyLeGiam.Size = new Size(234, 25);
            txtTyLeGiam.TabIndex = 3;
            // 
            // lblTyLeGiam
            // 
            lblTyLeGiam.AutoSize = true;
            lblTyLeGiam.Location = new Point(0, 58);
            lblTyLeGiam.Name = "lblTyLeGiam";
            lblTyLeGiam.Size = new Size(132, 17);
            lblTyLeGiam.TabIndex = 2;
            lblTyLeGiam.Text = "Tỷ lệ miễn giảm (%):";
            // 
            // cboHocKy
            // 
            cboHocKy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new Point(0, 24);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new Size(234, 25);
            cboHocKy.TabIndex = 1;
            // 
            // lblHocKy
            // 
            lblHocKy.AutoSize = true;
            lblHocKy.Location = new Point(0, 2);
            lblHocKy.Name = "lblHocKy";
            lblHocKy.Size = new Size(54, 17);
            lblHocKy.TabIndex = 0;
            lblHocKy.Text = "Học kỳ:";
            // 
            // pnlHP2
            // 
            pnlHP2.Controls.Add(txtTienGiam);
            pnlHP2.Controls.Add(lblTienGiam);
            pnlHP2.Controls.Add(cboNamHoc);
            pnlHP2.Controls.Add(lblNamHoc);
            pnlHP2.Dock = DockStyle.Fill;
            pnlHP2.Location = new Point(250, 0);
            pnlHP2.Margin = new Padding(8, 0, 8, 0);
            pnlHP2.Name = "pnlHP2";
            pnlHP2.Size = new Size(226, 110);
            pnlHP2.TabIndex = 1;
            // 
            // txtTienGiam
            // 
            txtTienGiam.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTienGiam.Location = new Point(0, 80);
            txtTienGiam.Name = "txtTienGiam";
            txtTienGiam.ReadOnly = true;
            txtTienGiam.Size = new Size(226, 25);
            txtTienGiam.TabIndex = 3;
            // 
            // lblTienGiam
            // 
            lblTienGiam.AutoSize = true;
            lblTienGiam.Location = new Point(0, 58);
            lblTienGiam.Name = "lblTienGiam";
            lblTienGiam.Size = new Size(115, 17);
            lblTienGiam.TabIndex = 2;
            lblTienGiam.Text = "Số tiền miễn giảm:";
            // 
            // cboNamHoc
            // 
            cboNamHoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboNamHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNamHoc.FormattingEnabled = true;
            cboNamHoc.Location = new Point(0, 24);
            cboNamHoc.Name = "cboNamHoc";
            cboNamHoc.Size = new Size(226, 25);
            cboNamHoc.TabIndex = 1;
            // 
            // lblNamHoc
            // 
            lblNamHoc.AutoSize = true;
            lblNamHoc.Location = new Point(0, 2);
            lblNamHoc.Name = "lblNamHoc";
            lblNamHoc.Size = new Size(65, 17);
            lblNamHoc.TabIndex = 0;
            lblNamHoc.Text = "Năm học:";
            // 
            // pnlHP3
            // 
            pnlHP3.Controls.Add(txtThucPhaiDong);
            pnlHP3.Controls.Add(lblThucPhaiDong);
            pnlHP3.Controls.Add(txtSoTinChi);
            pnlHP3.Controls.Add(lblSoTinChi);
            pnlHP3.Dock = DockStyle.Fill;
            pnlHP3.Location = new Point(492, 0);
            pnlHP3.Margin = new Padding(8, 0, 8, 0);
            pnlHP3.Name = "pnlHP3";
            pnlHP3.Size = new Size(226, 110);
            pnlHP3.TabIndex = 2;
            // 
            // txtThucPhaiDong
            // 
            txtThucPhaiDong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtThucPhaiDong.Location = new Point(0, 80);
            txtThucPhaiDong.Name = "txtThucPhaiDong";
            txtThucPhaiDong.ReadOnly = true;
            txtThucPhaiDong.Size = new Size(226, 25);
            txtThucPhaiDong.TabIndex = 3;
            // 
            // lblThucPhaiDong
            // 
            lblThucPhaiDong.AutoSize = true;
            lblThucPhaiDong.Location = new Point(0, 58);
            lblThucPhaiDong.Name = "lblThucPhaiDong";
            lblThucPhaiDong.Size = new Size(103, 17);
            lblThucPhaiDong.TabIndex = 2;
            lblThucPhaiDong.Text = "Thực phải đóng:";
            // 
            // txtSoTinChi
            // 
            txtSoTinChi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSoTinChi.Location = new Point(0, 24);
            txtSoTinChi.Name = "txtSoTinChi";
            txtSoTinChi.Size = new Size(226, 25);
            txtSoTinChi.TabIndex = 1;
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(0, 2);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(65, 17);
            lblSoTinChi.TabIndex = 0;
            lblSoTinChi.Text = "Số tín chỉ:";
            // 
            // pnlHP4
            // 
            pnlHP4.Controls.Add(txtDonGia);
            pnlHP4.Controls.Add(lblDonGia);
            pnlHP4.Dock = DockStyle.Fill;
            pnlHP4.Location = new Point(734, 0);
            pnlHP4.Margin = new Padding(8, 0, 0, 0);
            pnlHP4.Name = "pnlHP4";
            pnlHP4.Size = new Size(234, 110);
            pnlHP4.TabIndex = 3;
            // 
            // txtDonGia
            // 
            txtDonGia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDonGia.Location = new Point(0, 24);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(234, 25);
            txtDonGia.TabIndex = 1;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(0, 2);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(97, 17);
            lblDonGia.TabIndex = 0;
            lblDonGia.Text = "Đơn giá tín chỉ:";
            // 
            // pnlThanhLoc
            // 
            pnlThanhLoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlThanhLoc.Controls.Add(btnBoLoc);
            pnlThanhLoc.Controls.Add(cboLocTrangThai);
            pnlThanhLoc.Controls.Add(cboLocHocKy);
            pnlThanhLoc.Controls.Add(txtLocMaSV);
            pnlThanhLoc.Controls.Add(lblLocNhanh);
            pnlThanhLoc.Controls.Add(lblDanhSachHocPhi);
            pnlThanhLoc.Location = new Point(20, 260);
            pnlThanhLoc.Name = "pnlThanhLoc";
            pnlThanhLoc.Size = new Size(968, 34);
            pnlThanhLoc.TabIndex = 5;
            // 
            // btnBoLoc
            // 
            btnBoLoc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBoLoc.Location = new Point(886, 2);
            btnBoLoc.Name = "btnBoLoc";
            btnBoLoc.Size = new Size(82, 30);
            btnBoLoc.TabIndex = 5;
            btnBoLoc.Text = "Bỏ lọc";
            btnBoLoc.UseVisualStyleBackColor = true;
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Location = new Point(734, 3);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(145, 25);
            cboLocTrangThai.TabIndex = 4;
            // 
            // cboLocHocKy
            // 
            cboLocHocKy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboLocHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocHocKy.FormattingEnabled = true;
            cboLocHocKy.Location = new Point(612, 3);
            cboLocHocKy.Name = "cboLocHocKy";
            cboLocHocKy.Size = new Size(115, 25);
            cboLocHocKy.TabIndex = 3;
            // 
            // txtLocMaSV
            // 
            txtLocMaSV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtLocMaSV.Location = new Point(420, 3);
            txtLocMaSV.Name = "txtLocMaSV";
            txtLocMaSV.PlaceholderText = "Mã SV hoặc Họ tên...";
            txtLocMaSV.Size = new Size(185, 25);
            txtLocMaSV.TabIndex = 2;
            // 
            // lblLocNhanh
            // 
            lblLocNhanh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLocNhanh.AutoSize = true;
            lblLocNhanh.Location = new Point(334, 8);
            lblLocNhanh.Name = "lblLocNhanh";
            lblLocNhanh.Size = new Size(73, 17);
            lblLocNhanh.TabIndex = 1;
            lblLocNhanh.Text = "Lọc nhanh:";
            // 
            // lblDanhSachHocPhi
            // 
            lblDanhSachHocPhi.AutoSize = true;
            lblDanhSachHocPhi.Font = new Font("Times New Roman", 9.5F, FontStyle.Bold);
            lblDanhSachHocPhi.Location = new Point(0, 7);
            lblDanhSachHocPhi.Name = "lblDanhSachHocPhi";
            lblDanhSachHocPhi.Size = new Size(173, 19);
            lblDanhSachHocPhi.TabIndex = 0;
            lblDanhSachHocPhi.Text = "DANH SÁCH HỌC PHÍ";
            // 
            // dgvHocPhi
            // 
            dgvHocPhi.AllowUserToAddRows = false;
            dgvHocPhi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHocPhi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHocPhi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHocPhi.Columns.AddRange(new DataGridViewColumn[] { colMaHP, colMaSV, colHoTen, colMaLop, colHocKy, colNamHoc, colSoTC, colDonGia, colThucPhaiDong, colTrangThai });
            dgvHocPhi.Location = new Point(20, 298);
            dgvHocPhi.Name = "dgvHocPhi";
            dgvHocPhi.ReadOnly = true;
            dgvHocPhi.RowHeadersVisible = false;
            dgvHocPhi.RowHeadersWidth = 51;
            dgvHocPhi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHocPhi.Size = new Size(968, 150);
            dgvHocPhi.TabIndex = 6;
            // 
            // colMaHP
            // 
            colMaHP.DataPropertyName = "MaHocPhi";
            colMaHP.FillWeight = 55F;
            colMaHP.HeaderText = "Mã HP";
            colMaHP.MinimumWidth = 6;
            colMaHP.Name = "colMaHP";
            colMaHP.ReadOnly = true;
            // 
            // colMaSV
            // 
            colMaSV.DataPropertyName = "MaSinhVien";
            colMaSV.FillWeight = 95F;
            colMaSV.HeaderText = "Mã SV";
            colMaSV.MinimumWidth = 6;
            colMaSV.Name = "colMaSV";
            colMaSV.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.FillWeight = 135F;
            colHoTen.HeaderText = "Họ Tên SV";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colMaLop
            // 
            colMaLop.DataPropertyName = "MaLop";
            colMaLop.FillWeight = 105F;
            colMaLop.HeaderText = "Lớp";
            colMaLop.MinimumWidth = 6;
            colMaLop.Name = "colMaLop";
            colMaLop.ReadOnly = true;
            // 
            // colHocKy
            // 
            colHocKy.DataPropertyName = "HocKy";
            colHocKy.FillWeight = 55F;
            colHocKy.HeaderText = "Học kỳ";
            colHocKy.MinimumWidth = 6;
            colHocKy.Name = "colHocKy";
            colHocKy.ReadOnly = true;
            // 
            // colNamHoc
            // 
            colNamHoc.DataPropertyName = "NamHoc";
            colNamHoc.FillWeight = 85F;
            colNamHoc.HeaderText = "Năm học";
            colNamHoc.MinimumWidth = 6;
            colNamHoc.Name = "colNamHoc";
            colNamHoc.ReadOnly = true;
            // 
            // colSoTC
            // 
            colSoTC.DataPropertyName = "SoTinChi";
            colSoTC.FillWeight = 65F;
            colSoTC.HeaderText = "Số TC";
            colSoTC.MinimumWidth = 6;
            colSoTC.Name = "colSoTC";
            colSoTC.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGiaTinChi";
            colDonGia.FillWeight = 90F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 6;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colThucPhaiDong
            // 
            colThucPhaiDong.DataPropertyName = "ThucPhaiDong";
            colThucPhaiDong.FillWeight = 105F;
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
            // pnlNutChucNang
            // 
            pnlNutChucNang.Anchor = AnchorStyles.Bottom;
            pnlNutChucNang.Controls.Add(btnLamMoi);
            pnlNutChucNang.Controls.Add(btnSua);
            pnlNutChucNang.Controls.Add(btnThem);
            pnlNutChucNang.Controls.Add(btnTinhHocPhi);
            pnlNutChucNang.Location = new Point(227, 456);
            pnlNutChucNang.Name = "pnlNutChucNang";
            pnlNutChucNang.Size = new Size(548, 40);
            pnlNutChucNang.TabIndex = 7;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(412, 2);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(124, 36);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(278, 2);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(124, 36);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(144, 2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(124, 36);
            btnThem.TabIndex = 1;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnTinhHocPhi
            // 
            btnTinhHocPhi.Location = new Point(10, 2);
            btnTinhHocPhi.Name = "btnTinhHocPhi";
            btnTinhHocPhi.Size = new Size(124, 36);
            btnTinhHocPhi.TabIndex = 0;
            btnTinhHocPhi.Text = "Tính học phí";
            btnTinhHocPhi.UseVisualStyleBackColor = true;
            // 
            // HocPhi
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1008, 505);
            Controls.Add(pnlNutChucNang);
            Controls.Add(dgvHocPhi);
            Controls.Add(pnlThanhLoc);
            Controls.Add(tlpHocPhi);
            Controls.Add(lblThongTinHP);
            Controls.Add(tlpSinhVien);
            Controls.Add(lblThongTinSV);
            Controls.Add(lblTieuDe);
            Font = new Font("Times New Roman", 9F);
            ForeColor = Color.FromArgb(30, 41, 59);
            Name = "HocPhi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý học phí";
            tlpSinhVien.ResumeLayout(false);
            pnlSV1.ResumeLayout(false);
            pnlSV1.PerformLayout();
            pnlSV2.ResumeLayout(false);
            pnlSV2.PerformLayout();
            pnlSV3.ResumeLayout(false);
            pnlSV3.PerformLayout();
            pnlSV4.ResumeLayout(false);
            pnlSV4.PerformLayout();
            tlpHocPhi.ResumeLayout(false);
            pnlHP1.ResumeLayout(false);
            pnlHP1.PerformLayout();
            pnlHP2.ResumeLayout(false);
            pnlHP2.PerformLayout();
            pnlHP3.ResumeLayout(false);
            pnlHP3.PerformLayout();
            pnlHP4.ResumeLayout(false);
            pnlHP4.PerformLayout();
            pnlThanhLoc.ResumeLayout(false);
            pnlThanhLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHocPhi).EndInit();
            pnlNutChucNang.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblThongTinSV;
        private System.Windows.Forms.TableLayoutPanel tlpSinhVien;
        private System.Windows.Forms.Panel pnlSV1;
        private System.Windows.Forms.Panel pnlSV2;
        private System.Windows.Forms.Panel pnlSV3;
        private System.Windows.Forms.Panel pnlSV4;
        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.TextBox txtLop;
        private System.Windows.Forms.Label lblMienGiam;
        private System.Windows.Forms.ComboBox cboMienGiam;
        private System.Windows.Forms.Label lblThongTinHP;
        private System.Windows.Forms.TableLayoutPanel tlpHocPhi;
        private System.Windows.Forms.Panel pnlHP1;
        private System.Windows.Forms.Panel pnlHP2;
        private System.Windows.Forms.Panel pnlHP3;
        private System.Windows.Forms.Panel pnlHP4;
        private System.Windows.Forms.Label lblHocKy;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Label lblTyLeGiam;
        private System.Windows.Forms.TextBox txtTyLeGiam;
        private System.Windows.Forms.Label lblNamHoc;
        private System.Windows.Forms.ComboBox cboNamHoc;
        private System.Windows.Forms.Label lblTienGiam;
        private System.Windows.Forms.TextBox txtTienGiam;
        private System.Windows.Forms.Label lblSoTinChi;
        private System.Windows.Forms.TextBox txtSoTinChi;
        private System.Windows.Forms.Label lblThucPhaiDong;
        private System.Windows.Forms.TextBox txtThucPhaiDong;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Panel pnlThanhLoc;
        private System.Windows.Forms.Label lblDanhSachHocPhi;
        private System.Windows.Forms.Label lblLocNhanh;
        private System.Windows.Forms.TextBox txtLocMaSV;
        private System.Windows.Forms.ComboBox cboLocHocKy;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnBoLoc;
        private System.Windows.Forms.DataGridView dgvHocPhi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaHP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHocKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNamHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoTC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThucPhaiDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Panel pnlNutChucNang;
        private System.Windows.Forms.Button btnTinhHocPhi;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLamMoi;
    }
}