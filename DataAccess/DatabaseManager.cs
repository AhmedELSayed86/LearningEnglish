using System;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Reflection;

namespace DataAccess
{
    public static class DatabaseManager
    {
        public static bool InitializeDatabase()
        {
            try
            {
                string dbPath = clsDataAccessSettings.GetDatabasePath();

                using(var connection = new SQLiteConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    // 1. تفعيل وضع الأداء العالي والمفاتيح الخارجية
                    using(var cmd = new SQLiteCommand("PRAGMA foreign_keys = ON; PRAGMA journal_mode = WAL;", connection))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // 2. التحقق من وجود جدول User الفعلي وليس الملف
                    if(!CheckIfTableExists(connection, "User"))
                    {
                        ExecuteSchemaScript(connection);
                    }
                }
                return true;
            }
            catch(Exception ex)
            {
                LogException(ex);
                return false;
            }
        }

        private static bool CheckIfTableExists(SQLiteConnection connection, string tableName)
        {
            using(var cmd = new SQLiteCommand(
                "SELECT count(*) FROM sqlite_schema WHERE type='table' AND name=@name;", connection))
            {
                cmd.Parameters.AddWithValue("@name", tableName);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static void ExecuteSchemaScript(SQLiteConnection connection)
        {
            string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "DatabaseSchema.sql");

            if(!File.Exists(scriptPath))
                throw new FileNotFoundException("Critical: DatabaseSchema.sql missing!", scriptPath);

            // قراءة الملف بالكامل كما هو (بدون أي تلاعب أو دمج)
            string script = File.ReadAllText(scriptPath);

            using(var transaction = connection.BeginTransaction())
            {
                try
                {
                    using(var command = new SQLiteCommand(script, connection, transaction))
                    {
                        // التنفيذ دفعة واحدة (المحرك سيتولى فهم التعليقات والفواصل المنقوطة)
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch(Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception($"Error executing SQL script: {ex.Message}", ex);
                }
            }
        }

        private static void LogException(Exception ex)
        {
            try
            {
                // كتابة السجل على سطح المكتب ليكون مرئياً فوراً
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string logPath = Path.Combine(desktopPath, "CRITICAL_DB_ERROR.log");

                string errorMessage = $"\n--- {DateTime.Now} ---\n" +
                                      $"Message: {ex.Message}\n" +
                                      $"Source: {ex.Source}\n" +
                                      $"StackTrace: {ex.StackTrace}\n" +
                                      $"InnerException: {ex.InnerException?.Message}\n";

                File.AppendAllText(logPath, errorMessage);
            }
            catch
            {
                // إذا فشل حتى التسجيل، أظهر رسالة مباشرة (حل أخير)
                throw new Exception("Fatal Error Detail: " + ex.Message, ex);
            }
        }
    }
}
