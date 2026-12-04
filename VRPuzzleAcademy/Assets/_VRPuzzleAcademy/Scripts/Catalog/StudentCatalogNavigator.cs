using System;
using System.Collections.Generic;
using System.Linq;

namespace VRPuzzleAcademy.Catalog
{
    /// <summary>Read-only student navigation over published catalog content.</summary>
    public sealed class StudentCatalogNavigator
    {
        private readonly CatalogRepository repository;

        public SubjectRecord SelectedSubject { get; private set; }
        public ExamRecord SelectedExam { get; private set; }
        public IReadOnlyList<SubjectRecord> Subjects => repository.PublishedSubjects();
        public IReadOnlyList<ExamRecord> Exams => SelectedSubject == null
            ? Array.Empty<ExamRecord>()
            : repository.PublishedExams(SelectedSubject.id);

        public StudentCatalogNavigator(CatalogRepository repository)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public bool SelectSubject(string subjectId)
        {
            var subject = Subjects.FirstOrDefault(item => item.id == subjectId);
            if (subject == null) return false;
            SelectedSubject = subject;
            SelectedExam = null;
            return true;
        }

        public bool SelectExam(string examId)
        {
            var exam = Exams.FirstOrDefault(item => item.id == examId);
            if (exam == null) return false;
            SelectedExam = exam;
            return true;
        }

        public void ReturnToSubjects()
        {
            SelectedExam = null;
        }

        public void Reset()
        {
            SelectedSubject = null;
            SelectedExam = null;
        }
    }
}
