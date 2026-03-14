using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Security;
using System;
using System.Linq;

namespace AppGestionCahierTexte.Services
{
    public class AuthenticationService
    {
        public bool TryAuthenticate(string identifiant, string motDePasse, out Utilisateur utilisateur, out string message)
        {
            utilisateur = null;
            message = string.Empty;

            DatabaseBootstrapper.EnsureInitialized();

            if (string.IsNullOrWhiteSpace(identifiant) || string.IsNullOrWhiteSpace(motDePasse))
            {
                message = "Veuillez renseigner l'identifiant et le mot de passe.";
                return false;
            }

            string normalizedIdentifiant = identifiant.Trim().ToLowerInvariant();

            using (var db = new BdCahierTexteContext())
            {
                utilisateur = db.Utilisateurs.FirstOrDefault(u => u.IdentifiantUtilisateur.ToLower() == normalizedIdentifiant);
                if (utilisateur == null)
                {
                    message = "Identifiant ou mot de passe incorrect.";
                    return false;
                }

                if (!utilisateur.IsActif)
                {
                    message = "Ce compte est desactive. Contactez le chef de departement.";
                    return false;
                }

                bool motDePasseValide = PasswordHasher.Verify(motDePasse, utilisateur.MotDePasse);

                // Migration douce: si ancien mot de passe en clair, on le remplace immediatement par un hash BCrypt.
                if (!motDePasseValide && string.Equals(utilisateur.MotDePasse, motDePasse, StringComparison.Ordinal))
                {
                    utilisateur.MotDePasse = PasswordHasher.Hash(motDePasse);
                    db.SaveChanges();
                    motDePasseValide = true;
                }

                if (!motDePasseValide)
                {
                    message = "Identifiant ou mot de passe incorrect.";
                    utilisateur = null;
                    return false;
                }
            }

            return true;
        }
    }
}
