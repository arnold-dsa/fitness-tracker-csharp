using System;
using System.Windows.Forms;

namespace FitnessTracker
{
    public partial class RegisterForm : Form
    {
        private UserManager manager;
        private string createdUsername;
        public RegisterForm(UserManager userManager)
        {
            InitializeComponent();
            manager = userManager;

            //Creating constraints with rule text using the real limit from the Validator
            lblRules.Text = "Username: letters and numbers only.\r\n" +
                            "Password: exactly " + manager.Rules.RequiredPasswordLength +
                            " characters, with at least one lowercase and one uppercase letter.";
        }
        public string CreatedUsername
        {
            get { return createdUsername; }
        }

        // Creating account
        private void cmdCreate_Click(object sender, EventArgs e)
        {
            string name = txtUsername.Text.Trim();
            string problem = manager.Register(name, txtPassword.Text, txtConfirm.Text);
            if (problem == "")
            {
                createdUsername = name;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblMessage.Text = problem;
            }
        }

        // Cancelling account creation, can press ESC key.
        private void cmdCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void lblMessage_Click(object sender, EventArgs e)
        {
        }
    }
}
