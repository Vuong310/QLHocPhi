using System.Drawing;
using System.Windows.Forms;

namespace GiaoDien
{
    public static class Style
    {
        // Bảng màu
        public static readonly Color PrimaryNavy = ColorTranslator.FromHtml("#1A365D"); // Màu chủ đạo
        public static readonly Color BgLight = ColorTranslator.FromHtml("#F8FAFC");     // Màu nền Form & TextBox
        public static readonly Color DangerRed = Color.FromArgb(185, 28, 28);           // Đỏ trầm cho nút Xóa / Hủy

        // Font Times New Roman
        public static readonly Font MainFont = new Font("Times New Roman", 11F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Times New Roman", 11F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Times New Roman", 16F, FontStyle.Bold);

        // Hàm áp dụng giao diện cho toàn bộ Form
        public static void Apply(Form form)
        {
            form.BackColor = BgLight;
            form.Font = MainFont;

            foreach (Control ctrl in form.Controls)
            {
                StyleControl(ctrl);
            }
        }

        private static void StyleControl(Control ctrl)
        {
            // 1. Nút bấm (Button)
            if (ctrl is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = BoldFont;
                btn.ForeColor = Color.White;
                btn.Cursor = Cursors.Hand;

                string text = btn.Text.ToLower();
                if (text.Contains("xóa") || text.Contains("hủy") || text.Contains("thoát"))
                    btn.BackColor = DangerRed;
                else
                    btn.BackColor = PrimaryNavy;
            }
            // 2. Ô nhập liệu (TextBox)
            else if (ctrl is TextBox txt)
            {
                txt.BackColor = BgLight;
                txt.ForeColor = Color.Black;
                txt.Font = MainFont;
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            // 3. Nhãn chữ (Label)
            else if (ctrl is Label lbl)
            {
                lbl.ForeColor = PrimaryNavy;
                lbl.Font = lbl.Font.Size >= 14 ? TitleFont : MainFont;
            }
            // 4. Bảng dữ liệu (DataGridView)
            else if (ctrl is DataGridView dgv)
            {
                dgv.BackgroundColor = BgLight;
                dgv.BorderStyle = BorderStyle.FixedSingle;
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryNavy;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
                dgv.ColumnHeadersHeight = 36;
                dgv.DefaultCellStyle.Font = MainFont;
                dgv.DefaultCellStyle.BackColor = Color.White;
                dgv.RowTemplate.Height = 30;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            // Áp dụng cho các control nằm trong Panel, GroupBox, TabPage...
            foreach (Control child in ctrl.Controls)
            {
                StyleControl(child);
            }
        }
    }
}