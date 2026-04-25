-- ===================================================================
-- سكربت قاعدة البيانات النهائي DatabaseSchema.sql - التصميم المتفق عليه (مرن وقوي)
-- يدعم: أي لغة، اختبارات متعددة، تتبع الأخطاء، نظام التكرار المتباعد (SRS)
-- تمت إضافة الفهارس اللازمة، والبيانات التجريبية
-- ===================================================================

-- تفعيل المفاتيح الخارجية ووضع WAL لتحسين الأداء
PRAGMA foreign_keys = ON;
PRAGMA journal_mode = WAL;

--BEGIN TRANSACTION;
-- ===================================================================
-- 1. جدول اللغات (لتوسيع البرنامج لأي لغة مستقبلاً)
-- ===================================================================
CREATE TABLE IF NOT EXISTS Language (
    LanguageID INTEGER PRIMARY KEY AUTOINCREMENT,
    LanguageName TEXT NOT NULL UNIQUE,   -- 'English', 'French', 'Spanish'
    LanguageDescription TEXT,
    Notes TEXT
);

-- فهرس للبحث السريع باسم اللغة
CREATE INDEX IF NOT EXISTS idx_language_name ON Language(LanguageName);

-- ===================================================================
-- 2. جدول الصفوف / المستويات الدراسية 
-- ===================================================================
CREATE TABLE IF NOT EXISTS GradeLevel (
    GradeLevelID INTEGER PRIMARY KEY,
    GradeLevelName TEXT NOT NULL UNIQUE,   -- 'Grade 1', 'Grade 2', ...
    GradeLevelDescription TEXT,
    Notes TEXT
);

CREATE INDEX IF NOT EXISTS idx_gradelevel_name ON GradeLevel(GradeLevelName);

-- ===================================================================
-- 2. جدول الفصل الدراسي 
-- ===================================================================
-- 1. الفصل الدراسي
CREATE TABLE IF NOT EXISTS Semester (
    SemesterID INTEGER PRIMARY KEY AUTOINCREMENT,
    SemesterName TEXT NOT NULL,   -- 'First Semester', 'Second Semester'
    GradeLevelMask INTEGER NOT NULL,  -- للربط بالصفوف (bitwise)
    Notes TEXT
);
CREATE INDEX IF NOT EXISTS idx_SemesterName ON Semester(SemesterName);

-- ===================================================================
-- 3. جدول المستخدمين (الأبناء)
-- ===================================================================
CREATE TABLE IF NOT EXISTS User (
    UserID INTEGER PRIMARY KEY AUTOINCREMENT,
    UserName TEXT NOT NULL UNIQUE,
    UserPassword TEXT NOT NULL ,
   -- UserSalt TEXT NOT NULL ,
    GradeLevelID INTEGER NOT NULL DEFAULT 1,   -- Bitwise mask (لا يدعم عدة صفوف)
    CreationDate TEXT NOT NULL DEFAULT (datetime('now')),
    Notes TEXT
);

-- فهارس للبحث السريع
CREATE INDEX IF NOT EXISTS idx_user_name ON User(UserName);
CREATE INDEX IF NOT EXISTS idx_user_grade_level ON User(GradeLevelID);

