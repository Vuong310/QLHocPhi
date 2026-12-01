using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GiaoDien
{
    public partial class ThanhToan : BaseForm
    {
        public ThanhToan()
        {
            InitializeComponent();
            dgvHocPhi.AutoGenerateColumns = false;
            dgvLichSuPhieuThu.AutoGenerateColumns = false;
        }

    }
}
