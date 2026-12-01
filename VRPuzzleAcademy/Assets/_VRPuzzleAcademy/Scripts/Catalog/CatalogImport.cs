using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using VRPuzzleAcademy.Quiz;

namespace VRPuzzleAcademy.Catalog
{
    [Serializable]
    public sealed class ExamImportDocument
    {
        public int schemaVersion = EducationCatalog.CurrentSchemaVersion;
        public string subjectName;
        public ExamRecord exam;
    }

    public sealed class ExamImportPreview
    {
        public string SourceFormat { get; set; }
        public string SubjectName { get; set; }
        public ExamRecord Exam { get; set; }
        public List<string> Warnings { get; } = new List<string>();
        public List<string> Errors { get; } = new List<string>();
        public bool CanSaveDraft => Exam != null && Errors.Count == 0;
        public bool CanPublish => CanSaveDraft && CatalogRules.TryValidateExam(Exam, Exam.subjectId, true, out _);
    }

    public static class CatalogJsonImporter
    {
        public static void Revalidate(ExamImportPreview preview)
        {
            if (preview == null || preview.Exam == null) return;
            preview.Errors.Clear();
            preview.Warnings.Clear();
            Normalize(preview);
            if (preview.Errors.Count == 0 &&
                !CatalogRules.TryValidateExam(preview.Exam, preview.Exam.subjectId, false, out var error))
                preview.Errors.Add(error);
        }

