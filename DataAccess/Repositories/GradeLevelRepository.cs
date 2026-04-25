using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;// Repositories/GradeLevelRepository.cs
using System.Data;
using System.Data.SQLite;
using Domain.Models;
using DataAccess.Helpers;

namespace DataAccess.Repositories
{
    public class GradeLevelRepository : BaseRepository<GradeLevel>
    {
        protected override string TableName => "GradeLevel";
        protected override string PrimaryKeyColumn => "GradeLevelID";

        private const string InsertSql = @"INSERT INTO GradeLevel (GradeLevelName, GradeLevelDescription, Notes)
                                           VALUES (@name, @desc, @notes);
                                           SELECT last_insert_rowid();";
        private const string UpdateSql = @"UPDATE GradeLevel SET GradeLevelName = @name, GradeLevelDescription = @desc, Notes = @notes
                                           WHERE GradeLevelID = @id";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override GradeLevel MapToEntity(IDataReader reader)
        {
            return new GradeLevel
            {
                GradeLevelID = SqliteHelper.GetValue<int>(reader["GradeLevelID"]),
                GradeLevelName = SqliteHelper.GetValue<string>(reader["GradeLevelName"]),
                GradeLevelDescription = SqliteHelper.GetValue<string>(reader["GradeLevelDescription"]),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected override void SetParameters(SQLiteCommand cmd, GradeLevel entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            cmd.Parameters.AddWithValue("@name", entity.GradeLevelName ?? "");
            cmd.Parameters.AddWithValue("@desc", entity.GradeLevelDescription ?? "");
            cmd.Parameters.AddWithValue("@notes", entity.Notes ?? "");
            if(isUpdate)
                cmd.Parameters.AddWithValue("@id", entity.GradeLevelID);
        }

        protected override int GetEntityId(GradeLevel entity) => entity.GradeLevelID;
    }
}
