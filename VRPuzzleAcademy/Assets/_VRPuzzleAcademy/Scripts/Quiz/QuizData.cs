using System;
using System.Collections.Generic;
using UnityEngine;

namespace VRPuzzleAcademy.Quiz
{
    [Serializable]
    public sealed class QuizQuestion
    {
        public string id;
        public string prompt;
        public string[] answers;
        public int correctIndex;
        public string explanation;
    }

    [Serializable]
    public sealed class QuizBank
    {
        public string subject;
        public QuizQuestion[] questions;
    }

    public static class QuizBankLoader
    {
        public static bool TryParse(string json, out QuizBank bank, out string error)
        {
            bank = null;
            error = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                error = "El archivo JSON está vacío.";
                return false;
            }

            try
            {
                bank = JsonUtility.FromJson<QuizBank>(json);
            }
            catch (Exception exception)
            {
                error = $"JSON ilegible: {exception.Message}";
                return false;
            }

            if (bank == null || string.IsNullOrWhiteSpace(bank.subject))
                error = "Falta el nombre de la asignatura (subject).";
            else if (bank.questions == null || bank.questions.Length < 6)
                error = "El cuestionario debe contener al menos seis preguntas.";
            else
            {
                var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (var i = 0; i < bank.questions.Length; i++)
                {
                    var question = bank.questions[i];
                    var number = i + 1;
                    if (question == null || string.IsNullOrWhiteSpace(question.id))
                        error = $"Pregunta {number}: falta un identificador (id).";
                    else if (!ids.Add(question.id.Trim()))
                        error = $"Pregunta {number}: identificador duplicado '{question.id}'.";
                    else if (string.IsNullOrWhiteSpace(question.prompt))
                        error = $"Pregunta {number}: el enunciado (prompt) está vacío.";
                    else if (question.answers == null || question.answers.Length != 4)
                        error = $"Pregunta {number}: se requieren exactamente cuatro respuestas.";
                    else if (Array.Exists(question.answers, string.IsNullOrWhiteSpace))
                        error = $"Pregunta {number}: hay una respuesta vacía.";
                    else if (question.correctIndex < 0 || question.correctIndex > 3)
                        error = $"Pregunta {number}: correctIndex debe estar entre 0 y 3.";

                    if (error != null)
                        break;
                }
            }

            if (error == null)
                return true;
            bank = null;
            return false;
        }
    }
}
