using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppGestionCahierTexte.Models
{
    public class ResponsableClasse : Utilisateur
    {
        public ResponsableClasse()
        {
            RoleUtilisateur = RoleUtilisateur.ResponsableClasse;
        }

        [Required, MaxLength(10)]
        public string MatriculeResponsable { get; set; }

        public int? IdClasseResponsable { get; set; }

        [ForeignKey("IdClasseResponsable")]
        public virtual LaClasse ClasseResponsable { get; set; }
    }
}
