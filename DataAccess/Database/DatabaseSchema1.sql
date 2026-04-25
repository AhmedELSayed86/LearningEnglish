-- ===========================
-- سكربت قاعدة بيانات نهائي لتطبيق "أتعلم إنجليزي" للأطفال
-- ✅ محسّن للأداء ✅ دعم كامل للعربية ✅ تجربة مرحة للأطفال
-- ✨ معالجة ذكية للإجابات ✨ مكافآت تلقائية ✨ تركيز على سياق الكلمة
-- ===========================

-- تفعيل المفاتيح الخارجية ووضع السجل الآمن (WAL)
PRAGMA foreign_keys = ON;
PRAGMA journal_mode = WAL;

-- ===========================
-- 1. جدول المستخدمين (الأطفال)
-- ===========================
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,     -- اسم المستخدم (مثل: ali_7)
    DisplayName TEXT NOT NULL,         -- الاسم المعروض (مثل: "علي")
    Age INTEGER NOT NULL,              -- العمر (لتقديم محتوى مناسب)
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now')),
    Level INTEGER DEFAULT 1,           -- المستوى التعليمي
    StreakCount INTEGER DEFAULT 0,     -- عدد الأيام المتتالية للدراسة
    LastStudyDate TEXT,                -- آخر يوم دراسة
    TotalPoints INTEGER DEFAULT 0      -- النقاط الإجمالية (لتسريع العرض)
);

-- ===========================
-- 2. جدول أنواع الكلمات (POS)
-- ===========================
CREATE TABLE IF NOT EXISTS POS (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Code TEXT NOT NULL UNIQUE,         -- 'noun', 'verb', 'adj' ...
    NameArabic TEXT NOT NULL,          -- اسم النوع بالعربية (لعرضه في التطبيق)
    NameEnglish TEXT NOT NULL          -- اسم النوع بالإنجليزية
);

-- ===========================
-- 3. جدول الكلمات (مُحسّن لدعم الأطفال)
-- ===========================
CREATE TABLE IF NOT EXISTS Words (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Text TEXT NOT NULL,                -- الكلمة الإنجليزية كما كُتبت (مثل: "Light")
    Normalized TEXT NOT NULL,          -- الشكل الموحد (مثل: "light") ← لمقارنة سريعة
    Pronunciation TEXT,                -- نطق الكلمة (مثل: /laɪt/) ← لمساعدة الأطفال
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now')),
    -- ضمان عدم تكرار الكلمة (نفس النص)
    UNIQUE(Text)
);

-- فهارس لتحسين الأداء
CREATE INDEX IF NOT EXISTS idx_words_text ON Words(Text);
CREATE INDEX IF NOT EXISTS idx_words_normalized ON Words(Normalized);

-- TRIGGER: توليد Normalized تلقائيًا (مُحسّن للعربية والإنجليزية)
CREATE TRIGGER IF NOT EXISTS trg_words_normalized_insert
AFTER INSERT ON Words
FOR EACH ROW
WHEN NEW.Normalized IS NULL OR NEW.Normalized = ''
BEGIN
  UPDATE Words
  SET Normalized = lower(trim(NEW.Text))
  WHERE Id = NEW.Id;
END;

CREATE TRIGGER IF NOT EXISTS trg_words_normalized_update
AFTER UPDATE OF Text ON Words
FOR EACH ROW
BEGIN
  UPDATE Words
  SET Normalized = lower(trim(NEW.Text))
  WHERE Id = NEW.Id;
END;

-- ===========================
-- 4. جدول المعاني (مُحسّن لدعم الأطفال)
-- ===========================
CREATE TABLE IF NOT EXISTS Meanings (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    WordID INTEGER NOT NULL REFERENCES Words(Id) ON DELETE CASCADE,
    POSId INTEGER REFERENCES POS(Id),
    Arabic TEXT NOT NULL,             -- الترجمة بالعربية (مثل: "نور")
    NormalizedArabic TEXT NOT NULL,   -- الشكل الموحد (مثل: "نور") ← للمقارنة السريعة
    Notes TEXT,                       -- ملاحظات إضافية (مثل: "يستخدم في السياقات اليومية")
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now'))
);

-- فهارس لتحسين الأداء
CREATE INDEX IF NOT EXISTS idx_meanings_word ON Meanings(WordID);
CREATE INDEX IF NOT EXISTS idx_meanings_normarab ON Meanings(NormalizedArabic);

