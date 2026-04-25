namespace Domain.Models
{
    public class QuizResult
    {
        public int QuizResultID { get; set; }

        public int QuizID { get; set; }

        public int UserID { set; get; }

        /// <summary>
        /// ملاحظات.
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }
}
