using DataAccess.Helpers;
using Domain.Models;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Threading.Tasks;// Repositories/QuizQuestionRepository.cs

namespace DataAccess.Repositories
{
    public class QuizQuestionRepository : BaseRepository<QuizQuestion>
    {
        protected override string TableName => "QuizQuestion";
        protected override string PrimaryKeyColumn => "QuizQuestionID";

        private const string InsertSql = @"
            INSERT INTO QuizQuestion (QuizSessionID, MeaningID, QuestionText, UserAnswer, IsCorrect, TimeTakenSeconds, WrongLettersHint, Notes)
            VALUES (@sid, @mid, @qtext, @uans, @iscorrect, @time, @hint, @notes);
            SELECT last_insert_rowid();";

        private const string UpdateSql = @"
            UPDATE QuizQuestion SET
                UserAnswer = @uans, IsCorrect = @iscorrect, TimeTakenSeconds = @time,
                WrongLettersHint = @hint, Notes = @notes
            WHERE QuizQuestionID = @qid";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override QuizQuestion MapToEntity(IDataReader reader)
        {
            return new QuizQuestion
            {
                QuizQuestionID = SqliteHelper.GetValue<int>(reader["QuizQuestionID"]),
                QuizSessionID = SqliteHelper.GetValue<int>(reader["QuizSessionID"]),
                MeaningID = SqliteHelper.GetValue<int>(reader["MeaningID"]),
                QuestionText = SqliteHelper.GetValue<string>(reader["QuestionText"]),
                UserAnswer = SqliteHelper.GetValue<string>(reader["UserAnswer"]),
                IsCorrect = SqliteHelper.GetValue<bool>(reader["IsCorrect"]),
                TimeTakenSeconds = SqliteHelper.GetValue<int>(reader["TimeTakenSeconds"]),
                WrongLettersHint = SqliteHelper.GetValue<string>(reader["WrongLettersHint"]),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected override void SetParameters(SQLiteCommand cmd, QuizQuestion entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            if(!isUpdate)
            {
                cmd.Parameters.AddWithValue("@sid", entity.QuizSessionID);
                cmd.Parameters.AddWithValue("@mid", entity.MeaningID);
                cmd.Parameters.AddWithValue("@qtext", entity.QuestionText ?? "");
                cmd.Parameters.AddWithValue("@uans", entity.UserAnswer ?? "");
                cmd.Parameters.AddWithValue("@iscorrect", entity.IsCorrect ? 1 : 0);
                cmd.Parameters.AddWithValue("@time", entity.TimeTakenSeconds);
                cmd.Parameters.AddWithValue("@hint", entity.WrongLettersHint ?? "");
                cmd.Parameters.AddWithValue("@notes", entity.Notes ?? "");
            }
            else
            {
                cmd.Parameters.AddWithValue("@uans", entity.UserAnswer ?? "");
                cmd.Parameters.AddWithValue("@iscorrect", entity.IsCorrect ? 1 : 0);
                cmd.Parameters.AddWithValue("@time", entity.TimeTakenSeconds);
                cmd.Parameters.AddWithValue("@hint", entity.WrongLettersHint ?? "");
                cmd.Parameters.AddWithValue("@notes", entity.Notes ?? "");
                cmd.Parameters.AddWithValue("@qid", entity.QuizQuestionID);
            }
        }

        protected override int GetEntityId(QuizQuestion entity) => entity.QuizQuestionID;

        public async Task<List<QuizQuestion>> GetBySessionIdAsync(int sessionId)
        {
            var list = new List<QuizQuestion>();
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM QuizQuestion WHERE QuizSessionID = @sid";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", sessionId);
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
