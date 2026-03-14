using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Security;
using System;

namespace AppGestionCahierTexte.Security
{
    public static class PasswordHasher
    {
        private const int DefaultCost = 12;
        private const int SaltSize = 16;
        private const string Version = "2y";

        public static string Hash(string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword))
            {
                throw new ArgumentException("Le mot de passe ne peut pas etre vide.", nameof(plainPassword));
            }

            byte[] salt = new byte[SaltSize];
            new SecureRandom().NextBytes(salt);

            return OpenBsdBCrypt.Generate(Version, plainPassword.ToCharArray(), salt, DefaultCost);
        }

        public static bool Verify(string plainPassword, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword) || string.IsNullOrWhiteSpace(hashedPassword))
            {
                return false;
            }

            try
            {
                return OpenBsdBCrypt.CheckPassword(hashedPassword, plainPassword.ToCharArray());
            }
            catch
            {
                return false;
            }
        }
    }
}
