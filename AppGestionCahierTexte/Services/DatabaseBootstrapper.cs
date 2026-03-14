using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Security;
using MySql.Data.MySqlClient;
using System;
using System.Linq;

namespace AppGestionCahierTexte.Services
{
    public static class DatabaseBootstrapper
    {
        private static bool _initialized;
        private static readonly object Sync = new object();

        public static void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            lock (Sync)
            {
                if (_initialized)
                {
                    return;
                }

                using (var db = new BdCahierTexteContext())
                {
                    EnsureColumn(db, "Utilisateurs", "Discriminator", "longtext NULL");
                    EnsureColumn(db, "Utilisateurs", "IsActif", "bit(1) NOT NULL DEFAULT b'1'");
                    EnsureColumn(db, "Utilisateurs", "RoleUtilisateur", "int NOT NULL DEFAULT 0");
                    EnsureColumn(db, "Utilisateurs", "SpecialiteProfesseur", "varchar(80) NULL");
                    EnsureColumn(db, "Utilisateurs", "MatriculeResponsable", "varchar(10) NULL");
                    EnsureColumn(db, "Utilisateurs", "IdClasseResponsable", "int NULL");
                    EnsureColumn(db, "Utilisateurs", "Departement", "varchar(50) NULL");

                    EnsureResponsibleClasseSchema(db);
                    EnsureCahierSchema(db);
                    EnsureSyllabusSchema(db);
                    EnsureDefaultUser(db);
                }

                _initialized = true;
            }
        }

        private static void EnsureResponsibleClasseSchema(BdCahierTexteContext db)
        {
            EnsureForeignKeyIndex(db, "Utilisateurs", "IX_Utilisateurs_IdClasseResponsable", "IdClasseResponsable");
            EnsureForeignKeyConstraint(db, "Utilisateurs", "FK_Utilisateurs_LaClasses_IdClasseResponsable", "IdClasseResponsable", "LaClasses", "IdClasse");
        }

