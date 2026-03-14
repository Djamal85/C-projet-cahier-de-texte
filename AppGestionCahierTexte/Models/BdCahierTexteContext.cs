using MySql.Data.EntityFramework;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace AppGestionCahierTexte.Models
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class BdCahierTexteContext : DbContext
    {
        static BdCahierTexteContext()
        {
            Database.SetInitializer<BdCahierTexteContext>(null);
        }

        public BdCahierTexteContext() : base("connCahierTexte")
        {
        }

        public DbSet<Matiere> Matieres { get; set; }
        public DbSet<AnneeAcademique> AnneesAcademiques { get; set; }
        public DbSet<LaClasse> LaClasses { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Professeur> Professeurs { get; set; }
        public DbSet<ResponsableClasse> ResponsablesClasses { get; set; }
        public DbSet<ChefDepartement> ChefsDepartement { get; set; }
        public DbSet<Syllabus> Syllabus { get; set; }
        public DbSet<CahierTexte> CahierTextes { get; set; }
        public DbSet<DetailsSyllabus> DetailsSyllabus { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();

            modelBuilder.Entity<ResponsableClasse>()
                .HasOptional(r => r.ClasseResponsable)
                .WithMany()
                .HasForeignKey(r => r.IdClasseResponsable)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CahierTexte>()
                .HasRequired(c => c.Professeur)
                .WithMany()
                .HasForeignKey(c => c.IdProfesseur)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CahierTexte>()
                .HasRequired(c => c.Classe)
                .WithMany()
                .HasForeignKey(c => c.IdClasse)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CahierTexte>()
                .HasRequired(c => c.Matiere)
                .WithMany()
                .HasForeignKey(c => c.IdMatiere)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CahierTexte>()
                .HasOptional(c => c.ResponsableClasse)
                .WithMany()
                .HasForeignKey(c => c.IdResponsableClasse)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CahierTexte>()
                .HasOptional(c => c.ChefDepartementValidation)
                .WithMany()
                .HasForeignKey(c => c.IdChefDepartementValidation)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Syllabus>()
                .HasOptional(s => s.Professeur)
                .WithMany()
                .HasForeignKey(s => s.IdProfesseur)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Syllabus>()
                .HasOptional(s => s.Matiere)
                .WithMany()
                .HasForeignKey(s => s.IdMatiere)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Syllabus>()
                .HasOptional(s => s.Classe)
                .WithMany()
                .HasForeignKey(s => s.IdClasse)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
