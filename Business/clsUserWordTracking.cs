using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Models;
using DataAccess.Repositories;
using DataAccess.Helpers;  

namespace Business
{
    public class clsUserWordTracking
    {
        private readonly UserWordTrackingRepository _repo = new UserWordTrackingRepository();
        private UserWordTracking _tracking;

        public enum enMode { AddNew, Update }
        public enMode Mode { get; private set; }

        public int TrackingID => _tracking.TrackingID;
        public int UserID
        {
            get => _tracking.UserID;
            set => _tracking.UserID = value;
        }
        public int MeaningID
        {
            get => _tracking.MeaningID;
            set => _tracking.MeaningID = value;
        }
        public int StreakCorrect
        {
            get => _tracking.StreakCorrect;
            set => _tracking.StreakCorrect = value;
        }
        public int TotalCorrect
        {
            get => _tracking.TotalCorrect;
            set => _tracking.TotalCorrect = value;
        }
        public int TotalWrong
        {
            get => _tracking.TotalWrong;
            set => _tracking.TotalWrong = value;
        }
        public DateTime LastReviewDate
        {
            get => _tracking.LastReviewDate;
            set => _tracking.LastReviewDate = value;
        }
        public DateTime NextReviewDate
        {
            get => _tracking.NextReviewDate;
            set => _tracking.NextReviewDate = value;
        }
        public double EaseFactor
        {
            get => _tracking.EaseFactor;
            set => _tracking.EaseFactor = value;
        }
        public bool IsMemorized
        {
            get => _tracking.IsMemorized;
            set => _tracking.IsMemorized = value;
        }
        public string Notes
        {
            get => _tracking.Notes;
            set => _tracking.Notes = value;
        }

        public clsUserWordTracking()
        {
            _tracking = new UserWordTracking
            {
                TrackingID = -1,
                UserID = 0,
                MeaningID = 0,
                StreakCorrect = 0,
                TotalCorrect = 0,
                TotalWrong = 0,
                LastReviewDate = DateTime.Now,
                NextReviewDate = DateTime.Now,
                EaseFactor = 2.5,
                IsMemorized = false
            };
            Mode = enMode.AddNew;
        }

        private clsUserWordTracking(UserWordTracking tracking)
        {
            _tracking = tracking;
            Mode = enMode.Update;
        }

        public static async Task<clsUserWordTracking> FindByUserAndMeaningAsync(int userId, int meaningId)
        {
            var repo = new UserWordTrackingRepository();
            var tracking = await repo.GetByUserAndMeaningAsync(userId, meaningId);
            return tracking != null ? new clsUserWordTracking(tracking) : null;
        }

        /// <summary>
        /// تحديث التتبع بعد إجابة المستخدم (صحيحة أو خاطئة)
        /// </summary>
        public void UpdateAfterAnswer(bool isCorrect, int timeTakenSeconds = 0)
        {
            _tracking.LastReviewDate = DateTime.Now;
            if(isCorrect)
            {
                _tracking.StreakCorrect++;
                _tracking.TotalCorrect++;
                _tracking.NextReviewDate = SpacedRepetitionHelper.CalculateNextReview(
                    _tracking.LastReviewDate, _tracking.StreakCorrect, true);
                if(_tracking.StreakCorrect >= 5)
                    _tracking.IsMemorized = true;
            }
            else
            {
                _tracking.StreakCorrect = 0;
                _tracking.TotalWrong++;
                _tracking.NextReviewDate = DateTime.Today.AddDays(1);
                _tracking.IsMemorized = false;
            }
        }

        public async Task<bool> SaveAsync()
        {
            int newId = await _repo.SaveAsync(_tracking);
            if(newId > 0 && Mode == enMode.AddNew)
            {
                _tracking.TrackingID = newId;
                Mode = enMode.Update;
                return true;
            }
            return newId > 0;
        }

        public static async Task<List<clsUserWordTracking>> GetDueReviewsAsync(int userId, int limit = 20)
        {
            var repo = new UserWordTrackingRepository();
            var list = await repo.GetDueReviewsAsync(userId, limit);
            var result = new List<clsUserWordTracking>();
            foreach(var item in list)
                result.Add(new clsUserWordTracking(item));
            return result;
        }

        public static async Task<List<clsUserWordTracking>> GetDifficultWordsAsync(int userId, int minWrong = 3, int limit = 10)
        {
            var repo = new UserWordTrackingRepository();
            var list = await repo.GetDifficultWordsAsync(userId, minWrong, limit);
            var result = new List<clsUserWordTracking>();
            foreach(var item in list)
                result.Add(new clsUserWordTracking(item));
            return result;
        }

        public UserWordTracking GetDomainModel() => _tracking;
    }
}
