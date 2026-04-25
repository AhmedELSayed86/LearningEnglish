using DataAccess.Helpers;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;// Repositories/QuizSessionRepository.cs (مصحح لـ .NET 4.8)
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class QuizSessionRepository : BaseRepository<QuizSession>
    {
        protected override string TableName => "QuizSession";
        protected override string PrimaryKeyColumn => "QuizSessionID";

        private const string InsertSql = @"
            INSERT INTO QuizSession (UserID, QuizTypeID, StartTime, EndTime, TotalQuestions, CorrectAnswers, ScorePercent, Notes)
            VALUES (@uid, @qtid, @st, @et, @tq, @ca, @sp, @notes);
            SELECT last_insert_rowid();";

        private const string UpdateSql = @"
            UPDATE QuizSession SET
                EndTime = @et, TotalQuestions = @tq, CorrectAnswers = @ca, ScorePercent = @sp, Notes = @notes
            WHERE QuizSessionID = @qid";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override QuizSession MapToEntity(IDataReader reader)
        {
            return new QuizSession
            {
                QuizSessionID = SqliteHelper.GetValue<int>(reader["QuizSessionID"]),
                UserID = SqliteHelper.GetValue<int>(reader["UserID"]),
                QuizTypeID = SqliteHelper.GetValue<int>(reader["QuizTypeID"]),
                StartTime = SqliteHelper.GetValue<DateTime>(reader["StartTime"]),
                EndTime = SqliteHelper.GetValue<DateTime?>(reader["EndTime"]),
                TotalQuestions = SqliteHelper.GetValue<int>(reader["TotalQuestions"]),
                CorrectAnswers = SqliteHelper.GetValue<int>(reader["CorrectAnswers"]),
                ScorePercent = SqliteHelper.GetValue<int>(reader["ScorePercent"]),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected override void SetParameters(SQLiteCommand cmd, QuizSession entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            if(!isUpdate)
            {
                cmd.Parameters.AddWithValue("@uid", entity.UserID);
                cmd.Parameters.AddWithValue("@qtid", entity.QuizTypeID);
                cmd.Parameters.AddWithValue("@st", entity.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                // معالجة EndTime بدون ternary مع أنواع مختلفة
                if(entity.EndTime.HasValue)
                    cmd.Parameters.AddWithValue("@et", entity.EndTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                else
                    cmd.Parameters.AddWithValue("@et", DBNull.Value);
                cmd.Parameters.AddWithValue("@tq", entity.TotalQuestions);
                cmd.Parameters.AddWithValue("@ca", entity.CorrectAnswers);
                cmd.Parameters.AddWithValue("@sp", entity.ScorePercent);
                cmd.Parameters.AddWithValue("@notes", entity.Notes ?? "");
            }
            else
            {
                // تحديث
                if(entity.EndTime.HasValue)
                    cmd.Parameters.AddWithValue("@et", entity.EndTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                else
                    cmd.Parameters.AddWithValue("@et", DBNull.Value);
                cmd.Parameters.AddWithValue("@tq", entity.TotalQuestions);
                cmd.Parameters.AddWithValue("@ca", entity.CorrectAnswers);
                cmd.Parameters.AddWithValue("@sp", entity.ScorePercent);
                cmd.Parameters.AddWithValue("@notes", entity.Notes ?? "");
                cmd.Parameters.AddWithValue("@qid", entity.QuizSessionID);
            }
        }

        protected override int GetEntityId(QuizSession entity) => entity.QuizSessionID;

        public async Task<List<QuizSession>> GetSessionsByUserAsync(int userId, int limit = 20)
        {
            var list = new List<QuizSession>();
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM QuizSession WHERE UserID = @uid ORDER BY StartTime DESC LIMIT @limit";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@limit", limit);
                    using(var reader = await cmd.ExecuteReaderAsync())
                    {
                        while(await reader.ReadAsync())
                            list.Add(MapToEntity(reader));
                    }
                }
            }
            return list;
        }
    }
}
