using DataAccess.Helpers;
using Domain.Models;
using System.Data;
using System.Data.SQLite;

namespace DataAccess.Repositories
{
    public class QuizTypeRepository : BaseRepository<QuizType>
    {
        protected override string TableName => "QuizType";
        protected override string PrimaryKeyColumn => "QuizTypeID";

        private const string InsertSql = @"INSERT INTO QuizType (QuizTypeName, QuizTypeNature, Notes)
                                           VALUES (@name, @nature, @notes);
                                           SELECT last_insert_rowid();";
        private const string UpdateSql = @"UPDATE QuizType SET QuizTypeName = @name, QuizTypeNature = @nature, Notes = @notes
                                           WHERE QuizTypeID = @id";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override QuizType MapToEntity(IDataReader reader)
        {
            return new QuizType
            {
                QuizTypeID = SqliteHelper.GetValue<int>(reader["QuizTypeID"]),
                QuizTypeName = SqliteHelper.GetValue<string>(reader["QuizTypeName"]),
                QuizTypeNature = SqliteHelper.GetValue<string>(reader["QuizTypeNature"]),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected override void SetParameters(SQLiteCommand cmd, QuizType entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            cmd.Parameters.AddWithValue("@name", entity.QuizTypeName ?? "");
            cmd.Parameters.AddWithValue("@nature", entity.QuizTypeNature ?? "");
            cmd.Parameters.AddWithValue("@notes", entity.Notes ?? "");
            if(isUpdate)
                cmd.Parameters.AddWithValue("@id", entity.QuizTypeID);
        }

        protected override int GetEntityId(QuizType entity) => entity.QuizTypeID;
    }
}