-- ===================================================================
-- 2. جدول الوحدة 
-- ===================================================================
-- 2. الوحدة
CREATE TABLE IF NOT EXISTS Unit (
    UnitID INTEGER PRIMARY KEY AUTOINCREMENT,
    UnitName TEXT NOT NULL,        -- 'Unit 1: Greetings'
   -- SemesterID INTEGER NOT NULL, -- تم نقل هذا الحقل إلى جدول Lesson لربط الدروس مباشرة بالفصول
    OrderIndex INTEGER DEFAULT 0,  -- ترتيب الوحدة داخل الفصل
    Notes TEXT
   -- FOREIGN KEY (SemesterID) REFERENCES Semester(SemesterID) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS idx_UnitName ON Unit(UnitName);

-- ===================================================================
-- 2. جدول الدرس  
-- ===================================================================
-- 3. الدرس
CREATE TABLE IF NOT EXISTS Lesson (
    LessonID INTEGER PRIMARY KEY AUTOINCREMENT,
    LessonName TEXT NOT NULL,      -- 'Lesson 1: Hello'
    UnitID INTEGER NOT NULL,
    OrderIndex INTEGER DEFAULT 0,  -- ترتيب الدرس داخل الوحدة
    Notes TEXT,
    FOREIGN KEY (UnitID) REFERENCES Unit(UnitID) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_LessonName ON Lesson(LessonName);

-- ===================================================================
-- 4. جدول الكلمات 
-- ===================================================================
CREATE TABLE IF NOT EXISTS Word (
    WordID INTEGER PRIMARY KEY AUTOINCREMENT,
    WordText TEXT NOT NULL,                -- الكلمة الأصلية (مثل 'run')
    LanguageID INTEGER NOT NULL,
    Notes TEXT,
    FOREIGN KEY (LanguageID) REFERENCES Language(LanguageID) ON DELETE CASCADE,
    UNIQUE(WordText, LanguageID)           -- نفس الكلمة بلغتين مختلفتين مسموح
);

CREATE INDEX IF NOT EXISTS idx_word_text ON Word(WordText);
CREATE INDEX IF NOT EXISTS idx_word_lang ON Word(LanguageID);

-- ===================================================================
-- 5. جدول المعاني  – محور التطبيق
-- ===================================================================
CREATE TABLE IF NOT EXISTS Meaning (
    MeaningID INTEGER PRIMARY KEY AUTOINCREMENT,
    WordID INTEGER NOT NULL,
    MeaningText TEXT NOT NULL,                 -- المعنى بالعربية (أو لغة المستخدم)
    ExampleSentence TEXT,                      -- جملة توضيحية باللغة المستهدفة
    ExampleSentenceTranslation TEXT,           -- ترجمة الجملة للعربية
    GradeLevelMask INTEGER NOT NULL DEFAULT 1, -- Bitwise mask للصفوف المسموح بها
    WordTypeOfSpeech TEXT,                         -- 'noun', 'verb', 'adjective', ...
    EducationalCategoryID INTEGER,
    IsCoreWord INTEGER DEFAULT 0,              -- 1 = كلمة رئيسية أساسية
    PartOfSpeech              TEXT,                      -- noun, verb, adjective, etc.
    WordRole                  TEXT    DEFAULT 'Core',    -- 'Core', 'Extra', 'Preposition'
    UnitID                    INTEGER,                   -- الوحدة (يمكن أن تكون NULL إذا لم ترتبط)
    LessonID                  INTEGER,                   -- الدرس (يمكن أن يكون NULL)
    Notes TEXT,
   FOREIGN KEY (WordID)      REFERENCES Word(WordID) ON DELETE CASCADE,
    FOREIGN KEY (UnitID)      REFERENCES Unit(UnitID) ON DELETE SET NULL,
    FOREIGN KEY (LessonID)    REFERENCES Lesson(LessonID) ON DELETE SET NULL
);

-- فهارس متعددة لتحسين أداء الاستعلامات
CREATE INDEX IF NOT EXISTS idx_meaning_word ON Meaning(WordID);
CREATE INDEX IF NOT EXISTS idx_meaning_grade_mask ON Meaning(GradeLevelMask);
CREATE INDEX IF NOT EXISTS idx_meaning_WordTypeOfSpeech ON Meaning(WordTypeOfSpeech);
CREATE INDEX IF NOT EXISTS idx_meaning_core ON Meaning(IsCoreWord);

-- ===================================================================
-- 6.  ربط المعنى بالدروس  
-- ===================================================================
-- 4. ربط المعنى بالدروس Many-to-Many
CREATE TABLE IF NOT EXISTS MeaningLesson (
    MeaningID INTEGER NOT NULL,
    LessonID INTEGER NOT NULL,
    PRIMARY KEY (MeaningID, LessonID),
    FOREIGN KEY (MeaningID) REFERENCES Meaning(MeaningID) ON DELETE CASCADE,
    FOREIGN KEY (LessonID) REFERENCES Lesson(LessonID) ON DELETE CASCADE
);

-- ===================================================================
-- 6.   الفئات التعليمية (قائمة ثابتة)   
-- ===================================================================
-- 5. الفئات التعليمية (قائمة ثابتة)
CREATE TABLE IF NOT EXISTS EducationalCategory (
    CategoryID INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryName TEXT NOT NULL UNIQUE   -- 'Key Vocabulary', 'Extra Vocabulary', 'Adjectives', 'Conjugation'
);
CREATE INDEX IF NOT EXISTS idx_CategoryName ON EducationalCategory(CategoryName);

-- ===================================================================
-- 6.  ربط المعنى بالدروس  
-- ===================================================================
-- ===================================================================
-- 6. جدول الوسائط المتعددة (صور – صوت – فيديو)
-- ===================================================================
CREATE TABLE IF NOT EXISTS Media (
    MediaID INTEGER PRIMARY KEY AUTOINCREMENT,
    MeaningID INTEGER NOT NULL,
    MediaType TEXT NOT NULL,               -- 'Image', 'Audio', 'Video'
    FilePath TEXT NOT NULL,
    DisplayOrder INTEGER DEFAULT 0,
    Notes TEXT,
    FOREIGN KEY (MeaningID) REFERENCES Meaning(MeaningID) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_media_meaning ON Media(MeaningID);
CREATE INDEX IF NOT EXISTS idx_media_type ON Media(MediaType);

-- ===================================================================
-- 7. جدول أنواع الاختبارات 
-- ===================================================================
CREATE TABLE IF NOT EXISTS QuizType (
    QuizTypeID INTEGER PRIMARY KEY AUTOINCREMENT,
    QuizTypeName TEXT NOT NULL UNIQUE,     -- 'Standard', 'FillBlank', 'TrueFalse'
    QuizTypeNature TEXT,                   -- 'Writing', 'Completion', 'Selection'
    Notes TEXT
);

-- ===================================================================
-- 8. جدول جلسات الاختبار 
-- ===================================================================
CREATE TABLE IF NOT EXISTS QuizSession (
    QuizSessionID INTEGER PRIMARY KEY AUTOINCREMENT,
    UserID INTEGER NOT NULL,
    QuizTypeID INTEGER NOT NULL,
    StartTime TEXT NOT NULL DEFAULT (datetime('now')),
    EndTime TEXT,
    TotalQuestions INTEGER DEFAULT 0,
    CorrectAnswers INTEGER DEFAULT 0,
    ScorePercent INTEGER DEFAULT 0,
    Notes TEXT,
    FOREIGN KEY (UserID) REFERENCES User(UserID) ON DELETE CASCADE,
    FOREIGN KEY (QuizTypeID) REFERENCES QuizType(QuizTypeID)
);

CREATE INDEX IF NOT EXISTS idx_quizsession_user ON QuizSession(UserID);
CREATE INDEX IF NOT EXISTS idx_quizsession_date ON QuizSession(StartTime);

-- ===================================================================
-- 9. جدول أسئلة الاختبار – يسجل كل سؤال وجواب
-- ===================================================================
CREATE TABLE IF NOT EXISTS QuizQuestion (
    QuizQuestionID INTEGER PRIMARY KEY AUTOINCREMENT,
    QuizSessionID INTEGER NOT NULL,
    MeaningID INTEGER NOT NULL,
    QuestionText TEXT,                     -- نص السؤال كما عرض للمستخدم
    UserAnswer TEXT,
    IsCorrect INTEGER DEFAULT 0,           -- 1 = صحيح، 0 = خطأ
    TimeTakenSeconds INTEGER DEFAULT 0,    -- الوقت المستغرق بالثواني
    WrongLettersHint TEXT,                 -- الحروف التي أخطأ فيها (لاختبار إكمال الفراغات)
    Notes TEXT,
    FOREIGN KEY (QuizSessionID) REFERENCES QuizSession(QuizSessionID) ON DELETE CASCADE,
    FOREIGN KEY (MeaningID) REFERENCES Meaning(MeaningID)
);

CREATE INDEX IF NOT EXISTS idx_quizquestion_session ON QuizQuestion(QuizSessionID);
CREATE INDEX IF NOT EXISTS idx_quizquestion_meaning ON QuizQuestion(MeaningID);
CREATE INDEX IF NOT EXISTS idx_quizquestion_correct ON QuizQuestion(IsCorrect);

-- ===================================================================
-- 10. جدول تتبع تقدم المستخدم لكل كلمة  – قلب نظام 
-- ===================================================================
CREATE TABLE IF NOT EXISTS UserWordTracking (
    TrackingID INTEGER PRIMARY KEY AUTOINCREMENT,
    UserID INTEGER NOT NULL,
    MeaningID INTEGER NOT NULL,
    StreakCorrect INTEGER DEFAULT 0,       -- عدد النجاحات المتتالية
    TotalCorrect INTEGER DEFAULT 0,
    TotalWrong INTEGER DEFAULT 0,
    LastReviewDate TEXT NOT NULL DEFAULT (datetime('now')),
    NextReviewDate TEXT NOT NULL DEFAULT (datetime('now')),
    EaseFactor REAL DEFAULT 2.5,           -- عامل السهولة (لخوارزميات SM-2)
    IsMemorized INTEGER DEFAULT 0,         -- 1 = تم الحفظ (بعد 5 نجاحات متتالية مثلاً)
     -- الحقول الجديدة لدعم تمارين الكتابة الإجبارية
    TodayWriteCount INTEGER DEFAULT 0,
    LastWriteDate   TEXT,
    IsReadyForTest  INTEGER DEFAULT 0,   -- 1 = تمت كتابة الكلمة 10 مرات اليوم (أو إجمالاً حسب السياسة)
    Notes TEXT,
    FOREIGN KEY (UserID) REFERENCES User(UserID) ON DELETE CASCADE,
    FOREIGN KEY (MeaningID) REFERENCES Meaning(MeaningID) ON DELETE CASCADE,
    UNIQUE(UserID, MeaningID)              -- ضمان عدم تكرار التسجيل لنفس المستخدم والكلمة
);

-- فهارس ضرورية لاستعلامات المراجعة اليومية
CREATE INDEX IF NOT EXISTS idx_tracking_user ON UserWordTracking(UserID);
CREATE INDEX IF NOT EXISTS idx_tracking_nextreview ON UserWordTracking(NextReviewDate);
CREATE INDEX IF NOT EXISTS idx_tracking_memorized ON UserWordTracking(IsMemorized);
CREATE INDEX IF NOT EXISTS idx_tracking_user_next ON UserWordTracking(UserID, NextReviewDate);
 
 
-- ============================================================
-- 13. جدول الأخطاء الإملائية المسموحة (للتسامح في التصحيح)
-- ============================================================
CREATE TABLE IF NOT EXISTS AllowedSpellingMistakes (
    MistakeID       INTEGER PRIMARY KEY AUTOINCREMENT,
    MeaningID       INTEGER NOT NULL,
    WrongSpelling   TEXT    NOT NULL,   -- الإملاء الخاطئ الذي نقبله كصحيح
    CorrectSpelling TEXT    NOT NULL,   -- الإملاء الصحيح (للتطبيع)
    Notes           TEXT,
    FOREIGN KEY (MeaningID) REFERENCES Meaning(MeaningID) ON DELETE CASCADE,
    UNIQUE(MeaningID, WrongSpelling)
);

-- ============================================================
-- الفهارس الأساسية لتحسين الأداء
-- ============================================================
CREATE INDEX IF NOT EXISTS idx_word_text ON Word(WordText);
CREATE INDEX IF NOT EXISTS idx_word_lang ON Word(LanguageID);
CREATE INDEX IF NOT EXISTS idx_meaning_word ON Meaning(WordID);
CREATE INDEX IF NOT EXISTS idx_meaning_lesson ON Meaning(LessonID);
CREATE INDEX IF NOT EXISTS idx_meaning_unit ON Meaning(UnitID);
CREATE INDEX IF NOT EXISTS idx_meaning_grade ON Meaning(GradeLevelMask);
CREATE INDEX IF NOT EXISTS idx_tracking_user ON UserWordTracking(UserID);                
CREATE INDEX IF NOT EXISTS idx_tracking_review ON UserWordTracking(NextReviewDate);        
CREATE INDEX IF NOT EXISTS idx_tracking_ready ON UserWordTracking(IsReadyForTest);        
CREATE INDEX IF NOT EXISTS idx_spelling_meaning ON AllowedSpellingMistakes(MeaningID);

-- ============================================================
-- نهاية السكربت
 -- ===================================================================
-- 11. البيانات التجريبية  - النسخة المصححة والمترابطة
-- ===================================================================  
-- ===================================================================
-- 11. البيانات التجريبية  - شاملة لكل الجداول
-- ===================================================================

-- 1. إضافة اللغات (Language)
INSERT OR IGNORE INTO Language (LanguageName, LanguageDescription, Notes) VALUES
('English', 'اللغة الإنجليزية', 'اللغة الأساسية المستهدفة'),
('French', 'اللغة الفرنسية', 'لغة ثانية مستقبلية'),
('Spanish', 'اللغة الإسبانية', 'لغة ثانية مستقبلية'),
('German', 'اللغة الألمانية', 'لغة ثانية مستقبلية'),
('Chinese', 'اللغة الصينية', 'لغة ثانية مستقبلية');

-- 2. إضافة الصفوف الدراسية (GradeLevel)
INSERT OR IGNORE INTO GradeLevel (GradeLevelID, GradeLevelName, GradeLevelDescription) VALUES
(1 ,'Primary1', 'الصف الأول الابتدائي'),
(2 ,'Primary2', 'الصف الثاني الابتدائي'),
(4 ,'Primary3', 'الصف الثالث الابتدائي'),
(8 ,'Primary4', 'الصف الرابع الابتدائي'),
(16 ,'Primary5', 'الصف الخامس الابتدائي'),
(32 ,'Primary6', 'الصف السادس الابتدائي'),

(64 ,'Preparatory1', 'الصف الاول الإعدادي'),
(128 ,'Preparatory2', 'الصف الثاني الإعدادي'),
(256 ,'Preparatory3', 'الصف الثالث الإعدادي'),

(512 ,'Secondary1', 'الصف الاول الثانوي'),
(1024 ,'Secondary2', 'الصف الثاني الثانوي'),
(2048 ,'Secondary3', 'الصف الثالث الثانوي'),

(4096 ,'Commercial1', 'الصف الاول الثانوي التجاري'),
(8192 ,'Commercial2', 'الصف الثاني الثانوي التجاري'),
(16384 ,'Commercial3', 'الصف الثالث الثانوي التجاري'),

(32768 ,'Industrial1', 'الصف الأول الثانوي الصناعي'),
(65536 ,'Industrial2', 'الصف الثاني الثانوي الصناعي'),
(131072 ,'Industrial3', 'الصف الثالث الثانوي الصناعي'),

(262144 ,'HighLevel', 'المستوى الرفيع لمدارس اللغات والنموذجي');

-- 3. إضافة الفصول الدراسية (Semester)
INSERT OR IGNORE INTO Semester (SemesterName, GradeLevelMask, Notes) VALUES
('First Semester', 1, 'الفصل الدراسي الأول - الصف الأول الابتدائي'),
('Second Semester', 1, 'الفصل الدراسي الثاني - الصف الأول الابتدائي'),
('First Semester', 2, 'الفصل الدراسي الأول - الصف الثاني الابتدائي'),
('Second Semester', 2, 'الفصل الدراسي الثاني - الصف الثاني الابتدائي'),
('First Semester', 4, 'الفصل الدراسي الأول - الصف الثالث الابتدائي'),
('Second Semester', 4, 'الفصل الدراسي الثاني - الصف الثالث الابتدائي');

-- 4. إضافة الوحدات (Unit)
INSERT OR IGNORE INTO Unit (UnitName, OrderIndex, Notes) VALUES
('Unit 1: Greetings', 1, 'التحيات والتعارف'),
('Unit 2: Family', 2, 'أفراد العائلة'),
('Unit 3: School', 3, 'المدرسة'),
('Unit 4: Colors', 4, 'الألوان'),
('Unit 5: Animals', 5, 'الحيوانات');

-- 5. إضافة الدروس (Lesson)
-- نربط كل درس بوحدة مناسبة
INSERT OR IGNORE INTO Lesson (LessonName, UnitID, OrderIndex, Notes) VALUES
('Lesson 1: Hello', 1, 1, 'كيفية الترحيب'),
('Lesson 2: Goodbye', 1, 2, 'كيفية الوداع'),
('Lesson 1: Mother and Father', 2, 1, 'الأب والأم'),
('Lesson 2: Brothers and Sisters', 2, 2, 'الإخوة والأخوات'),
('Lesson 1: Classroom Objects', 3, 1, 'أدوات المدرسة'),
('Lesson 1: Red and Blue', 4, 1, 'الأحمر والأزرق'),
('Lesson 2: Yellow and Green', 4, 2, 'الأصفر والأخضر'),
('Lesson 1: Cat and Dog', 5, 1, 'القط والكلب');

-- 6. إضافة المستخدمين (User)
-- ملاحظة: كلمات المرور مشفرة بشكل بسيط (للتجربة فقط، استخدم SHA256 في الإنتاج)
INSERT OR IGNORE INTO User (UserName, UserPassword, GradeLevelID, CreationDate, Notes) VALUES
('Ahmed', '12345678', 1, datetime('now'), 'الابن الأكبر - الصف الأول الابتدائي'),
('Sara', '12345678', 2, datetime('now'), 'الابنة - الصف الثاني الابتدائي'),
('Youssef', '12345678', 4, datetime('now'), 'الابن الأصغر - الصف الثالث الابتدائي');

-- 7. إضافة الكلمات (Word)
INSERT OR IGNORE INTO Word (WordText, LanguageID, Notes) VALUES
('run', 1, 'فعل حركة'),
('walk', 1, 'فعل حركة'),
('book', 1, 'اسم'),
('pen', 1, 'اسم'),
('light', 1, 'اسم / صفة'),
('heavy', 1, 'صفة'),
('happy', 1, 'صفة'),
('sad', 1, 'صفة'),
('cat', 1, 'حيوان أليف'),
('dog', 1, 'حيوان أليف'),
('red', 1, 'لون'),
('blue', 1, 'لون');

-- 8. إضافة الفئات التعليمية (EducationalCategory)
INSERT OR IGNORE INTO EducationalCategory (CategoryName) VALUES
('Key Vocabulary'),      -- كلمات أساسية
('Extra Vocabulary'),    -- كلمات إضافية
('Adjectives'),          -- صفات
('Conjugation');         -- تصريف أفعال

-- 9. إضافة المعاني (Meaning)
-- نربط كل كلمة بمعانيها مع تحديد الوحدة والدرس والتصنيفات
INSERT OR IGNORE INTO Meaning (
    WordID, MeaningText, ExampleSentence, ExampleSentenceTranslation,
    GradeLevelMask, WordTypeOfSpeech, EducationalCategoryID, IsCoreWord,
    PartOfSpeech, WordRole, UnitID, LessonID, Notes
) VALUES
-- run (WordID = 1)
(1, 'يجري', 'He can run fast.', 'يستطيع الجري بسرعة.', 1, 'verb', 1, 1, 'verb', 'Core', 1, 1, 'فعل حركة أساسي'),
(1, 'يدير (مشروعاً)', 'She runs a company.', 'هي تدير شركة.', 8, 'verb', 4, 0, 'verb', 'Extra', NULL, NULL, 'معنى مجازي للمستويات المتقدمة'),
-- walk (WordID = 2)
(2, 'يمشي', 'I walk to school.', 'أمشي إلى المدرسة.', 1, 'verb', 1, 1, 'verb', 'Core', 1, 1, 'فعل حركة'),
-- book (WordID = 3)
(3, 'كتاب', 'Open the book.', 'افتح الكتاب.', 1, 'noun', 1, 1, 'noun', 'Core', 3, 5, 'كتاب مدرسي'),
(3, 'يحجز (تذكرة)', 'I will book a ticket.', 'سأحجز تذكرة.', 8, 'verb', 4, 0, 'verb', 'Extra', NULL, NULL, 'معنى آخر لكلمة book'),
-- pen (WordID = 4)
(4, 'قلم', 'This is a pen.', 'هذا قلم.', 1, 'noun', 1, 1, 'noun', 'Core', 3, 5, 'أداة كتابة'),
-- light (WordID = 5)
(5, 'نور', 'Turn on the light.', 'شغل النور.', 1, 'noun', 1, 1, 'noun', 'Core', 1, 1, 'الإضاءة'),
(5, 'خفيف (وزناً)', 'This bag is light.', 'هذه الحقيبة خفيفة.', 2, 'adjective', 3, 1, 'adjective', 'Core', NULL, NULL, 'صفة'),
-- heavy (WordID = 6)
(6, 'ثقيل', 'This box is heavy.', 'هذا الصندوق ثقيل.', 2, 'adjective', 3, 1, 'adjective', 'Core', NULL, NULL, 'صفة مضادة لـ light'),
-- happy (WordID = 7)
(7, 'سعيد', 'She is happy.', 'هي سعيدة.', 1, 'adjective', 3, 1, 'adjective', 'Core', 2, 3, 'مشاعر إيجابية'),
-- sad (WordID = 8)
(8, 'حزين', 'He feels sad.', 'هو يشعر بالحزن.', 2, 'adjective', 3, 0, 'adjective', 'Extra', NULL, NULL, 'مشاعر سلبية'),
-- cat (WordID = 9)
(9, 'قط', 'The cat is sleeping.', 'القط نائم.', 1, 'noun', 1, 1, 'noun', 'Core', 5, 8, 'حيوان أليف'),
-- dog (WordID = 10)
(10, 'كلب', 'The dog barks.', 'الكلب ينبح.', 1, 'noun', 1, 1, 'noun', 'Core', 5, 8, 'حيوان أليف'),
-- red (WordID = 11)
(11, 'أحمر', 'The apple is red.', 'التفاحة حمراء.', 1, 'adjective', 3, 1, 'adjective', 'Core', 4, 6, 'لون'),
-- blue (WordID = 12)
(12, 'أزرق', 'The sky is blue.', 'السماء زرقاء.', 1, 'adjective', 3, 1, 'adjective', 'Core', 4, 6, 'لون');

-- 10. ربط المعاني بالدروس (MeaningLesson) - للكلمات التي قد تظهر في دروس متعددة
-- على سبيل المثال، كلمة "happy" تظهر في درس العائلة ودرس المشاعر
INSERT OR IGNORE INTO MeaningLesson (MeaningID, LessonID) VALUES
(7, 3),   -- happy (MeaningID 7) مرتبطة بـ Lesson 3 (Mother and Father)
(7, 4);   -- وأيضاً بـ Lesson 4 (Brothers and Sisters) إن وجد، لكننا لم نضف LessonID=4 بعد. لتجنب الخطأ، نستخدم LessonID موجود.
-- بما أن LessonID=4 غير موجود، سنعلق هذا السطر أو نضيف درساً جديداً. الأفضل إضافة درس:
-- Lesson 3: Feelings (درس المشاعر) - سنضيفه الآن
INSERT OR IGNORE INTO Lesson (LessonName, UnitID, OrderIndex, Notes) VALUES
('Lesson 3: Feelings', 2, 3, 'المشاعر');
-- ثم نربط:
INSERT OR IGNORE INTO MeaningLesson (MeaningID, LessonID) VALUES
(7, (SELECT LessonID FROM Lesson WHERE LessonName = 'Lesson 3: Feelings' AND UnitID = 2));

-- 11. إضافة الوسائط المتعددة (Media) - بعض الأمثلة
INSERT OR IGNORE INTO Media (MeaningID, MediaType, FilePath, DisplayOrder, Notes) VALUES
(1, 'Image', 'Images/run.png', 1, 'صورة شخص يجري'),
(1, 'Audio', 'Audio/run.mp3', 2, 'نطق كلمة run'),
(5, 'Image', 'Images/light_bulb.png', 1, 'صورة لمبة ضوء'),
(9, 'Image', 'Images/cat.png', 1, 'صورة قط');

-- 12. إضافة أنواع الاختبارات (QuizType)
INSERT OR IGNORE INTO QuizType (QuizTypeName, QuizTypeNature, Notes) VALUES
('Standard', 'Writing', 'يظهر المعنى العربي، يكتب المستخدم الكلمة الإنجليزية'),
('FillBlank', 'Completion', 'تظهر الكلمة بحروف ناقصة، يكملها المستخدم'),
('TrueFalse', 'Selection', 'يظهر الكلمة ومعناها، يختار هل المعنى صحيح أم خطأ');

-- 13. إضافة جلسات اختبار (QuizSession) لكل مستخدم
-- للمستخدم Ahmed (UserID=1)
INSERT OR IGNORE INTO QuizSession (UserID, QuizTypeID, StartTime, EndTime, TotalQuestions, CorrectAnswers, ScorePercent, Notes) VALUES
(1, 1, datetime('now', '-2 days'), datetime('now', '-2 days', '+5 minutes'), 3, 2, 66, 'جلسة اختبار كتابي'),
(1, 2, datetime('now', '-1 day'), datetime('now', '-1 day', '+4 minutes'), 2, 1, 50, 'جلسة إكمال فراغات');

-- للمستخدم Sara (UserID=2)
INSERT OR IGNORE INTO QuizSession (UserID, QuizTypeID, StartTime, EndTime, TotalQuestions, CorrectAnswers, ScorePercent, Notes) VALUES
(2, 1, datetime('now', '-3 days'), datetime('now', '-3 days', '+6 minutes'), 4, 3, 75, 'اختبار جيد');

-- 14. إضافة أسئلة الاختبار (QuizQuestion)
-- أسئلة للجلسة الأولى (QuizSessionID=1)
INSERT OR IGNORE INTO QuizQuestion (QuizSessionID, MeaningID, QuestionText, UserAnswer, IsCorrect, TimeTakenSeconds, WrongLettersHint, Notes) VALUES
(1, 1, 'ما هي الكلمة الإنجليزية لـ "يجري"؟', 'run', 1, 4, NULL, 'إجابة صحيحة'),
(1, 3, 'ما هي الكلمة الإنجليزية لـ "كتاب"؟', 'buk', 0, 7, 'الحرف الثاني خطأ', 'إجابة خاطئة'),
(1, 5, 'ما هي الكلمة الإنجليزية لـ "نور"؟', 'light', 1, 3, NULL, 'إجابة صحيحة');

-- أسئلة للجلسة الثانية (QuizSessionID=2) - نوع FillBlank
INSERT OR IGNORE INTO QuizQuestion (QuizSessionID, MeaningID, QuestionText, UserAnswer, IsCorrect, TimeTakenSeconds, WrongLettersHint, Notes) VALUES
(2, 9, 'أكمل الكلمة: c_t', 'cat', 1, 5, NULL, 'صحيح'),
(2, 11, 'أكمل الكلمة: r_d', 'red', 1, 4, NULL, 'صحيح');

-- أسئلة للجلسة الثالثة (QuizSessionID=3)
INSERT OR IGNORE INTO QuizQuestion (QuizSessionID, MeaningID, QuestionText, UserAnswer, IsCorrect, TimeTakenSeconds, WrongLettersHint, Notes) VALUES
(3, 2, 'ما هي الكلمة الإنجليزية لـ "يمشي"؟', 'walk', 1, 3, NULL, 'صحيح'),
(3, 7, 'ما هي الكلمة الإنجليزية لـ "سعيد"؟', 'happi', 0, 6, 'الحرف الأخير', 'خطأ إملائي'),
(3, 10, 'ما هي الكلمة الإنجليزية لـ "كلب"؟', 'dog', 1, 2, NULL, 'صحيح'),
(3, 12, 'ما هي الكلمة الإنجليزية لـ "أزرق"؟', 'blue', 1, 3, NULL, 'صحيح');

-- 15. إضافة تتبع الكلمات للمستخدمين (UserWordTracking)
-- للمستخدم أحمد (UserID=1)
INSERT OR IGNORE INTO UserWordTracking (UserID, MeaningID, StreakCorrect, TotalCorrect, TotalWrong, LastReviewDate, NextReviewDate, EaseFactor, IsMemorized, TodayWriteCount, LastWriteDate, IsReadyForTest, Notes) VALUES
(1, 1, 3, 5, 1, date('now', '-5 days'), date('now', '+2 days'), 2.5, 0, 10, date('now'), 1, 'جاهز للاختبار'),
(1, 3, 0, 2, 3, date('now', '-1 day'), date('now'), 1.8, 0, 5, date('now'), 0, 'لم يكمل الكتابة بعد'),
(1, 5, 5, 8, 0, date('now', '-10 days'), date('now', '+7 days'), 2.8, 1, 10, date('now'), 1, 'تم الحفظ');

-- للمستخدم سارة (UserID=2)
INSERT OR IGNORE INTO UserWordTracking (UserID, MeaningID, StreakCorrect, TotalCorrect, TotalWrong, LastReviewDate, NextReviewDate, EaseFactor, IsMemorized, TodayWriteCount, LastWriteDate, IsReadyForTest, Notes) VALUES
(2, 2, 2, 3, 1, date('now', '-3 days'), date('now', '+1 day'), 2.2, 0, 8, date('now'), 0, 'يحتاج كتابتين'),
(2, 7, 4, 4, 0, date('now', '-7 days'), date('now', '+3 days'), 2.6, 0, 10, date('now'), 1, 'جاهز'),
(2, 9, 1, 2, 2, date('now', '-2 days'), date('now', '+1 day'), 2.0, 0, 10, date('now'), 1, 'جاهز لكن عنده أخطاء');

-- للمستخدم يوسف (UserID=3)
INSERT OR IGNORE INTO UserWordTracking (UserID, MeaningID, StreakCorrect, TotalCorrect, TotalWrong, LastReviewDate, NextReviewDate, EaseFactor, IsMemorized, TodayWriteCount, LastWriteDate, IsReadyForTest, Notes) VALUES
(3, 5, 2, 3, 1, date('now', '-4 days'), date('now', '+2 days'), 2.4, 0, 10, date('now'), 1, 'جاهز'),
(3, 11, 0, 1, 2, date('now', '-1 day'), date('now'), 1.5, 0, 3, date('now'), 0, 'لم يكمل');

-- 16. إضافة الأخطاء الإملائية المسموحة (AllowedSpellingMistakes)
INSERT OR IGNORE INTO AllowedSpellingMistakes (MeaningID, WrongSpelling, CorrectSpelling, Notes) VALUES
(1, 'ran', 'run', 'خطأ شائع: الماضي بدل المضارع'),
(3, 'buk', 'book', 'خطأ إملائي: حذف حرف o'),
(5, 'lite', 'light', 'خطأ إملائي: حذف gh'),
(7, 'happi', 'happy', 'خطأ إملائي: y بدل i'),
(9, 'kat', 'cat', 'خطأ إملائي: k بدل c'),
(11, 'read', 'red', 'خطأ إملائي: تشابه لفظي');

-- ===================================================================
-- 12. عرض (VIEW) أداء المستخدم لكل كلمة (محدث ليشمل الحقول الجديدة)
-- ===================================================================
DROP VIEW IF EXISTS UserWordPerformance;
CREATE VIEW UserWordPerformance AS
SELECT 
    u.UserID,
    u.UserName,
    w.WordText,
    m.MeaningText,
    m.WordRole,
    m.GradeLevelMask,
    t.StreakCorrect,
    t.TotalCorrect,
    t.TotalWrong,
    t.LastReviewDate,
    t.NextReviewDate,
    t.IsReadyForTest,
    CASE WHEN t.NextReviewDate <= date('now') THEN 1 ELSE 0 END AS NeedsReview,
    t.IsMemorized,
    (t.TodayWriteCount) AS TodayWriteCount
FROM User u
JOIN UserWordTracking t ON u.UserID = t.UserID
JOIN Meaning m ON t.MeaningID = m.MeaningID
JOIN Word w ON m.WordID = w.WordID;

 --COMMIT;
-- ===================================================================
-- 13. استعلامات إضافية مفيدة للتجربة
-- ===================================================================

-- 6) الحصول على كلمات درس معين (مثال: درس التحيات LessonID=1)
-- SELECT w.WordText, m.MeaningText FROM Meaning m
-- JOIN Word w ON m.WordID = w.WordID
-- JOIN MeaningLesson ml ON m.MeaningID = ml.MeaningID
-- WHERE ml.LessonID = 1;

-- 7) الحصول على كلمات وحدة معينة (مثال: UnitID=1)
-- SELECT DISTINCT w.WordText, m.MeaningText FROM Meaning m
-- JOIN Word w ON m.WordID = w.WordID
-- WHERE m.UnitID = 1;

-- 8) تحديث حالة IsReadyForTest بعد كتابة 10 مرات (مثال)
-- UPDATE UserWordTracking SET IsReadyForTest = 1, LastWriteDate = date('now')
-- WHERE TodayWriteCount >= 10 AND IsReadyForTest = 0;

-- ===================================================================
-- نهاية البيانات التجريبية
-- =================================================================== 
-- ===================================================================
-- نهاية السكربت
-- ===================================================================