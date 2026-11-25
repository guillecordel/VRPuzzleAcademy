using System;
using System.Collections.Generic;

namespace VRPuzzleAcademy.Quiz
{
    public enum AnswerResult { Incorrect, Correct, AlreadyResolved, Unavailable }

    public interface IPieceRewardSink
    {
        int Count { get; }
        bool TryAward(string questionId, int pieceNumber);
        void Reset();
    }

    public sealed class PieceRewardLedger : IPieceRewardSink
    {
        private readonly HashSet<string> rewardedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public event Action<int> PieceAwarded;
        public int Count => rewardedIds.Count;

        public bool TryAward(string questionId, int pieceNumber)
        {
            if (!rewardedIds.Add(questionId))
                return false;
            PieceAwarded?.Invoke(pieceNumber);
            return true;
        }

        public void Reset() => rewardedIds.Clear();
    }

    public sealed class QuizSession
    {
        public const int QuestionsPerGame = 6;
        private readonly QuizBank bank;
        private readonly IPieceRewardSink rewards;
        private bool questionResolved;

        public QuizSession(QuizBank bank, IPieceRewardSink rewards)
        {
            if (bank == null || bank.questions == null || bank.questions.Length < QuestionsPerGame)
                throw new ArgumentException("Se necesitan seis preguntas válidas.", nameof(bank));
            this.bank = bank;
            this.rewards = rewards ?? throw new ArgumentNullException(nameof(rewards));
            Reset();
        }

        public int CurrentIndex { get; private set; }
        public int PieceCount => rewards.Count;
        public int QuestionCount => bank.questions.Length;
        public bool IsComplete => CurrentIndex == QuestionCount - 1 && questionResolved;
        public bool CanAdvance => questionResolved && !IsComplete;
        public QuizQuestion CurrentQuestion => bank.questions[CurrentIndex];
        public string Subject => bank.subject;

        public AnswerResult Submit(int answerIndex)
        {
            if (answerIndex < 0 || answerIndex > 3 || IsComplete)
                return AnswerResult.Unavailable;
            if (questionResolved)
                return AnswerResult.AlreadyResolved;
            if (answerIndex != CurrentQuestion.correctIndex)
                return AnswerResult.Incorrect;

            questionResolved = true;
            rewards.TryAward(CurrentQuestion.id, CurrentIndex + 1);
            return AnswerResult.Correct;
        }

        public bool Advance()
        {
            if (!CanAdvance)
                return false;
            CurrentIndex++;
            questionResolved = false;
            return true;
        }

        public void Reset()
        {
            CurrentIndex = 0;
            questionResolved = false;
            rewards.Reset();
        }
    }
}
