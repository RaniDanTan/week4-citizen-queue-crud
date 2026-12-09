using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week4_CitizenQueue_Crud
{
    public partial class LoginForm : Form
    {
        public string UserName { get; private set; } = "";

        private readonly TextBox txtUser = new();
        private readonly TextBox txtPass = new();
        private readonly Button btnLogin = new();
        private readonly Label lblStatus = new();

        public LoginForm()
        {
            Text = "Citizen Queue - Login";
            Width = 340;
            Height = 210;
            StartPosition = FormStartPosition.CenterScreen;

            Label lblUser = new() { Text = "Username:", Left = 20, Top = 20, Width = 80 };
            txtUser.SetBounds(110, 17, 190, 25);

            Label lblPass = new() { Text = "Password:", Left = 20, Top = 55, Width = 80 };
            txtPass.SetBounds(110, 52, 190, 25);
            txtPass.UseSystemPasswordChar = true;

            btnLogin.Text = "Login";
            btnLogin.SetBounds(110, 90, 100, 30);
            btnLogin.Click += BtnLogin_Click;

            lblStatus.SetBounds(20, 130, 280, 35);
            lblStatus.ForeColor = Color.Red;

            Controls.AddRange(new Control[] { lblUser, txtUser, lblPass, txtPass, btnLogin, lblStatus });
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                lblStatus.Text = "Invalid username or password";
                return;
            }

            if (AuthService.ValidateUser(user, pass))
            {
                UserName = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                AppLogger.Log("WARN", $"Failed login attempt for user '{user}'");
                lblStatus.Text = "Invalid username or password";
            }
        }
    }
}