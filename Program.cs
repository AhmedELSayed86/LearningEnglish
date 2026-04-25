using DataAccess;
using LearningEnglish.Helper;
using LearningEnglish.Windows.Users;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LearningEnglish
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 1. تأكد من وجود الملفات الثنائية
            SetupSQLiteBinaries();

            // 3. تشغيل التطبيق
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // تهيئة قاعدة البيانات مرة واحدة فقط عند انطلاق المشروع
            if(!DatabaseManager.InitializeDatabase())
            {
                MessageBox.Show("خطأ فادح في تهيئة قاعدة البيانات. يرجى مراجعة ملف السجل.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // أوقف التشغيل فوراً
            }

            FontHelper.LoadFont();

            using(frmLoginWindow login = new frmLoginWindow())
            {
                if(login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new frmMainForm());
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private static void SetupSQLiteBinaries()
        {
            string platformFolder = Environment.Is64BitProcess ? "x64" : "x86";
            string targetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, platformFolder);
            Directory.CreateDirectory(targetFolder);
            string interopPath = Path.Combine(targetFolder, "SQLite.Interop.dll");

            // إذا كان الملف موجودًا بالفعل في الوجهة، لا داعي للبحث
            if(File.Exists(interopPath)) return;

            try
            {
                // 1. ابحث في مجلد الإخراج الحالي (للحالات التي قد يكون فيها الملف موجودًا)
                string localPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    platformFolder,
                    "SQLite.Interop.dll"
                );
                if(File.Exists(localPath))
                {
                    File.Copy(localPath, interopPath, true);
                    return;
                }

                // 2. ابحث في كاش NuGet (الحل الذكي الذي يتعامل مع جميع الإصدارات)
                string nugetCacheRoot = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    ".nuget", "packages"
                );

                if(Directory.Exists(nugetCacheRoot))
                {
                    // ابحث عن جميع حزم SQLite المحتملة
                    string[] possiblePackages = new[] {
                "system.data.sqlite.core",
                "stub.system.data.sqlite.core.netframework",
                "stub.system.data.sqlite.core"
            };

                    foreach(string packageName in possiblePackages)
                    {
                        string packageRoot = Path.Combine(nugetCacheRoot, packageName);
                        if(!Directory.Exists(packageRoot)) continue;

                        // ابحث عن أحدث إصدار (الإصدارات مرتبة حسب الاسم)
                        var versions = Directory.GetDirectories(packageRoot)
                            .OrderByDescending(d => Path.GetFileName(d))
                            .ToList();

                        foreach(string versionDir in versions)
                        {
                            // حاول مسارات متعددة قد تحتوي على الملف
                            string[] searchPaths = new[] {
                        Path.Combine(versionDir, "build", "net45", platformFolder, "SQLite.Interop.dll"),
                        Path.Combine(versionDir, "build", "net40", platformFolder, "SQLite.Interop.dll"),
                        Path.Combine(versionDir, "runtimes", platformFolder, "native", "SQLite.Interop.dll"),
                        Path.Combine(versionDir, "runtimes", "win", platformFolder, "SQLite.Interop.dll")
                    };

                            foreach(string searchPath in searchPaths)
                            {
                                if(File.Exists(searchPath))
                                {
                                    File.Copy(searchPath, interopPath, true);
                                    return; // نجحنا في العثور على الملف
                                }
                            }
                        }
                    }
                }

                // 3. إذا لم نجد الملف، ابحث في مكان مخصص (للحالات النادرة)
                string programFilesFolder = Environment.Is64BitProcess
                    ? Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
                    : Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);

                string sqliteInstallPath = Path.Combine(
                    programFilesFolder, "System.Data.SQLite", platformFolder, "SQLite.Interop.dll"
                );

                if(File.Exists(sqliteInstallPath))
                {
                    File.Copy(sqliteInstallPath, interopPath, true);
                    return;
                }

                // 4. إذا لم نجد الملف أخيرًا، أنشئ ملف سجل لتسهيل التشخيص
                string logPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "sqliteInterop_search.log"
                );
                string logContent = $"[!] لم يتم العثور على SQLite.Interop.dll\n" +
                                    $"- البحث في: {targetFolder}\n" +
                                    $"- المحاولات في NuGet:\n";

                foreach(string packageName in new[] { "system.data.sqlite.core", "stub.system.data..." })
                {
                    logContent += $"  • {packageName} (بحث في جميع الإصدارات)\n";
                }

                logContent += $"\n[+] تأكد من تثبيت الحزمة 'System.Data.SQLite.Core' عبر NuGet";

                File.WriteAllText(logPath, logContent);

                // لا ترفع استثناءً، فبعض أنظمة التشغيل قد لا تحتاج إلى هذا الملف
                Console.WriteLine("تحذير: لم يتم العثور على SQLite.Interop.dll - قد يعمل التطبيق بدونه");
            }
            catch(Exception ex)
            {
                File.WriteAllText(
                    Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        "sqliteInterop_error.log"
                    ),
                    $"خطأ في تهيئة SQLite: {ex.Message}\n{ex.StackTrace}"
                );
            }
        }
    }
}