        private static void EnsureCahierSchema(BdCahierTexteContext db)
        {
            EnsureStatusAsEnumInt(db);

            EnsureColumn(db, "CahierTextes", "DateSoumission", "datetime NULL");
            EnsureColumn(db, "CahierTextes", "CommentaireValidation", "varchar(400) NULL");
            EnsureColumn(db, "CahierTextes", "DateValidation", "datetime NULL");
            EnsureColumn(db, "CahierTextes", "IdChefDepartementValidation", "int NULL");
            EnsureColumn(db, "CahierTextes", "CommentaireClasse", "varchar(400) NULL");
            EnsureColumn(db, "CahierTextes", "DateControleClasse", "datetime NULL");
            EnsureColumn(db, "CahierTextes", "HeureCahierTexte", "varchar(5) NULL");
            EnsureColumn(db, "CahierTextes", "SalleCahierTexte", "varchar(80) NULL");
            EnsureColumn(db, "CahierTextes", "ObservationsCahierTexte", "varchar(400) NULL");
            EnsureColumn(db, "CahierTextes", "IdProfesseur", "int NOT NULL DEFAULT 0");
            EnsureColumn(db, "CahierTextes", "IdClasse", "int NOT NULL DEFAULT 0");
            EnsureColumn(db, "CahierTextes", "IdMatiere", "int NOT NULL DEFAULT 0");

            db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` MODIFY COLUMN `TitreCahierTexte` varchar(150) NOT NULL;");
            db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` MODIFY COLUMN `DescriptionCahierTexte` varchar(2000) NOT NULL;");
            db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` MODIFY COLUMN `ObservationsCahierTexte` varchar(400) NULL;");
            db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` MODIFY COLUMN `IdProfesseur` int NOT NULL DEFAULT 0;");
            db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` MODIFY COLUMN `IdClasse` int NOT NULL DEFAULT 0;");
            db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` MODIFY COLUMN `IdMatiere` int NOT NULL DEFAULT 0;");

            BackfillCahierForeignKeys(db);
            EnsureForeignKeyIndex(db, "CahierTextes", "IX_Cahier_IdProfesseur", "IdProfesseur");
            EnsureForeignKeyIndex(db, "CahierTextes", "IX_Cahier_IdClasse", "IdClasse");
            EnsureForeignKeyIndex(db, "CahierTextes", "IX_Cahier_IdMatiere", "IdMatiere");
            EnsureForeignKeyIndex(db, "CahierTextes", "IX_Cahier_IdResponsableClasse", "IdResponsableClasse");
            EnsureForeignKeyIndex(db, "CahierTextes", "IX_Cahier_IdChefDepartementValidation", "IdChefDepartementValidation");

            EnsureForeignKeyConstraint(db, "CahierTextes", "FK_Cahier_Utilisateurs_IdProfesseur", "IdProfesseur", "Utilisateurs", "IdUtilisateur");
            EnsureForeignKeyConstraint(db, "CahierTextes", "FK_Cahier_LaClasses_IdClasse", "IdClasse", "LaClasses", "IdClasse");
            EnsureForeignKeyConstraint(db, "CahierTextes", "FK_Cahier_Matieres_IdMatiere", "IdMatiere", "Matieres", "IdMatiere");
            EnsureForeignKeyConstraint(db, "CahierTextes", "FK_Cahier_Utilisateurs_IdResponsableClasse", "IdResponsableClasse", "Utilisateurs", "IdUtilisateur");
            EnsureForeignKeyConstraint(db, "CahierTextes", "FK_Cahier_Utilisateurs_IdChefDepartementValidation", "IdChefDepartementValidation", "Utilisateurs", "IdUtilisateur");

            db.Database.ExecuteSqlCommand(@"
UPDATE `CahierTextes`
SET `DateSoumission` = COALESCE(`DateSoumission`, `DateCahierTexte`)
WHERE `StatutCahierTexte` IN (1,2,3,4,5);");
        }

        private static void EnsureSyllabusSchema(BdCahierTexteContext db)
        {
            EnsureColumn(db, "Syllabus", "IdProfesseur", "int NULL");
            EnsureColumn(db, "Syllabus", "IdMatiere", "int NULL");
            EnsureColumn(db, "Syllabus", "IdClasse", "int NULL");

            EnsureForeignKeyIndex(db, "Syllabus", "IX_Syllabus_IdProfesseur", "IdProfesseur");
            EnsureForeignKeyIndex(db, "Syllabus", "IX_Syllabus_IdMatiere", "IdMatiere");
            EnsureForeignKeyIndex(db, "Syllabus", "IX_Syllabus_IdClasse", "IdClasse");

            BackfillSyllabusForeignKeys(db);
            EnsureForeignKeyConstraint(db, "Syllabus", "FK_Syllabus_Utilisateurs_IdProfesseur", "IdProfesseur", "Utilisateurs", "IdUtilisateur");
            EnsureForeignKeyConstraint(db, "Syllabus", "FK_Syllabus_Matieres_IdMatiere", "IdMatiere", "Matieres", "IdMatiere");
            EnsureForeignKeyConstraint(db, "Syllabus", "FK_Syllabus_LaClasses_IdClasse", "IdClasse", "LaClasses", "IdClasse");
        }

        private static void EnsureStatusAsEnumInt(BdCahierTexteContext db)
        {
            if (!ColumnExists(db, "CahierTextes", "StatutCahierTexte"))
            {
                EnsureColumn(db, "CahierTextes", "StatutCahierTexte", "int NOT NULL DEFAULT 1");
                return;
            }

            string dataType = GetColumnDataType(db, "CahierTextes", "StatutCahierTexte");
            if (string.IsNullOrWhiteSpace(dataType))
            {
                return;
            }

            string normalized = dataType.Trim().ToLowerInvariant();
            bool isIntType = normalized == "int" || normalized == "tinyint" || normalized == "smallint" || normalized == "mediumint" || normalized == "bigint";

            if (!isIntType)
            {
                if (!ColumnExists(db, "CahierTextes", "StatutCahierTexte_tmp"))
                {
                    db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` ADD COLUMN `StatutCahierTexte_tmp` int NOT NULL DEFAULT 1;");
                }

                db.Database.ExecuteSqlCommand(@"
UPDATE `CahierTextes`
SET `StatutCahierTexte_tmp` = CASE
    WHEN LOWER(TRIM(`StatutCahierTexte`)) = 'brouillon' THEN 0
    WHEN LOWER(TRIM(`StatutCahierTexte`)) = 'soumis' THEN 1
    WHEN LOWER(TRIM(`StatutCahierTexte`)) = 'en attente de validation' THEN 1
    WHEN LOWER(TRIM(`StatutCahierTexte`)) = 'valide' THEN 2
    WHEN LOWER(TRIM(`StatutCahierTexte`)) = 'rejete' THEN 3
    WHEN LOWER(TRIM(`StatutCahierTexte`)) = 'confirmeparclasse' THEN 4
    WHEN LOWER(TRIM(`StatutCahierTexte`)) = 'confirme par classe' THEN 4
    WHEN LOWER(TRIM(`StatutCahierTexte`)) = 'signaleparclasse' THEN 5
    WHEN LOWER(TRIM(`StatutCahierTexte`)) = 'signale par classe' THEN 5
    ELSE 1
END;");

                db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` DROP COLUMN `StatutCahierTexte`;");
                db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` CHANGE COLUMN `StatutCahierTexte_tmp` `StatutCahierTexte` int NOT NULL DEFAULT 1;");
            }

            db.Database.ExecuteSqlCommand("ALTER TABLE `CahierTextes` MODIFY COLUMN `StatutCahierTexte` int NOT NULL DEFAULT 1;");
            db.Database.ExecuteSqlCommand("UPDATE `CahierTextes` SET `StatutCahierTexte` = 1 WHERE `StatutCahierTexte` NOT IN (0,1,2,3,4,5);");
        }

        private static void BackfillCahierForeignKeys(BdCahierTexteContext db)
        {
            int idProfesseur = db.Utilisateurs
                .Where(u => u.RoleUtilisateur == RoleUtilisateur.Professeur)
                .Select(u => u.IdUtilisateur)
                .FirstOrDefault();

            int idClasse = db.LaClasses
                .Select(c => c.IdClasse)
                .FirstOrDefault();

            int idMatiere = db.Matieres
                .Select(m => m.IdMatiere)
                .FirstOrDefault();

            if (idProfesseur > 0)
            {
                db.Database.ExecuteSqlCommand("UPDATE `CahierTextes` SET `IdProfesseur` = @id WHERE `IdProfesseur` IS NULL OR `IdProfesseur` = 0;",
                    new MySqlParameter("@id", idProfesseur));
            }

            if (idClasse > 0)
            {
                db.Database.ExecuteSqlCommand("UPDATE `CahierTextes` SET `IdClasse` = @id WHERE `IdClasse` IS NULL OR `IdClasse` = 0;",
                    new MySqlParameter("@id", idClasse));
            }

            if (idMatiere > 0)
            {
                db.Database.ExecuteSqlCommand("UPDATE `CahierTextes` SET `IdMatiere` = @id WHERE `IdMatiere` IS NULL OR `IdMatiere` = 0;",
                    new MySqlParameter("@id", idMatiere));
            }
        }

        private static void BackfillSyllabusForeignKeys(BdCahierTexteContext db)
        {
            var classes = db.LaClasses
                .Select(c => new { c.IdClasse, c.LibelleClasse })
                .ToList();

            foreach (var classe in classes)
            {
                if (string.IsNullOrWhiteSpace(classe.LibelleClasse))
                {
                    continue;
                }

                db.Database.ExecuteSqlCommand(@"
UPDATE `Syllabus`
SET `IdClasse` = @idClasse
WHERE (`IdClasse` IS NULL OR `IdClasse` = 0)
  AND UPPER(TRIM(`NiveauSyllabus`)) = UPPER(TRIM(@niveau));",
                    new MySqlParameter("@idClasse", classe.IdClasse),
                    new MySqlParameter("@niveau", classe.LibelleClasse));
            }
        }

        private static void EnsureForeignKeyIndex(BdCahierTexteContext db, string tableName, string indexName, string columnName)
        {
            const string sql = @"SELECT COUNT(*) 
                                 FROM INFORMATION_SCHEMA.STATISTICS
                                 WHERE TABLE_SCHEMA = DATABASE()
                                   AND TABLE_NAME = @tableName
                                   AND INDEX_NAME = @indexName";

            int exists = db.Database.SqlQuery<int>(
                sql,
                new MySqlParameter("@tableName", tableName),
                new MySqlParameter("@indexName", indexName)
            ).FirstOrDefault();

            if (exists > 0)
            {
                return;
            }

            db.Database.ExecuteSqlCommand($"CREATE INDEX `{indexName}` ON `{tableName}`(`{columnName}`);");
        }

        private static void EnsureForeignKeyConstraint(BdCahierTexteContext db, string tableName, string constraintName, string columnName, string referencedTable, string referencedColumn)
        {
            const string sql = @"SELECT COUNT(*)
                                 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS
                                 WHERE CONSTRAINT_SCHEMA = DATABASE()
                                   AND CONSTRAINT_NAME = @constraintName
                                   AND TABLE_NAME = @tableName";

            int exists = db.Database.SqlQuery<int>(
                sql,
                new MySqlParameter("@constraintName", constraintName),
                new MySqlParameter("@tableName", tableName)
            ).FirstOrDefault();

            if (exists > 0)
            {
                return;
            }

            db.Database.ExecuteSqlCommand($@"
ALTER TABLE `{tableName}`
ADD CONSTRAINT `{constraintName}`
FOREIGN KEY (`{columnName}`) REFERENCES `{referencedTable}`(`{referencedColumn}`)
ON DELETE RESTRICT
ON UPDATE CASCADE;");
        }

        private static bool ColumnExists(BdCahierTexteContext db, string tableName, string columnName)
        {
            const string sql = @"SELECT COUNT(*) 
                                 FROM INFORMATION_SCHEMA.COLUMNS
                                 WHERE TABLE_SCHEMA = DATABASE()
                                   AND TABLE_NAME = @tableName
                                   AND COLUMN_NAME = @columnName";

            int exists = db.Database.SqlQuery<int>(
                sql,
                new MySqlParameter("@tableName", tableName),
                new MySqlParameter("@columnName", columnName)
            ).FirstOrDefault();

            return exists > 0;
        }

        private static string GetColumnDataType(BdCahierTexteContext db, string tableName, string columnName)
        {
            const string sql = @"SELECT DATA_TYPE
                                 FROM INFORMATION_SCHEMA.COLUMNS
                                 WHERE TABLE_SCHEMA = DATABASE()
                                   AND TABLE_NAME = @tableName
                                   AND COLUMN_NAME = @columnName
                                 LIMIT 1";

            return db.Database.SqlQuery<string>(
                sql,
                new MySqlParameter("@tableName", tableName),
                new MySqlParameter("@columnName", columnName)
            ).FirstOrDefault();
        }

        private static void EnsureColumn(BdCahierTexteContext db, string tableName, string columnName, string sqlDefinition)
        {
            if (ColumnExists(db, tableName, columnName))
            {
                return;
            }

            db.Database.ExecuteSqlCommand($"ALTER TABLE `{tableName}` ADD COLUMN `{columnName}` {sqlDefinition};");
        }

        private static void EnsureDefaultUser(BdCahierTexteContext db)
        {
            const string login = "user";
            const string plainPassword = "passer";

            Utilisateur account = db.Utilisateurs.FirstOrDefault(u => u.IdentifiantUtilisateur == login);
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

                db.Utilisateurs.Add(account);
                db.SaveChanges();
                return;
            }

            if (string.IsNullOrWhiteSpace(account.MotDePasse) || !PasswordHasher.Verify(plainPassword, account.MotDePasse))
            {
                account.MotDePasse = PasswordHasher.Hash(plainPassword);
            }

            account.IsActif = true;
            account.RoleUtilisateur = RoleUtilisateur.ChefDepartement;
            db.SaveChanges();
        }
    }
}
