namespace AppGestionCahierTexte.Migrations
{
    using AppGestionCahierTexte.Models;
    using AppGestionCahierTexte.Security;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<AppGestionCahierTexte.Models.BdCahierTexteContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(AppGestionCahierTexte.Models.BdCahierTexteContext context)
        {
            const string login = "user";
            const string plainPassword = "passer";

            Utilisateur account = context.Utilisateurs.FirstOrDefault(u => u.IdentifiantUtilisateur == login);
            if (account == null)
            {
                account = new ChefDepartement
                {
                    NomUtilisateur = "Compte",
                    PrenomUtilisateur = "Admin",
                    AdresseUtilisateur = "N/A",
                    EmailUtilisateur = "user@app.local",
                    TelephoneUtilisateur = "770000000",
                    IdentifiantUtilisateur = login,
                    IsActif = true,
                    RoleUtilisateur = RoleUtilisateur.ChefDepartement,
                    MotDePasse = PasswordHasher.Hash(plainPassword),
                    Departement = "Informatique"
                };

                context.Utilisateurs.Add(account);
            }
            else
            {
                account.MotDePasse = PasswordHasher.Hash(plainPassword);
                account.IsActif = true;
                account.RoleUtilisateur = RoleUtilisateur.ChefDepartement;
            }

            context.SaveChanges();
        }
    }
}
