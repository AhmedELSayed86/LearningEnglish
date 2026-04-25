namespace Domain.Models
{
    public class QuizQuestion
    {
        public int QuizQuestionID { get; set; }
        public int QuizSessionID { get; set; }
        public int MeaningID { get; set; }           // السؤال عن هذا المعنى

        // السؤال الذي عرض على المستخدم (نص ديناميكي)
        public string QuestionText { get; set; }     // "معنى 'run'؟" أو "اكمل: _un"

        public string UserAnswer { get; set; }       // ما أدخله المستخدم
        public bool IsCorrect { get; set; }
        public int TimeTakenSeconds { get; set; }    // المؤقت لكل كلمة

        public string WrongLettersHint { get; set; } // للاختبارات: الحروف الناقصة التي أخطأ فيها

        /// <summary>
        /// ملاحظات.
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }
}
