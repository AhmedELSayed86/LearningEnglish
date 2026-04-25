using System;
using static Domain.Models.Meaning;

namespace Domain.Models
{
    public class Meaning
    {       
        public enum enWordType
        {
            None = 0,
            /// <summary>
            /// اسم
            /// </summary>
            Noun = 1,          // اسم
            /// <summary>
            /// فعل
            /// </summary>
            Verb = 2,          // فعل
            /// <summary>
            /// صفة
            /// </summary>
            Adjective = 3,     // صفة
            /// <summary>
            /// ظرف
            /// </summary>
            Adverb = 4,        // ظرف
            /// <summary>
            /// ضمير
            /// </summary>
            Pronoun = 5,      // ضمير
            /// <summary>
            /// حرف جر
            /// </summary>
            Preposition = 6,  // حرف جر
            /// <summary>
            /// أداة ربط
            /// </summary>
            Conjunction = 7,  // أداة ربط
            /// <summary>
            /// صيغة تعجب
            /// </summary>
            Interjection = 8 // صيغة تعجب
        }

        public int MeaningID { get; set; }

        /// <summary>
        /// معرف الكلمة المرتبط بهذا المعنى، والذي يشير إلى الكلمة التي ينتمي إليها هذا المعنى. هذا الحقل يساعد في ربط المعنى بالكلمة الصحيحة، مما يسهل عملية استرجاع المعلومات وتذكرها بشكل أفضل.
        /// </summary>
        public int WordID { get; set; }
        /// <summary>
        /// المعنى باللغة العربية، وهو الحقل الأساسي في هذا الكيان، حيث يتم تخزين المعنى الذي يرغب المستخدم في تعلمه أو تذكره. هذا الحقل يساعد في توضيح معنى الكلمة وربطها بسياق معين، مما يسهل عملية استرجاع المعلومات وتذكرها بشكل أفضل.
        /// </summary>
        public string MeaningText { get; set; }   // مثلاً: "يركض"

        /// <summary>
        /// الجملة التي تحتوي على الكلمة، لتسهيل تذكرها وربطها بسياق معين
        /// </summary>
        public string ExampleSentence { get; set; } = string.Empty; // "He runs fast"
        /// <summary>
        /// ترجمة الجملة للغة الأم (مهم جداً للفهم)
        /// </summary>
        public string ExampleSentenceTranslation { get; set; } // "إنه يركض بسرعة"

        /// <summary>
        /// مستوى الصعوبة 
        /// </summary>
      //  public enDifficultyLevel DifficultyLevel { get; set; } = enDifficultyLevel.Easy;    // 1-5 (سهل إلى صعب)

        /// <summary>
        /// الصف الدراسي أو المستوى التعليمي الذي ينتمي إليه المعنى، مما يساعد في تنظيم الكلمات والمعاني حسب الفئة العمرية أو المستوى التعليمي المناسب لها.
        /// </summary> 
        public enGradeMask GradeLevelMask { get; set; } // مثلاً 5 تعني صف أول + ثالث : الصف الدراسي


        /// <summary>
        /// نوع الكلمة اهي اسم او فعل او صفة ..
        /// </summary>
        public enWordType WordTypeOfSpeech { get; set; } = enWordType.None;    // noun, verb, adjective...

        public int? EducationalCategoryID { get; set; }    // nullable حسب الجدول


        /// <summary>
        /// كلمة رئيسية أساسية
        /// </summary>
        public bool IsCoreWord { get; set; }      // كلمة رئيسية أساسية

        /// <summary>
        /// قواعد أو دور الكلمة في الجملة، هذا الحقل يساعد في توضيح كيفية استخدام الكلمة في سياق معين، مما يسهل عملية استرجاع المعلومات وتذكرها بشكل أفضل. على سبيل المثال، إذا كانت الكلمة تستخدم كفعل في الجملة، يمكن تخزين "فعل" هنا لتسهيل التنظيم والتصنيف.
        /// </summary>
        public string WordRole { get; set; }

