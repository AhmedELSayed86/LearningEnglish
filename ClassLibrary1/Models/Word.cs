namespace Domain.Models
{
    public class Word
    {
        public int WordID { get; set; }

        /// <summary>
        /// الكلمة نفسها، وهي العنصر الأساسي في هذا الكيان، حيث يتم تخزين الكلمة التي يرغب المستخدم في تعلمها أو تذكرها.
        /// </summary>
        public string WordText { get; set; }

        /// <summary>
        /// معرف اللغة التي تنتمي إليها الكلمة، حيث يمكن أن يكون هذا معرفًا يشير إلى لغة معينة في قاعدة البيانات، مما يساعد في تنظيم الكلمات حسب اللغات المختلفة وتسهيل عملية البحث والتصنيف.
        /// </summary>
        public int LanguageID { get; set; }
      
        /// <summary>
        /// ملاحظات حول الكلمة، يمكن استخدامها لتخزين معلومات إضافية تساعد المستخدم في تذكر الكلمة أو فهمها بشكل أفضل.
        /// </summary>
        public string Notes { get; set; } 
    }
}
