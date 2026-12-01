using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using VRPuzzleAcademy.Catalog;

namespace VRPuzzleAcademy.Authoring
{
    public static class DocumentExamImporter
    {
        public const long MaximumFileBytes = 10 * 1024 * 1024;

        public static ExamImportPreview Import(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return Error("No existe el archivo seleccionado.");
            var info = new FileInfo(path);
            if (info.Length > MaximumFileBytes) return Error("El archivo supera el límite de 10 MB.");
            var extension = info.Extension.ToLowerInvariant();
            try
            {
                switch (extension)
                {
                    case ".json": return CatalogJsonImporter.Parse(File.ReadAllText(path));
                    case ".docx": return ImportDocx(path);
                    case ".pdf": return ImportPdf(path);
                    case ".doc": return Error("El formato DOC antiguo debe convertirse a DOCX con LibreOffice o Word antes de importarlo.");
                    default: return Error("Formato no admitido. Usa JSON, DOCX o PDF con texto.");
                }
            }
            catch (Exception exception)
            {
                return Error($"No se pudo leer el documento: {exception.Message}");
            }
        }

        public static ExamImportPreview ImportDocx(string path)
        {
            using var archive = ZipFile.OpenRead(path);
            var entry = archive.GetEntry("word/document.xml");
            if (entry == null) return Error("El DOCX no contiene word/document.xml.");
            using var stream = entry.Open();
            var document = XDocument.Load(stream);
            XNamespace word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
            var lines = document.Descendants(word + "p")
                .Select(paragraph => string.Concat(paragraph.Descendants(word + "t").Select(node => node.Value)))
                .Where(line => !string.IsNullOrWhiteSpace(line));
            var text = string.Join("\n", lines);
            if (text.Length < 20) return Error("El DOCX no contiene texto útil.");
            return StructuredQuestionParser.Parse(text, Path.GetFileNameWithoutExtension(path), "DOCX");
        }

        public static ExamImportPreview ImportPdf(string path, string executable = "pdftotext")
        {
            var temporary = Path.Combine(Path.GetTempPath(), $"vrpa-pdf-{Guid.NewGuid():N}.txt");
            try
            {
                var start = new ProcessStartInfo
                {
                    FileName = executable,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true
                };
                start.Arguments = $"-layout \"{path.Replace("\"", "\\\"")}\" \"{temporary.Replace("\"", "\\\"")}\"";
                using var process = Process.Start(start);
                if (process == null || !process.WaitForExit(15000)) return Error("pdftotext no respondió dentro de 15 segundos.");
                var stderr = process.StandardError.ReadToEnd();
                if (process.ExitCode != 0) return Error($"No se pudo extraer el PDF: {stderr.Trim()}");
                var text = File.Exists(temporary) ? File.ReadAllText(temporary) : string.Empty;
                if (!HasUsefulPdfText(text))
                    return Error("El PDF no contiene texto extraíble útil; si está escaneado necesita OCR antes de importarlo.");
                return StructuredQuestionParser.Parse(text, Path.GetFileNameWithoutExtension(path), "PDF");
            }
            catch (System.ComponentModel.Win32Exception)
            {
                return Error("No se encontró pdftotext. Instala Poppler en el ordenador de autoría.");
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
            }
        }

        public static bool HasUsefulPdfText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;
            var letters = Regex.Matches(text, @"\p{L}").Count;
            return letters >= 20;
        }

        private static ExamImportPreview Error(string message)
        {
            var preview = new ExamImportPreview();
            preview.Errors.Add(message);
            return preview;
        }
    }
}
