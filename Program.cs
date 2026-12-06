using System;
using System.Windows.Forms;

namespace FitnessTracker
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            UserManager manager = new UserManager();
            string loadProblem = manager.Load();
            if (loadProblem != "")
            {
                MessageBox.Show(loadProblem, "Fitness Tracker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Keep returning to the login window until the user closes it.
            bool keepGoing = true;
            while (keepGoing)
            {
                LoginForm login = new LoginForm(manager);
                if (login.ShowDialog() == DialogResult.OK)
                {
                    MainForm main = new MainForm(login.LoggedInUser, manager);
                    main.ShowDialog();
                    keepGoing = main.LoggedOut;
                    main.Dispose();
                }
                else
                {
                    keepGoing = false;
                }
                login.Dispose();
            }
        }
    }
}
