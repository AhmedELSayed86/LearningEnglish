using DataAccess.Helpers;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class UserWordTrackingRepository : BaseRepository<UserWordTracking>
    {
        protected override string TableName => "UserWordTracking";
        protected override string PrimaryKeyColumn => "TrackingID";

        private const string InsertSql = @"
            INSERT INTO UserWordTracking (UserID, MeaningID, StreakCorrect, TotalCorrect, TotalWrong,
                                           LastReviewDate, NextReviewDate, EaseFactor, IsMemorized, Notes)
            VALUES (@uid, @mid, @sc, @tc, @tw, @lrd, @nrd, @ef, @mem, @notes);
            SELECT last_insert_rowid();";

        private const string UpdateSql = @"
            UPDATE UserWordTracking SET
                StreakCorrect = @sc, TotalCorrect = @tc, TotalWrong = @tw,
                LastReviewDate = @lrd, NextReviewDate = @nrd, EaseFactor = @ef,
                IsMemorized = @mem, Notes = @notes
            WHERE TrackingID = @tid";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override UserWordTracking MapToEntity(IDataReader reader)
        {
            return new UserWordTracking
            {
                TrackingID = SqliteHelper.GetValue<int>(reader["TrackingID"]),
                UserID = SqliteHelper.GetValue<int>(reader["UserID"]),
                MeaningID = SqliteHelper.GetValue<int>(reader["MeaningID"]),
                StreakCorrect = SqliteHelper.GetValue<int>(reader["StreakCorrect"]),
                TotalCorrect = SqliteHelper.GetValue<int>(reader["TotalCorrect"]),
                TotalWrong = SqliteHelper.GetValue<int>(reader["TotalWrong"]),
                LastReviewDate = SqliteHelper.GetValue<DateTime>(reader["LastReviewDate"]),
                NextReviewDate = SqliteHelper.GetValue<DateTime>(reader["NextReviewDate"]),
                EaseFactor = SqliteHelper.GetValue<double>(reader["EaseFactor"], 2.5),
                IsMemorized = SqliteHelper.GetValue<bool>(reader["IsMemorized"]),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected override void SetParameters(SQLiteCommand cmd, UserWordTracking entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            cmd.Parameters.AddWithValue("@uid", entity.UserID);
            cmd.Parameters.AddWithValue("@mid", entity.MeaningID);
            cmd.Parameters.AddWithValue("@sc", entity.StreakCorrect);
            cmd.Parameters.AddWithValue("@tc", entity.TotalCorrect);
            cmd.Parameters.AddWithValue("@tw", entity.TotalWrong);
            cmd.Parameters.AddWithValue("@lrd", entity.LastReviewDate.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@nrd", entity.NextReviewDate.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@ef", entity.EaseFactor);
            cmd.Parameters.AddWithValue("@mem", entity.IsMemorized ? 1 : 0);
            cmd.Parameters.AddWithValue("@notes", entity.Notes ?? "");
            if(isUpdate)
                cmd.Parameters.AddWithValue("@tid", entity.TrackingID);
        }

        protected override int GetEntityId(UserWordTracking entity) => entity.TrackingID;

        public async Task<UserWordTracking> GetByUserAndMeaningAsync(int userId, int meaningId)
        {
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM UserWordTracking WHERE UserID = @uid AND MeaningID = @mid";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@mid", meaningId);
                    using(var reader = await cmd.ExecuteReaderAsync())
                    {
                        if(await reader.ReadAsync())
                            return MapToEntity(reader);
                        return null;
                    }
                }
            }
        }

        public async Task<List<UserWordTracking>> GetDueReviewsAsync(int userId, int limit = 20)
        {
            var list = new List<UserWordTracking>();
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = @"
                    SELECT * FROM UserWordTracking 
                    WHERE UserID = @uid AND IsMemorized = 0 AND NextReviewDate <= date('now')
                    ORDER BY NextReviewDate ASC LIMIT @limit";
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
         
        public async Task<List<UserWordTracking>> GetDifficultWordsAsync(int userId, int minWrong = 3, int limit = 10)
        {
            var list = new List<UserWordTracking>();
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = @"
            SELECT * FROM UserWordTracking 
            WHERE UserID = @uid AND TotalWrong >= @minWrong AND IsMemorized = 0
            ORDER BY TotalWrong DESC LIMIT @limit";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@minWrong", minWrong);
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
