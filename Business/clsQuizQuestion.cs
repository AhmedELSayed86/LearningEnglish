using System.Threading.Tasks;
using Domain.Models;
using DataAccess.Repositories;

namespace Business
{
    public class clsQuizQuestion
    {
        private readonly QuizQuestionRepository _repo = new QuizQuestionRepository();
        private QuizQuestion _question;

        public enum enMode { AddNew, Update }
        public enMode Mode { get; private set; }

        public int QuizQuestionID => _question.QuizQuestionID;
        public int QuizSessionID
        {
            get => _question.QuizSessionID;
            set => _question.QuizSessionID = value;
        }
        public int MeaningID
        {
            get => _question.MeaningID;
            set => _question.MeaningID = value;
        }
        public string QuestionText
        {
            get => _question.QuestionText;
            set => _question.QuestionText = value;
        }
        public string UserAnswer
        {
            get => _question.UserAnswer;
            set => _question.UserAnswer = value;
        }
        public bool IsCorrect
        {
            get => _question.IsCorrect;
            set => _question.IsCorrect = value;
        }
        public int TimeTakenSeconds
        {
            get => _question.TimeTakenSeconds;
            set => _question.TimeTakenSeconds = value;
        }
        public string WrongLettersHint
        {
            get => _question.WrongLettersHint;
            set => _question.WrongLettersHint = value;
        }
        public string Notes
        {
            get => _question.Notes;
            set => _question.Notes = value;
        }

        public clsQuizQuestion()
        {
            _question = new QuizQuestion { QuizQuestionID = -1 };
            Mode = enMode.AddNew;
        }

        private clsQuizQuestion(QuizQuestion question)
        {
            _question = question;
            Mode = enMode.Update;
        }

        public async Task<bool> SaveAsync()
        {
            int newId = await _repo.SaveAsync(_question);
            if(newId > 0 && Mode == enMode.AddNew)
            {
                _question.QuizQuestionID = newId;
                Mode = enMode.Update;
                return true;
            }
            return newId > 0;
        }

        public QuizQuestion GetDomainModel() => _question;
    }
}
