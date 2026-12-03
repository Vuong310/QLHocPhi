namespace GiaoDien
{
    partial class frmLopHoc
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
            lblMaLop = new Label();
            txtMaLop = new TextBox();
            lblTenLop = new Label();
            txtTenLop = new TextBox();
            lblKhoa = new Label();
            txtKhoa = new TextBox();
            lblNienKhoa = new Label();
            txtNienKhoa = new TextBox();
            pnlToolBar = new Panel();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            pnlGrid = new Panel();
            grpDanhSach = new GroupBox();
            dgvLopHoc = new DataGridView();
            pnlInput.SuspendLayout();
            grpThongTin.SuspendLayout();
            pnlToolBar.SuspendLayout();
            pnlGrid.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLopHoc).BeginInit();
            SuspendLayout();
            // 
            // pnlInput
            // 
            pnlInput.Controls.Add(grpThongTin);
            pnlInput.Dock = DockStyle.Top;
            pnlInput.Location = new Point(11, 13);
            pnlInput.Margin = new Padding(3, 4, 3, 4);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(1258, 133);
            pnlInput.TabIndex = 0;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(lblMaLop);
            grpThongTin.Controls.Add(txtMaLop);
            grpThongTin.Controls.Add(lblTenLop);
            grpThongTin.Controls.Add(txtTenLop);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(txtKhoa);
            grpThongTin.Controls.Add(lblNienKhoa);
            grpThongTin.Controls.Add(txtNienKhoa);
            grpThongTin.Dock = DockStyle.Fill;
            grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTin.Location = new Point(0, 0);
            grpThongTin.Margin = new Padding(3, 4, 3, 4);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(3, 4, 3, 4);
            grpThongTin.Size = new Size(1258, 133);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "THÔNG TIN LỚP HỌC";
            // 
            // lblMaLop
            // 
            lblMaLop.AutoSize = true;
            lblMaLop.Font = new Font("Segoe UI", 9F);
            lblMaLop.Location = new Point(23, 40);
            lblMaLop.Name = "lblMaLop";
            lblMaLop.Size = new Size(59, 20);
            lblMaLop.TabIndex = 0;
            lblMaLop.Text = "Mã lớp:";
            // 
            // txtMaLop
            // 
            txtMaLop.Font = new Font("Segoe UI", 9F);
            txtMaLop.Location = new Point(114, 36);
            txtMaLop.Margin = new Padding(3, 4, 3, 4);
            txtMaLop.Name = "txtMaLop";
            txtMaLop.Size = new Size(457, 27);
            txtMaLop.TabIndex = 1;
            // 
            // lblTenLop
            // 
            lblTenLop.AutoSize = true;
            lblTenLop.Font = new Font("Segoe UI", 9F);
            lblTenLop.Location = new Point(23, 87);
            lblTenLop.Name = "lblTenLop";
            lblTenLop.Size = new Size(61, 20);
            lblTenLop.TabIndex = 2;
            lblTenLop.Text = "Tên lớp:";
            // 
            // txtTenLop
            // 
            txtTenLop.Font = new Font("Segoe UI", 9F);
            txtTenLop.Location = new Point(114, 83);
            txtTenLop.Margin = new Padding(3, 4, 3, 4);
            txtTenLop.Name = "txtTenLop";
            txtTenLop.Size = new Size(457, 27);
            txtTenLop.TabIndex = 3;
            // 
            // lblKhoa
            // 
            lblKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 9F);
            lblKhoa.Location = new Point(618, 40);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(46, 20);
            lblKhoa.TabIndex = 4;
            lblKhoa.Text = "Khoa:";
            // 
            // txtKhoa
            // 
            txtKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtKhoa.Font = new Font("Segoe UI", 9F);
            txtKhoa.Location = new Point(721, 36);
            txtKhoa.Margin = new Padding(3, 4, 3, 4);
            txtKhoa.Name = "txtKhoa";
            txtKhoa.Size = new Size(514, 27);
            txtKhoa.TabIndex = 5;
            // 
            // lblNienKhoa
            // 
            lblNienKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNienKhoa.AutoSize = true;
            lblNienKhoa.Font = new Font("Segoe UI", 9F);
            lblNienKhoa.Location = new Point(618, 87);
            lblNienKhoa.Name = "lblNienKhoa";
            lblNienKhoa.Size = new Size(79, 20);
            lblNienKhoa.TabIndex = 6;
            lblNienKhoa.Text = "Niên khóa:";
            // 
            // txtNienKhoa
            // 
            txtNienKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtNienKhoa.Font = new Font("Segoe UI", 9F);
            txtNienKhoa.Location = new Point(721, 83);
            txtNienKhoa.Margin = new Padding(3, 4, 3, 4);
            txtNienKhoa.Name = "txtNienKhoa";
            txtNienKhoa.Size = new Size(514, 27);
            txtNienKhoa.TabIndex = 7;
            // 
            // pnlToolBar
            // 
            pnlToolBar.Controls.Add(btnThem);
            pnlToolBar.Controls.Add(btnSua);
            pnlToolBar.Controls.Add(btnXoa);
            pnlToolBar.Controls.Add(btnLamMoi);
            pnlToolBar.Dock = DockStyle.Top;
            pnlToolBar.Location = new Point(11, 146);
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
            // pnlGrid
            // 
            pnlGrid.Controls.Add(grpDanhSach);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(11, 206);
            pnlGrid.Margin = new Padding(3, 4, 3, 4);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(0, 7, 0, 0);
            pnlGrid.Size = new Size(1258, 648);
            pnlGrid.TabIndex = 2;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Controls.Add(dgvLopHoc);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpDanhSach.Location = new Point(0, 7);
            grpDanhSach.Margin = new Padding(3, 4, 3, 4);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Padding = new Padding(3, 4, 3, 4);
            grpDanhSach.Size = new Size(1258, 641);
            grpDanhSach.TabIndex = 0;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "DANH SÁCH LỚP HỌC";
            // 
            // dgvLopHoc
            // 
            dgvLopHoc.AllowUserToAddRows = false;
            dgvLopHoc.AllowUserToDeleteRows = false;
            dgvLopHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLopHoc.BackgroundColor = Color.White;
            dgvLopHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLopHoc.Dock = DockStyle.Fill;
            dgvLopHoc.Font = new Font("Segoe UI", 9F);
            dgvLopHoc.Location = new Point(3, 26);
            dgvLopHoc.Margin = new Padding(3, 4, 3, 4);
            dgvLopHoc.Name = "dgvLopHoc";
            dgvLopHoc.ReadOnly = true;
            dgvLopHoc.RowHeadersWidth = 30;
            dgvLopHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLopHoc.Size = new Size(1252, 611);
            dgvLopHoc.TabIndex = 0;
            dgvLopHoc.CellClick += dgvLopHoc_CellClick;
            // 
            // frmLopHoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 867);
            Controls.Add(pnlGrid);
            Controls.Add(pnlToolBar);
            Controls.Add(pnlInput);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmLopHoc";
            Padding = new Padding(11, 13, 11, 13);
            Text = "Quản lý lớp học";
            pnlInput.ResumeLayout(false);
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            pnlToolBar.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLopHoc).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaLop;
        private System.Windows.Forms.TextBox txtMaLop;
        private System.Windows.Forms.Label lblTenLop;
        private System.Windows.Forms.TextBox txtTenLop;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.TextBox txtKhoa;
        private System.Windows.Forms.Label lblNienKhoa;
        private System.Windows.Forms.TextBox txtNienKhoa;

        private System.Windows.Forms.Panel pnlToolBar;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;

        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.DataGridView dgvLopHoc;
    }
}