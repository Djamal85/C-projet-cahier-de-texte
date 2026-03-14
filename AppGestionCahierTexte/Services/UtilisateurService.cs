using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Security;
using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace AppGestionCahierTexte.Services
{
    public class UtilisateurService
    {
        public string GenererIdentifiantDisponible(string nom, string prenom)
        {
            string baseId = NormaliserIdentifiantBase(nom, prenom);
            if (string.IsNullOrWhiteSpace(baseId))
            {
                baseId = "utilisateur";
            }

            using (var db = new BdCahierTexteContext())
            {
                string candidate = baseId;
                int suffix = 1;
                while (db.Utilisateurs.Any(u => u.IdentifiantUtilisateur == candidate))
                {
                    candidate = $"{baseId}{suffix}";
                    suffix++;
                }

                return candidate;
            }
        }

        public bool CreerUtilisateur(Utilisateur utilisateur, string motDePasseClair, out string message)
        {
            message = string.Empty;
            if (utilisateur == null)
            {
                message = "Utilisateur invalide.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(utilisateur.IdentifiantUtilisateur))
            {
                utilisateur.IdentifiantUtilisateur = GenererIdentifiantDisponible(utilisateur.NomUtilisateur, utilisateur.PrenomUtilisateur);
            }

            if (string.IsNullOrWhiteSpace(motDePasseClair))
            {
                message = "Le mot de passe est obligatoire.";
                return false;
            }

            using (var db = new BdCahierTexteContext())
            {
                bool exists = db.Utilisateurs.Any(u => u.IdentifiantUtilisateur == utilisateur.IdentifiantUtilisateur);
                if (exists)
                {
                    message = "Cet identifiant existe deja. Choisissez-en un autre.";
                    return false;
                }

                utilisateur.MotDePasse = PasswordHasher.Hash(motDePasseClair);
                utilisateur.IsActif = true;

                db.Utilisateurs.Add(utilisateur);
                db.SaveChanges();
            }

            return true;
        }

        private static string NormaliserIdentifiantBase(string nom, string prenom)
        {
            string source = $"{(string.IsNullOrWhiteSpace(prenom) ? string.Empty : prenom[0].ToString())}{nom}".ToLowerInvariant().Trim();
            string normalized = source.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (char c in normalized)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                if (char.IsLetterOrDigit(c))
                {
                    builder.Append(c);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
