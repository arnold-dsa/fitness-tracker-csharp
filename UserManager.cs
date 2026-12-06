using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace FitnessTracker
{
    /// This class stores all users in a List, registers and logs people in,
    /// and saves/loads them to a text file using StreamWriter/StreamReader 
    public class UserManager
    {
        private List<User> users;
        private string filePath;
        private Validator validator;

        public UserManager()
        {
            users = new List<User>();
            validator = new Validator();
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.txt");
        }

        public Validator Rules
        {
            get { return validator; }
        }

        public int UserCount
        {
            get { return users.Count; }
        }

        private User FindUser(string name)
        {
            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Username.ToLower() == name.ToLower())
                {
                    return users[i];
                }
            }
            return null;
        }

        /// Creates an account. Returns "" on success, otherwise the reason it failed.
        public string Register(string name, string password, string confirm)
        {
            string problem = validator.CheckUsername(name);
            if (problem != "") { return problem; }

            problem = validator.CheckPassword(password);
            if (problem != "") { return problem; }

            if (password != confirm)
            {
                return "The two passwords do not match.";
            }
            if (FindUser(name) != null)
            {
                return "That username is already taken. Please choose another.";
            }

            users.Add(new User(name, password));
            return Save();
        }

        /// Attempts a login. 'message' explains any failure (including lock-out).
        public bool Login(string name, string password, out User loggedIn, out string message)
        {
            loggedIn = null;
            message = "";

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrEmpty(password))
            {
                message = "Please enter both your username and password.";
                return false;
            }

            User found = FindUser(name);
            if (found == null)
            {
                message = "No account with that username. Use Register to create one.";
                return false;
            }
            if (found.Locked)
            {
                message = "This account is locked after " + User.MaxFailedLogins +
                          " failed attempts. Please contact the administrator.";
                return false;
            }

            if (found.CheckPassword(password))
            {
                loggedIn = found;
                Save();
                return true;
            }

            if (found.Locked)
            {
                message = "Too many failed attempts - the account is now locked.";
            }
            else
            {
                message = "Incorrect password. You have " + found.AttemptsLeft() + " attempt(s) left.";
            }
            Save();
            return false;
        }
        
        /// Writes every user to the file, one line each. Returns "" or an error message.
        public string Save()
        {
            try
            {
                StreamWriter output = new StreamWriter(filePath);
                for (int i = 0; i < users.Count; i++)
                {
                    User u = users[i];
                    output.WriteLine(u.Username + "|" + u.PasswordHash + "|" +
                                     u.GoalCalories.ToString(CultureInfo.InvariantCulture) + "|" +
                                     u.FailedLogins + "|" + u.Locked);
                }
                output.Close();
                return "";
            }
            catch (IOException ex)
            {
                return "Could not save your data: " + ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                return "Not allowed to save your data: " + ex.Message;
            }
        }
      
        /// Loads users from the file (if it exists). Returns "" or an error message.
        public string Load()
        {
            users.Clear();
            if (!File.Exists(filePath))
            {
                return "";
            }
            try
            {
                StreamReader input = new StreamReader(filePath);
                string line = input.ReadLine();
                while (line != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 5)
                    {
                        double goal;
                        int failed;
                        bool isLocked;
                        if (double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out goal) &&
                            int.TryParse(parts[3], out failed) &&
                            bool.TryParse(parts[4], out isLocked))
                        {
                            users.Add(new User(parts[0], parts[1], goal, failed, isLocked));
                        }
                    }
                    line = input.ReadLine();
                }
                input.Close();
                return "";
            }
            catch (IOException ex)
            {
                return "Could not load saved users: " + ex.Message;
            }
        }    }}
