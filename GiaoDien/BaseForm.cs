using System.Windows.Forms;

namespace GiaoDien
{
    public partial class BaseForm : Form
    {
        public BaseForm()
        {
            InitializeComponent();
        }

        // Sự kiện Load chạy cả lúc Design và lúc Runtime
        protected override void OnLoad(System.EventArgs e)
        {
            base.OnLoad(e);
            Style.Apply(this);
        }
    }
}