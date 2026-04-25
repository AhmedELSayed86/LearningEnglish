// Business/clsQuizSession.cs
using System;
using System.Threading.Tasks;
using Domain.Models;
using DataAccess.Repositories;

namespace Business
{
    public class clsQuizSession
    {
        private readonly QuizSessionRepository _repo = new QuizSessionRepository();
        private QuizSession _session;

        public enum enMode { AddNew, Update }
        public enMode Mode { get; private set; }

        public int QuizSessionID => _session.QuizSessionID;
        public int UserID
        {
            get => _session.UserID;
            set => _session.UserID = value;
        }
        public int QuizTypeID
        {
            get => _session.QuizTypeID;
            set => _session.QuizTypeID = value;
        }
        public DateTime StartTime
        {
            get => _session.StartTime;
            set => _session.StartTime = value;
        }
        public DateTime? EndTime
        {
            get => _session.EndTime;
            set => _session.EndTime = value;
        }
        public int TotalQuestions
        {
            get => _session.TotalQuestions;
            set => _session.TotalQuestions = value;
        }
        public int CorrectAnswers
        {
            get => _session.CorrectAnswers;
            set => _session.CorrectAnswers = value;
        }
        public int ScorePercent
        {
            get => _session.ScorePercent;
            set => _session.ScorePercent = value;
        }
        public string Notes
        {
            get => _session.Notes;
            set => _session.Notes = value;
        }

        public clsQuizSession()
        {
            _session = new QuizSession { QuizSessionID = -1, StartTime = DateTime.Now };
            Mode = enMode.AddNew;
        }

        private clsQuizSession(QuizSession session)
        {
            _session = session;
            Mode = enMode.Update;
        }

        public static async Task<clsQuizSession> FindAsync(int sessionId)
        {
            var repo = new QuizSessionRepository();
            var session = await repo.GetByIdAsync(sessionId);
            return session != null ? new clsQuizSession(session) : null;
        }

        public async Task<bool> SaveAsync()
        {
            int newId = await _repo.SaveAsync(_session);
            if(newId > 0 && Mode == enMode.AddNew)
            {
                _session.QuizSessionID = newId;
                Mode = enMode.Update;
                return true;
            }
            return newId > 0;
        }

        public async Task<bool> EndSessionAsync(int totalQuestions, int correctAnswers)
        {
            _session.EndTime = DateTime.Now;
            _session.TotalQuestions = totalQuestions;
            _session.CorrectAnswers = correctAnswers;
            if(totalQuestions > 0)
                _session.ScorePercent = (int)((double)correctAnswers / totalQuestions * 100);
            return await SaveAsync();
        }

        public QuizSession GetDomainModel() => _session;
    }
}
