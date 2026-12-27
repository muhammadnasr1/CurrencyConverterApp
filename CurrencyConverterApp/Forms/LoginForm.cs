using System;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : Form
    {
        private const string ValidUser = "Admin";
        private const string ValidPass = "123";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == ValidUser && txtPass.Text == ValidPass)
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                UiTheme.Show("اسم المستخدم أو كلمة المرور غير صحيحة", MessageBoxIcon.Error);
                txtPass.Clear();
                txtPass.Focus();
            }
        }
    }
}
