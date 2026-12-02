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
            this.pnlInput = new System.Windows.Forms.Panel();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaLop = new System.Windows.Forms.Label();
            this.txtMaLop = new System.Windows.Forms.TextBox();
            this.lblTenLop = new System.Windows.Forms.Label();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.txtKhoa = new System.Windows.Forms.TextBox();
            this.lblNienKhoa = new System.Windows.Forms.Label();
            this.txtNienKhoa = new System.Windows.Forms.TextBox();

            this.pnlToolBar = new System.Windows.Forms.Panel();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();

            this.pnlGrid = new System.Windows.Forms.Panel();
            this.grpDanhSach = new System.Windows.Forms.GroupBox();
            this.dgvLopHoc = new System.Windows.Forms.DataGridView();

            this.pnlInput.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlToolBar.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHoc)).BeginInit();
            this.SuspendLayout();

            // 
            // pnlInput
            // 
            this.pnlInput.Controls.Add(this.grpThongTin);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInput.Location = new System.Drawing.Point(10, 10);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(1100, 100);
            this.pnlInput.TabIndex = 0;

            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaLop);
            this.grpThongTin.Controls.Add(this.txtMaLop);
            this.grpThongTin.Controls.Add(this.lblTenLop);
            this.grpThongTin.Controls.Add(this.txtTenLop);
            this.grpThongTin.Controls.Add(this.lblKhoa);
            this.grpThongTin.Controls.Add(this.txtKhoa);
            this.grpThongTin.Controls.Add(this.lblNienKhoa);
            this.grpThongTin.Controls.Add(this.txtNienKhoa);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpThongTin.Location = new System.Drawing.Point(0, 0);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(1100, 100);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "THÔNG TIN LỚP HỌC";

            // Cột 1
            this.lblMaLop.AutoSize = true;
            this.lblMaLop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaLop.Location = new System.Drawing.Point(20, 30);
            this.lblMaLop.Text = "Mã lớp:";

            this.txtMaLop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMaLop.Location = new System.Drawing.Point(100, 27);
            this.txtMaLop.Size = new System.Drawing.Size(400, 25);

            this.lblTenLop.AutoSize = true;
            this.lblTenLop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTenLop.Location = new System.Drawing.Point(20, 65);
            this.lblTenLop.Text = "Tên lớp:";

            this.txtTenLop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTenLop.Location = new System.Drawing.Point(100, 62);
            this.txtTenLop.Size = new System.Drawing.Size(400, 25);

            // Cột 2
            this.lblKhoa.AutoSize = true;
            this.lblKhoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblKhoa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKhoa.Location = new System.Drawing.Point(540, 30);
            this.lblKhoa.Text = "Khoa:";

            this.txtKhoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtKhoa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKhoa.Location = new System.Drawing.Point(630, 27);
            this.txtKhoa.Size = new System.Drawing.Size(450, 25);

            this.lblNienKhoa.AutoSize = true;
            this.lblNienKhoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblNienKhoa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNienKhoa.Location = new System.Drawing.Point(540, 65);
            this.lblNienKhoa.Text = "Niên khóa:";

            this.txtNienKhoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtNienKhoa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNienKhoa.Location = new System.Drawing.Point(630, 62);
            this.txtNienKhoa.Size = new System.Drawing.Size(450, 25);

            // 
            // pnlToolBar
            // 
            this.pnlToolBar.Controls.Add(this.btnThem);
            this.pnlToolBar.Controls.Add(this.btnSua);
            this.pnlToolBar.Controls.Add(this.btnXoa);
            this.pnlToolBar.Controls.Add(this.btnLamMoi);
            this.pnlToolBar.Controls.Add(this.txtTimKiem);
            this.pnlToolBar.Controls.Add(this.btnTimKiem);
            this.pnlToolBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolBar.Location = new System.Drawing.Point(10, 110);
            this.pnlToolBar.Name = "pnlToolBar";
            this.pnlToolBar.Size = new System.Drawing.Size(1100, 45);
            this.pnlToolBar.TabIndex = 1;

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

            this.txtTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimKiem.Location = new System.Drawing.Point(740, 9);
            this.txtTimKiem.Size = new System.Drawing.Size(250, 26);

            this.btnTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnTimKiem.Location = new System.Drawing.Point(1000, 8);
            this.btnTimKiem.Size = new System.Drawing.Size(100, 28);
            this.btnTimKiem.Text = "Tìm kiếm";

            // 
            // pnlGrid
            // 
            this.pnlGrid.Controls.Add(this.grpDanhSach);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(10, 155);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.pnlGrid.Size = new System.Drawing.Size(1100, 485);
            this.pnlGrid.TabIndex = 2;

            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Controls.Add(this.dgvLopHoc);
            this.grpDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDanhSach.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDanhSach.Location = new System.Drawing.Point(0, 5);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new System.Drawing.Size(1100, 480);
            this.grpDanhSach.TabIndex = 0;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "DANH SÁCH LỚP HỌC";

            // 
            // dgvLopHoc
            // 
            this.dgvLopHoc.AllowUserToAddRows = false;
            this.dgvLopHoc.AllowUserToDeleteRows = false;
            this.dgvLopHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLopHoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvLopHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLopHoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLopHoc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvLopHoc.Location = new System.Drawing.Point(3, 22);
            this.dgvLopHoc.Name = "dgvLopHoc";
            this.dgvLopHoc.ReadOnly = true;
            this.dgvLopHoc.RowHeadersWidth = 30;
            this.dgvLopHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLopHoc.Size = new System.Drawing.Size(1094, 455);
            this.dgvLopHoc.TabIndex = 0;

            // 
            // frmLopHoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 650);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlToolBar);
            this.Controls.Add(this.pnlInput);
            this.Name = "frmLopHoc";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Text = "Quản lý lớp học";

            this.pnlInput.ResumeLayout(false);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.pnlToolBar.ResumeLayout(false);
            this.pnlToolBar.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHoc)).EndInit();
            this.ResumeLayout(false);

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
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;

        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.DataGridView dgvLopHoc;
    }
}