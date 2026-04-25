using DataAccess.Helpers;
using Domain.Models;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class LanguageRepository : BaseRepository<Language>
    {
        protected override string TableName => "Language";
        protected override string PrimaryKeyColumn => "LanguageID";

        private const string InsertSql = @"INSERT INTO Language (LanguageName, LanguageDescription, Notes)
                                           VALUES (@name, @desc, @notes);
                                           SELECT last_insert_rowid();";
        private const string UpdateSql = @"UPDATE Language SET LanguageName = @name, LanguageDescription = @desc, Notes = @notes
                                           WHERE LanguageID = @id";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override Language MapToEntity(IDataReader reader)
        {
            return new Language
            {
                LanguageID = SqliteHelper.GetValue<int>(reader["LanguageID"]),
                LanguageName = SqliteHelper.GetValue<string>(reader["LanguageName"]),
                LanguageDescription = SqliteHelper.GetValue<string>(reader["LanguageDescription"]),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected override void SetParameters(SQLiteCommand cmd, Language entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            cmd.Parameters.AddWithValue("@name", entity.LanguageName ?? "");
            cmd.Parameters.AddWithValue("@desc", entity.LanguageDescription ?? "");
            cmd.Parameters.AddWithValue("@notes", entity.Notes ?? "");
            if(isUpdate)
                cmd.Parameters.AddWithValue("@id", entity.LanguageID);
        }

        protected override int GetEntityId(Language entity) => entity.LanguageID;
               
        public new async Task<List<Language>> GetAllAsync()
        {
            return await base.GetAllAsync();
        }
    }
}
