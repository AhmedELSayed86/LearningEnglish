using System;
using System.Data.SQLite;
using System.IO;

namespace DataAccess
{
    public class clsDataAccessSettings
    {
        static clsDataAccessSettings()
        {
            EnsureSQLiteInteropIsReady();
        }

        public static string GetDatabasePath()
        {
            // 1. تحديد مسار المجلد (بدون اسم الملف)
            string appDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "LearningEnglish" // ✅ فقط اسم المجلد
            );

            // 2. إنشاء المجلد إذا لم يكن موجودًا
            Directory.CreateDirectory(appDataFolder); // ✅ الآن صحيح

            // 3. تحديد مسار قاعدة البيانات (اسم الملف هنا فقط)
            return Path.Combine(appDataFolder, "EnglishWords.db3"); // ✅
        }

        // 2. نص الاتصال أصبح Property بسيطة ولا يستدعي أي دوال معقدة
        public static string ConnectionString => $"Data Source={GetDatabasePath()};Version=3;Pooling=True;Max Pool Size=100;";

        private static void EnsureSQLiteInteropIsReady()
        {
            // كود نسخ SQLite.Interop.dll الخاص بك كما هو
            string targetFolder = Path.Combine(AppDomain.CurrentDomain.SetupInformation.ApplicationBase, "x64");
            Directory.CreateDirectory(targetFolder);

            string interopPath = Path.Combine(targetFolder, "SQLite.Interop.dll");
            if(!File.Exists(interopPath))
            {
                string nugetCachePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    ".nuget\\packages\\system.data.sqlite.core\\1.0.118\\build\\net46\\x64\\SQLite.Interop.dll" // تأكد من المسار
                );
                if(File.Exists(nugetCachePath))
                {
                    File.Copy(nugetCachePath, interopPath, true);
                }
            }

            string path = Environment.GetEnvironmentVariable("PATH") ?? "";
            if(!path.Contains(targetFolder))
            {
                Environment.SetEnvironmentVariable("PATH", path + Path.PathSeparator + targetFolder);
            }
        }
    }
}
