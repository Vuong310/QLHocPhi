namespace GiaoDien
{
    partial class ThanhToan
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
            label1 = new Label();
            label2 = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvHocPhi = new DataGridView();
            colMaSV = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtSoTienThu = new TextBox();
            cboHinhThuc = new ComboBox();
            txtNguoiThu = new TextBox();
            txtGhiChu = new TextBox();
            btnLapPhieuThu = new Button();
            label9 = new Label();
            dgvLichSuPhieuThu = new DataGridView();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvHocPhi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuPhieuThu).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 19);
            label1.Name = "label1";
            label1.Size = new Size(1408, 34);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ THANH TOÁN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(317, 76);
            label2.Name = "label2";
            label2.Size = new Size(168, 20);
            label2.TabIndex = 1;
            label2.Text = "Nhập Mã SV/Tên SV:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(517, 72);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(400, 28);
            txtTimKiem.TabIndex = 2;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(933, 70);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(156, 30);
            btnTimKiem.TabIndex = 3;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // dgvHocPhi
            // 
            dgvHocPhi.AllowUserToAddRows = false;
            dgvHocPhi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHocPhi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHocPhi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHocPhi.Columns.AddRange(new DataGridViewColumn[] { colMaSV, colHoTen, Column1, Column2, Column3, Column4 });
            dgvHocPhi.Location = new Point(33, 167);
            dgvHocPhi.Name = "dgvHocPhi";
            dgvHocPhi.ReadOnly = true;
            dgvHocPhi.RowHeadersVisible = false;
            dgvHocPhi.RowHeadersWidth = 62;
            dgvHocPhi.Size = new Size(822, 224);
            dgvHocPhi.TabIndex = 4;
            dgvHocPhi.CellClick += dgvHocPhi_CellClick;
            // 
            // colMaSV
            // 
            colMaSV.DataPropertyName = "MaSinhVien";
            colMaSV.FillWeight = 85F;
            colMaSV.HeaderText = "Mã SV";
            colMaSV.MinimumWidth = 8;
            colMaSV.Name = "colMaSV";
            colMaSV.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.FillWeight = 135F;
            colHoTen.HeaderText = "Họ tên SV";
            colHoTen.MinimumWidth = 8;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "HocKy";
            Column1.FillWeight = 55F;
            Column1.HeaderText = "Kỳ";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "NamHoc";
            Column2.FillWeight = 85F;
            Column2.HeaderText = "Năm học";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "ThucPhaiDong";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            Column3.DefaultCellStyle = dataGridViewCellStyle2;
            Column3.FillWeight = 95F;
            Column3.HeaderText = "Phải đóng";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "ConNo";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            Column4.DefaultCellStyle = dataGridViewCellStyle3;
            Column4.FillWeight = 95F;
            Column4.HeaderText = "Còn nợ";
            Column4.MinimumWidth = 8;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // label3
            // 
            label3.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
            label3.Location = new Point(33, 133);
            label3.Name = "label3";
            label3.Size = new Size(822, 24);
            label3.TabIndex = 5;
            label3.Text = "DANH SÁCH CÔNG NỢ HỌC PHÍ";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
            label4.Location = new Point(894, 133);
            label4.Name = "label4";
            label4.Size = new Size(480, 24);
            label4.TabIndex = 6;
            label4.Text = "THÔNG TIN LẬP PHIẾU THU";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(900, 171);
            label5.Name = "label5";
            label5.Size = new Size(91, 20);
            label5.TabIndex = 7;
            label5.Text = "Số tiền thu:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(900, 211);
            label6.Name = "label6";
            label6.Size = new Size(86, 20);
            label6.TabIndex = 8;
            label6.Text = "Hình thức:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(900, 251);
            label7.Name = "label7";
            label7.Size = new Size(86, 20);
            label7.TabIndex = 9;
            label7.Text = "Người thu:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(900, 291);
            label8.Name = "label8";
            label8.Size = new Size(70, 20);
            label8.TabIndex = 10;
            label8.Text = "Ghi chú:";
            // 
            // txtSoTienThu
            // 
            txtSoTienThu.Location = new Point(1028, 168);
            txtSoTienThu.Name = "txtSoTienThu";
            txtSoTienThu.Size = new Size(346, 28);
            txtSoTienThu.TabIndex = 11;
            txtSoTienThu.TextChanged += txtSoTienThu_TextChanged;
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThuc.FormattingEnabled = true;
            cboHinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            cboHinhThuc.Location = new Point(1028, 208);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(346, 28);
            cboHinhThuc.TabIndex = 12;
            // 
            // txtNguoiThu
            // 
            txtNguoiThu.Location = new Point(1028, 248);
            txtNguoiThu.Name = "txtNguoiThu";
            txtNguoiThu.Size = new Size(346, 28);
            txtNguoiThu.TabIndex = 13;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(1028, 288);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(346, 50);
            txtGhiChu.TabIndex = 14;
            // 
            // btnLapPhieuThu
            // 
            btnLapPhieuThu.Location = new Point(1028, 352);
            btnLapPhieuThu.Name = "btnLapPhieuThu";
            btnLapPhieuThu.Size = new Size(200, 34);
            btnLapPhieuThu.TabIndex = 15;
            btnLapPhieuThu.Text = "Lập Phiếu Thu";
            btnLapPhieuThu.UseVisualStyleBackColor = true;
            btnLapPhieuThu.Click += btnLapPhieuThu_Click;
            // 
            // label9
            // 
            label9.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
            label9.Location = new Point(33, 414);
            label9.Name = "label9";
            label9.Size = new Size(1341, 24);
            label9.TabIndex = 16;
            label9.Text = "LỊCH SỬ PHIẾU THU CỦA KHOẢN HỌC PHÍ ĐANG CHỌN";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvLichSuPhieuThu
            // 
            dgvLichSuPhieuThu.AllowUserToAddRows = false;
            dgvLichSuPhieuThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvLichSuPhieuThu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvLichSuPhieuThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSuPhieuThu.Columns.AddRange(new DataGridViewColumn[] { Column5, Column6, Column10, Column7, Column8, Column9 });
            dgvLichSuPhieuThu.Location = new Point(33, 448);
            dgvLichSuPhieuThu.Name = "dgvLichSuPhieuThu";
            dgvLichSuPhieuThu.ReadOnly = true;
            dgvLichSuPhieuThu.RowHeadersVisible = false;
            dgvLichSuPhieuThu.RowHeadersWidth = 62;
            dgvLichSuPhieuThu.Size = new Size(1341, 138);
            dgvLichSuPhieuThu.TabIndex = 17;
            // 
            // Column5
            // 
            Column5.DataPropertyName = "MaPhieuThu";
            Column5.FillWeight = 70F;
            Column5.HeaderText = "Mã phiếu thu";
            Column5.MinimumWidth = 8;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.DataPropertyName = "SoTienThu";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N0";
            Column6.DefaultCellStyle = dataGridViewCellStyle5;
            Column6.FillWeight = 90F;
            Column6.HeaderText = "Số tiền thu";
            Column6.MinimumWidth = 8;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column10
            // 
            Column10.DataPropertyName = "NgayThu";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "dd/MM/yyyy HH:mm";
            Column10.DefaultCellStyle = dataGridViewCellStyle6;
            Column10.HeaderText = "Ngày thu";
            Column10.MinimumWidth = 8;
            Column10.Name = "Column10";
            Column10.ReadOnly = true;
            // 
            // Column7
            // 
            Column7.DataPropertyName = "HinhThucThanhToan";
            Column7.FillWeight = 85F;
            Column7.HeaderText = "Hình thức";
            Column7.MinimumWidth = 8;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // Column8
            // 
            Column8.DataPropertyName = "NguoiThu";
            Column8.FillWeight = 95F;
            Column8.HeaderText = "Người thu";
            Column8.MinimumWidth = 8;
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            // 
            // Column9
            // 
            Column9.DataPropertyName = "GhiChu";
            Column9.FillWeight = 140F;
            Column9.HeaderText = "Ghi chú";
            Column9.MinimumWidth = 8;
            Column9.Name = "Column9";
            Column9.ReadOnly = true;
            // 
            // ThanhToan
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1408, 615);
            Controls.Add(dgvLichSuPhieuThu);
            Controls.Add(label9);
            Controls.Add(btnLapPhieuThu);
            Controls.Add(txtGhiChu);
            Controls.Add(txtNguoiThu);
            Controls.Add(cboHinhThuc);
            Controls.Add(txtSoTienThu);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dgvHocPhi);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 9F);
            ForeColor = Color.FromArgb(30, 41, 59);
            Name = "ThanhToan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thanh toán học phí";
            Load += ThanhToan_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHocPhi).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuPhieuThu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView dgvHocPhi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSoTienThu;
        private System.Windows.Forms.ComboBox cboHinhThuc;
        private System.Windows.Forms.TextBox txtNguoiThu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnLapPhieuThu;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dgvLichSuPhieuThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
    }
}