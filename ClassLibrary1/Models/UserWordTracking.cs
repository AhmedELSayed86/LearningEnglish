using System;

namespace Domain.Models
{
    public class UserWordTracking
    {
        public int TrackingID { get; set; }

        /// <summary>
        /// معرف معنى الكلمة المنسية، والذي يشير إلى المعنى المرتبط بالكلمة المنسية. هذا الحقل يساعد في ربط الكلمة المنسية بمعناها الصحيح، مما يسهل عملية استرجاع المعلومات وتذكرها بشكل أفضل.
        /// </summary>
        public int MeaningID { get; set; }

        public int UserID { set; get; }
        
        public int StreakCorrect { get; set; }   // سلسلة النجاحات المتتالية
        public int TotalCorrect { get; set; }
        public int TotalSuccess { get; set; }
        public int TotalWrong { get; set; }
        public DateTime LastReviewDate { get; set; }
        public DateTime NextReviewDate { get; set; } // خوارزمية التكرار المتباعد

        /// <summary>
        /// تم الحفظ بعد 5 او 7 نجاحات متتالية
        /// </summary>
        public bool IsMemorized { get; set; }        // بعد 5 نجاحات متتالية مثلاً

        public double EaseFactor { get; set; } = 2.5;  // عامل السهولة (لخوارزميات متقدمة)

        public int TodayWriteCount { get; set; }
        public string LastWriteDate { get; set; }   // نصي لأن SQLite قد تخزن تاريخ
        public int IsReadyForTest { get; set; }
        /// <summary>
        /// ملاحظات حول الكلمة، يمكن استخدامها لتخزين معلومات إضافية تساعد المستخدم في تذكر الكلمة أو فهمها بشكل أفضل.
        /// </summary>
        public string Notes { get; set; }
    }
}
