namespace Claims.Common.RuleEngineHelper
{
    using System;
    using System.Security.Cryptography;

    public static class EncryptionHelper
    {
        public static string Encrypt(string input)
        {
            byte[] salt = new byte[16];
            new RNGCryptoServiceProvider().GetBytes(salt);
            var pbkdf2 = new Rfc2898DeriveBytes(input, salt, 10000);
            byte[] hash = pbkdf2.GetBytes(20);
            byte[] hashBytes = new byte[36];
            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 20);
            return Convert.ToBase64String(hashBytes);
        }

        public static bool Decrypt(string encryptedKey, string key)
        {
            string savedKeyHash = encryptedKey;
            /* Extract the bytes */
            byte[] hashBytes = Convert.FromBase64String(savedKeyHash);
            /* Get the salt */
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);
            /* Compute the hash on the password the user entered */
#pragma warning disable S2053 // Hashes should include an unpredictable salt
            var pbkdf2 = new Rfc2898DeriveBytes(key, salt, 10000);
#pragma warning restore S2053 // Hashes should include an unpredictable salt
            byte[] hash = pbkdf2.GetBytes(20);
            /* Compare the results */
            for (int i = 0; i < 20; i++)
            {
                if (hashBytes[i + 16] != hash[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}

