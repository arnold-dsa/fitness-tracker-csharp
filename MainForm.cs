using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTracker
{
  
    /// Main window is created using designer + code hybrid which will insert the Activities in the blank panel.
    /// The fixed controls - goal bar, buttons, labels, the scrolling panel are in MainForm.Designer.cs.
    /// The six activity boxes are built here in BuildActivityBoxes(), because they are made from
    /// the ActivityLog (one box per Activity)
    public partial class MainForm : Form
    {
        private User currentUser;
        private UserManager manager;
        private ActivityLog log;
        private bool loggedOut;

        // Created in code (one set per activity).
        private GroupBox[] grpActivity;
        private Label[,] lblMetric;
        private TextBox[,] txtMetric;
        private Label[] lblCalories;

        public MainForm(User user, UserManager userManager)
        {
            InitializeComponent();   

            currentUser = user;
            manager = userManager;
            log = new ActivityLog();
            loggedOut = false;

            lblWelcome.Text = "Welcome, " + currentUser.Username;
            BuildActivityBoxes();
            ShowGoal();
        }

        public bool LoggedOut
        {
            get { return loggedOut; }
        }

        /// Adds one group box per activity (2 columns) to the blank panel.
        /// Each box shows that activity's three metric names and a calories label.
        private void BuildActivityBoxes()
        {
            int count = log.Count;
            grpActivity = new GroupBox[count];
            lblMetric = new Label[count, 3];
            txtMetric = new TextBox[count, 3];
            lblCalories = new Label[count];

            for (int i = 0; i < count; i++)
            {
                Activity act = log.GetActivity(i);
                int col = i % 2;
                int row = i / 2;

                grpActivity[i] = new GroupBox();
                grpActivity[i].Text = act.Name;
                grpActivity[i].Location = new Point(8 + col * 355, 8 + row * 150);
                grpActivity[i].Size = new Size(345, 140);

                for (int m = 0; m < 3; m++)
                {
                    lblMetric[i, m] = new Label();
                    lblMetric[i, m].Text = act.GetMetricName(m) + ":";
                    lblMetric[i, m].Location = new Point(10, 24 + m * 28);
                    lblMetric[i, m].Size = new Size(170, 20);

                    txtMetric[i, m] = new TextBox();
                    txtMetric[i, m].Location = new Point(185, 21 + m * 28);
                    txtMetric[i, m].Size = new Size(140, 23);

                    grpActivity[i].Controls.Add(lblMetric[i, m]);
                    grpActivity[i].Controls.Add(txtMetric[i, m]);
                }

                lblCalories[i] = new Label();
                lblCalories[i].Text = "Calories: -";
                lblCalories[i].Location = new Point(10, 112);
                lblCalories[i].Size = new Size(320, 20);
                lblCalories[i].Font = new Font("Segoe UI", 9, FontStyle.Bold);
                grpActivity[i].Controls.Add(lblCalories[i]);

                pnlActivities.Controls.Add(grpActivity[i]);
            }
        }

        private void ShowGoal()
        {
            if (currentUser.GoalCalories > 0)
            {
                lblCurrentGoal.Text = "Your saved goal: " + currentUser.GoalCalories + " kcal";
                txtGoal.Text = currentUser.GoalCalories.ToString();
            }
            else
            {
                lblCurrentGoal.Text = "No goal set yet.";
            }
        }

        private void cmdSetGoal_Click(object sender, EventArgs e)
        {
            double goal;
            string error;
            if (!manager.Rules.TryReadNumber(txtGoal.Text, out goal, out error))
            {
                MessageBox.Show(error + "\r\nEnter the calories you want to burn, e.g. 300.",
                    "Invalid goal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (goal <= 0 || goal > 20000)
            {
                MessageBox.Show("The goal must be more than 0 and not more than 20000 calories.",
                    "Invalid goal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentUser.GoalCalories = goal;
            string saveProblem = manager.Save();
            if (saveProblem != "")
            {
                MessageBox.Show(saveProblem, "Save problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ShowGoal();
            if (log.TotalCalories > 0)
            {
                ShowReport();
            }
        }

        // for Calculating calories when button is clicked.
        private void cmdCalculate_Click(object sender, EventArgs e)
        {
            log.ResetAll();
            ClearCalorieLabels();

            // Read and validate every activity before calculating anything.
            for (int i = 0; i < log.Count; i++)
            {
                Activity act = log.GetActivity(i);
                string a = txtMetric[i, 0].Text.Trim();
                string b = txtMetric[i, 1].Text.Trim();
                string c = txtMetric[i, 2].Text.Trim();

                if (a == "" && b == "" && c == "")
                {
                    continue; 
                }
                if (a == "" || b == "" || c == "")
                {
                    MessageBox.Show("Please fill in all THREE values for " + act.Name +
                        " (or leave all three empty if you did not do it).",
                        "Missing values", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double[] values = new double[3];
                string[] texts = new string[] { a, b, c };
                for (int m = 0; m < 3; m++)
                {
                    string error;
                    if (!manager.Rules.TryReadNumber(texts[m], out values[m], out error))
                    {
                        MessageBox.Show(act.Name + " - " + act.GetMetricName(m) + ": " + error +
                            "\r\nPlease type a number such as 25 or 4.5.",
                            "Invalid number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMetric[i, m].Focus();
                        return;
                    }
                }

                try
                {
                    act.SetMetrics(values[0], values[1], values[2]);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show(ex.Message, "Value out of range",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (log.CountRecorded() == 0)
            {
                MessageBox.Show("Enter the three values for at least one activity first.",
                    "Nothing to calculate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            log.CalculateTotal();
            for (int i = 0; i < log.Count; i++)
            {
                Activity act = log.GetActivity(i);
                if (act.HasMetrics)
                {
                    lblCalories[i].Text = "Calories: " + act.CaloriesBurned + " kcal";
                }
            }
            ShowReport();
        }

        private void ShowReport()
        {
            lblTotal.Text = "Total calories burned: " + log.TotalCalories + " kcal";
            double goal = currentUser.GoalCalories;

            if (goal <= 0)
            {
                lblReport.ForeColor = Color.DimGray;
                lblReport.Text = "You have not set a goal yet. Enter one above and press Set goal.";
            }
            else if (log.GoalAchieved(goal))
            {
                lblReport.ForeColor = Color.SeaGreen;
                lblReport.Text = "Goal achieved! You burned " + log.TotalCalories +
                                 " kcal against a goal of " + goal + " kcal.";
            }
            else
            {
                lblReport.ForeColor = Color.Firebrick;
                lblReport.Text = "Goal not reached yet. You still need " +
                                 Math.Round(goal - log.TotalCalories, 1) + " kcal (goal " + goal + " kcal).";
            }
        }

        private void ClearCalorieLabels()
        {
            for (int i = 0; i < log.Count; i++)
            {
                lblCalories[i].Text = "Calories: -";
            }
        }

        // to Clear all activities inputs.
        private void cmdClear_Click(object sender, EventArgs e)
        {
            log.ResetAll();
            for (int i = 0; i < log.Count; i++)
            {
                for (int m = 0; m < 3; m++)
                {
                    txtMetric[i, m].Clear();
                }
            }
            ClearCalorieLabels();
            lblTotal.Text = "Total calories burned: 0";
            lblReport.ForeColor = Color.DimGray;
            lblReport.Text = "Enter metrics for at least one activity, then press Calculate.";
        }

        // Runs when Log out is clicked.
        private void cmdLogout_Click(object sender, EventArgs e)
        {
            loggedOut = true;
            this.Close();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }}
