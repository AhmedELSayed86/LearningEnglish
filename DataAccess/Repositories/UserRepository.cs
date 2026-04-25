using System.Data;
using System.Data.SQLite;
using System.Threading.Tasks;
using Domain.Models;
using DataAccess.Helpers;

namespace DataAccess.Repositories
{
    public class UserRepository : BaseRepository<User>
    {
        protected override string TableName => "User";
        protected override string PrimaryKeyColumn => "UserID";

        private const string InsertSql = @"
            INSERT INTO User (UserName, UserPassword, GradeLevelMask, CreationDate, Notes)
            VALUES (@UserName,@UserPassword, @GradeLevelMask, @CreationDate, @Notes);
            SELECT last_insert_rowid();";

        private const string UpdateSql = @"
            UPDATE User SET
                UserName = @UserName,
                UserPassword = @UserPassword,
                GradeLevelMask = @GradeLevelMask,
                Notes = @Notes
            WHERE UserID = @UserID";

        protected override string GenerateInsertSql() => InsertSql;
        protected override string GenerateUpdateSql() => UpdateSql;

        protected override User MapToEntity(IDataReader reader)
        {
            return new User
            {
                UserID = SqliteHelper.GetValue<int>(reader["UserID"]),
                UserName = SqliteHelper.GetValue<string>(reader["UserName"]),
                UserPassword = SqliteHelper.GetValue<string>(reader["UserPassword"]),
                GradeLevelID = SqliteHelper.GetValue<int>(reader["GradeLevelID"]),
                CreationDate = SqliteHelper.GetValue<System.DateTime>(reader["CreationDate"], System.DateTime.Now),
                Notes = SqliteHelper.GetValue<string>(reader["Notes"])
            };
        }

        protected override void SetParameters(SQLiteCommand cmd, User entity, bool isUpdate, SQLiteTransaction transaction = null)
        {
            cmd.Parameters.AddWithValue("@UserName", entity.UserName ?? "");
            cmd.Parameters.AddWithValue("@UserPassword", entity.UserPassword ?? "");
            cmd.Parameters.AddWithValue("@GradeLevelID", entity.GradeLevelID);
            cmd.Parameters.AddWithValue("@Notes", entity.Notes ?? "");
            if(!isUpdate)
                cmd.Parameters.AddWithValue("@CreationDate", entity.CreationDate.ToString("yyyy-MM-dd HH:mm:ss"));
            if(isUpdate)
                cmd.Parameters.AddWithValue("@UserID", entity.UserID);
        }

        protected override int GetEntityId(User entity) => entity.UserID;

        // دوال إضافية
        public async Task<User> GetByUserNameAsync(string userName)
        {
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                string query = "SELECT * FROM User WHERE UserName = @uname";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uname", userName);
                    using(var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        if(await reader.ReadAsync().ConfigureAwait(false))
                            return MapToEntity(reader);
                        return null;
                    }
                }
            }
        }
        public async Task<User> GetByUserNameAndUserPasswordAsync(string userName, string userPassword)
        {
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                string query = "SELECT * FROM User WHERE UserName = @uname AND UserPassword = @upass";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uname", userName);
                    cmd.Parameters.AddWithValue("@upass", userPassword);
                    using(var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        if(await reader.ReadAsync().ConfigureAwait(false))
                            return MapToEntity(reader);
                        return null;
                    }
                }
            }
        }
    }
}