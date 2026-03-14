using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppGestionCahierTexte.Models
{
    public class Matiere
    {
        [Key]
        public int IdMatiere { get; set; }

        [Required, MaxLength(200)]
        [Index("IX_Matiere_Niveau", 1, IsUnique = true)]
        public string LibelleMatire { get; set; }

        [Required]
        public int? VolumeHoraireMatiere { get; set; }

        [Required, MaxLength(80)]
        [Index("IX_Matiere_Niveau", 2, IsUnique = true)]
        public string Niveau { get; set; }
    }
}
