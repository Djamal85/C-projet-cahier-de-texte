using AppGestionCahierTexte.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Shared
{
    internal static class PdfExportService
    {
        private sealed class BrandingOptions
        {
            public string UniversityName { get; set; }
            public string FacultyName { get; set; }
            public string DepartmentName { get; set; }
            public string FooterText { get; set; }
            public string LogoText { get; set; }
        }

        public static bool ExportCahierTexte(IWin32Window owner, CahierTexte cahier, string exportScope)
        {
            if (cahier == null)
            {
                MessageBox.Show(owner, "Aucun cahier selectionne.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Enregistrer le cahier de texte en PDF";
                dialog.Filter = "Fichier PDF (*.pdf)|*.pdf";
                dialog.FileName = BuildFileName(cahier);

                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    return false;
                }

                var lines = BuildCahierLines(cahier, exportScope);
                WriteSimplePdf(dialog.FileName, "Cahier de texte universitaire", lines, GetBrandingOptions());

                MessageBox.Show(owner, "Le PDF a ete genere avec succes.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
        }

        private static string BuildFileName(CahierTexte cahier)
        {
            string title = SanitizeFileComponent(cahier.TitreCahierTexte);
            string date = cahier.DateCahierTexte.ToString("yyyyMMdd");
            return $"CahierTexte_{date}_{title}.pdf";
        }

        private static List<string> BuildCahierLines(CahierTexte cahier, string exportScope)
        {
            string professeur = cahier.Professeur != null
                ? $"{cahier.Professeur.PrenomUtilisateur} {cahier.Professeur.NomUtilisateur}".Trim()
                : string.Empty;

            string classe = cahier.Classe != null ? cahier.Classe.LibelleClasse : string.Empty;
            string matiere = cahier.Matiere != null ? cahier.Matiere.LibelleMatire : string.Empty;
            string responsable = cahier.ResponsableClasse != null
                ? $"{cahier.ResponsableClasse.PrenomUtilisateur} {cahier.ResponsableClasse.NomUtilisateur}".Trim()
                : string.Empty;
            string chefValidation = cahier.ChefDepartementValidation != null
                ? $"{cahier.ChefDepartementValidation.PrenomUtilisateur} {cahier.ChefDepartementValidation.NomUtilisateur}".Trim()
                : string.Empty;

            var rawLines = new List<string>
            {
                $"Reference : CT-{cahier.IdCahierTexte:0000}-{cahier.DateCahierTexte:yyyyMMdd}",
                $"Type d'export : {NullSafe(exportScope)}",
                $"Genere le : {DateTime.Now:dd/MM/yyyy HH:mm}",
                string.Empty,
                "## INFORMATIONS GENERALES",
                $"Titre : {cahier.TitreCahierTexte}",
                $"Date de seance : {cahier.DateCahierTexte:dd/MM/yyyy}",
                $"Date de soumission : {FormatDate(cahier.DateSoumission)}",
                $"Annee academique : {(cahier.Annee.HasValue ? cahier.Annee.Value.ToString() : string.Empty)}",
                $"Professeur : {professeur}",
                $"Classe : {classe}",
                $"Matiere : {matiere}",
                $"Statut : {ToStatusLabel(cahier.StatutCahierTexte)}",
                string.Empty,
                "## SUIVI PEDAGOGIQUE",
                $"Observations : {NullSafe(cahier.ObservationsCahierTexte)}",
                $"Commentaire classe : {NullSafe(cahier.CommentaireClasse)}",
                $"Date controle classe : {FormatDate(cahier.DateControleClasse)}",
                $"Responsable classe : {responsable}",
                $"Commentaire validation finale : {NullSafe(cahier.CommentaireValidation)}",
                $"Date validation finale : {FormatDate(cahier.DateValidation)}",
                $"Chef validateur : {NullSafe(chefValidation)}",
                string.Empty,
                "## CONTENU DU COURS",
                NullSafe(cahier.DescriptionCahierTexte)
            };

            var wrapped = new List<string>();
            foreach (string line in rawLines)
            {
                wrapped.AddRange(WrapLine(line, 90));
            }

            return wrapped;
        }

        private static void WriteSimplePdf(string filePath, IReadOnlyList<string> linesTitle, IReadOnlyList<string> lines)
        {
            var allLines = new List<string>();
            allLines.AddRange(linesTitle);
            allLines.Add(string.Empty);
            allLines.AddRange(lines);
            WriteSimplePdf(filePath, allLines, GetBrandingOptions());
        }

        private static void WriteSimplePdf(string filePath, string title, IReadOnlyList<string> lines, BrandingOptions branding)
        {
            var allLines = new List<string> { title, string.Empty };
            allLines.AddRange(lines);
            WriteSimplePdf(filePath, allLines, branding);
        }

        private static void WriteSimplePdf(string filePath, IReadOnlyList<string> lines, BrandingOptions branding)
        {
            const int pageWidth = 595;
            const int pageHeight = 842;
            const int marginLeft = 48;
            const int startY = 678;
            const int lineHeight = 16;
            int maxLinesPerPage = 33;

            var pages = new List<List<string>>();
            for (int i = 0; i < lines.Count; i += maxLinesPerPage)
            {
                pages.Add(lines.Skip(i).Take(maxLinesPerPage).ToList());
            }

            if (pages.Count == 0)
            {
                pages.Add(new List<string> { "Document vide" });
            }

            var objects = new List<byte[]>();
            objects.Add(Encoding.ASCII.GetBytes("<< /Type /Catalog /Pages 2 0 R >>"));

            string kids = string.Join(" ", Enumerable.Range(0, pages.Count).Select(i => $"{4 + (i * 2)} 0 R"));
            objects.Add(Encoding.ASCII.GetBytes($"<< /Type /Pages /Count {pages.Count} /Kids [{kids}] >>"));
            objects.Add(Encoding.ASCII.GetBytes("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>"));

            for (int i = 0; i < pages.Count; i++)
            {
                int pageObjectNumber = 4 + (i * 2);
                int contentObjectNumber = pageObjectNumber + 1;
                string pageObject = $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {pageWidth} {pageHeight}] /Resources << /Font << /F1 3 0 R >> >> /Contents {contentObjectNumber} 0 R >>";
                objects.Add(Encoding.ASCII.GetBytes(pageObject));

                string content = BuildPageContent(pages[i], i + 1, pages.Count, marginLeft, startY, lineHeight, branding);
                string streamObject = $"<< /Length {Encoding.ASCII.GetByteCount(content)} >>\nstream\n{content}\nendstream";
                objects.Add(Encoding.ASCII.GetBytes(streamObject));
            }

            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (var writer = new BinaryWriter(stream, Encoding.ASCII))
            {
                writer.Write(Encoding.ASCII.GetBytes("%PDF-1.4\n"));
                writer.Write(new byte[] { 0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A });

                var offsets = new List<long> { 0 };
                for (int i = 0; i < objects.Count; i++)
                {
                    offsets.Add(stream.Position);
                    writer.Write(Encoding.ASCII.GetBytes($"{i + 1} 0 obj\n"));
                    writer.Write(objects[i]);
                    writer.Write(Encoding.ASCII.GetBytes("\nendobj\n"));
                }

                long xrefPosition = stream.Position;
                writer.Write(Encoding.ASCII.GetBytes($"xref\n0 {objects.Count + 1}\n"));
                writer.Write(Encoding.ASCII.GetBytes("0000000000 65535 f \n"));

                for (int i = 1; i < offsets.Count; i++)
                {
                    writer.Write(Encoding.ASCII.GetBytes($"{offsets[i].ToString("0000000000", CultureInfo.InvariantCulture)} 00000 n \n"));
                }

                writer.Write(Encoding.ASCII.GetBytes($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPosition}\n%%EOF"));
            }
        }

        private static string BuildPageContent(IReadOnlyList<string> lines, int pageNumber, int pageCount, int marginLeft, int startY, int lineHeight, BrandingOptions branding)
        {
            var builder = new StringBuilder();
            DrawHeader(builder, branding, pageNumber);

            int currentY = startY;
            for (int i = 0; i < lines.Count; i++)
            {
                string line = lines[i] ?? string.Empty;
                if (line.StartsWith("## ", StringComparison.Ordinal))
                {
                    DrawSectionTitle(builder, line.Substring(3), marginLeft, currentY);
                    currentY -= 24;
                    continue;
                }

                DrawBodyText(builder, line, marginLeft, currentY);
                currentY -= lineHeight;
            }

            DrawFooter(builder, branding, pageNumber, pageCount);
            return builder.ToString();
        }

        private static IEnumerable<string> WrapLine(string text, int maxLength)
        {
            string value = ToPdfSafeText(text);
            if (string.IsNullOrWhiteSpace(value))
            {
                return new[] { string.Empty };
            }

            var result = new List<string>();
            var words = value.Split(new[] { ' ' }, StringSplitOptions.None);
            var current = new StringBuilder();

            foreach (string word in words)
            {
                if (current.Length == 0)
                {
                    current.Append(word);
                }
                else if (current.Length + 1 + word.Length <= maxLength)
                {
                    current.Append(' ').Append(word);
                }
                else
                {
                    result.Add(current.ToString());
                    current.Clear();
                    current.Append(word);
                }
            }

            if (current.Length > 0)
            {
                result.Add(current.ToString());
            }

            return result;
        }

        private static string EscapePdfText(string text)
        {
            return (text ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("(", "\\(")
                .Replace(")", "\\)");
        }

        private static string ToPdfSafeText(string text)
        {
            string value = RemoveDiacritics(text ?? string.Empty)
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Trim();

            var builder = new StringBuilder(value.Length);
            foreach (char c in value)
            {
                builder.Append(c <= 126 ? c : '?');
            }

            return builder.ToString();
        }

        private static string RemoveDiacritics(string text)
        {
            string normalized = text.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (char c in normalized)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }

        private static string NullSafe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();
        }

        private static string FormatDate(DateTime? value)
        {
            return value.HasValue ? value.Value.ToString("dd/MM/yyyy HH:mm") : "-";
        }

        private static string SanitizeFileComponent(string value)
        {
            string safe = RemoveDiacritics(value ?? "Document");
            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                safe = safe.Replace(invalid, '_');
            }

            safe = safe.Replace(' ', '_').Trim('_');
            return string.IsNullOrWhiteSpace(safe) ? "Document" : safe;
        }

        private static string ToStatusLabel(StatutCahier statut)
        {
            switch (statut)
            {
                case StatutCahier.Brouillon:
                    return "Brouillon";
                case StatutCahier.Soumis:
                    return "En attente de validation";
                case StatutCahier.ConfirmeParClasse:
                    return "Confirme par classe";
                case StatutCahier.SignaleParClasse:
                    return "Signale par classe";
                case StatutCahier.Valide:
                    return "Valide";
                case StatutCahier.Rejete:
                    return "Rejete";
                default:
                    return "En attente de validation";
            }
        }

        private static BrandingOptions GetBrandingOptions()
        {
            return new BrandingOptions
            {
                UniversityName = GetConfig("PdfUniversityName", "Universite / Etablissement"),
                FacultyName = GetConfig("PdfFacultyName", "Faculte / UFR"),
                DepartmentName = GetConfig("PdfDepartmentName", "Departement"),
                FooterText = GetConfig("PdfDocumentFooter", "Application de gestion du cahier de texte"),
                LogoText = GetConfig("PdfLogoText", "FAC")
            };
        }

        private static string GetConfig(string key, string fallback)
        {
            string value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        private static void DrawHeader(StringBuilder builder, BrandingOptions branding, int pageNumber)
        {
            builder.AppendLine("0.09 0.24 0.48 rg");
            builder.AppendLine("0 760 595 82 re f");

            builder.AppendLine("1 1 1 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 13 Tf");
            builder.AppendLine("110 812 Td");
            builder.AppendLine($"({EscapePdfText(ToPdfSafeText(branding.UniversityName))}) Tj");
            builder.AppendLine("ET");

            builder.AppendLine("1 1 1 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 16 Tf");
            builder.AppendLine("110 790 Td");
            builder.AppendLine($"({EscapePdfText(ToPdfSafeText(branding.FacultyName))}) Tj");
            builder.AppendLine("ET");

            builder.AppendLine("0.88 0.93 0.99 rg");
            builder.AppendLine("110 768 330 1 re f");

            builder.AppendLine("1 1 1 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 10 Tf");
            builder.AppendLine("110 772 Td");
            builder.AppendLine($"({EscapePdfText(ToPdfSafeText(branding.DepartmentName))}) Tj");
            builder.AppendLine("ET");

            builder.AppendLine("1 1 1 rg");
            builder.AppendLine("40 774 50 50 re f");
            builder.AppendLine("0.09 0.24 0.48 RG");
            builder.AppendLine("2 w");
            builder.AppendLine("40 774 50 50 re S");

            builder.AppendLine("0.09 0.24 0.48 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 16 Tf");
            builder.AppendLine("52 798 Td");
            builder.AppendLine($"({EscapePdfText(ToPdfSafeText(branding.LogoText))}) Tj");
            builder.AppendLine("ET");

            builder.AppendLine("0.93 0.96 0.99 rg");
            builder.AppendLine("40 720 515 24 re f");

            builder.AppendLine("0.15 0.19 0.27 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 12 Tf");
            builder.AppendLine("48 728 Td");
            builder.AppendLine("(Cahier de texte universitaire - Document officiel) Tj");
            builder.AppendLine("ET");

            builder.AppendLine("0.40 0.49 0.63 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 9 Tf");
            builder.AppendLine("470 728 Td");
            builder.AppendLine($"(Page {pageNumber}) Tj");
            builder.AppendLine("ET");
        }

        private static void DrawSectionTitle(StringBuilder builder, string text, int x, int y)
        {
            builder.AppendLine("0.16 0.38 0.66 rg");
            builder.AppendLine($"{x} {y - 4} 220 18 re f");
            builder.AppendLine("1 1 1 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 10 Tf");
            builder.AppendLine($"{x + 8} {y + 1} Td");
            builder.AppendLine($"({EscapePdfText(ToPdfSafeText(text))}) Tj");
            builder.AppendLine("ET");
        }

        private static void DrawBodyText(StringBuilder builder, string text, int x, int y)
        {
            builder.AppendLine("0.17 0.20 0.27 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 11 Tf");
            builder.AppendLine($"{x} {y} Td");
            builder.AppendLine($"({EscapePdfText(ToPdfSafeText(text))}) Tj");
            builder.AppendLine("ET");
        }

        private static void DrawFooter(StringBuilder builder, BrandingOptions branding, int pageNumber, int pageCount)
        {
            builder.AppendLine("0.83 0.88 0.93 rg");
            builder.AppendLine("40 26 515 1 re f");

            builder.AppendLine("0.33 0.39 0.47 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 9 Tf");
            builder.AppendLine("48 14 Td");
            builder.AppendLine($"({EscapePdfText(ToPdfSafeText(branding.FooterText))}) Tj");
            builder.AppendLine("ET");

            builder.AppendLine("0.33 0.39 0.47 rg");
            builder.AppendLine("BT");
            builder.AppendLine("/F1 9 Tf");
            builder.AppendLine("500 14 Td");
            builder.AppendLine($"(Page {pageNumber}/{pageCount}) Tj");
            builder.AppendLine("ET");
        }
    }
}
