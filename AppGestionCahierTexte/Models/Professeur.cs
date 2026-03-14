using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionCahierTexte.Models
{
    public class Professeur: Utilisateur
    {
        public Professeur()
        {
            RoleUtilisateur = RoleUtilisateur.Professeur;
        }

        [Required, MaxLength(80)]
        public string SpecialiteProfesseur { get; set; }




    }
}
