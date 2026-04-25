namespace Domain.Models
{
    public class Language
    {
        public int LanguageID { get; set; }
        /// <summary>
        /// اسم اللغة، وهو الحقل الأساسي في هذا الكيان، حيث يتم تخزين اسم اللغة التي ينتمي إليها المعنى أو المستخدم. هذا الحقل يساعد في تنظيم الكلمات والمعاني حسب اللغة، مما يسهل عملية استرجاع المعلومات وتذكرها بشكل أفضل. على سبيل المثال، يمكن أن يكون هناك لغات مختلفة مثل العربية، الإنجليزية، الفرنسية، وهكذا، وكل لغة يمكن أن تحتوي على كلمات ومعاني مناسبة لها.
        /// </summary>
        public string LanguageName { get; set; }
        /// <summary>
        /// وصف إضافي للغة، يمكن استخدامه لتوفير معلومات تفصيلية حول اللغة، مثل الفئة العمرية المناسبة لها، المواد الدراسية التي يتم تدريسها في هذه اللغة، أو أي تفاصيل أخرى تساعد المستخدم في فهم اللغة بشكل أفضل. هذا الحقل يمكن أن يكون مفيدًا في توضيح الفروق بين اللغات المختلفة وتوجيه المستخدم لاختيار اللغة المناسبة له بناءً على احتياجاته وأهدافه التعليمية.
        /// </summary>
        public string LanguageDescription { get; set; }

        /// <summary>
        /// ملاحظات حول اللغة، يمكن استخدامها لتخزين معلومات إضافية تساعد في تذكر اللغة أو فهمها بشكل أفضل.
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }

    public class LanguageItem
    {
        public string NameAr { get; set; }   // الاسم بالعربي للعرض
        public string LangCode { get; set; } // كود اللغة للتعامل معه في قاعدة البيانات

        public LanguageItem(string nameAr, string langCode)
        {
            NameAr = nameAr;
            LangCode = langCode;
        }

        // لكي يظهر الاسم العربي في الكومبو بوكس
        public override string ToString() => NameAr;
    }

}
