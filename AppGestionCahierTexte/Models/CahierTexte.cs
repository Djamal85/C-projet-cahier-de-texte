using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppGestionCahierTexte.Models
{
    public enum StatutCahier
    {
        Brouillon = 0,
        Soumis = 1,
        Valide = 2,
        Rejete = 3,
        ConfirmeParClasse = 4,
        SignaleParClasse = 5
    }

    public class CahierTexte
    {
        [Key]
        public int IdCahierTexte { get; set; }

        [Required, MaxLength(150)]
        public string TitreCahierTexte { get; set; }

        [Required, MaxLength(2000)]
        public string DescriptionCahierTexte { get; set; }

        public DateTime DateCahierTexte { get; set; } = DateTime.Now;

        [MaxLength(5)]
        public string HeureCahierTexte { get; set; }

        [MaxLength(80)]
        public string SalleCahierTexte { get; set; }

        [MaxLength(400)]
        public string ObservationsCahierTexte { get; set; }

        public int? Annee { get; set; }

        public StatutCahier StatutCahierTexte { get; set; } = StatutCahier.Soumis;

        public DateTime? DateSoumission { get; set; }

        [MaxLength(400)]
        public string CommentaireValidation { get; set; }

        public DateTime? DateValidation { get; set; }

        public int? IdChefDepartementValidation { get; set; }

        [ForeignKey("IdChefDepartementValidation")]
        public virtual ChefDepartement ChefDepartementValidation { get; set; }

        [MaxLength(400)]
        public string CommentaireClasse { get; set; }

        public DateTime? DateControleClasse { get; set; }

        public int IdProfesseur { get; set; }

        [ForeignKey("IdProfesseur")]
        public virtual Professeur Professeur { get; set; }

        public int IdClasse { get; set; }

        [ForeignKey("IdClasse")]
        public virtual LaClasse Classe { get; set; }

        public int IdMatiere { get; set; }

        [ForeignKey("IdMatiere")]
        public virtual Matiere Matiere { get; set; }

        public int? IdResponsableClasse { get; set; }

        [ForeignKey("IdResponsableClasse")]
        public virtual ResponsableClasse ResponsableClasse { get; set; }
    }
}
