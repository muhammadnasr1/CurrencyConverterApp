using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class BaseScreenForm : Form
    {
        public BaseScreenForm()
        {
            InitializeComponent();
        }

        public virtual void RefreshData() { }
    }
}
