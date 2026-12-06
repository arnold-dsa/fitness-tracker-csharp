using System;

namespace FitnessTracker
{
    /// This class holds all the rules for usernames, passwords and numeric input.
    /// Every form applies them in the same way.
   
    public class Validator
    {
        // Encapsulation - Private attributes  exposed only through read-only properties.
        private const int requiredPasswordLength = 12;
        private const int maxUsernameLength = 20;

        public int RequiredPasswordLength
        {
            get { return requiredPasswordLength; }
        }

        public int MaxUsernameLength
        {
            get { return maxUsernameLength; }
        }
        
        /// Username may contain letters and numbers only.
        /// Returns an empty string when valid, otherwise a help message.
       
        public string CheckUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return "Please enter a username.";
            }
            if (username.Length > maxUsernameLength)
            {
                return "The username must be " + maxUsernameLength + " characters or fewer.";
            }
            for (int i = 0; i < username.Length; i++)
            {
                char c = username[i];
                bool isAsciiLetter = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
                bool isDigit = c >= '0' && c <= '9';
                if (!isAsciiLetter && !isDigit)
                {
                    return "The username can only contain letters and numbers (no spaces or symbols).";
                }
            }
            return "";
        }

        /// Password should be 12 characters with at least one lowercase and one uppercase letter.
        /// Returns an empty string when valid, otherwise a help message.

        public string CheckPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return "Please enter a password.";
            }
            if (password.Length != requiredPasswordLength)
            {
                return "The password must be exactly " + requiredPasswordLength +
                       " characters long (yours is " + password.Length + ").";
            }

            bool hasLower = false;
            bool hasUpper = false;
            for (int i = 0; i < password.Length; i++)
            {
                if (char.IsLower(password[i]))
                {
                    hasLower = true;
                }
                else if (char.IsUpper(password[i]))
                {
                    hasUpper = true;
                }
            }

            if (!hasLower)
            {
                return "The password needs at least one lowercase letter.";
            }
            if (!hasUpper)
            {
                return "The password needs at least one uppercase letter.";
            }
            return "";
        }

     
        /// Turns text into a number, using try/catch-free parsing, and says why if it fails.
      
        public bool TryReadNumber(string text, out double value, out string error)
        {
            error = "";
            if (!double.TryParse(text, out value))
            {
                error = "'" + text + "' is not a valid number.";
                return false;
            }
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                error = "Please enter a normal number.";
                return false;
            }
            return true;
        }
    }}
