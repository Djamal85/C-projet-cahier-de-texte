using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppGestionCahierTexte.Models
{
    public class LaClasse
    {
        [Key]
        public int IdClasse { get; set; }

        [Required, MaxLength(30)]
        [Index("IX_LibelleClasse_Annee", 1, IsUnique = true)]
        public string LibelleClasse { get; set; }

        [Index("IX_LibelleClasse_Annee", 2, IsUnique = true)]
        public int IdAnneeAcademique { get; set; }

        [ForeignKey("IdAnneeAcademique")]
        public virtual AnneeAcademique AnneeAcademique { get; set; }
    }
}
