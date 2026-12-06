using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTracker
{
  
    public partial class LoginForm : Form
    {
        private UserManager manager;
        private User loggedInUser;

        public LoginForm(UserManager userManager)
        {
            InitializeComponent();   
            manager = userManager;
        }

        public User LoggedInUser
        {
            get { return loggedInUser; }
        }

        // For existing user
        private void cmdLogin_Click(object sender, EventArgs e)
        {
            User user;
            string message;
            if (manager.Login(txtUsername.Text.Trim(), txtPassword.Text, out user, out message))
            {
                loggedInUser = user;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblMessage.ForeColor = Color.Firebrick;
                lblMessage.Text = message;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        // For new user without account 
        private void cmdRegister_Click(object sender, EventArgs e)
        {
            RegisterForm reg = new RegisterForm(manager);
            if (reg.ShowDialog() == DialogResult.OK)
            {
                lblMessage.ForeColor = Color.SeaGreen;
                lblMessage.Text = "Account created. You can now log in.";
                txtUsername.Text = reg.CreatedUsername;
                txtPassword.Clear();
                txtPassword.Focus();
            }
            reg.Dispose();
        }
    }
}
