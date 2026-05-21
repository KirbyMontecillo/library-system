using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '●';
            UIStyleHelper.StyleForm(this);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Username and Password are required.";
                lblError.ForeColor = Color.Red;
                return;
            }

            if (username.Equals("admin", StringComparison.OrdinalIgnoreCase) && password.Equals("admin"))
            {
                lblError.Text = "";
                this.Hide();
                
                Menu mainMenu = new Menu();
                mainMenu.FormClosed += (s, args) => this.Close();
                mainMenu.Show();
            }
            else
            {
                lblError.Text = "Invalid Username or Password";
                lblError.ForeColor = Color.Red;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
