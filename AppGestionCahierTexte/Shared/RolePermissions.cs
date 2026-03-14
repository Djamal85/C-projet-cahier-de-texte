using AppGestionCahierTexte.Models;
using System.Collections.Generic;

namespace AppGestionCahierTexte.Shared
{
    internal static class RolePermissions
    {
        public static bool CanAccess(RoleUtilisateur role, AppFeature feature)
        {
            switch (role)
            {
                case RoleUtilisateur.Professeur:
                    return feature == AppFeature.ConsulterCahier
                        || feature == AppFeature.SaisirCahier
                        || feature == AppFeature.GererSyllabus
                        || feature == AppFeature.TelechargerPdfPersonnel;

                case RoleUtilisateur.ResponsableClasse:
                    return feature == AppFeature.ConsulterCahier
                        || feature == AppFeature.SaisirCahier
                        || feature == AppFeature.ControlerCahierClasse
                        || feature == AppFeature.TelechargerPdfClasse;

                case RoleUtilisateur.ChefDepartement:
                    return feature == AppFeature.ConsulterCahier
                        || feature == AppFeature.ValiderFinalementCahier
                        || feature == AppFeature.GererSyllabus
                        || feature == AppFeature.GererParametres
                        || feature == AppFeature.GererUtilisateurs
                        || feature == AppFeature.TelechargerPdfOfficiel;

                default:
                    return false;
            }
        }

        public static string GetRoleDescription(RoleUtilisateur role)
        {
            switch (role)
            {
                case RoleUtilisateur.Professeur:
                    return "Saisit ses cahiers, gere son syllabus et telecharge uniquement ses documents personnels.";
                case RoleUtilisateur.ResponsableClasse:
                    return "Controle les cahiers de sa classe, peut signaler une incoherence et telecharger les exports limites a sa classe.";
                case RoleUtilisateur.ChefDepartement:
                    return "Administre l'application, valide officiellement les cahiers et telecharge les PDF officiels du departement.";
                default:
                    return "Aucun droit defini.";
            }
        }

        public static IReadOnlyList<string> GetVisibleCapabilities(RoleUtilisateur role)
        {
            var capabilities = new List<string>();

            if (CanAccess(role, AppFeature.SaisirCahier))
            {
                capabilities.Add("Saisie du cahier");
            }

            if (CanAccess(role, AppFeature.ControlerCahierClasse))
            {
                capabilities.Add("Controle de classe");
            }

            if (CanAccess(role, AppFeature.ValiderFinalementCahier))
            {
                capabilities.Add("Validation finale");
            }

            if (CanAccess(role, AppFeature.GererSyllabus))
            {
                capabilities.Add("Gestion du syllabus");
            }

            if (CanAccess(role, AppFeature.GererParametres))
            {
                capabilities.Add("Parametrage academique");
            }

            if (CanAccess(role, AppFeature.GererUtilisateurs))
            {
                capabilities.Add("Gestion des utilisateurs");
            }

            if (CanAccess(role, AppFeature.TelechargerPdfPersonnel))
            {
                capabilities.Add("PDF personnel");
            }

            if (CanAccess(role, AppFeature.TelechargerPdfClasse))
            {
                capabilities.Add("PDF de classe");
            }

            if (CanAccess(role, AppFeature.TelechargerPdfOfficiel))
            {
                capabilities.Add("PDF officiel");
            }

            return capabilities;
        }
    }
}
