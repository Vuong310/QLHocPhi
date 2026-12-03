#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using NghiepVu;

namespace GiaoDien
{
    public partial class FrmMain : Form
    {
        private Form _currentChildForm;
        private Button _activeNavButton;
        private readonly Dictionary<Control, Font> _designerFonts = new Dictionary<Control, Font>();

        // Màu sắc theo sơ đồ giao diện
        private static readonly Color HeaderNavy = ColorTranslator.FromHtml("#1A365D");
        private static readonly Color ContentLightGray = ColorTranslator.FromHtml("#F8FAFC");
        private static readonly Color ActiveButtonColor = ColorTranslator.FromHtml("#2B6CB0");
        private static readonly Color HoverButtonColor = ColorTranslator.FromHtml("#2C5282");
        private static readonly Color ExitButtonRed = ColorTranslator.FromHtml("#C53030");

        public FrmMain()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            LuuFontTuDesigner();
            Style.Apply(this);
            KhoiPhucFontTuDesigner();

            SapXepHeaderTuDong();
            ApDungMauHeader();
            GanSuKienDieuHuong();
        }

        private void LuuFontTuDesigner()
        {
            _designerFonts.Clear();
            Control[] headerControls =
            {
                lblLogo, btnTaiKhoan, btnSinhVien, btnLopHoc,
                btnHocPhi, btnPhieuThu, btnBaoCao, btnTraCuuHocPhi,
                lblThongTinUser, btnDangXuat
            };

            foreach (var ctrl in headerControls)
            {
                if (ctrl != null && ctrl.Font != null)
                {
                    _designerFonts[ctrl] = (Font)ctrl.Font.Clone();
                }
            }
        }

        private void KhoiPhucFontTuDesigner()
        {
            foreach (var pair in _designerFonts)
            {
                if (pair.Key != null && pair.Value != null)
                {
                    pair.Key.Font = pair.Value;
                }
            }
        }