-- TRIGGER: توليد NormalizedArabic تلقائيًا (مُحسّن للعربية)
CREATE TRIGGER IF NOT EXISTS trg_meanings_norm_insert
AFTER INSERT ON Meanings
FOR EACH ROW
WHEN NEW.NormalizedArabic IS NULL OR NEW.NormalizedArabic = ''
BEGIN
  UPDATE Meanings
  SET NormalizedArabic = lower(trim(NEW.Arabic))
  WHERE Id = NEW.Id;
END;

CREATE TRIGGER IF NOT EXISTS trg_meanings_norm_update
AFTER UPDATE OF Arabic ON Meanings
FOR EACH ROW
BEGIN
  UPDATE Meanings
  SET NormalizedArabic = lower(trim(NEW.Arabic))
  WHERE Id = NEW.Id;
END;

-- ===========================
-- 5. جدول الإجابات البديلة (مهم جدًّا للأطفال!)
-- ===========================
CREATE TABLE IF NOT EXISTS AlternativeSpellings (
    MeaningId INTEGER NOT NULL REFERENCES Meanings(Id) ON DELETE CASCADE,
    Spelling TEXT NOT NULL,           -- كتابة بديلة (مثل: "colour")
    NormalizedSpelling TEXT NOT NULL, -- الشكل الموحد (مثل: "colour" → "color")
    PRIMARY KEY (MeaningId, Spelling)
);

-- فهرس لتحسين الأداء
CREATE INDEX IF NOT EXISTS idx_altspellings_meaning ON AlternativeSpellings(MeaningId);

-- ===========================
-- 6. أمثلة/جمل توضيحية (مُحسّن لدعم الأطفال)
-- ===========================
CREATE TABLE IF NOT EXISTS Sentence (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MeaningId INTEGER NOT NULL REFERENCES Meanings(Id) ON DELETE CASCADE,
    ExampleText TEXT NOT NULL,        -- الجملة بالإنجليزية (مثل: "Turn on the light.")
    Translation TEXT NOT NULL,        -- الترجمة بالعربية (مثل: "شغل الضوء.")
    IsCommon INTEGER DEFAULT 1,       -- هل الجملة شائعة؟ (1=نعم) ← لعرض أهم الأمثلة أولًا
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now'))
);

-- فهارس لتحسين الأداء
CREATE INDEX IF NOT EXISTS idx_Sentence_meaning ON Sentence(MeaningId);
CREATE INDEX IF NOT EXISTS idx_Sentence_common ON Sentence(IsCommon);

-- ===========================
-- 7. الجداول الداعمة: الصفوف، الفصول، الوحدات
-- ===========================
CREATE TABLE IF NOT EXISTS Grades (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,        -- (مثل: "الصف الأول الابتدائي")
    OrderIndex INTEGER DEFAULT 0      -- لترتيب الصفوف
);

