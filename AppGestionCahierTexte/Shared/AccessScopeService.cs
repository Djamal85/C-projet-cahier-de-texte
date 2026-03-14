using AppGestionCahierTexte.Models;
using System.Data.Entity;
using System.Linq;

namespace AppGestionCahierTexte.Shared
{
    internal static class AccessScopeService
    {
        public static int? GetResponsibleClassId(BdCahierTexteContext db, int idResponsable)
        {
            if (db == null || idResponsable <= 0)
            {
                return null;
            }

            return db.Utilisateurs
                .AsNoTracking()
                .OfType<ResponsableClasse>()
                .Where(r => r.IdUtilisateur == idResponsable)
                .Select(r => r.IdClasseResponsable)
                .FirstOrDefault();
        }

        public static IQueryable<CahierTexte> ApplyCahierScope(BdCahierTexteContext db, IQueryable<CahierTexte> query, RoleUtilisateur role, int idUtilisateur)
        {
            switch (role)
            {
                case RoleUtilisateur.Professeur:
                    return query.Where(c => c.IdProfesseur == idUtilisateur);

                case RoleUtilisateur.ResponsableClasse:
                    int? idClasse = GetResponsibleClassId(db, idUtilisateur);
                    return idClasse.HasValue ? query.Where(c => c.IdClasse == idClasse.Value) : query.Where(c => false);

                default:
                    return query;
            }
        }

        public static IQueryable<Syllabus> ApplySyllabusScope(BdCahierTexteContext db, IQueryable<Syllabus> query, RoleUtilisateur role, int idUtilisateur)
        {
            switch (role)
            {
                case RoleUtilisateur.Professeur:
                    return query.Where(s => s.IdProfesseur == idUtilisateur);

                case RoleUtilisateur.ResponsableClasse:
                    int? idClasse = GetResponsibleClassId(db, idUtilisateur);
                    return idClasse.HasValue ? query.Where(s => s.IdClasse == idClasse.Value) : query.Where(s => false);

                default:
                    return query;
            }
        }
    }
}
