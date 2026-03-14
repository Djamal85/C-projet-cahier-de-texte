using System.ComponentModel.DataAnnotations;

namespace AppGestionCahierTexte.Models
{
    public class ChefDepartement : Utilisateur
    {
        public ChefDepartement()
        {
            RoleUtilisateur = RoleUtilisateur.ChefDepartement;
        }

        [MaxLength(50)]
        public string Departement { get; set; }
    }
}
