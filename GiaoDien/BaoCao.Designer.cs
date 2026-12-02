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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            tabControl = new TabControl();
            tbChuaDong = new TabPage();
            lblTongSVNo = new Label();
            label3 = new Label();
            lblTongNo = new Label();
            label1 = new Label();
            dgvChuaDong = new DataGridView();
            col1_MaSV = new DataGridViewTextBoxColumn();
            col1_HoTen = new DataGridViewTextBoxColumn();
            col1_MaLop = new DataGridViewTextBoxColumn();
            col1_HocKy = new DataGridViewTextBoxColumn();
            col1_NamHoc = new DataGridViewTextBoxColumn();
            col1_PhaiDong = new DataGridViewTextBoxColumn();
            col1_DaDong = new DataGridViewTextBoxColumn();
            col1_ConNo = new DataGridViewTextBoxColumn();
            col1_TrangThai = new DataGridViewTextBoxColumn();
            btnThongKeNo = new Button();
            cboLop1 = new ComboBox();
            cboHocKy1 = new ComboBox();
            cboNamHoc1 = new ComboBox();
            tpDoanhThu = new TabPage();
            lblTongDoanhThu = new Label();
            label2 = new Label();
            dgvDoanhThu = new DataGridView();
            col2_MaPT = new DataGridViewTextBoxColumn();
            col2_MaSV = new DataGridViewTextBoxColumn();
            col2_HoTen = new DataGridViewTextBoxColumn();
            col2_MaLop = new DataGridViewTextBoxColumn();
            col2_HocKy = new DataGridViewTextBoxColumn();
            col2_NamHoc = new DataGridViewTextBoxColumn();
            col2_SoTien = new DataGridViewTextBoxColumn();
            col2_NgayThu = new DataGridViewTextBoxColumn();
            col2_HinhThuc = new DataGridViewTextBoxColumn();
            col2_NguoiThu = new DataGridViewTextBoxColumn();
            btnThongKeDoanhThu = new Button();
            cboHinhThuc2 = new ComboBox();
            cboHocKy2 = new ComboBox();
            cboNamHoc2 = new ComboBox();
            tabControl.SuspendLayout();
            tbChuaDong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChuaDong).BeginInit();
            tpDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tbChuaDong);
            tabControl.Controls.Add(tpDoanhThu);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1008, 505);
            tabControl.TabIndex = 0;
            // 
            // tbChuaDong
            // 
            tbChuaDong.BackColor = Color.FromArgb(248, 250, 252);
            tbChuaDong.Controls.Add(lblTongSVNo);
            tbChuaDong.Controls.Add(label3);
            tbChuaDong.Controls.Add(lblTongNo);
            tbChuaDong.Controls.Add(label1);
            tbChuaDong.Controls.Add(dgvChuaDong);
            tbChuaDong.Controls.Add(btnThongKeNo);
            tbChuaDong.Controls.Add(cboLop1);
            tbChuaDong.Controls.Add(cboHocKy1);
            tbChuaDong.Controls.Add(cboNamHoc1);
            tbChuaDong.Location = new Point(4, 29);
            tbChuaDong.Name = "tbChuaDong";
            tbChuaDong.Padding = new Padding(3);
            tbChuaDong.Size = new Size(1000, 472);
            tbChuaDong.TabIndex = 0;
            tbChuaDong.Text = "Danh sách SV chưa đóng học phí";
            // 
            // lblTongSVNo
            // 
            lblTongSVNo.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTongSVNo.AutoSize = true;
            lblTongSVNo.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongSVNo.Location = new Point(865, 434);
            lblTongSVNo.Name = "lblTongSVNo";
            lblTongSVNo.Size = new Size(97, 23);
            lblTongSVNo.TabIndex = 8;
            lblTongSVNo.Text = "0 sinh viên";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(585, 434);
            label3.Name = "label3";
            label3.Size = new Size(220, 23);
            label3.TabIndex = 7;
            label3.Text = "Tổng số sinh viên còn nợ:";
            // 
            // lblTongNo
            // 
            lblTongNo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongNo.AutoSize = true;
            lblTongNo.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongNo.Location = new Point(120, 434);
            lblTongNo.Name = "lblTongNo";
            lblTongNo.Size = new Size(67, 23);
            lblTongNo.TabIndex = 6;
            lblTongNo.Text = "0 VNĐ";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 434);
            label1.Name = "label1";
            label1.Size = new Size(86, 23);
            label1.TabIndex = 5;
            label1.Text = "Tổng nợ:";
            // 
            // dgvChuaDong
            // 
            dgvChuaDong.AllowUserToAddRows = false;
            dgvChuaDong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChuaDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvChuaDong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvChuaDong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChuaDong.Columns.AddRange(new DataGridViewColumn[] { col1_MaSV, col1_HoTen, col1_MaLop, col1_HocKy, col1_NamHoc, col1_PhaiDong, col1_DaDong, col1_ConNo, col1_TrangThai });
            dgvChuaDong.Location = new Point(25, 65);
            dgvChuaDong.Name = "dgvChuaDong";
            dgvChuaDong.ReadOnly = true;
            dgvChuaDong.RowHeadersVisible = false;
            dgvChuaDong.RowHeadersWidth = 62;
            dgvChuaDong.Size = new Size(950, 355);
            dgvChuaDong.TabIndex = 4;
            // 
            // col1_MaSV
            // 
            col1_MaSV.DataPropertyName = "MaSinhVien";
            col1_MaSV.FillWeight = 90F;
            col1_MaSV.HeaderText = "Mã SV";
            col1_MaSV.MinimumWidth = 8;
            col1_MaSV.Name = "col1_MaSV";
            col1_MaSV.ReadOnly = true;
            // 
            // col1_HoTen
            // 
            col1_HoTen.DataPropertyName = "HoTen";
            col1_HoTen.FillWeight = 135F;
            col1_HoTen.HeaderText = "Họ tên SV";
            col1_HoTen.MinimumWidth = 8;
            col1_HoTen.Name = "col1_HoTen";
            col1_HoTen.ReadOnly = true;
            // 
            // col1_MaLop
            // 
            col1_MaLop.DataPropertyName = "MaLop";
            col1_MaLop.FillWeight = 110F;
            col1_MaLop.HeaderText = "Lớp";
            col1_MaLop.MinimumWidth = 8;
            col1_MaLop.Name = "col1_MaLop";
            col1_MaLop.ReadOnly = true;
            // 
            // col1_HocKy
            // 
            col1_HocKy.DataPropertyName = "HocKy";
            col1_HocKy.FillWeight = 45F;
            col1_HocKy.HeaderText = "Kỳ";
            col1_HocKy.MinimumWidth = 8;
            col1_HocKy.Name = "col1_HocKy";
            col1_HocKy.ReadOnly = true;
            // 
            // col1_NamHoc
            // 
            col1_NamHoc.DataPropertyName = "NamHoc";
            col1_NamHoc.FillWeight = 90F;
            col1_NamHoc.HeaderText = "Năm học";
            col1_NamHoc.MinimumWidth = 8;
            col1_NamHoc.Name = "col1_NamHoc";
            col1_NamHoc.ReadOnly = true;
            // 
            // col1_PhaiDong
            // 
            col1_PhaiDong.DataPropertyName = "ThucPhaiDong";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            col1_PhaiDong.DefaultCellStyle = dataGridViewCellStyle2;
            col1_PhaiDong.FillWeight = 95F;
            col1_PhaiDong.HeaderText = "Phải đóng";
            col1_PhaiDong.MinimumWidth = 8;
            col1_PhaiDong.Name = "col1_PhaiDong";
            col1_PhaiDong.ReadOnly = true;
            // 
            // col1_DaDong
            // 
            col1_DaDong.DataPropertyName = "DaDong";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            col1_DaDong.DefaultCellStyle = dataGridViewCellStyle3;
            col1_DaDong.FillWeight = 95F;
            col1_DaDong.HeaderText = "Đã đóng";
            col1_DaDong.MinimumWidth = 8;
            col1_DaDong.Name = "col1_DaDong";
            col1_DaDong.ReadOnly = true;
            // 
            // col1_ConNo
            // 
            col1_ConNo.DataPropertyName = "ConNo";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            col1_ConNo.DefaultCellStyle = dataGridViewCellStyle4;
            col1_ConNo.FillWeight = 95F;
            col1_ConNo.HeaderText = "Còn nợ";
            col1_ConNo.MinimumWidth = 8;
            col1_ConNo.Name = "col1_ConNo";
            col1_ConNo.ReadOnly = true;
            // 
            // col1_TrangThai
            // 
            col1_TrangThai.DataPropertyName = "TrangThaiDong";
            col1_TrangThai.FillWeight = 105F;
            col1_TrangThai.HeaderText = "Trạng thái";
            col1_TrangThai.MinimumWidth = 8;
            col1_TrangThai.Name = "col1_TrangThai";
            col1_TrangThai.ReadOnly = true;
            // 
            // btnThongKeNo
            // 
            btnThongKeNo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThongKeNo.Location = new Point(825, 19);
            btnThongKeNo.Name = "btnThongKeNo";
            btnThongKeNo.Size = new Size(150, 34);
            btnThongKeNo.TabIndex = 3;
            btnThongKeNo.Text = "Thống Kê Nợ";
            btnThongKeNo.UseVisualStyleBackColor = true;
            btnThongKeNo.Click += btnThongKeNo_Click;
            // 
            // cboLop1
            // 
            cboLop1.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop1.FormattingEnabled = true;
            cboLop1.Location = new Point(505, 22);
            cboLop1.Name = "cboLop1";
            cboLop1.Size = new Size(210, 28);
            cboLop1.TabIndex = 2;
            // 
            // cboHocKy1
            // 
            cboHocKy1.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKy1.FormattingEnabled = true;
            cboHocKy1.Location = new Point(265, 22);
            cboHocKy1.Name = "cboHocKy1";
            cboHocKy1.Size = new Size(210, 28);
            cboHocKy1.TabIndex = 1;
            // 
            // cboNamHoc1
            // 
            cboNamHoc1.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNamHoc1.FormattingEnabled = true;
            cboNamHoc1.Location = new Point(25, 22);
            cboNamHoc1.Name = "cboNamHoc1";
            cboNamHoc1.Size = new Size(210, 28);
            cboNamHoc1.TabIndex = 0;
            // 
            // tpDoanhThu
            // 
            tpDoanhThu.BackColor = Color.FromArgb(248, 250, 252);
            tpDoanhThu.Controls.Add(lblTongDoanhThu);
            tpDoanhThu.Controls.Add(label2);
            tpDoanhThu.Controls.Add(dgvDoanhThu);
            tpDoanhThu.Controls.Add(btnThongKeDoanhThu);
            tpDoanhThu.Controls.Add(cboHinhThuc2);
            tpDoanhThu.Controls.Add(cboHocKy2);
            tpDoanhThu.Controls.Add(cboNamHoc2);
            tpDoanhThu.Location = new Point(4, 29);
            tpDoanhThu.Name = "tpDoanhThu";
            tpDoanhThu.Padding = new Padding(3);
            tpDoanhThu.Size = new Size(1000, 472);
            tpDoanhThu.TabIndex = 1;
            tpDoanhThu.Text = "Thống kê thu học phí";
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongDoanhThu.Location = new Point(125, 449);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(67, 23);
            lblTongDoanhThu.TabIndex = 6;
            lblTongDoanhThu.Text = "0 VNĐ";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(25, 449);
            label2.Name = "label2";
            label2.Size = new Size(92, 23);
            label2.TabIndex = 5;
            label2.Text = "Tổng thu:";
            // 
            // dgvDoanhThu
            // 
            dgvDoanhThu.AllowUserToAddRows = false;
            dgvDoanhThu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvDoanhThu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThu.Columns.AddRange(new DataGridViewColumn[] { col2_MaPT, col2_MaSV, col2_HoTen, col2_MaLop, col2_HocKy, col2_NamHoc, col2_SoTien, col2_NgayThu, col2_HinhThuc, col2_NguoiThu });
            dgvDoanhThu.Location = new Point(25, 65);
            dgvDoanhThu.Name = "dgvDoanhThu";
            dgvDoanhThu.ReadOnly = true;
            dgvDoanhThu.RowHeadersVisible = false;
            dgvDoanhThu.RowHeadersWidth = 62;
            dgvDoanhThu.Size = new Size(950, 370);
            dgvDoanhThu.TabIndex = 4;
            // 
            // col2_MaPT
            // 
            col2_MaPT.DataPropertyName = "MaPhieuThu";
            col2_MaPT.FillWeight = 60F;
            col2_MaPT.HeaderText = "Mã PT";
            col2_MaPT.MinimumWidth = 8;
            col2_MaPT.Name = "col2_MaPT";
            col2_MaPT.ReadOnly = true;
            // 
            // col2_MaSV
            // 
            col2_MaSV.DataPropertyName = "MaSinhVien";
            col2_MaSV.FillWeight = 90F;
            col2_MaSV.HeaderText = "Mã SV";
            col2_MaSV.MinimumWidth = 8;
            col2_MaSV.Name = "col2_MaSV";
            col2_MaSV.ReadOnly = true;
            // 
            // col2_HoTen
            // 
            col2_HoTen.DataPropertyName = "HoTen";
            col2_HoTen.FillWeight = 130F;
            col2_HoTen.HeaderText = "Họ tên SV";
            col2_HoTen.MinimumWidth = 8;
            col2_HoTen.Name = "col2_HoTen";
            col2_HoTen.ReadOnly = true;
            // 
            // col2_MaLop
            // 
            col2_MaLop.DataPropertyName = "MaLop";
            col2_MaLop.FillWeight = 110F;
            col2_MaLop.HeaderText = "Lớp";
            col2_MaLop.MinimumWidth = 8;
            col2_MaLop.Name = "col2_MaLop";
            col2_MaLop.ReadOnly = true;
            // 
            // col2_HocKy
            // 
            col2_HocKy.DataPropertyName = "HocKy";
            col2_HocKy.FillWeight = 45F;
            col2_HocKy.HeaderText = "Kỳ";
            col2_HocKy.MinimumWidth = 8;
            col2_HocKy.Name = "col2_HocKy";
            col2_HocKy.ReadOnly = true;
            // 
            // col2_NamHoc
            // 
            col2_NamHoc.DataPropertyName = "NamHoc";
            col2_NamHoc.FillWeight = 85F;
            col2_NamHoc.HeaderText = "Năm học";
            col2_NamHoc.MinimumWidth = 8;
            col2_NamHoc.Name = "col2_NamHoc";
            col2_NamHoc.ReadOnly = true;
            // 
            // col2_SoTien
            // 
            col2_SoTien.DataPropertyName = "SoTienThu";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            col2_SoTien.DefaultCellStyle = dataGridViewCellStyle6;
            col2_SoTien.FillWeight = 95F;
            col2_SoTien.HeaderText = "Số tiền thu";
            col2_SoTien.MinimumWidth = 8;
            col2_SoTien.Name = "col2_SoTien";
            col2_SoTien.ReadOnly = true;
            // 
            // col2_NgayThu
            // 
            col2_NgayThu.DataPropertyName = "NgayThu";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.Format = "dd/MM/yyyy";
            col2_NgayThu.DefaultCellStyle = dataGridViewCellStyle7;
            col2_NgayThu.FillWeight = 85F;
            col2_NgayThu.HeaderText = "Ngày thu";
            col2_NgayThu.MinimumWidth = 8;
            col2_NgayThu.Name = "col2_NgayThu";
            col2_NgayThu.ReadOnly = true;
            // 
            // col2_HinhThuc
            // 
            col2_HinhThuc.DataPropertyName = "HinhThucThanhToan";
            col2_HinhThuc.FillWeight = 105F;
            col2_HinhThuc.HeaderText = "Hình thức";
            col2_HinhThuc.MinimumWidth = 8;
            col2_HinhThuc.Name = "col2_HinhThuc";
            col2_HinhThuc.ReadOnly = true;
            // 
            // col2_NguoiThu
            // 
            col2_NguoiThu.DataPropertyName = "NguoiThu";
            col2_NguoiThu.FillWeight = 105F;
            col2_NguoiThu.HeaderText = "Người thu";
            col2_NguoiThu.MinimumWidth = 8;
            col2_NguoiThu.Name = "col2_NguoiThu";
            col2_NguoiThu.ReadOnly = true;
            // 
            // btnThongKeDoanhThu
            // 
            btnThongKeDoanhThu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThongKeDoanhThu.Location = new Point(825, 19);
            btnThongKeDoanhThu.Name = "btnThongKeDoanhThu";
            btnThongKeDoanhThu.Size = new Size(150, 34);
            btnThongKeDoanhThu.TabIndex = 3;
            btnThongKeDoanhThu.Text = "Thống Kê";
            btnThongKeDoanhThu.UseVisualStyleBackColor = true;
            btnThongKeDoanhThu.Click += btnThongKeDoanhThu_Click;
            // 
            // cboHinhThuc2
            // 
            cboHinhThuc2.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThuc2.FormattingEnabled = true;
            cboHinhThuc2.Location = new Point(505, 22);
            cboHinhThuc2.Name = "cboHinhThuc2";
            cboHinhThuc2.Size = new Size(210, 28);
            cboHinhThuc2.TabIndex = 2;
            // 
            // cboHocKy2
            // 
            cboHocKy2.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKy2.FormattingEnabled = true;
            cboHocKy2.Location = new Point(265, 22);
            cboHocKy2.Name = "cboHocKy2";
            cboHocKy2.Size = new Size(210, 28);
            cboHocKy2.TabIndex = 1;
            // 
            // cboNamHoc2
            // 
            cboNamHoc2.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNamHoc2.FormattingEnabled = true;
            cboNamHoc2.Location = new Point(25, 22);
            cboNamHoc2.Name = "cboNamHoc2";
            cboNamHoc2.Size = new Size(210, 28);
            cboNamHoc2.TabIndex = 0;
            // 
            // BaoCao
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 505);
            Controls.Add(tabControl);
            Font = new Font("Times New Roman", 9F);
            ForeColor = Color.FromArgb(30, 41, 59);
            Margin = new Padding(4);
            Name = "BaoCao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Báo cáo thống kê học phí";
            Load += BaoCao_Load;
            tabControl.ResumeLayout(false);
            tbChuaDong.ResumeLayout(false);
            tbChuaDong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChuaDong).EndInit();
            tpDoanhThu.ResumeLayout(false);
            tpDoanhThu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
            ResumeLayout(false);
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