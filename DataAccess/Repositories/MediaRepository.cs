using DataAccess.Helpers;
using Domain.Models;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Threading.Tasks; 

namespace DataAccess.Repositories
{
    public class MediaRepository : BaseRepository<Media>
    {
        protected override string TableName => "Media";
        protected override string PrimaryKeyColumn => "MediaID";

        private const string InsertSql = @"INSERT INTO Media (MeaningID, MediaType, FilePath, DisplayOrder, Notes)
                                           VALUES (@mid, @type, @path, @order, @notes);
                                           SELECT last_insert_rowid();";
        private const string UpdateSql = @"UPDATE Media SET MeaningID = @mid, MediaType = @type, FilePath = @path,
                                           DisplayOrder = @order, Notes = @notes WHERE MediaID = @id";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override Media MapToEntity(IDataReader reader)
        {
            return new Media
            {
                MediaID = SqliteHelper.GetValue<int>(reader["MediaID"]),
                MeaningID = SqliteHelper.GetValue<int>(reader["MeaningID"]),
                MediaType = SqliteHelper.GetValue<string>(reader["MediaType"]),
                FilePath = SqliteHelper.GetValue<string>(reader["FilePath"]),
                DisplayOrder = SqliteHelper.GetValue<int>(reader["DisplayOrder"]),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected override void SetParameters(SQLiteCommand cmd, Media entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            cmd.Parameters.AddWithValue("@mid", entity.MeaningID);
            cmd.Parameters.AddWithValue("@type", entity.MediaType ?? "");
            cmd.Parameters.AddWithValue("@path", entity.FilePath ?? "");
            cmd.Parameters.AddWithValue("@order", entity.DisplayOrder);
            cmd.Parameters.AddWithValue("@notes", entity.Notes ?? "");
            if(isUpdate)
                cmd.Parameters.AddWithValue("@id", entity.MediaID);
        }

        protected override int GetEntityId(Media entity) => entity.MediaID;

        // دوال إضافية
        public async Task<List<Media>> GetByMeaningIdAsync(int meaningId)
        {
            var list = new List<Media>();
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Media WHERE MeaningID = @mid ORDER BY DisplayOrder";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@mid", meaningId);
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
