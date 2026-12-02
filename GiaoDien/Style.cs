using System;
using System.Drawing;
using System.Windows.Forms;

namespace GiaoDien
{
    public static class Style
    {
        public static readonly Color PrimaryNavy = Color.FromArgb(26, 54, 93);        // #1A365D
        public static readonly Color BackgroundLight = Color.FromArgb(248, 250, 252); // #F8FAFC
        public static readonly Color TextDark = Color.FromArgb(30, 41, 59);           // #1E293B
        public static readonly Color DangerRed = Color.FromArgb(185, 28, 28);         // #B91C1C

        // Cỡ chữ đồng đều 10.5pt
        public static readonly float BaseSize = 10.5F;

        public static readonly Font MainFont = new Font("Times New Roman", BaseSize, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Times New Roman", BaseSize, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Times New Roman", BaseSize + 4.5F, FontStyle.Bold);

        public static void Apply(Form form)
        {
            form.BackColor = BackgroundLight;
            form.Font = MainFont;
            form.ForeColor = TextDark;
            ApplyControls(form.Controls);
        }

        private static void ApplyControls(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = PrimaryNavy;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = BoldFont;
                    btn.Cursor = Cursors.Hand;
                }
                else if (ctrl is Label lbl)
                {
                    if (lbl.Font.Size >= 13F)
                    {
                        lbl.Font = TitleFont;
                        lbl.ForeColor = PrimaryNavy;
                    }
                    else if (lbl.Font.Bold)
                    {
                        lbl.Font = BoldFont;
                        lbl.ForeColor = PrimaryNavy;
                    }
                    else
                    {
                        lbl.Font = MainFont;
                        lbl.ForeColor = TextDark;
                    }
                }
                else if (ctrl is TextBox || ctrl is ComboBox)
                {
                    ctrl.Font = MainFont;
                    ctrl.BackColor = Color.White;
                    ctrl.ForeColor = TextDark;
                }
                else if (ctrl is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.FixedSingle;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryNavy;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
                    dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                    dgv.ColumnHeadersHeight = 36;

                    dgv.DefaultCellStyle.Font = MainFont;
                    dgv.DefaultCellStyle.ForeColor = TextDark;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
                    dgv.DefaultCellStyle.SelectionForeColor = PrimaryNavy;
                    dgv.RowTemplate.Height = 30;

                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.AllowUserToAddRows = false;
                    dgv.ReadOnly = true;
                }
                else if (ctrl is TabPage page)
                {
                    page.UseVisualStyleBackColor = false;
                    page.BackColor = BackgroundLight;
                }

                if (ctrl.HasChildren)
                {
                    ApplyControls(ctrl.Controls);
                }
            }
        }
    }
}