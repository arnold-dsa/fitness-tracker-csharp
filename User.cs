using System;
using System.Security.Cryptography;
using System.Text;

namespace FitnessTracker
{
    /// This Class holds users account details with their set goals
    public class User
    {
        public const int MaxFailedLogins = 3;

        private string username;
        private string passwordHash;
        private double goalCalories;
        private int failedLogins;
        private bool locked;

        public User(string name, string plainPassword)
        {
            username = name;
            passwordHash = Hash(plainPassword);
            goalCalories = 0;
            failedLogins = 0;
            locked = false;
        }

        // Used when loading from file - the password is already hashed.
        public User(string name, string hash, double goal, int failed, bool isLocked)
        {
            username = name;
            passwordHash = hash;
            goalCalories = goal;
            failedLogins = failed;
            locked = isLocked;
        }

        public string Username
        {
            get { return username; }
        }

        public string PasswordHash
        {
            get { return passwordHash; }
        }

        public double GoalCalories
        {
            get { return goalCalories; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("The goal cannot be negative.");
                }
                goalCalories = value;
            }
        }

        public int FailedLogins
        {
            get { return failedLogins; }
        }

        public bool Locked
        {
            get { return locked; }
        }
       
        /// Validating password. Three wrong attempts in a row lock the account.
        public bool CheckPassword(string attempt)
        {
            if (locked)
            {
                return false;
            }
            if (Hash(attempt) == passwordHash)
            {
                failedLogins = 0;
                return true;
            }
            failedLogins++;
            if (failedLogins >= MaxFailedLogins)
            {
                locked = true;
            }
            return false;
        }

        public int AttemptsLeft()
        {
            return Math.Max(0, MaxFailedLogins - failedLogins);
        }

        private static string Hash(string text)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    sb.Append(bytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }    }}
