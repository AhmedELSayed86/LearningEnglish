using System.Data;
using System.Data.SQLite;
using System.Threading.Tasks;
using Domain.Models;
using DataAccess.Helpers;

namespace DataAccess.Repositories
{
    public class WordRepository : BaseRepository<Word>
    {
        protected override string TableName => "Word";
        protected override string PrimaryKeyColumn => "WordID";

        private const string InsertSql = @"
            INSERT INTO Word (WordText, LanguageID, Notes)
            VALUES (@WordText, @LanguageID, @Notes);
            SELECT last_insert_rowid();";

        private const string UpdateSql = @"
            UPDATE Word SET
                WordText = @WordText,
                LanguageID = @LanguageID,
                Notes = @Notes
            WHERE WordID = @WordID";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override Word MapToEntity(IDataReader reader)
        {
            return new Word
            {
                WordID = SqliteHelper.GetValue<int>(reader["WordID"]),
                WordText = SqliteHelper.GetValue<string>(reader["WordText"]),
                LanguageID = SqliteHelper.GetValue<int>(reader["LanguageID"]),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected override void SetParameters(SQLiteCommand cmd, Word entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            cmd.Parameters.AddWithValue("@WordText", entity.WordText ?? "");
            cmd.Parameters.AddWithValue("@LanguageID", entity.LanguageID);
            cmd.Parameters.AddWithValue("@Notes", entity.Notes ?? "");
            if(isUpdate)
                cmd.Parameters.AddWithValue("@WordID", entity.WordID);
        }

        protected override int GetEntityId(Word entity) => entity.WordID;

        // دوال إضافية خاصة
        public async Task<Word> GetByTextAsync(string wordText, int languageId)
        {
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Word WHERE lower(WordText) = lower(@text) AND LanguageID = @langId";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@text", wordText);
                    cmd.Parameters.AddWithValue("@langId", languageId);
                    using(var reader = await cmd.ExecuteReaderAsync())
                    {
                        if(await reader.ReadAsync())
                            return MapToEntity(reader);
                        return null;
                    }
                }
            }
        }

        public async Task<bool> ExistsAsync(int WordID)
        {
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = "SELECT 1 FROM Word WHERE WordID = @id LIMIT 1";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", WordID);
                    using(var reader = await cmd.ExecuteReaderAsync())
                        return reader.HasRows;
                }
            }
        }

    }
}