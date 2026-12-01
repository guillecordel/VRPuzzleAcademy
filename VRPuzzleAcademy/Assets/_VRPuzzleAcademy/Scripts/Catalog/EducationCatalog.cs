using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VRPuzzleAcademy.Quiz;

namespace VRPuzzleAcademy.Catalog
{
    public enum UserRole { None, Teacher, Student }
    public enum ExamStatus { Draft, Published }

    [Serializable]
    public sealed class CatalogQuestion
    {
        public string id;
        public string prompt;
        public string[] answers = new string[4];
        public int correctIndex = -1;
        public string explanation;

        public QuizQuestion ToQuizQuestion() => new QuizQuestion
        {
            id = id,
            prompt = prompt,
            answers = answers == null ? null : (string[])answers.Clone(),
            correctIndex = correctIndex,
            explanation = explanation
        };
    }

    [Serializable]
    public sealed class ExamRecord
    {
        public string id;
        public string subjectId;
        public string title;
        public string description;
        public ExamStatus status;
        public string createdUtc;
        public string modifiedUtc;
        public List<CatalogQuestion> questions = new List<CatalogQuestion>();

        public QuizBank ToQuizBank(string subjectName) => new QuizBank
        {
            subject = subjectName,
            questions = questions.Select(question => question.ToQuizQuestion()).ToArray()
        };
    }

    [Serializable]
    public sealed class SubjectRecord
    {
        public string id;
        public string name;
        public string description;
        public List<ExamRecord> exams = new List<ExamRecord>();
    }

    [Serializable]
    public sealed class EducationCatalog
    {
        public const int CurrentSchemaVersion = 1;
        public int schemaVersion = CurrentSchemaVersion;
        public List<SubjectRecord> subjects = new List<SubjectRecord>();
    }

    public static class CatalogRules
    {
        public const int MinimumQuestions = 6;
        public const int MaximumQuestions = 12;

        public static bool TryValidate(EducationCatalog catalog, out string error)
        {
            error = null;
            if (catalog == null) error = "El catálogo es nulo.";
            else if (catalog.schemaVersion != EducationCatalog.CurrentSchemaVersion)
                error = $"Versión de catálogo no compatible: {catalog.schemaVersion}.";
            else if (catalog.subjects == null) error = "Falta la lista de asignaturas.";
            if (error != null) return false;

            var subjectIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var examIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var subject in catalog.subjects)
            {
                if (subject == null || string.IsNullOrWhiteSpace(subject.id) ||
                    string.IsNullOrWhiteSpace(subject.name))
                {
                    error = "Cada asignatura necesita ID y nombre.";
                    return false;
                }
                if (!subjectIds.Add(subject.id))
                {
                    error = $"ID de asignatura duplicado: {subject.id}.";
                    return false;
                }
                if (subject.exams == null)
                {
                    error = $"La asignatura {subject.name} no tiene lista de exámenes.";
                    return false;
                }
                foreach (var exam in subject.exams)
                {
                    if (!TryValidateExam(exam, subject.id, false, out error) || !examIds.Add(exam.id))
                    {
                        if (error == null) error = $"ID de examen duplicado: {exam.id}.";
                        return false;
                    }
                }
            }
            return true;
        }

        public static bool TryValidateExam(ExamRecord exam, string subjectId, bool requireComplete,
            out string error)
        {
            error = null;
            if (exam == null || string.IsNullOrWhiteSpace(exam.id)) error = "El examen necesita un ID estable.";
            else if (exam.subjectId != subjectId) error = "El examen no pertenece a la asignatura indicada.";
            else if (string.IsNullOrWhiteSpace(exam.title)) error = "El examen necesita un título.";
            else if (exam.questions == null) error = "El examen no tiene lista de preguntas.";
            else if (requireComplete && (exam.questions.Count < MinimumQuestions || exam.questions.Count > MaximumQuestions))
                error = $"El puzzle admite entre {MinimumQuestions} y {MaximumQuestions} preguntas.";
            if (error != null) return false;

            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < exam.questions.Count; i++)
            {
                var question = exam.questions[i];
                if (question == null || string.IsNullOrWhiteSpace(question.id)) error = $"Pregunta {i + 1}: falta ID.";
                else if (!ids.Add(question.id)) error = $"Pregunta {i + 1}: ID duplicado.";
                else if (requireComplete && string.IsNullOrWhiteSpace(question.prompt))
                    error = $"Pregunta {i + 1}: falta enunciado.";
                else if (question.answers == null || question.answers.Length != 4)
                    error = $"Pregunta {i + 1}: se requieren exactamente cuatro opciones.";
                else if (requireComplete && question.answers.Any(string.IsNullOrWhiteSpace))
                    error = $"Pregunta {i + 1}: se requieren cuatro opciones no vacías.";
                else if (question.correctIndex < -1 || question.correctIndex > 3 ||
                         (requireComplete && question.correctIndex < 0))
                    error = $"Pregunta {i + 1}: selecciona la respuesta correcta.";
                if (error != null) return false;
            }
            return true;
        }
    }

    public static class CatalogSeed
    {
        public static EducationCatalog FromQuizBanks(IEnumerable<QuizBank> banks)
        {
            var catalog = new EducationCatalog();
            var index = 0;
            foreach (var bank in banks)
            {
                var subjectId = $"initial-subject-{index}";
                catalog.subjects.Add(new SubjectRecord
                {
                    id = subjectId,
                    name = bank.subject,
                    description = "Contenido inicial incluido con VR Puzzle Academy.",
                    exams = new List<ExamRecord>
                    {
                        new ExamRecord
                        {
                            id = $"initial-exam-{index}", subjectId = subjectId,
                            title = $"Cuestionario de {bank.subject}", status = ExamStatus.Published,
                            createdUtc = DateTime.UtcNow.ToString("O"),
                            modifiedUtc = DateTime.UtcNow.ToString("O"),
                            questions = bank.questions.Select(question => new CatalogQuestion
                            {
                                id = question.id, prompt = question.prompt,
                                answers = (string[])question.answers.Clone(),
                                correctIndex = question.correctIndex, explanation = question.explanation
                            }).ToList()
                        }
                    }
                });
                index++;
            }
            return catalog;
        }
    }
}
