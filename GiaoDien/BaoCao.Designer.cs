namespace GiaoDien
{
    partial class BaoCao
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();

            this.tabControl = new System.Windows.Forms.TabControl();
            this.tbChuaDong = new System.Windows.Forms.TabPage();
            this.lblTongSVNo = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTongNo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvChuaDong = new System.Windows.Forms.DataGridView();
            this.col1_MaSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col1_HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col1_MaLop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col1_HocKy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col1_NamHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col1_PhaiDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col1_DaDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col1_ConNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col1_TrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnThongKeNo = new System.Windows.Forms.Button();
            this.cboLop1 = new System.Windows.Forms.ComboBox();
            this.cboHocKy1 = new System.Windows.Forms.ComboBox();
            this.cboNamHoc1 = new System.Windows.Forms.ComboBox();
            this.tpDoanhThu = new System.Windows.Forms.TabPage();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.col2_MaPT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2_MaSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2_HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2_MaLop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2_HocKy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2_NamHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2_SoTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2_NgayThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2_HinhThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2_NguoiThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnThongKeDoanhThu = new System.Windows.Forms.Button();
            this.cboHinhThuc2 = new System.Windows.Forms.ComboBox();
            this.cboHocKy2 = new System.Windows.Forms.ComboBox();
            this.cboNamHoc2 = new System.Windows.Forms.ComboBox();

            this.tabControl.SuspendLayout();
            this.tbChuaDong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuaDong)).BeginInit();
            this.tpDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tbChuaDong);
            this.tabControl.Controls.Add(this.tpDoanhThu);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1008, 505);
            this.tabControl.TabIndex = 0;
            // 
            // tbChuaDong
            // 
            this.tbChuaDong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbChuaDong.Controls.Add(this.lblTongSVNo);
            this.tbChuaDong.Controls.Add(this.label3);
            this.tbChuaDong.Controls.Add(this.lblTongNo);
            this.tbChuaDong.Controls.Add(this.label1);
            this.tbChuaDong.Controls.Add(this.dgvChuaDong);
            this.tbChuaDong.Controls.Add(this.btnThongKeNo);
            this.tbChuaDong.Controls.Add(this.cboLop1);
            this.tbChuaDong.Controls.Add(this.cboHocKy1);
            this.tbChuaDong.Controls.Add(this.cboNamHoc1);
            this.tbChuaDong.Location = new System.Drawing.Point(4, 29);
            this.tbChuaDong.Name = "tbChuaDong";
            this.tbChuaDong.Padding = new System.Windows.Forms.Padding(3);
            this.tbChuaDong.Size = new System.Drawing.Size(1000, 472);
            this.tbChuaDong.TabIndex = 0;
            this.tbChuaDong.Text = "Danh sách SV chưa đóng học phí";
            // 
            // lblTongSVNo
            // 
            this.lblTongSVNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTongSVNo.AutoSize = true;
            this.lblTongSVNo.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSVNo.Location = new System.Drawing.Point(870, 434);
            this.lblTongSVNo.Name = "lblTongSVNo";
            this.lblTongSVNo.Size = new System.Drawing.Size(87, 23);
            this.lblTongSVNo.TabIndex = 8;
            this.lblTongSVNo.Text = "0 sinh viên";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(640, 434);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(220, 23);
            this.label3.TabIndex = 7;
            this.label3.Text = "Tổng số sinh viên còn nợ:";
            // 
            // lblTongNo
            // 
            this.lblTongNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongNo.AutoSize = true;
            this.lblTongNo.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongNo.Location = new System.Drawing.Point(120, 434);
            this.lblTongNo.Name = "lblTongNo";
            this.lblTongNo.Size = new System.Drawing.Size(67, 23);
            this.lblTongNo.TabIndex = 6;
            this.lblTongNo.Text = "0 VNĐ";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 434);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 23);
            this.label1.TabIndex = 5;
            this.label1.Text = "Tổng nợ:";
            // 
            // dgvChuaDong
            // 
            this.dgvChuaDong.AllowUserToAddRows = false;
            this.dgvChuaDong.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChuaDong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvChuaDong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvChuaDong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChuaDong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col1_MaSV,
            this.col1_HoTen,
            this.col1_MaLop,
            this.col1_HocKy,
            this.col1_NamHoc,
            this.col1_PhaiDong,
            this.col1_DaDong,
            this.col1_ConNo,
            this.col1_TrangThai});
            this.dgvChuaDong.Location = new System.Drawing.Point(25, 65);
            this.dgvChuaDong.Name = "dgvChuaDong";
            this.dgvChuaDong.ReadOnly = true;
            this.dgvChuaDong.RowHeadersVisible = false;
            this.dgvChuaDong.Size = new System.Drawing.Size(950, 355);
            this.dgvChuaDong.TabIndex = 4;
            // 
            // col1_MaSV
            // 
            this.col1_MaSV.DataPropertyName = "MaSinhVien";
            this.col1_MaSV.FillWeight = 90F;
            this.col1_MaSV.HeaderText = "Mã SV";
            this.col1_MaSV.MinimumWidth = 8;
            this.col1_MaSV.Name = "col1_MaSV";
            this.col1_MaSV.ReadOnly = true;
            // 
            // col1_HoTen
            // 
            this.col1_HoTen.DataPropertyName = "HoTen";
            this.col1_HoTen.FillWeight = 135F;
            this.col1_HoTen.HeaderText = "Họ tên SV";
            this.col1_HoTen.MinimumWidth = 8;
            this.col1_HoTen.Name = "col1_HoTen";
            this.col1_HoTen.ReadOnly = true;
            // 
            // col1_MaLop
            // 
            this.col1_MaLop.DataPropertyName = "MaLop";
            this.col1_MaLop.FillWeight = 110F;
            this.col1_MaLop.HeaderText = "Lớp";
            this.col1_MaLop.MinimumWidth = 8;
            this.col1_MaLop.Name = "col1_MaLop";
            this.col1_MaLop.ReadOnly = true;
            // 
            // col1_HocKy
            // 
            this.col1_HocKy.DataPropertyName = "HocKy";
            this.col1_HocKy.FillWeight = 45F;
            this.col1_HocKy.HeaderText = "Kỳ";
            this.col1_HocKy.MinimumWidth = 8;
            this.col1_HocKy.Name = "col1_HocKy";
            this.col1_HocKy.ReadOnly = true;
            // 
            // col1_NamHoc
            // 
            this.col1_NamHoc.DataPropertyName = "NamHoc";
            this.col1_NamHoc.FillWeight = 90F;
            this.col1_NamHoc.HeaderText = "Năm học";
            this.col1_NamHoc.MinimumWidth = 8;
            this.col1_NamHoc.Name = "col1_NamHoc";
            this.col1_NamHoc.ReadOnly = true;
            // 
            // col1_PhaiDong
            // 
            this.col1_PhaiDong.DataPropertyName = "ThucPhaiDong";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            this.col1_PhaiDong.DefaultCellStyle = dataGridViewCellStyle2;
            this.col1_PhaiDong.FillWeight = 95F;
            this.col1_PhaiDong.HeaderText = "Phải đóng";
            this.col1_PhaiDong.MinimumWidth = 8;
            this.col1_PhaiDong.Name = "col1_PhaiDong";
            this.col1_PhaiDong.ReadOnly = true;
            // 
            // col1_DaDong
            // 
            this.col1_DaDong.DataPropertyName = "DaDong";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            this.col1_DaDong.DefaultCellStyle = dataGridViewCellStyle3;
            this.col1_DaDong.FillWeight = 95F;
            this.col1_DaDong.HeaderText = "Đã đóng";
            this.col1_DaDong.MinimumWidth = 8;
            this.col1_DaDong.Name = "col1_DaDong";
            this.col1_DaDong.ReadOnly = true;
            // 
            // col1_ConNo
            // 
            this.col1_ConNo.DataPropertyName = "ConNo";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            this.col1_ConNo.DefaultCellStyle = dataGridViewCellStyle4;
            this.col1_ConNo.FillWeight = 95F;
            this.col1_ConNo.HeaderText = "Còn nợ";
            this.col1_ConNo.MinimumWidth = 8;
            this.col1_ConNo.Name = "col1_ConNo";
            this.col1_ConNo.ReadOnly = true;
            // 
            // col1_TrangThai
            // 
            this.col1_TrangThai.DataPropertyName = "TrangThaiDong";
            this.col1_TrangThai.FillWeight = 105F;
            this.col1_TrangThai.HeaderText = "Trạng thái";
            this.col1_TrangThai.MinimumWidth = 8;
            this.col1_TrangThai.Name = "col1_TrangThai";
            this.col1_TrangThai.ReadOnly = true;
            // 
            // btnThongKeNo
            // 
            this.btnThongKeNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThongKeNo.Location = new System.Drawing.Point(825, 19);
            this.btnThongKeNo.Name = "btnThongKeNo";
            this.btnThongKeNo.Size = new System.Drawing.Size(150, 34);
            this.btnThongKeNo.TabIndex = 3;
            this.btnThongKeNo.Text = "Thống Kê Nợ";
            this.btnThongKeNo.UseVisualStyleBackColor = true;
            this.btnThongKeNo.Click += new System.EventHandler(this.btnThongKeNo_Click);
            // 
            // cboLop1
            // 
            this.cboLop1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop1.FormattingEnabled = true;
            this.cboLop1.Location = new System.Drawing.Point(505, 22);
            this.cboLop1.Name = "cboLop1";
            this.cboLop1.Size = new System.Drawing.Size(210, 28);
            this.cboLop1.TabIndex = 2;
            // 
            // cboHocKy1
            // 
            this.cboHocKy1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocKy1.FormattingEnabled = true;
            this.cboHocKy1.Location = new System.Drawing.Point(265, 22);
            this.cboHocKy1.Name = "cboHocKy1";
            this.cboHocKy1.Size = new System.Drawing.Size(210, 28);
            this.cboHocKy1.TabIndex = 1;
            // 
            // cboNamHoc1
            // 
            this.cboNamHoc1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNamHoc1.FormattingEnabled = true;
            this.cboNamHoc1.Location = new System.Drawing.Point(25, 22);
            this.cboNamHoc1.Name = "cboNamHoc1";
            this.cboNamHoc1.Size = new System.Drawing.Size(210, 28);
            this.cboNamHoc1.TabIndex = 0;
            // 
            // tpDoanhThu
            // 
            this.tpDoanhThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tpDoanhThu.Controls.Add(this.lblTongDoanhThu);
            this.tpDoanhThu.Controls.Add(this.label2);
            this.tpDoanhThu.Controls.Add(this.dgvDoanhThu);
            this.tpDoanhThu.Controls.Add(this.btnThongKeDoanhThu);
            this.tpDoanhThu.Controls.Add(this.cboHinhThuc2);
            this.tpDoanhThu.Controls.Add(this.cboHocKy2);
            this.tpDoanhThu.Controls.Add(this.cboNamHoc2);
            this.tpDoanhThu.Location = new System.Drawing.Point(4, 29);
            this.tpDoanhThu.Name = "tpDoanhThu";
            this.tpDoanhThu.Padding = new System.Windows.Forms.Padding(3);
            this.tpDoanhThu.Size = new System.Drawing.Size(1000, 472);
            this.tpDoanhThu.TabIndex = 1;
            this.tpDoanhThu.Text = "Thống kê thu học phí";
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongDoanhThu.Location = new System.Drawing.Point(125, 434);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(67, 23);
            this.lblTongDoanhThu.TabIndex = 6;
            this.lblTongDoanhThu.Text = "0 VNĐ";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 434);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 23);
            this.label2.TabIndex = 5;
            this.label2.Text = "Tổng thu:";
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDoanhThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDoanhThu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col2_MaPT,
            this.col2_MaSV,
            this.col2_HoTen,
            this.col2_MaLop,
            this.col2_HocKy,
            this.col2_NamHoc,
            this.col2_SoTien,
            this.col2_NgayThu,
            this.col2_HinhThuc,
            this.col2_NguoiThu});
            this.dgvDoanhThu.Location = new System.Drawing.Point(25, 65);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.RowHeadersVisible = false;
            this.dgvDoanhThu.Size = new System.Drawing.Size(950, 355);
            this.dgvDoanhThu.TabIndex = 4;
            // 
            // col2_MaPT
            // 
            this.col2_MaPT.DataPropertyName = "MaPhieuThu";
            this.col2_MaPT.FillWeight = 60F;
            this.col2_MaPT.HeaderText = "Mã PT";
            this.col2_MaPT.MinimumWidth = 8;
            this.col2_MaPT.Name = "col2_MaPT";
            this.col2_MaPT.ReadOnly = true;
            // 
            // col2_MaSV
            // 
            this.col2_MaSV.DataPropertyName = "MaSinhVien";
            this.col2_MaSV.FillWeight = 90F;
            this.col2_MaSV.HeaderText = "Mã SV";
            this.col2_MaSV.MinimumWidth = 8;
            this.col2_MaSV.Name = "col2_MaSV";
            this.col2_MaSV.ReadOnly = true;
            // 
            // col2_HoTen
            // 
            this.col2_HoTen.DataPropertyName = "HoTen";
            this.col2_HoTen.FillWeight = 130F;
            this.col2_HoTen.HeaderText = "Họ tên SV";
            this.col2_HoTen.MinimumWidth = 8;
            this.col2_HoTen.Name = "col2_HoTen";
            this.col2_HoTen.ReadOnly = true;
            // 
            // col2_MaLop
            // 
            this.col2_MaLop.DataPropertyName = "MaLop";
            this.col2_MaLop.FillWeight = 110F;
            this.col2_MaLop.HeaderText = "Lớp";
            this.col2_MaLop.MinimumWidth = 8;
            this.col2_MaLop.Name = "col2_MaLop";
            this.col2_MaLop.ReadOnly = true;
            // 
            // col2_HocKy
            // 
            this.col2_HocKy.DataPropertyName = "HocKy";
            this.col2_HocKy.FillWeight = 45F;
            this.col2_HocKy.HeaderText = "Kỳ";
            this.col2_HocKy.MinimumWidth = 8;
            this.col2_HocKy.Name = "col2_HocKy";
            this.col2_HocKy.ReadOnly = true;
            // 
            // col2_NamHoc
            // 
            this.col2_NamHoc.DataPropertyName = "NamHoc";
            this.col2_NamHoc.FillWeight = 85F;
            this.col2_NamHoc.HeaderText = "Năm học";
            this.col2_NamHoc.MinimumWidth = 8;
            this.col2_NamHoc.Name = "col2_NamHoc";
            this.col2_NamHoc.ReadOnly = true;
            // 
            // col2_SoTien
            // 
            this.col2_SoTien.DataPropertyName = "SoTienThu";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            this.col2_SoTien.DefaultCellStyle = dataGridViewCellStyle6;
            this.col2_SoTien.FillWeight = 95F;
            this.col2_SoTien.HeaderText = "Số tiền thu";
            this.col2_SoTien.MinimumWidth = 8;
            this.col2_SoTien.Name = "col2_SoTien";
            this.col2_SoTien.ReadOnly = true;
            // 
            // col2_NgayThu
            // 
            this.col2_NgayThu.DataPropertyName = "NgayThu";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.Format = "dd/MM/yyyy";
            this.col2_NgayThu.DefaultCellStyle = dataGridViewCellStyle7;
            this.col2_NgayThu.FillWeight = 85F;
            this.col2_NgayThu.HeaderText = "Ngày thu";
            this.col2_NgayThu.MinimumWidth = 8;
            this.col2_NgayThu.Name = "col2_NgayThu";
            this.col2_NgayThu.ReadOnly = true;
            // 
            // col2_HinhThuc
            // 
            this.col2_HinhThuc.DataPropertyName = "HinhThucThanhToan";
            this.col2_HinhThuc.FillWeight = 105F;
            this.col2_HinhThuc.HeaderText = "Hình thức";
            this.col2_HinhThuc.MinimumWidth = 8;
            this.col2_HinhThuc.Name = "col2_HinhThuc";
            this.col2_HinhThuc.ReadOnly = true;
            // 
            // col2_NguoiThu
            // 
            this.col2_NguoiThu.DataPropertyName = "NguoiThu";
            this.col2_NguoiThu.FillWeight = 105F;
            this.col2_NguoiThu.HeaderText = "Người thu";
            this.col2_NguoiThu.MinimumWidth = 8;
            this.col2_NguoiThu.Name = "col2_NguoiThu";
            this.col2_NguoiThu.ReadOnly = true;
            // 
            // btnThongKeDoanhThu
            // 
            this.btnThongKeDoanhThu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThongKeDoanhThu.Location = new System.Drawing.Point(825, 19);
            this.btnThongKeDoanhThu.Name = "btnThongKeDoanhThu";
            this.btnThongKeDoanhThu.Size = new System.Drawing.Size(150, 34);
            this.btnThongKeDoanhThu.TabIndex = 3;
            this.btnThongKeDoanhThu.Text = "Thống Kê";
            this.btnThongKeDoanhThu.UseVisualStyleBackColor = true;
            this.btnThongKeDoanhThu.Click += new System.EventHandler(this.btnThongKeDoanhThu_Click);
            // 
            // cboHinhThuc2
            // 
            this.cboHinhThuc2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHinhThuc2.FormattingEnabled = true;
            this.cboHinhThuc2.Location = new System.Drawing.Point(505, 22);
            this.cboHinhThuc2.Name = "cboHinhThuc2";
            this.cboHinhThuc2.Size = new System.Drawing.Size(210, 28);
            this.cboHinhThuc2.TabIndex = 2;
            // 
            // cboHocKy2
            // 
            this.cboHocKy2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocKy2.FormattingEnabled = true;
            this.cboHocKy2.Location = new System.Drawing.Point(265, 22);
            this.cboHocKy2.Name = "cboHocKy2";
            this.cboHocKy2.Size = new System.Drawing.Size(210, 28);
            this.cboHocKy2.TabIndex = 1;
            // 
            // cboNamHoc2
            // 
            this.cboNamHoc2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNamHoc2.FormattingEnabled = true;
            this.cboNamHoc2.Location = new System.Drawing.Point(25, 22);
            this.cboNamHoc2.Name = "cboNamHoc2";
            this.cboNamHoc2.Size = new System.Drawing.Size(210, 28);
            this.cboNamHoc2.TabIndex = 0;
            // 
            // BaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 505);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.Name = "BaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo thống kê học phí";
            this.Load += new System.EventHandler(this.BaoCao_Load);
            this.tabControl.ResumeLayout(false);
            this.tbChuaDong.ResumeLayout(false);
            this.tbChuaDong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuaDong)).EndInit();
            this.tpDoanhThu.ResumeLayout(false);
            this.tpDoanhThu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tbChuaDong;
        private System.Windows.Forms.TabPage tpDoanhThu;
        private System.Windows.Forms.Button btnThongKeNo;
        private System.Windows.Forms.ComboBox cboLop1;
        private System.Windows.Forms.ComboBox cboHocKy1;
        private System.Windows.Forms.ComboBox cboNamHoc1;
        private System.Windows.Forms.Label lblTongNo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvChuaDong;
        private System.Windows.Forms.ComboBox cboNamHoc2;
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.Button btnThongKeDoanhThu;
        private System.Windows.Forms.ComboBox cboHinhThuc2;
        private System.Windows.Forms.ComboBox cboHocKy2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTongDoanhThu;

        private System.Windows.Forms.DataGridViewTextBoxColumn col1_MaSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1_HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1_MaLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1_HocKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1_NamHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1_PhaiDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1_DaDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1_ConNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1_TrangThai;

        private System.Windows.Forms.DataGridViewTextBoxColumn col2_MaPT;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2_MaSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2_HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2_MaLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2_HocKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2_NamHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2_SoTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2_NgayThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2_HinhThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2_NguoiThu;
        private System.Windows.Forms.Label lblTongSVNo;
        private System.Windows.Forms.Label label3;
    }
}