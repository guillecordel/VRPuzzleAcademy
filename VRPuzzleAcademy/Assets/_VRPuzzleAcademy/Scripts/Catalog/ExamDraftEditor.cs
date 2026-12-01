using System;
using System.Collections.Generic;

namespace VRPuzzleAcademy.Catalog
{
    public sealed class ExamDraftEditor
    {
        private readonly IRoleAuthorization authorization;

        public ExamDraftEditor(IRoleAuthorization authorization)
        {
            this.authorization = authorization ?? throw new ArgumentNullException(nameof(authorization));
        }

        public CatalogQuestion AddQuestion(ExamRecord exam, out string error)
        {
            error = RequireTeacher(exam);
            if (error != null) return null;
            var question = new CatalogQuestion
            {
                id = Guid.NewGuid().ToString("N"),
                prompt = string.Empty,
                answers = new[] { string.Empty, string.Empty, string.Empty, string.Empty },
                correctIndex = -1,
                explanation = string.Empty
            };
            exam.questions.Add(question);
            Touch(exam);
            return question;
        }

        public bool UpdateQuestion(ExamRecord exam, string questionId, string prompt,
            IReadOnlyList<string> answers, int correctIndex, string explanation, out string error)
        {
            error = RequireTeacher(exam);
            var question = Find(exam, questionId);
            if (error == null && question == null) error = "Pregunta no encontrada.";
            if (error == null && (answers == null || answers.Count != 4))
                error = "Se requieren exactamente cuatro opciones.";
            if (error == null && (correctIndex < -1 || correctIndex > 3))
                error = "El índice de respuesta correcta debe estar entre 0 y 3, o -1 en un borrador.";
            if (error != null) return false;

            question.prompt = prompt?.Trim() ?? string.Empty;
            question.answers = new[]
            {
                answers[0]?.Trim() ?? string.Empty, answers[1]?.Trim() ?? string.Empty,
                answers[2]?.Trim() ?? string.Empty, answers[3]?.Trim() ?? string.Empty
            };
            question.correctIndex = correctIndex;
            question.explanation = explanation?.Trim() ?? string.Empty;
            exam.status = ExamStatus.Draft;
            Touch(exam);
            return true;
        }

        public bool RemoveQuestion(ExamRecord exam, string questionId, bool confirmed, out string error)
        {
            error = RequireTeacher(exam);
            if (error == null && !confirmed) error = "Confirma la eliminación de la pregunta.";
            var question = Find(exam, questionId);
            if (error == null && question == null) error = "Pregunta no encontrada.";
            if (error != null) return false;
            exam.questions.Remove(question);
            exam.status = ExamStatus.Draft;
            Touch(exam);
            return true;
        }

        public bool MoveQuestion(ExamRecord exam, string questionId, int offset, out string error)
        {
            error = RequireTeacher(exam);
            var current = exam?.questions?.FindIndex(item => item.id == questionId) ?? -1;
            var destination = current + offset;
            if (error == null && current < 0) error = "Pregunta no encontrada.";
            if (error == null && offset != -1 && offset != 1) error = "El desplazamiento debe ser una posición.";
            if (error == null && (destination < 0 || destination >= exam.questions.Count))
                error = "La pregunta ya está en el límite del examen.";
            if (error != null) return false;
            var question = exam.questions[current];
            exam.questions.RemoveAt(current);
            exam.questions.Insert(destination, question);
            exam.status = ExamStatus.Draft;
            Touch(exam);
            return true;
        }

        private string RequireTeacher(ExamRecord exam)
        {
            if (!authorization.CanManageCatalog) return "La operación requiere autorización de profesor.";
            if (exam == null) return "El examen es nulo.";
            if (exam.questions == null) exam.questions = new List<CatalogQuestion>();
            return null;
        }

        private static CatalogQuestion Find(ExamRecord exam, string id) =>
            exam?.questions?.Find(question => question.id == id);

        private static void Touch(ExamRecord exam) => exam.modifiedUtc = DateTime.UtcNow.ToString("O");
    }
}
