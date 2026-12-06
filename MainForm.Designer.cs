namespace FitnessTracker
{
    partial class MainForm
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
            lblWelcome = new System.Windows.Forms.Label();
            cmdLogout = new System.Windows.Forms.Button();
            lblGoal = new System.Windows.Forms.Label();
            txtGoal = new System.Windows.Forms.TextBox();
            cmdSetGoal = new System.Windows.Forms.Button();
            lblCurrentGoal = new System.Windows.Forms.Label();
            pnlActivities = new System.Windows.Forms.Panel();
            cmdCalculate = new System.Windows.Forms.Button();
            cmdClear = new System.Windows.Forms.Button();
            lblTotal = new System.Windows.Forms.Label();
            lblReport = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblWelcome.Location = new System.Drawing.Point(15, 10);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new System.Drawing.Size(91, 25);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // cmdLogout
            // 
            cmdLogout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            cmdLogout.Location = new System.Drawing.Point(655, 10);
            cmdLogout.Name = "cmdLogout";
            cmdLogout.Size = new System.Drawing.Size(90, 28);
            cmdLogout.TabIndex = 1;
            cmdLogout.Text = "Log out";
            cmdLogout.UseVisualStyleBackColor = true;
            cmdLogout.Click += cmdLogout_Click;
            // 
            // lblGoal
            // 
            lblGoal.AutoSize = true;
            lblGoal.Location = new System.Drawing.Point(15, 52);
            lblGoal.Name = "lblGoal";
            lblGoal.Size = new System.Drawing.Size(147, 15);
            lblGoal.TabIndex = 2;
            lblGoal.Text = "Calorie goal (kcal to burn):";
            // 
            // txtGoal
            // 
            txtGoal.Location = new System.Drawing.Point(200, 49);
            txtGoal.Name = "txtGoal";
            txtGoal.Size = new System.Drawing.Size(90, 23);
            txtGoal.TabIndex = 3;
            // 
            // cmdSetGoal
            // 
            cmdSetGoal.Location = new System.Drawing.Point(300, 46);
            cmdSetGoal.Name = "cmdSetGoal";
            cmdSetGoal.Size = new System.Drawing.Size(90, 28);
            cmdSetGoal.TabIndex = 4;
            cmdSetGoal.Text = "Set goal";
            cmdSetGoal.UseVisualStyleBackColor = true;
            cmdSetGoal.Click += cmdSetGoal_Click;
            // 
            // lblCurrentGoal
            // 
            lblCurrentGoal.AutoSize = true;
            lblCurrentGoal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblCurrentGoal.Location = new System.Drawing.Point(405, 52);
            lblCurrentGoal.Name = "lblCurrentGoal";
            lblCurrentGoal.Size = new System.Drawing.Size(93, 15);
            lblCurrentGoal.TabIndex = 5;
            lblCurrentGoal.Text = "No goal set yet.";
            // 
            // pnlActivities
            // 
            pnlActivities.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlActivities.AutoScroll = true;
            pnlActivities.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlActivities.Location = new System.Drawing.Point(15, 85);
            pnlActivities.Name = "pnlActivities";
            pnlActivities.Size = new System.Drawing.Size(730, 286);
            pnlActivities.TabIndex = 6;
            // 
            // cmdCalculate
            // 
            cmdCalculate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            cmdCalculate.Location = new System.Drawing.Point(15, 386);
            cmdCalculate.Name = "cmdCalculate";
            cmdCalculate.Size = new System.Drawing.Size(150, 34);
            cmdCalculate.TabIndex = 7;
            cmdCalculate.Text = "Calculate calories";
            cmdCalculate.UseVisualStyleBackColor = true;
            cmdCalculate.Click += cmdCalculate_Click;
            // 
            // cmdClear
            // 
            cmdClear.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            cmdClear.Location = new System.Drawing.Point(175, 386);
            cmdClear.Name = "cmdClear";
            cmdClear.Size = new System.Drawing.Size(100, 34);
            cmdClear.TabIndex = 8;
            cmdClear.Text = "Clear all";
            cmdClear.UseVisualStyleBackColor = true;
            cmdClear.Click += cmdClear_Click;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTotal.Location = new System.Drawing.Point(15, 436);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new System.Drawing.Size(187, 21);
            lblTotal.TabIndex = 9;
            lblTotal.Text = "Total calories burned: 0";
            // 
            // lblReport
            // 
            lblReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblReport.Location = new System.Drawing.Point(15, 469);
            lblReport.Name = "lblReport";
            lblReport.Size = new System.Drawing.Size(730, 80);
            lblReport.TabIndex = 10;
            lblReport.Text = "Enter metrics for at least one activity, then press Calculate.";
            // 
            // MainForm
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(764, 561);
            Controls.Add(lblReport);
            Controls.Add(lblTotal);
            Controls.Add(cmdClear);
            Controls.Add(cmdCalculate);
            Controls.Add(pnlActivities);
            Controls.Add(lblCurrentGoal);
            Controls.Add(cmdSetGoal);
            Controls.Add(txtGoal);
            Controls.Add(lblGoal);
            Controls.Add(cmdLogout);
            Controls.Add(lblWelcome);
            MinimumSize = new System.Drawing.Size(780, 600);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Fitness Tracker";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblGoal;
        private System.Windows.Forms.TextBox txtGoal;
        private System.Windows.Forms.Button cmdSetGoal;
        private System.Windows.Forms.Label lblCurrentGoal;
        private System.Windows.Forms.Panel pnlActivities;
        private System.Windows.Forms.Button cmdCalculate;
        private System.Windows.Forms.Button cmdClear;
        private System.Windows.Forms.Button cmdLogout;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblReport;
    }
}
