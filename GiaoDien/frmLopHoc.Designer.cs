namespace GiaoDien
{
    partial class frmLopHoc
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
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            dgvLopHoc = new DataGridView();
            txtMaLop = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtTenLop = new TextBox();
            txtNienKhoa = new TextBox();
            txtKhoa = new TextBox();
            btnLamMoi = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLopHoc).BeginInit();
            SuspendLayout();
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(189, 176);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(63, 29);
            btnXoa.TabIndex = 30;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(120, 176);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(63, 29);
            btnSua.TabIndex = 28;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(51, 176);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(63, 29);
            btnThem.TabIndex = 27;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // dgvLopHoc
            // 
            dgvLopHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLopHoc.Location = new Point(51, 225);
            dgvLopHoc.Name = "dgvLopHoc";
            dgvLopHoc.RowHeadersWidth = 51;
            dgvLopHoc.Size = new Size(980, 192);
            dgvLopHoc.TabIndex = 26;
            dgvLopHoc.CellClick += dgvLopHoc_CellClick;
            dgvLopHoc.Click += FrmLopHoc_Load;
            // 
            // txtMaLop
            // 
            txtMaLop.Location = new Point(164, 32);
            txtMaLop.Name = "txtMaLop";
            txtMaLop.Size = new Size(189, 27);
            txtMaLop.TabIndex = 25;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 35);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 24;
            label1.Text = "Mã lớp:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 68);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 31;
            label2.Text = "Tên lớp:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 101);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 32;
            label3.Text = "Niên khóa:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(51, 134);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 33;
            label4.Text = "Khoa: ";
            // 
            // txtTenLop
            // 
            txtTenLop.Location = new Point(164, 65);
            txtTenLop.Name = "txtTenLop";
            txtTenLop.Size = new Size(189, 27);
            txtTenLop.TabIndex = 34;
            // 
            // txtNienKhoa
            // 
            txtNienKhoa.Location = new Point(164, 98);
            txtNienKhoa.Name = "txtNienKhoa";
            txtNienKhoa.Size = new Size(189, 27);
            txtNienKhoa.TabIndex = 35;
            // 
            // txtKhoa
            // 
            txtKhoa.Location = new Point(164, 131);
            txtKhoa.Name = "txtKhoa";
            txtKhoa.Size = new Size(189, 27);
            txtKhoa.TabIndex = 36;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(258, 176);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(95, 29);
            btnLamMoi.TabIndex = 37;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // frmLopHoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1099, 450);
            Controls.Add(btnLamMoi);
            Controls.Add(txtKhoa); 
            Controls.Add(txtNienKhoa);
            Controls.Add(txtTenLop);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dgvLopHoc);
            Controls.Add(txtMaLop);
            Controls.Add(label1);
            Name = "frmLopHoc";
            Text = "Lớp học";
            Click += FrmLopHoc_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLopHoc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnXoa;
        private Button button4;
        private Button btnSua;
        private Button btnThem;
        private DataGridView dgvLopHoc;
        private TextBox txtMaLop;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtTenLop;
        private TextBox txtNienKhoa;
        private TextBox txtKhoa;
        private Button btnLamMoi;
    }
}