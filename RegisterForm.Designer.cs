namespace FitnessTracker
{
    partial class RegisterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblRules = new System.Windows.Forms.Label();
            lblUsername = new System.Windows.Forms.Label();
            lblPassword = new System.Windows.Forms.Label();
            lblConfirm = new System.Windows.Forms.Label();
            lblMessage = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            txtPassword = new System.Windows.Forms.TextBox();
            txtConfirm = new System.Windows.Forms.TextBox();
            cmdCreate = new System.Windows.Forms.Button();
            cmdCancel = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblRules
            // 
            lblRules.Location = new System.Drawing.Point(20, 15);
            lblRules.Name = "lblRules";
            lblRules.Size = new System.Drawing.Size(380, 55);
            lblRules.TabIndex = 0;
            lblRules.Text = "Username: letters and numbers only.\r\nPassword: exactly 12 characters, with at least one lowercase and one uppercase letter.";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new System.Drawing.Point(20, 90);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(63, 15);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(20, 130);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(60, 15);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new System.Drawing.Point(20, 170);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new System.Drawing.Size(107, 15);
            lblConfirm.TabIndex = 5;
            lblConfirm.Text = "Confirm password:";
            // 
            // lblMessage
            // 
            lblMessage.ForeColor = System.Drawing.Color.Firebrick;
            lblMessage.Location = new System.Drawing.Point(20, 260);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new System.Drawing.Size(380, 80);
            lblMessage.TabIndex = 9;
            lblMessage.Click += lblMessage_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new System.Drawing.Point(150, 87);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(240, 23);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new System.Drawing.Point(150, 127);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(240, 23);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new System.Drawing.Point(150, 167);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new System.Drawing.Size(240, 23);
            txtConfirm.TabIndex = 6;
            txtConfirm.UseSystemPasswordChar = true;
            // 
            // cmdCreate
            // 
            cmdCreate.Location = new System.Drawing.Point(150, 210);
            cmdCreate.Name = "cmdCreate";
            cmdCreate.Size = new System.Drawing.Size(115, 32);
            cmdCreate.TabIndex = 7;
            cmdCreate.Text = "Create account";
            cmdCreate.UseVisualStyleBackColor = true;
            cmdCreate.Click += cmdCreate_Click;
            // 
            // cmdCancel
            // 
            cmdCancel.Location = new System.Drawing.Point(275, 210);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new System.Drawing.Size(115, 32);
            cmdCancel.TabIndex = 8;
            cmdCancel.Text = "Cancel";
            cmdCancel.UseVisualStyleBackColor = true;
            cmdCancel.Click += cmdCancel_Click;
            // 
            // RegisterForm
            // 
            AcceptButton = cmdCreate;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = cmdCancel;
            ClientSize = new System.Drawing.Size(420, 360);
            Controls.Add(lblMessage);
            Controls.Add(cmdCancel);
            Controls.Add(cmdCreate);
            Controls.Add(txtConfirm);
            Controls.Add(lblConfirm);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblRules);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Fitness Tracker - Register";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRules;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Button cmdCreate;
        private System.Windows.Forms.Button cmdCancel;
    }
}
