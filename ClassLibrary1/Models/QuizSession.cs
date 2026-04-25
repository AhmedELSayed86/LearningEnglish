using System;

namespace Domain.Models
{
    public class QuizSession
    {
        public int QuizSessionID { get; set; }
        public int UserID { get; set; }
        public int QuizTypeID { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int ScorePercent { get; set; }   // 0-100
       
        /// <summary>
        /// ملاحظات.
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }
}
