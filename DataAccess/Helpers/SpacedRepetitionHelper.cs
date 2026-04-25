using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Helpers
{
    public static class SpacedRepetitionHelper
    {
        private static readonly double[] Intervals = { 1, 2, 4, 7, 15, 30, 60, 120, 180, 365 };

        public static DateTime CalculateNextReview(DateTime lastReview, int streakCorrect, bool isCorrect)
        {
            if(!isCorrect)
                return DateTime.Today.AddDays(1);

            int index = Math.Min(streakCorrect, Intervals.Length - 1);
            return lastReview.AddDays(Intervals[index]);
        }
    }
}