        /// <summary>
        /// Chia pnlHeader thành 2 cụm FlowLayoutPanel (Trái & Phải) để không bao giờ bị tràn hoặc cắt nút
        /// </summary>
        private void SapXepHeaderTuDong()
        {
            this.BackColor = ContentLightGray;

            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 56;
            pnlHeader.BackColor = HeaderNavy;
            pnlHeader.Padding = new Padding(12, 0, 12, 0);

            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = ContentLightGray;

            // Cụm bên trái: Logo + các nút chức năng
            var flpLeft = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 10)
            };

            // Cụm bên phải: User | Vai trò + Đăng xuất
            var flpRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 10)
            };

            pnlHeader.Controls.Clear();
            pnlHeader.Controls.Add(flpRight);
            pnlHeader.Controls.Add(flpLeft);

            // Chỉnh Logo
            lblLogo.AutoSize = true;
            lblLogo.ForeColor = Color.White;
            lblLogo.Margin = new Padding(0, 7, 14, 0);
            lblLogo.Cursor = Cursors.Hand;
            flpLeft.Controls.Add(lblLogo);

            // Đưa các nút chức năng vào cụm bên trái
            Button[] leftButtons =
            {
                btnTaiKhoan, btnSinhVien, btnLopHoc,
                btnHocPhi, btnPhieuThu, btnBaoCao, btnTraCuuHocPhi
            };

            foreach (var btn in leftButtons)
            {
                if (btn == null) continue;
                btn.AutoSize = true;
                btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                btn.MinimumSize = new Size(0, 34);
                btn.Padding = new Padding(10, 0, 10, 0);
                btn.Margin = new Padding(0, 0, 4, 0);
                flpLeft.Controls.Add(btn);
            }

            // Đưa User và Đăng xuất vào cụm bên phải
            lblThongTinUser.AutoSize = true;
            lblThongTinUser.ForeColor = Color.White;
            lblThongTinUser.Margin = new Padding(0, 8, 12, 0);

            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.AutoSize = true;
            btnDangXuat.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDangXuat.MinimumSize = new Size(84, 34);
            btnDangXuat.Padding = new Padding(12, 0, 12, 0);
            btnDangXuat.Margin = new Padding(0);

            flpRight.Controls.Add(lblThongTinUser);
            flpRight.Controls.Add(btnDangXuat);
        }

        private void ApDungMauHeader()
        {
            pnlHeader.BackColor = HeaderNavy;
            pnlContent.BackColor = ContentLightGray;
            lblLogo.ForeColor = Color.White;

            Button[] navButtons =
            {
                btnTaiKhoan, btnSinhVien, btnLopHoc,
                btnHocPhi, btnPhieuThu, btnBaoCao, btnTraCuuHocPhi
            };

            foreach (var btn in navButtons)
            {
                if (btn == null) continue;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.ForeColor = Color.White;
                btn.BackColor = (btn == _activeNavButton) ? ActiveButtonColor : HeaderNavy;
                btn.Cursor = Cursors.Hand;
            }

            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.BackColor = ExitButtonRed;
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Cursor = Cursors.Hand;

            lblThongTinUser.ForeColor = Color.White;
            lblThongTinUser.BackColor = Color.Transparent;
        }

        private void GanSuKienDieuHuong()
        {
            Button[] navButtons =
            {
                btnTaiKhoan, btnSinhVien, btnLopHoc,
                btnHocPhi, btnPhieuThu, btnBaoCao, btnTraCuuHocPhi
            };

            foreach (var btn in navButtons)
            {
                if (btn == null) continue;
                btn.MouseEnter += NavButton_MouseEnter;
                btn.MouseLeave += NavButton_MouseLeave;
                btn.Click += (s, e) => ChonNutHeader(btn);
            }
        }

        private void ChonNutHeader(Button clickedBtn)
        {
            if (_activeNavButton != null && _activeNavButton != clickedBtn)
            {
                _activeNavButton.BackColor = HeaderNavy;
            }

            _activeNavButton = clickedBtn;
            if (_activeNavButton != null)
            {
                _activeNavButton.BackColor = ActiveButtonColor;
            }
        }

        private void NavButton_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn && btn != _activeNavButton)
            {
                btn.BackColor = HoverButtonColor;
            }
        }

        private void NavButton_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn && btn != _activeNavButton)
            {
                btn.BackColor = HeaderNavy;
            }
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            HienThiThongTinNguoiDung();
            PhanQuyenTheoVaiTro();
            ApDungMauHeader();
            HienThiManHinhChao();
        }

        private void HienThiThongTinNguoiDung()
        {
            bool chuaDangNhap = string.IsNullOrWhiteSpace(PhienDangNhap.TenDangNhap)
                                && string.IsNullOrWhiteSpace(PhienDangNhap.HoTen);

            if (chuaDangNhap)
            {
                lblThongTinUser.Text = "User: Admin (Test) | Admin";
                return;
            }

            string tenNguoiDung = string.IsNullOrWhiteSpace(PhienDangNhap.HoTen)
                ? PhienDangNhap.TenDangNhap
                : $"{PhienDangNhap.HoTen} ({PhienDangNhap.MaSinhVien})";

            string vaiTroText = PhienDangNhap.VaiTro ?? "Chưa xác định";
            lblThongTinUser.Text = $"User: {tenNguoiDung} | {vaiTroText}";
        }

        private void PhanQuyenTheoVaiTro()
        {
            // Mặc định ẩn tất cả trước
            btnTaiKhoan.Visible = false;
            btnSinhVien.Visible = false;
            btnLopHoc.Visible = false;
            btnHocPhi.Visible = false;
            btnPhieuThu.Visible = false;
            btnBaoCao.Visible = false;
            btnTraCuuHocPhi.Visible = false;
            btnDangXuat.Visible = true;

            // Chuẩn hóa nhãn mặc định
            btnTaiKhoan.Text = "Tài khoản";
            btnSinhVien.Text = "Sinh viên";
            btnLopHoc.Text = "Lớp học";
            btnHocPhi.Text = "Học phí";
            btnPhieuThu.Text = "Thanh toán";
            btnBaoCao.Text = "Báo cáo";
            btnTraCuuHocPhi.Text = "Tra cứu học phí";

            if (btnTraCuuHocPhi != null && _designerFonts.TryGetValue(btnTraCuuHocPhi, out Font fontGoc))
            {
                btnTraCuuHocPhi.Font = fontGoc;
            }

            bool chuaDangNhap = !PhienDangNhap.LaAdmin
                                && !PhienDangNhap.LaKeToan
                                && !PhienDangNhap.LaSinhVien;

            if (PhienDangNhap.LaAdmin || chuaDangNhap)
            {
                // Admin: Tài khoản, Sinh viên, Lớp học + Tra cứu học phí
                btnTaiKhoan.Visible = true;
                btnSinhVien.Visible = true;
                btnLopHoc.Visible = true;
                btnTraCuuHocPhi.Visible = true;
            }
            else if (PhienDangNhap.LaKeToan)
            {
                // Kế toán: Học phí, Thanh toán, Báo cáo
                btnHocPhi.Visible = true;
                btnPhieuThu.Visible = true;
                btnBaoCao.Visible = true;
            }
            else if (PhienDangNhap.LaSinhVien)
            {
                // Sinh viên: Hồ sơ cá nhân, Tra cứu học phí (Times New Roman, 11pt, Bold)
                btnSinhVien.Text = "Hồ sơ cá nhân";
                btnSinhVien.Visible = true;
                btnTraCuuHocPhi.Text = "Tra cứu học phí";
                btnTraCuuHocPhi.Visible = true;
            }
        }

        private void HienThiManHinhChao()
        {
            ChonNutHeader(null);
            pnlContent.Controls.Clear();

            var pnlWelcome = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ContentLightGray
            };

            var lblChao = new Label
            {
                Text = "HỆ THỐNG QUẢN LÝ HỌC PHÍ SINH VIÊN",
                Font = new Font("Times New Roman", 16F, FontStyle.Bold),
                ForeColor = HeaderNavy,
                AutoSize = true,
                Location = new Point(36, 36)
            };

            string tenHienThi = string.IsNullOrWhiteSpace(PhienDangNhap.HoTen)
                ? (PhienDangNhap.TenDangNhap ?? "Quản trị viên")
                : $"{PhienDangNhap.HoTen} (Mã SV: {PhienDangNhap.MaSinhVien})";

            var lblMoTa = new Label
            {
                Text = $"Xin chào {tenHienThi}. Hãy chọn chức năng trên thanh tiêu đề.",
                Font = Style.MainFont,
                ForeColor = Style.TextDark,
                AutoSize = true,
                Location = new Point(38, 76)
            };

            pnlWelcome.Controls.Add(lblChao);
            pnlWelcome.Controls.Add(lblMoTa);
            pnlContent.Controls.Add(pnlWelcome);
        }

        /// <summary>
        /// Nhúng Form con lọt khít vào toàn bộ vùng pnlContent (#F8FAFC)
        /// </summary>
        private void MoFormCon(Form childForm)
        {
            if (_currentChildForm != null)
            {
                _currentChildForm.Close();
                _currentChildForm.Dispose();
                _currentChildForm = null;
            }

            _currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.BackColor = ContentLightGray;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // 1. Nút Tài khoản -> FrmTaiKhoan (Admin)
        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            if (PhienDangNhap.LaKeToan || PhienDangNhap.LaSinhVien)
            {
                MessageBox.Show("Chỉ tài khoản Admin mới có quyền quản lý tài khoản!",
                    "Cảnh báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MoFormCon(new FrmTaiKhoan());
        }

        // 2. Nút Sinh viên -> frmSinhVien (Admin) | Hồ sơ cá nhân -> frmHoSoCaNhan (SinhVien)
        private void btnSinhVien_Click(object sender, EventArgs e)
        {
            if (PhienDangNhap.LaKeToan)
            {
                MessageBox.Show("Tài khoản Kế toán không có quyền truy cập mục này!",
                    "Cảnh báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (PhienDangNhap.LaSinhVien)
            {
                MoFormCon(new frmHoSoCaNhan());
            }
            else
            {
                MoFormCon(new frmSinhVien());
            }
        }

        // 3. Nút Lớp học -> frmLopHoc (Admin)
        private void btnLopHoc_Click(object sender, EventArgs e)
        {
            if (PhienDangNhap.LaKeToan || PhienDangNhap.LaSinhVien)
            {
                MessageBox.Show("Chỉ tài khoản Admin mới có quyền quản lý lớp học!",
                    "Cảnh báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MoFormCon(new frmLopHoc());
        }

        // 4. Nút Học phí -> HocPhi (KeToan)
        private void btnHocPhi_Click(object sender, EventArgs e)
        {
            if (!PhienDangNhap.LaKeToan)
            {
                MessageBox.Show("Chức năng Quản lý Học phí dành cho tài khoản Kế toán!",
                    "Cảnh báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MoFormCon(new HocPhi());
        }

        // 5. Nút Thanh toán -> ThanhToan (KeToan)
        private void btnPhieuThu_Click(object sender, EventArgs e)
        {
            if (!PhienDangNhap.LaKeToan)
            {
                MessageBox.Show("Chức năng Thanh toán dành cho tài khoản Kế toán!",
                    "Cảnh báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MoFormCon(new ThanhToan());
        }

        // 6. Nút Báo cáo -> BaoCao (KeToan)
        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            if (!PhienDangNhap.LaKeToan)
            {
                MessageBox.Show("Chức năng Báo cáo thống kê dành cho tài khoản Kế toán!",
                    "Cảnh báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MoFormCon(new BaoCao());
        }

        // 7. Nút Tra cứu học phí (SinhVien & Admin)
        private void btnTraCuuHocPhi_Click(object sender, EventArgs e)
        {
            if (PhienDangNhap.LaKeToan)
            {
                MessageBox.Show("Tài khoản Kế toán sử dụng chức năng Học phí để quản lý!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MoFormCon(new HocPhi());
        }

        // 8. Nút Đăng xuất
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            var dr = MessageBox.Show("Bạn có chắc muốn đăng xuất khỏi hệ thống?",
                "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                PhienDangNhap.DangXuat();
                this.Close();
            }
        }

        private void lblLogo_Click(object sender, EventArgs e)
        {
            HienThiManHinhChao();
        }

        private void OpenChildForm(Form childForm)
        {
            // Xóa form cũ ra khỏi panel hiển thị
            pnlContent.Controls.Clear();

            // Cấu hình nhúng Form con
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill; // Bắt buộc phải có để Form nhúng tràn khít pnlContent

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
    }
}