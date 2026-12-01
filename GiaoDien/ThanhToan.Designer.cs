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
            label1 = new Label();
            label2 = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvHocPhi = new DataGridView();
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
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(473, 28);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(365, 36);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ THANH TOÁN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(261, 82);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(204, 25);
            label2.TabIndex = 1;
            label2.Text = "Nhập Mã SV/Tên SV:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(473, 79);
            txtTimKiem.Margin = new Padding(4, 3, 4, 3);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(358, 33);
            txtTimKiem.TabIndex = 2;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(839, 77);
            btnTimKiem.Margin = new Padding(4, 3, 4, 3);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(155, 34);
            btnTimKiem.TabIndex = 3;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // dgvHocPhi
            // 
            dgvHocPhi.AllowUserToAddRows = false;
            dgvHocPhi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 11F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHocPhi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHocPhi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHocPhi.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvHocPhi.Location = new Point(30, 183);
            dgvHocPhi.Margin = new Padding(4, 3, 4, 3);
            dgvHocPhi.Name = "dgvHocPhi";
            dgvHocPhi.RowHeadersWidth = 62;
            dgvHocPhi.Size = new Size(701, 225);
            dgvHocPhi.TabIndex = 4;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "HocKy";
            Column1.HeaderText = "Kỳ";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "NamHoc";
            Column2.HeaderText = "Năm học";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "ThucPhaiDong";
            Column3.HeaderText = "Phải đóng";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "ConNo";
            Column4.HeaderText = "Còn nợ";
            Column4.MinimumWidth = 8;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(205, 141);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(338, 25);
            label3.TabIndex = 5;
            label3.Text = "DANH SÁCH CÔNG NỢ HỌC PHÍ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(897, 141);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(293, 25);
            label4.TabIndex = 6;
            label4.Text = "THÔNG TIN LẬP PHIẾU THU";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(817, 183);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(112, 25);
            label5.TabIndex = 7;
            label5.Text = "Số tiền thu:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(817, 226);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(103, 25);
            label6.TabIndex = 8;
            label6.Text = "Hình thức:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(817, 269);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(107, 25);
            label7.TabIndex = 9;
            label7.Text = "Người thu:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(817, 312);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(87, 25);
            label8.TabIndex = 10;
            label8.Text = "Ghi chú:";
            // 
            // txtSoTienThu
            // 
            txtSoTienThu.Location = new Point(958, 180);
            txtSoTienThu.Margin = new Padding(4, 3, 4, 3);
            txtSoTienThu.Name = "txtSoTienThu";
            txtSoTienThu.Size = new Size(286, 33);
            txtSoTienThu.TabIndex = 11;
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThuc.FormattingEnabled = true;
            cboHinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            cboHinhThuc.Location = new Point(958, 223);
            cboHinhThuc.Margin = new Padding(4, 3, 4, 3);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(286, 33);
            cboHinhThuc.TabIndex = 12;
            // 
            // txtNguoiThu
            // 
            txtNguoiThu.Location = new Point(958, 266);
            txtNguoiThu.Margin = new Padding(4, 3, 4, 3);
            txtNguoiThu.Name = "txtNguoiThu";
            txtNguoiThu.Size = new Size(286, 33);
            txtNguoiThu.TabIndex = 13;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(958, 309);
            txtGhiChu.Margin = new Padding(4, 3, 4, 3);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(286, 46);
            txtGhiChu.TabIndex = 14;
            // 
            // btnLapPhieuThu
            // 
            btnLapPhieuThu.Location = new Point(942, 374);
            btnLapPhieuThu.Margin = new Padding(4, 3, 4, 3);
            btnLapPhieuThu.Name = "btnLapPhieuThu";
            btnLapPhieuThu.Size = new Size(200, 34);
            btnLapPhieuThu.TabIndex = 15;
            btnLapPhieuThu.Text = "Lập Phiếu Thu";
            btnLapPhieuThu.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(390, 447);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(577, 25);
            label9.TabIndex = 16;
            label9.Text = "LỊCH SỬ PHIẾU THU CỦA KHOẢN HỌC PHÍ ĐANG CHỌN";
            // 
            // dgvLichSuPhieuThu
            // 
            dgvLichSuPhieuThu.AllowUserToAddRows = false;
            dgvLichSuPhieuThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 11F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLichSuPhieuThu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLichSuPhieuThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSuPhieuThu.Columns.AddRange(new DataGridViewColumn[] { Column5, Column6, Column10, Column7, Column8, Column9 });
            dgvLichSuPhieuThu.Location = new Point(30, 487);
            dgvLichSuPhieuThu.Margin = new Padding(4, 3, 4, 3);
            dgvLichSuPhieuThu.Name = "dgvLichSuPhieuThu";
            dgvLichSuPhieuThu.RowHeadersWidth = 62;
            dgvLichSuPhieuThu.Size = new Size(1214, 111);
            dgvLichSuPhieuThu.TabIndex = 17;
            // 
            // Column5
            // 
            Column5.DataPropertyName = "MaPhieuThu";
            Column5.HeaderText = "Mã phiếu thu";
            Column5.MinimumWidth = 8;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.DataPropertyName = "SoTienThu";
            Column6.HeaderText = "Số tiền thu";
            Column6.MinimumWidth = 8;
            Column6.Name = "Column6";
            // 
            // Column10
            // 
            Column10.DataPropertyName = "NgayThu";
            Column10.HeaderText = "Ngày thu";
            Column10.MinimumWidth = 8;
            Column10.Name = "Column10";
            // 
            // Column7
            // 
            Column7.DataPropertyName = "HinhThucThanhToan";
            Column7.HeaderText = "Hình thức";
            Column7.MinimumWidth = 8;
            Column7.Name = "Column7";
            // 
            // Column8
            // 
            Column8.DataPropertyName = "NguoiThu";
            Column8.HeaderText = "Người thu";
            Column8.MinimumWidth = 8;
            Column8.Name = "Column8";
            // 
            // Column9
            // 
            Column9.DataPropertyName = "GhiChu";
            Column9.HeaderText = "Ghi chú";
            Column9.MinimumWidth = 8;
            Column9.Name = "Column9";
            // 
            // ThanhToan
            // 
            AutoScaleDimensions = new SizeF(12F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1267, 646);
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
            Font = new Font("Times New Roman", 11F);
            ForeColor = Color.FromArgb(30, 41, 59);
            Margin = new Padding(4, 3, 4, 3);
            Name = "ThanhToan";
            Text = "ThanhToan";
            ((System.ComponentModel.ISupportInitialize)dgvHocPhi).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuPhieuThu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvHocPhi;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtSoTienThu;
        private ComboBox cboHinhThuc;
        private TextBox txtNguoiThu;
        private TextBox txtGhiChu;
        private Button btnLapPhieuThu;
        private Label label9;
        private DataGridView dgvLichSuPhieuThu;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
    }
}