        /// <summary>
        /// الوحدة الدراسية التي تنتمي إليها الكلمة، هذا الحقل يساعد في ربط الكلمة بوحدة دراسية معينة، مما يسهل عملية استرجاع المعلومات وتذكرها بشكل أفضل. على سبيل المثال، إذا كانت الكلمة جزءًا من وحدة دراسية تتعلق بالرياضة، يمكن تخزين عدد الكلمات في تلك الوحدة هنا لسهولة التنظيم والتصنيف.
        /// </summary> 
        public int? UnitID { get; set; } 
                
        /// <summary>
        /// رقم الدرس داخل الوحدة، هذا الحقل يساعد في تحديد موقع الكلمة داخل الوحدة الدراسية، مما يسهل عملية استرجاع المعلومات وتذكرها بشكل أفضل. على سبيل المثال، إذا كانت الوحدة تحتوي على عدة دروس، يمكن تخزين رقم الدرس الذي تنتمي إليه الكلمة هنا لتسهيل التنظيم والتصنيف.
        /// </summary>
        public int? LessonID { get; set; }
        // Key Vocabulary - الكلمات الأساسية

        // Extra Vocabulary - الكلمات الإضافية

        // Adjectives - الصفات

        // Conjugation of verbs - تصريف الأفعال

        // Important expressions and prepositions - التعبيرات وحروف الجر المهمة

        /// <summary>
        /// ملاحظات حول الكلمة، يمكن استخدامها لتخزين معلومات إضافية تساعد المستخدم في تذكر الكلمة أو فهمها بشكل أفضل.
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }

    public enum enDifficultyLevel
    {
        VeryEasy = 1,
        Easy = 2,
        Normal = 3,
        Hard = 4,
        VeryHard = 5,
        Mastery = 6   // تم تعديل Mastring إلى Mastery (إتقان/احتراف)
    }

    [Flags]
    public enum enGradeMask : long // استخدمنا long لأن عدد الخيارات قد يتجاوز 32 بت مستقبلاً
    {
        None = 0,

        // الابتدائي (6 صفوف)
        Primary1 = 1,        // 2^0
        Primary2 = 2,        // 2^1
        Primary3 = 4,        // 2^2
        Primary4 = 8,        // 2^3
        Primary5 = 16,       // 2^4
        Primary6 = 32,       // 2^5

        // الإعدادي (3 صفوف)
        Preparatory1 = 64,   // 2^6
        Preparatory2 = 128,  // 2^7
        Preparatory3 = 256,  // 2^8

        // الثانوي العام (3 صفوف)
        Secondary1 = 512,    // 2^9
        Secondary2 = 1024,   // 2^10
        Secondary3 = 2048,   // 2^11

        // أنواع خاصة (المدارس الفنية)
        Commercial1 = 4096,   // 2^12 (الثانوي التجاري)
        Commercial2 = 8192,   // 2^13 (الثانوي التجاري)
        Commercial3 = 16384,   // 2^14 (الثانوي التجاري)

        Industrial1 = 32768,  // 2^15 (الثانوي الصناعي)
        Industrial2 = 65536,  // 2^16 (الثانوي الصناعي)
        Industrial3 = 131072,  // 2^17 (الثانوي الصناعي)

        // أنواع خاصة (المستوى الرفيع والمدارس الفنية)
        HighLevel = 262144,   // 2^18 (لمدارس اللغات والنموذجي)

        // أمثلة لدمج المجموعات (Helper Groups)
        AllPrimary = Primary1 | Primary2 | Primary3 | Primary4 | Primary5 | Primary6,
        AllPreparatory = Preparatory1 | Preparatory2 | Preparatory3,
        AllGeneralSecondary = Secondary1 | Secondary2 | Secondary3
    }

    public class GradeItem
    {
        public string NameAr { get; set; } // الاسم بالعربي
        public enGradeMask Value { get; set; } // القيمة من الـ Enum

        public GradeItem(string name, enGradeMask value)
        {
            NameAr = name;
            Value = value;
        }
    }

    public class WordTypeItem
    {
        public string NameAr { get; set; }
        public enWordType Value { get; set; }

        public WordTypeItem(string nameAr, enWordType value)
        {
            NameAr = nameAr;
            Value = value;
        }
    } 
}
