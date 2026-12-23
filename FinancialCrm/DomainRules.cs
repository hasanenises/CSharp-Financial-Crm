using System;
using System.Globalization;
using System.Security.Cryptography;

namespace FinancialCrm
{
    public static class DomainRules
    {
        public const decimal MaxMoney = 9999999999999999.99m;
        public static decimal Amount(string input, CultureInfo culture)
        {
            decimal value;
            if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, culture, out value)
                || value <= 0 || value > MaxMoney || decimal.Round(value, 2) != value)
                throw new InvalidOperationException("Enter a positive amount with at most two decimal places.");
            return value;
        }
        public static string Text(string input, string field, int max = 50)
        {
            var value = (input ?? "").Trim();
            if (value.Length == 0 || value.Length > max)
                throw new InvalidOperationException(field + " must contain 1-" + max + " characters.");
            return value;
        }
        public static int Id(string input)
        {
            int id;
            if (!int.TryParse(input, out id) || id <= 0)
                throw new InvalidOperationException("Select a valid record.");
            return id;
        }
        public static decimal Signed(string type, decimal amount)
        {
            if (amount <= 0 || amount > MaxMoney || decimal.Round(amount, 2) != amount)
                throw new InvalidOperationException("Invalid transaction amount.");
            switch (type)
            {
                case "Gelen Havale":
                case "Yatırma": return amount;
                case "Giden Havale":
                case "Çekme": return -amount;
                default: throw new InvalidOperationException("Select a valid transaction type.");
            }
        }
        public static decimal Apply(decimal balance, decimal delta)
        {
            var result = balance + delta;
            if (result < 0) throw new InvalidOperationException("Insufficient balance for this change.");
            if (result > MaxMoney) throw new InvalidOperationException("The resulting balance is too large.");
            return result;
        }
        public static decimal Replace(decimal balance, decimal previousSigned, decimal nextSigned)
        {
            return Apply(balance, nextSigned - previousSigned);
        }
    }

    public static class Passwords
    {
        private const int Iterations = 600000;
        private const string Prefix = "pbkdf2-sha256";
        public static string Hash(string password)
        {
            if (password == null || password.Length < 12 || password.Length > 256)
                throw new InvalidOperationException("Use a password with 12-256 characters.");
            return Encode(password);
        }
        // Only the existing-account migration path may preserve a shorter historical password.
        public static string UpgradeLegacy(string password) { return Encode(password); }
        private static string Encode(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                return Prefix + "$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(kdf.GetBytes(32));
        }
        public static bool IsHashed(string value) { return value != null && value.StartsWith(Prefix + "$", StringComparison.Ordinal); }
        public static bool Verify(string password, string stored)
        {
            if (password == null || password.Length > 256 || string.IsNullOrEmpty(stored)) return false;
            if (!IsHashed(stored)) return ConstantTime(System.Text.Encoding.UTF8.GetBytes(password), System.Text.Encoding.UTF8.GetBytes(stored));
            try
            {
                var parts = stored.Split('$');
                int rounds;
                if (parts.Length != 4 || !int.TryParse(parts[1], out rounds) || rounds < 100000 || rounds > 2000000) return false;
                var salt = Convert.FromBase64String(parts[2]);
                var target = Convert.FromBase64String(parts[3]);
                if (salt.Length != 16 || target.Length != 32) return false;
                using (var kdf = new Rfc2898DeriveBytes(password, salt, rounds, HashAlgorithmName.SHA256))
                    return ConstantTime(kdf.GetBytes(32), target);
            }
            catch (FormatException) { return false; }
        }
        private static bool ConstantTime(byte[] a, byte[] b)
        {
            int diff = a.Length ^ b.Length;
            for (int i = 0; i < Math.Min(a.Length, b.Length); i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
