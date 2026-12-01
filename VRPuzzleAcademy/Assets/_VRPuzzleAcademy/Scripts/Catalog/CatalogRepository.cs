using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace VRPuzzleAcademy.Catalog
{
    public interface IRoleAuthorization
    {
        UserRole Role { get; }
        bool CanManageCatalog { get; }
    }

    public sealed class LocalRoleAuthorization : IRoleAuthorization
    {
        public UserRole Role { get; private set; }
        public bool CanManageCatalog => Role == UserRole.Teacher;
        public void Select(UserRole role) => Role = role;
    }

    public sealed class CatalogRepository
    {
        private readonly IRoleAuthorization authorization;
        public EducationCatalog Catalog { get; }

        public CatalogRepository(EducationCatalog catalog, IRoleAuthorization authorization)
        {
            Catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            this.authorization = authorization ?? throw new ArgumentNullException(nameof(authorization));
        }

        public SubjectRecord CreateSubject(string name, string description, out string error)
        {
            error = RequireTeacher();
            if (error == null && string.IsNullOrWhiteSpace(name)) error = "El nombre de asignatura es obligatorio.";
            if (error != null) return null;
            var subject = new SubjectRecord
            {
                id = NewId(), name = name.Trim(), description = description?.Trim(),
                exams = new List<ExamRecord>()
            };
            Catalog.subjects.Add(subject);
            return subject;
        }

        public bool RenameSubject(string subjectId, string name, out string error)
        {
            error = RequireTeacher();
            var subject = FindSubject(subjectId);
            if (error == null && subject == null) error = "Asignatura no encontrada.";
            if (error == null && string.IsNullOrWhiteSpace(name)) error = "El nombre no puede estar vacío.";
            if (error != null) return false;
            subject.name = name.Trim();
            return true;
        }

        public ExamRecord CreateExam(string subjectId, string title, string description, out string error)
        {
            error = RequireTeacher();
            var subject = FindSubject(subjectId);
            if (error == null && subject == null) error = "Asignatura no encontrada.";
            if (error == null && string.IsNullOrWhiteSpace(title)) error = "El título es obligatorio.";
            if (error != null) return null;
            var now = DateTime.UtcNow.ToString("O");
            var exam = new ExamRecord
            {
                id = NewId(), subjectId = subjectId, title = title.Trim(),
                description = description?.Trim(), status = ExamStatus.Draft,
                createdUtc = now, modifiedUtc = now, questions = new List<CatalogQuestion>()
            };
            subject.exams.Add(exam);
            return exam;
        }

        public bool SaveExam(ExamRecord edited, out string error)
        {
            error = RequireTeacher();
            var subject = FindSubject(edited?.subjectId);
            var index = subject?.exams.FindIndex(exam => exam.id == edited.id) ?? -1;
            if (error == null && index < 0) error = "Examen no encontrado.";
            if (error == null && !CatalogRules.TryValidateExam(edited, subject.id, false, out error)) { }
            if (error != null) return false;
            edited.modifiedUtc = DateTime.UtcNow.ToString("O");
            subject.exams[index] = edited;
            return true;
        }

        public ExamRecord ImportExam(string subjectId, ExamRecord imported, bool saveAsCopy,
            out string error)
        {
            error = RequireTeacher();
            var subject = FindSubject(subjectId);
            if (error == null && subject == null) error = "Asignatura no encontrada.";
            if (error == null && imported == null) error = "El examen importado es nulo.";
            var conflict = imported != null && Catalog.subjects.SelectMany(item => item.exams)
                .Any(exam => string.Equals(exam.id, imported.id, StringComparison.OrdinalIgnoreCase));
            if (error == null && conflict && !saveAsCopy)
                error = "Ya existe un examen con el mismo ID. Confirma Guardar como copia para conservar ambos.";
            if (error != null) return null;

            var copy = JsonUtility.FromJson<ExamRecord>(JsonUtility.ToJson(imported));
            if (conflict || string.IsNullOrWhiteSpace(copy.id)) copy.id = NewId();
            copy.subjectId = subject.id;
            copy.status = ExamStatus.Draft;
            var now = DateTime.UtcNow.ToString("O");
            copy.createdUtc = now;
            copy.modifiedUtc = now;
            if (!CatalogRules.TryValidateExam(copy, subject.id, false, out error)) return null;
            subject.exams.Add(copy);
            return copy;
        }

        public bool SetPublished(string examId, bool published, out string error)
        {
            error = RequireTeacher();
            var exam = FindExam(examId, out var subject);
            if (error == null && exam == null) error = "Examen no encontrado.";
            if (error == null && published && !CatalogRules.TryValidateExam(exam, subject.id, true, out error)) { }
            if (error != null) return false;
            exam.status = published ? ExamStatus.Published : ExamStatus.Draft;
            exam.modifiedUtc = DateTime.UtcNow.ToString("O");
            return true;
        }

        public IReadOnlyList<SubjectRecord> PublishedSubjects() => Catalog.subjects
            .Where(subject => subject.exams.Any(exam => exam.status == ExamStatus.Published)).ToArray();

        public IReadOnlyList<ExamRecord> PublishedExams(string subjectId) =>
            FindSubject(subjectId)?.exams.Where(exam => exam.status == ExamStatus.Published).ToArray() ??
            Array.Empty<ExamRecord>();

        private string RequireTeacher() => authorization.CanManageCatalog ? null :
            "La operación requiere autorización de profesor.";
        private SubjectRecord FindSubject(string id) => Catalog.subjects.Find(subject => subject.id == id);
        private ExamRecord FindExam(string id, out SubjectRecord owner)
        {
            owner = Catalog.subjects.FirstOrDefault(subject => subject.exams.Any(exam => exam.id == id));
            return owner?.exams.FirstOrDefault(exam => exam.id == id);
        }
        private static string NewId() => Guid.NewGuid().ToString("N");
    }

    public static class CatalogPersistence
    {
        public const string FileName = "education-catalog-v1.json";
        public static string DefaultPath => Path.Combine(Application.persistentDataPath, FileName);

        public static bool TryLoadOrCreate(string path, EducationCatalog initialCatalog,
            out EducationCatalog catalog, out string error)
        {
            catalog = null;
            error = null;
            try
            {
                if (!File.Exists(path))
                {
                    catalog = Clone(initialCatalog);
                    return TrySave(path, catalog, out error);
                }
                catalog = JsonUtility.FromJson<EducationCatalog>(File.ReadAllText(path));
                return CatalogRules.TryValidate(catalog, out error);
            }
            catch (Exception exception)
            {
                error = $"No se pudo cargar el catálogo: {exception.Message}";
                catalog = null;
                return false;
            }
        }

        public static bool TrySave(string path, EducationCatalog catalog, out string error)
        {
            error = null;
            if (!CatalogRules.TryValidate(catalog, out error)) return false;
            try
            {
                var directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
                var temporary = path + ".tmp";
                File.WriteAllText(temporary, JsonUtility.ToJson(catalog, true));
                if (File.Exists(path)) File.Copy(path, path + ".backup", true);
                File.Copy(temporary, path, true);
                File.Delete(temporary);
                return true;
            }
            catch (Exception exception)
            {
                error = $"No se pudo guardar el catálogo: {exception.Message}";
                return false;
            }
        }

        public static bool TryExport(string sourcePath, string destinationPath, out string error)
        {
            error = null;
            try
            {
                if (!File.Exists(sourcePath)) throw new FileNotFoundException("No existe el catálogo guardado.");
                File.Copy(sourcePath, destinationPath, true);
                return true;
            }
            catch (Exception exception)
            {
                error = $"No se pudo exportar la copia: {exception.Message}";
                return false;
            }
        }

        private static EducationCatalog Clone(EducationCatalog source) =>
            JsonUtility.FromJson<EducationCatalog>(JsonUtility.ToJson(source));
    }
}
