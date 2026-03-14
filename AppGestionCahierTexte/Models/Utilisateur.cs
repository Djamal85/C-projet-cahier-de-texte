using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppGestionCahierTexte.Models
{
    public class Utilisateur
    {
        [Key]
        public int IdUtilisateur { get; set; }

        [Required, MaxLength(80)]
        public string NomUtilisateur { get; set; }

        [Required, MaxLength(80)]
        public string PrenomUtilisateur { get; set; }

        [MaxLength(300)]
        public string AdresseUtilisateur { get; set; }

        [Required, MaxLength(80)]
        [Index("IX_EmailUtilisateur", IsUnique = true)]
        public string EmailUtilisateur { get; set; }

        [Required, MaxLength(20)]
        public string TelephoneUtilisateur { get; set; }

        [Required, MaxLength(20)]
        [Index("IX_IdentifiantUtilisateur", IsUnique = true)]
        public string IdentifiantUtilisateur { get; set; }

        [Required, MaxLength(300)]
        public string MotDePasse { get; set; }

        [Required]
        public bool IsActif { get; set; } = true;

        public RoleUtilisateur RoleUtilisateur { get; set; } = RoleUtilisateur.NonDefini;
    }
}