CREATE TABLE IF NOT EXISTS Semesters (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,               -- (مثل: "الفصل الدراسي الأول")
    GradeId INTEGER NOT NULL REFERENCES Grades(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Units (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,               -- (مثل: "الوحدة 1: الأشياء اليومية")
    GradeId INTEGER NOT NULL REFERENCES Grades(Id) ON DELETE CASCADE,
    SemesterId INTEGER NOT NULL REFERENCES Semesters(Id) ON DELETE CASCADE,
    OrderIndex INTEGER DEFAULT 0      -- لترتيب الوحدات
);

-- ===========================
-- 8. ربط المعنى بالمنهج (مُحسّن)
-- ===========================
CREATE TABLE IF NOT EXISTS WordPlacement (
    MeaningId INTEGER NOT NULL REFERENCES Meanings(Id) ON DELETE CASCADE,
    GradeId INTEGER NOT NULL REFERENCES Grades(Id) ON DELETE CASCADE,
    SemesterId INTEGER NOT NULL REFERENCES Semesters(Id) ON DELETE CASCADE,
    UnitId INTEGER NOT NULL REFERENCES Units(Id) ON DELETE CASCADE,
    PRIMARY KEY (MeaningId, GradeId, SemesterId, UnitId)
);

-- ===========================
-- 9. تسجيل محاولات التعلم (مُحسّن لدعم SRS)
-- ===========================
CREATE TABLE IF NOT EXISTS LearnAttempts (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
    MeaningId INTEGER NOT NULL REFERENCES Meanings(Id) ON DELETE CASCADE,
    AttemptText TEXT NOT NULL,        -- ما كتبه الطفل (مثل: "  LIGHT  ")
    IsCorrect INTEGER NOT NULL,       -- 0/1
    TimeMs INTEGER NOT NULL,          -- زمن الكتابة (بالمللي ثانية)
    PointsEarned INTEGER NOT NULL DEFAULT 0,
    AttemptedAt TEXT NOT NULL DEFAULT (datetime('now')),
    NextReviewDate TEXT               -- تاريخ المراجعة التالية (لـ SRS)
);

-- فهارس لتحسين الأداء
CREATE INDEX IF NOT EXISTS idx_attempts_user ON LearnAttempts(UserId);
CREATE INDEX IF NOT EXISTS idx_attempts_user_meaning ON LearnAttempts(UserId, MeaningId);
CREATE INDEX IF NOT EXISTS idx_attempts_nextreview ON LearnAttempts(NextReviewDate);

-- ===========================
-- 10. سجل النقاط (مُحسّن لعرض سريع)
-- ===========================
CREATE TABLE IF NOT EXISTS PointsLog (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
    Source TEXT NOT NULL,             -- (مثل: "typing_quiz", "streak_bonus")
    Points INTEGER NOT NULL,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now'))
);

-- ===========================
-- 11. جدول المكافآت (لتجربة مرحة)
-- ===========================
CREATE TABLE IF NOT EXISTS Achievements (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
    Type TEXT NOT NULL,               -- (مثل: "streak_3", "100_points")
    Name TEXT NOT NULL,               -- اسم المكافأة (مثل: "3 أيام متواصلة!")
    Description TEXT NOT NULL,        -- وصف (مثل: "أحسنت! استمر على هذا النحو")
    EarnedAt TEXT NOT NULL DEFAULT (datetime('now')),
    IsDisplayed INTEGER DEFAULT 0     -- هل عُرضت على الطفل؟ (0=لا، 1=نعم)
);

-- فهارس لتحسين الأداء
CREATE INDEX IF NOT EXISTS idx_achievements_user ON Achievements(UserId);
CREATE INDEX IF NOT EXISTS idx_achievements_displayed ON Achievements(IsDisplayed);

-- ===========================
-- 12. جدول الكلمات المربكة (مهم جدًّا للأطفال!)
-- ===========================
CREATE TABLE IF NOT EXISTS ConfusionPairs (
    WordID1 INTEGER NOT NULL REFERENCES Words(Id),
    WordID2 INTEGER NOT NULL REFERENCES Words(Id),
    Reason TEXT NOT NULL,             -- سبب الالتباس (مثل: "تشبه في النطق")
    PRIMARY KEY (WordID1, WordID2)
);

-- ===========================
-- 13. VIEW: أداء الكلمات (مُحسّن)
-- ===========================
CREATE VIEW IF NOT EXISTS WordPerformance AS
SELECT
  m.Id AS MeaningId,
  w.Id AS WordID,
  w.Text AS Word,
  w.Pronunciation,
  m.Arabic,
  m.NormalizedArabic,
  COUNT(a.Id) AS Attempts,
  SUM(a.IsCorrect) AS Corrects,
  CASE WHEN COUNT(a.Id) = 0 THEN NULL
       ELSE (CAST(SUM(a.IsCorrect) AS REAL) / COUNT(a.Id))
  END AS SuccessRate,
  MAX(a.AttemptedAt) AS LastAttempt,
  -- حساب الصعوبة: 0=سهل، 1=متوسط، 2=صعب
  CASE 
    WHEN COUNT(a.Id) = 0 THEN 0
    WHEN (CAST(SUM(a.IsCorrect) AS REAL) / COUNT(a.Id)) >= 0.8 THEN 0
    WHEN (CAST(SUM(a.IsCorrect) AS REAL) / COUNT(a.Id)) >= 0.5 THEN 1
    ELSE 2 
  END AS DifficultyLevel,
  -- هل تحتاج مراجعة اليوم؟
  CASE 
    WHEN MAX(a.NextReviewDate) <= date('now') THEN 1
    ELSE 0 
  END AS NeedsReviewToday
FROM Meanings m
JOIN Words w ON m.WordID = w.Id
LEFT JOIN LearnAttempts a ON a.MeaningId = m.Id
GROUP BY m.Id;

-- ===========================
-- 14. TRIGGER: تحديث الكلمات الصعبة تلقائيًا (مُحسّن)
-- ===========================
CREATE TRIGGER IF NOT EXISTS trg_update_difficult_after_attempt
AFTER INSERT ON LearnAttempts
FOR EACH ROW
BEGIN
  -- 1. تحديث TotalPoints للمستخدم
  UPDATE Users 
  SET TotalPoints = TotalPoints + NEW.PointsEarned 
  WHERE Id = NEW.UserId;

  -- 2. تحديث سلسلة الدراسة (Streak)
  UPDATE Users 
  SET 
    StreakCount = CASE 
      WHEN date(LastStudyDate) = date('now', '-1 day') THEN StreakCount + 1 
      ELSE 1 
    END,
    LastStudyDate = date('now')
  WHERE Id = NEW.UserId;

  -- 3. إضافة مكافأة عند الوصول لـ 100 نقطة
  INSERT INTO Achievements (UserId, Type, Name, Description)
  SELECT NEW.UserId, '100_points', '100 نقطة!', 'جمعت 100 نقطة — أحسنت!'
  WHERE (SELECT TotalPoints FROM Users WHERE Id = NEW.UserId) >= 100
    AND NOT EXISTS (
      SELECT 1 FROM Achievements 
      WHERE UserId = NEW.UserId AND Type = '100_points'
    );
END;

-- ===========================
-- 15. TRIGGER: نظام SRS تلقائي (مهم للحفظ)
-- ===========================
CREATE TRIGGER IF NOT EXISTS trg_srs_after_correct
AFTER INSERT ON LearnAttempts
FOR EACH ROW
WHEN NEW.IsCorrect = 1
BEGIN
  -- 1. حساب تاريخ المراجعة التالي بناءً على مستوى الصعوبة
  UPDATE LearnAttempts
  SET NextReviewDate = 
    CASE 
      WHEN (SELECT SuccessRate FROM WordPerformance WHERE MeaningId = NEW.MeaningId) > 0.8 
        THEN date('now', '+7 days')  -- سهل: مراجعة بعد أسبوع
      WHEN (SELECT SuccessRate FROM WordPerformance WHERE MeaningId = NEW.MeaningId) > 0.5 
        THEN date('now', '+3 days')  -- متوسط: مراجعة بعد 3 أيام
      ELSE date('now', '+1 day')     -- صعب: مراجعة بعد يوم
    END
  WHERE Id = NEW.Id;
END;

-- ===========================
-- 16. بيانات تجريبية (مُحسّنة لدعم الأطفال)
-- ===========================
-- 1. أنواع الكلمات
INSERT OR IGNORE INTO POS (Id, Code, NameArabic, NameEnglish) VALUES 
(1, 'noun', 'اسم', 'Noun'),
(2, 'verb', 'فعل', 'Verb'),
(3, 'adj', 'صفة', 'Adjective'),
(4, 'adv', 'ظرف', 'Adverb');

-- 2. المستخدمون (الأطفال)
INSERT OR IGNORE INTO Users (Id, Username, DisplayName, Age) VALUES 
(1, 'ali_7', 'علي', 7),
(2, 'aya_8', 'آية', 8);

-- 3. الصفوف الدراسية
INSERT OR IGNORE INTO Grades (Id, Name, OrderIndex) VALUES 
(1, 'الصف الأول الابتدائي', 1),
(2, 'الصف الثاني الابتدائي', 2);

-- 4. الفصول
INSERT OR IGNORE INTO Semesters (Id, Name, GradeId) VALUES 
(1, 'الفصل الدراسي الأول', 1),
(2, 'الفصل الدراسي الثاني', 1),
(3, 'الفصل الدراسي الأول', 2);

-- 5. الوحدات
INSERT OR IGNORE INTO Units (Id, Name, GradeId, SemesterId, OrderIndex) VALUES 
(1, 'الوحدة 1: الأشياء اليومية', 1, 1, 1),
(2, 'الوحدة 2: العائلة', 1, 1, 2),
(3, 'الوحدة 1: الألوان', 2, 3, 1);

-- 6. الكلمات (مع تنويع في المعاني)
INSERT OR IGNORE INTO Words (Id, Text, Pronunciation) VALUES 
(1, 'light', '/laɪt/'),
(2, 'run', '/rʌn/'),
(3, 'bank', '/bæŋk/'),
(4, 'book', '/bʊk/'),
(5, 'play', '/pleɪ/'),
(6, 'watch', '/wɒtʃ/'),
(7, 'park', '/pɑːrk/'),
(8, 'cold', '/koʊld/'),
(9, 'hot', '/hɒt/'),
(10, 'plant', '/plænt/'),
(11, 'right', '/raɪt/'),
(12, 'left', '/left/'),
(13, 'ship', '/ʃɪp/'),
(14, 'sheep', '/ʃiːp/');

-- 7. المعاني (مع معالجة دقيقة للعربية)
INSERT OR IGNORE INTO Meanings (Id, WordID, POSId, Arabic) VALUES 
(1, 1, 1, 'نور'),           -- light = نور
(2, 1, 3, 'خفيف'),         -- light = خفيف
(3, 2, 2, 'يجري'),         -- run = يجري
(4, 3, 1, 'بنك'),          -- bank = بنك
(5, 3, 1, 'ضفة'),          -- bank = ضفة
(6, 4, 1, 'كتاب'),         -- book = كتاب
(7, 5, 2, 'يلعب'),         -- play = يلعب
(8, 6, 1, 'ساعة'),         -- watch = ساعة
(9, 6, 2, 'يراقب'),        -- watch = يراقب
(10, 7, 1, 'منتزه'),       -- park = منتزه
(11, 7, 2, 'يركن'),        -- park = يركن
(12, 8, 3, 'بارد'),        -- cold = بارد
(13, 9, 3, 'حار'),         -- hot = حار
(14, 10, 1, 'نبات'),       -- plant = نبات
(15, 10, 2, 'يزرع'),       -- plant = يزرع
(16, 11, 3, 'يمين'),       -- right = يمين
(17, 11, 3, 'صحيح'),      -- right = صحيح
(18, 12, 3, 'يسار'),      -- left = يسار
(19, 13, 1, 'سفينة'),     -- ship = سفينة
(20, 14, 1, 'خروف');      -- sheep = خروف

-- 8. الإجابات البديلة (مهم جدًّا!)
INSERT OR IGNORE INTO AlternativeSpellings (MeaningId, Spelling, NormalizedSpelling) VALUES 
(1, 'lait', 'light'),
(2, 'lite', 'light'),
(19, 'sheep', 'ship'),   -- مثال على خطأ شائع
(20, 'ship', 'sheep');  -- مثال على خطأ شائع

-- 9. الكلمات المربكة (لتجنب الالتباس)
INSERT OR IGNORE INTO ConfusionPairs (WordID1, WordID2, Reason) VALUES 
(13, 14, 'تشبه في النطق: ship (سفينة) / sheep (خروف)');

-- 10. الأمثلة (مع تحديد الشائعة)
INSERT OR IGNORE INTO Sentence (MeaningId, ExampleText, Translation, IsCommon) VALUES 
(1, 'Turn on the light.', 'شغل الضوء.', 1),
(2, 'This bag is light.', 'هذه الحقيبة خفيفة.', 1),
(3, 'He can run fast.', 'هو يستطيع الجري بسرعة.', 1),
(4, 'I went to the bank.', 'ذهبت إلى البنك.', 1),
(5, 'We sat by the river bank.', 'جلسنا عند ضفة النهر.', 0),
(6, 'Open the book.', 'افتح الكتاب.', 1),
(7, 'They play football.', 'هم يلعبون كرة القدم.', 1),
(8, 'I wear a watch.', 'أنا أرتدي ساعة.', 1),
(9, 'Please watch the baby.', 'من فضلك راقب الطفل.', 0),
(10, 'We go to the park.', 'نذهب إلى الحديقة.', 1),
(11, 'Don''t park here.', 'لا تركن هنا.', 0),
(12, 'Water is cold.', 'الماء بارد.', 1),
(13, 'The sun is hot.', 'الشمس حارّة.', 1),
(14, 'This is a plant.', 'هذا نبات.', 1),
(15, 'I plant a tree.', 'أزرع شجرة.', 0),
(16, 'Turn right.', 'اليمين.', 1),
(17, 'That is right.', 'هذا صحيح.', 0),
(18, 'Turn left.', 'اليسار.', 1),
(19, 'The ship is big.', 'السفينة كبيرة.', 1),
(20, 'The sheep is white.', 'الخروف أبيض.', 1);

-- 11. ربط المعاني بالمنهج
INSERT OR IGNORE INTO WordPlacement (MeaningId, GradeId, SemesterId, UnitId) VALUES 
(1, 1, 1, 1),  -- light = نور في الصف الأول، الوحدة 1
(2, 2, 3, 1),  -- light = خفيف في الصف الثاني، الوحدة 1
(3, 1, 1, 1),  -- run في الصف الأول، الوحدة 1
(19, 1, 1, 3), -- ship في الصف الأول، الوحدة 3
(20, 1, 1, 3); -- sheep في الصف الأول، الوحدة 3

-- 12. محاولات تجريبية لـ "علي" (لتفعيل نظام SRS)
-- محاولة 1: صحيح بسرعة (light = نور)
INSERT INTO LearnAttempts (UserId, MeaningId, AttemptText, IsCorrect, TimeMs, PointsEarned, NextReviewDate)
VALUES (1, 1, 'light', 1, 3000, 85, date('now', '+7 days'));

-- محاولة 2: خاطئ (light = خفيف)
INSERT INTO LearnAttempts (UserId, MeaningId, AttemptText, IsCorrect, TimeMs, PointsEarned)
VALUES (1, 2, 'light', 0, 15000, 0);

-- محاولة 3: خاطئ (light = خفيف)
INSERT INTO LearnAttempts (UserId, MeaningId, AttemptText, IsCorrect, TimeMs, PointsEarned)
VALUES (1, 2, 'lite', 0, 12000, 0);

-- محاولة 4: خاطئ (light = خفيف)
INSERT INTO LearnAttempts (UserId, MeaningId, AttemptText, IsCorrect, TimeMs, PointsEarned)
VALUES (1, 2, 'lyght', 0, 18000, 0);
-- هذه المحاولات الثلاث ستجعل المعنى (2) صعبًا لـ "علي"

-- 13. نقاط تجريبية
INSERT INTO PointsLog (UserId, Source, Points) VALUES 
(1, 'initial_bonus', 50),
(2, 'initial_bonus', 50);

-- ===========================
-- 17. استعلامات مفيدة (جاهزة للاستخدام في الكود)
-- ===========================
/*
-- 1) الحصول على قائمة تدريب مختلطة (جديدة + مراجعة + كلمات صعبة)
SELECT m.Id AS MeaningId, w.Text, w.Pronunciation, m.Arabic, wp.DifficultyLevel
FROM WordPerformance wp
JOIN Meanings m ON m.Id = wp.MeaningId
JOIN Words w ON w.Id = m.WordID
WHERE wp.NeedsReviewToday = 1 OR wp.Attempts = 0
ORDER BY wp.NeedsReviewToday DESC, RANDOM()
LIMIT 10;

-- 2) الحصول على الكلمات الصعبة للمستخدم (لعرضها في قائمة "التحديات")
SELECT m.Arabic, w.Text, wp.Attempts, wp.Corrects
FROM WordPerformance wp
JOIN Meanings m ON m.Id = wp.MeaningId
JOIN Words w ON w.Id = m.WordID
WHERE wp.UserId = 1 AND wp.DifficultyLevel = 2
ORDER BY wp.LastAttempt ASC;

-- 3) الحصول على المكافآت الجديدة لعرضها على الطفل
SELECT Type, Name, Description 
FROM Achievements 
WHERE UserId = 1 AND IsDisplayed = 0;

-- 4) التحقق من الإجابة مع دعم الإجابات البديلة
SELECT 1 
FROM Meanings m
JOIN Words w ON w.Id = m.WordID
LEFT JOIN AlternativeSpellings a ON a.MeaningId = m.Id
WHERE m.NormalizedArabic = @normalizedInput
   OR w.Normalized = @normalizedInput
   OR a.NormalizedSpelling = @normalizedInput
LIMIT 1;
*/

-- ===========================
-- نهاية السكربت
-- ===========================