        public static ExamImportPreview Parse(string json)
        {
            var preview = new ExamImportPreview { SourceFormat = "JSON" };
            if (string.IsNullOrWhiteSpace(json))
            {
                preview.Errors.Add("El archivo JSON está vacío.");
                return preview;
            }
            try
            {
                var trimmed = json.TrimStart();
                if (!trimmed.StartsWith("{", StringComparison.Ordinal))
                    throw new FormatException("La raíz debe ser un objeto JSON.");

                if (json.IndexOf("\"exam\"", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    var document = JsonUtility.FromJson<ExamImportDocument>(json);
                    if (document == null || document.schemaVersion != EducationCatalog.CurrentSchemaVersion)
                        throw new FormatException("La versión del documento no es compatible.");
                    preview.SubjectName = document.subjectName;
                    preview.Exam = document.exam;
                }
                else if (json.IndexOf("\"questions\"", StringComparison.OrdinalIgnoreCase) >= 0 &&
                         json.IndexOf("\"subjectId\"", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    preview.Exam = JsonUtility.FromJson<ExamRecord>(json);
                }
                else
                {
                    var bank = JsonUtility.FromJson<QuizBank>(json);
                    if (bank?.questions == null) throw new FormatException("No se reconoce un examen ni un banco M3.");
                    preview.SubjectName = bank.subject;
                    preview.Exam = FromQuizBank(bank);
                }
                Revalidate(preview);
            }
            catch (Exception exception)
            {
                preview.Exam = null;
                preview.Errors.Add($"JSON no válido: {exception.Message}");
            }
            return preview;
        }

        private static ExamRecord FromQuizBank(QuizBank bank)
        {
            return new ExamRecord
            {
                id = Guid.NewGuid().ToString("N"), title = $"Cuestionario de {bank.subject}",
                status = ExamStatus.Draft, questions = bank.questions.Select(question => new CatalogQuestion
                {
                    id = question.id, prompt = question.prompt, answers = question.answers,
                    correctIndex = question.correctIndex, explanation = question.explanation
                }).ToList()
            };
        }

        internal static void Normalize(ExamImportPreview preview)
        {
            var exam = preview.Exam;
            if (exam == null) { preview.Errors.Add("El documento no contiene un examen."); return; }
            if (string.IsNullOrWhiteSpace(exam.id)) exam.id = Guid.NewGuid().ToString("N");
            if (string.IsNullOrWhiteSpace(exam.subjectId)) exam.subjectId = "import-pending";
            if (string.IsNullOrWhiteSpace(exam.title)) preview.Errors.Add("El examen importado no tiene título.");
            exam.status = ExamStatus.Draft;
            exam.questions ??= new List<CatalogQuestion>();
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var index = 0; index < exam.questions.Count; index++)
            {
                var question = exam.questions[index];
                if (question == null)
                {
                    preview.Errors.Add($"Pregunta {index + 1}: el objeto es nulo.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(question.id) || !ids.Add(question.id))
                    question.id = $"import-{index + 1}-{Guid.NewGuid():N}";
                if (question.answers == null || question.answers.Length != 4)
                    preview.Errors.Add($"Pregunta {index + 1}: se requieren exactamente cuatro opciones.");
                if (question.correctIndex < -1 || question.correctIndex > 3)
                    preview.Errors.Add($"Pregunta {index + 1}: índice de respuesta fuera de rango.");
                if (question.correctIndex < 0)
                    preview.Warnings.Add($"Pregunta {index + 1}: falta marcar la respuesta correcta.");
            }
            if (exam.questions.Count < CatalogRules.MinimumQuestions || exam.questions.Count > CatalogRules.MaximumQuestions)
                preview.Warnings.Add($"El puzzle admite entre {CatalogRules.MinimumQuestions} y {CatalogRules.MaximumQuestions} preguntas; corrige la cantidad antes de publicar.");
        }
    }

    public static class StructuredQuestionParser
    {
        private static readonly Regex QuestionPattern = new Regex(
            @"^\s*(?:Pregunta\s+)?(?<number>\d+)\s*[\.\)\:\-]\s*(?<text>.+)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex OptionPattern = new Regex(
            @"^\s*(?<mark>\*)?\s*(?<letter>[A-D])\s*[\.\)\:\-]\s*(?<text>.+)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex AnswerPattern = new Regex(
            @"^\s*(?:Respuesta|Correcta|Respuesta correcta)\s*\:\s*(?<letter>[A-D])\s*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static ExamImportPreview Parse(string text, string title, string sourceFormat)
        {
            var preview = new ExamImportPreview { SourceFormat = sourceFormat };
            var exam = new ExamRecord
            {
                id = Guid.NewGuid().ToString("N"), subjectId = "import-pending",
                title = string.IsNullOrWhiteSpace(title) ? "Examen importado" : title.Trim(),
                status = ExamStatus.Draft, createdUtc = DateTime.UtcNow.ToString("O"),
                modifiedUtc = DateTime.UtcNow.ToString("O"), questions = new List<CatalogQuestion>()
            };
            preview.Exam = exam;
            CatalogQuestion current = null;
            var options = new List<string>();

            foreach (var raw in (text ?? string.Empty).Replace("\r", string.Empty).Split('\n'))
            {
                var line = raw.Trim();
                if (line.Length == 0) continue;
                var questionMatch = QuestionPattern.Match(line);
                var optionMatch = OptionPattern.Match(line);
                var answerMatch = AnswerPattern.Match(line);
                if (questionMatch.Success)
                {
                    Finish(current, options, exam.questions, preview);
                    current = new CatalogQuestion
                    {
                        id = $"import-q{exam.questions.Count + 1}-{Guid.NewGuid():N}",
                        prompt = questionMatch.Groups["text"].Value.Trim(), correctIndex = -1
                    };
                    options = new List<string>();
                }
                else if (current != null && optionMatch.Success)
                {
                    var letter = char.ToUpperInvariant(optionMatch.Groups["letter"].Value[0]);
                    var expected = (char)('A' + options.Count);
                    if (letter != expected) preview.Errors.Add($"{current.prompt}: se esperaba la opción {expected}.");
                    options.Add(optionMatch.Groups["text"].Value.Trim());
                    if (optionMatch.Groups["mark"].Success) current.correctIndex = letter - 'A';
                }
                else if (current != null && answerMatch.Success)
                    current.correctIndex = char.ToUpperInvariant(answerMatch.Groups["letter"].Value[0]) - 'A';
                else if (current != null && line.StartsWith("Explicación:", StringComparison.OrdinalIgnoreCase))
                    current.explanation = line.Substring(line.IndexOf(':') + 1).Trim();
                else
                    preview.Warnings.Add($"Línea no reconocida: {line}");
            }
            Finish(current, options, exam.questions, preview);
            if (exam.questions.Count == 0) preview.Errors.Add("No se identificaron preguntas en el documento.");
            CatalogJsonImporter.Normalize(preview);
            return preview;
        }

        private static void Finish(CatalogQuestion question, List<string> options,
            List<CatalogQuestion> destination, ExamImportPreview preview)
        {
            if (question == null) return;
            if (options.Count != 4)
            {
                preview.Errors.Add($"{question.prompt}: se detectaron {options.Count} opciones; deben ser cuatro.");
                question.answers = options.Concat(Enumerable.Repeat(string.Empty, Math.Max(0, 4 - options.Count))).Take(4).ToArray();
            }
            else question.answers = options.ToArray();
            destination.Add(question);
        }
    }

    public static class CatalogTransfer
    {
        public const string InboxDirectoryName = "Import";
        public const string InboxFileName = "catalog-import.json";

        public static bool TryMerge(EducationCatalog destination, EducationCatalog incoming,
            out int importedExams, out string error)
        {
            importedExams = 0;
            error = null;
            if (!CatalogRules.TryValidate(destination, out error) || !CatalogRules.TryValidate(incoming, out error)) return false;
            var knownExams = new HashSet<string>(destination.subjects.SelectMany(s => s.exams).Select(e => e.id),
                StringComparer.OrdinalIgnoreCase);
            var newExamCount = incoming.subjects.SelectMany(subject => subject.exams)
                .Count(exam => !knownExams.Contains(exam.id));
            if (newExamCount == 0)
            {
                error = "El catálogo importado no contiene exámenes nuevos.";
                return false;
            }
            foreach (var sourceSubject in incoming.subjects)
            {
                var target = destination.subjects.FirstOrDefault(subject => subject.id == sourceSubject.id);
                if (target == null)
                {
                    target = new SubjectRecord
                    {
                        id = sourceSubject.id, name = sourceSubject.name, description = sourceSubject.description,
                        exams = new List<ExamRecord>()
                    };
                    destination.subjects.Add(target);
                }
                foreach (var exam in sourceSubject.exams)
                {
                    if (!knownExams.Add(exam.id)) continue;
                    exam.subjectId = target.id;
                    target.exams.Add(exam);
                    importedExams++;
                }
            }
            return true;
        }

        public static bool TryImportInbox(string persistentRoot, EducationCatalog destination,
            out int importedExams, out string error)
        {
            var inbox = Path.Combine(persistentRoot, InboxDirectoryName, InboxFileName);
            var errorPath = inbox + ".error.txt";
            importedExams = 0;
            error = null;
            if (!File.Exists(inbox)) return true;
            try
            {
                var incoming = JsonUtility.FromJson<EducationCatalog>(File.ReadAllText(inbox));
                if (!TryMerge(destination, incoming, out importedExams, out error))
                {
                    WriteImportError(errorPath, error);
                    return false;
                }
                var processed = inbox + ".imported-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
                File.Move(inbox, processed);
                if (File.Exists(errorPath)) File.Delete(errorPath);
                return true;
            }
            catch (Exception exception)
            {
                error = $"No se pudo importar el catálogo transferido: {exception.Message}";
                WriteImportError(errorPath, error);
                return false;
            }
        }

        private static void WriteImportError(string path, string error)
        {
            try { File.WriteAllText(path, error ?? "Error de importación no especificado."); }
            catch (Exception exception) { Debug.LogError($"[CATALOG IMPORT] No se pudo escribir el diagnóstico: {exception.Message}"); }
        }
    }
}
