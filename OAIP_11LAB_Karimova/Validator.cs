using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace OAIP_11LAB_Karimova
{
    public static class Validator
    {
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            return Regex.IsMatch(name, @"^[a-zA-Zа-яА-ЯёЁ\s\-]+$");
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            var digits = new string(phone.Where(char.IsDigit).ToArray());
            return digits.Length >= 5 && digits.Length <= 15;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidBirthDate(DateTime birthDate)
        {
            if (birthDate > DateTime.Now) return false;
            if (birthDate < new DateTime(1900, 1, 1)) return false;
            var age = DateTime.Now.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Now.AddYears(-age)) age--;
            return age >= 18;
        }

        public static bool IsValidAmount(decimal amount)
        {
            return amount > 0 && amount <= 10_000_000m;
        }

        public static bool IsValidDealStatus(string status)
        {
            var allowed = new[] { "Active", "Completed", "Cancelled" };
            return allowed.Contains(status);
        }
    }
}