using Domain.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    /// <summary>
    /// كلاس أساسي لجميع الـ Repositories
    /// </summary>
    /// <typeparam name="T">نوع الكيان (Domain Model)</typeparam>
    // BaseRepository.cs (نسخة متوافقة مع .NET 4.8) 
    public abstract class BaseRepository<T> where T : class, new()
    {
        protected abstract string TableName { get; }
        protected abstract string PrimaryKeyColumn { get; }

        // تحويل من IDataReader إلى كيان
        protected abstract T MapToEntity(IDataReader reader);

        // تعيين المعاملات لأمر INSERT/UPDATE (يتم استدعاؤها داخل المعاملة)
        protected abstract void SetParameters(SQLiteCommand cmd, T entity, bool isUpdate, SQLiteTransaction transaction = null);

        // الحصول على قيمة المفتاح الأساسي من الكيان (للتحقق من وجوده)
        protected abstract int GetEntityId(T entity);

        // ========== إنشاء اتصال ==========
        protected SQLiteConnection CreateConnection() => new SQLiteConnection(clsDataAccessSettings.ConnectionString);

        // ========== دوال مساعدة للتعامل مع DBNull في .NET 4.8 ==========
        protected static TValue GetValue<TValue>(object value, TValue defaultValue = default(TValue))
        {
            if(value == DBNull.Value || value == null)
                return defaultValue;
            try
            {
                return (TValue)Convert.ChangeType(value, typeof(TValue));
            }
            catch
            {
                return defaultValue;
            }
        }

        // ========== العمليات الأساسية غير المتزامنة ==========
        public virtual async Task<T> GetByIdAsync(int id)
        {
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = $"SELECT * FROM {TableName} WHERE {PrimaryKeyColumn} = @id";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using(var reader = await cmd.ExecuteReaderAsync())
                    {
                        if(await reader.ReadAsync())
                            return MapToEntity(reader);
                        return null;
                    }
                }
            }
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            var list = new List<T>();
            using(var conn = CreateConnection())
            {
                await conn.OpenAsync();
                string query = $"SELECT * FROM {TableName}";
                using(var cmd = new SQLiteCommand(query, conn))
                using(var reader = await cmd.ExecuteReaderAsync())
                {
                    while(await reader.ReadAsync())
                        list.Add(MapToEntity(reader));
                }
            }
            return list;
        }

        /// <summary>
        /// حفظ الكيان (إدراج إذا كان جديداً، تحديث إذا موجود)
        /// </summary>
        /// <param name="entity">الكيان المراد حفظه</param>
        /// <param name="transaction">معاملة اختيارية (للمشاركة في معاملة أكبر)</param>
        /// <returns>المفتاح الأساسي للكيان بعد الحفظ</returns>
        public virtual async Task<int> SaveAsync(T entity, SQLiteTransaction transaction = null)
        {
            bool isUpdate = GetEntityId(entity) > 0;
            if(isUpdate)
            {
                await UpdateAsync(entity, transaction);
                return GetEntityId(entity);
            }
            else
            {
                return await InsertAsync(entity, transaction);
            }
        }

        protected virtual async Task<int> InsertAsync(T entity, SQLiteTransaction transaction = null)
        {
            bool closeConn = false;
            SQLiteConnection conn = null;
            try
            {
                if(transaction != null)
                    conn = transaction.Connection;
                else
                {
                    conn = CreateConnection();
                    await conn.OpenAsync();
                    closeConn = true;
                }
                using(var cmd = new SQLiteCommand(GenerateInsertSql(), conn))
                {
                    if(transaction != null) cmd.Transaction = transaction;
                    SetParameters(cmd, entity, false, transaction);
                    var result = await cmd.ExecuteScalarAsync();
                    return Convert.ToInt32(result);
                }
            }
            finally
            {
                if(closeConn && conn != null) conn.Close();
            }
        }

        protected virtual async Task UpdateAsync(T entity, SQLiteTransaction transaction = null)
        {
            bool closeConn = false;
            SQLiteConnection conn = null;
            try
            {
                if(transaction != null)
                {
                    conn = transaction.Connection;
                }
                else
                {
                    conn = CreateConnection();
                    await conn.OpenAsync();
                    closeConn = true;
                }

                string updateSql = GenerateUpdateSql();
                using(var cmd = new SQLiteCommand(updateSql, conn))
                {
                    if(transaction != null)
                        cmd.Transaction = transaction;
                    SetParameters(cmd, entity, true, transaction);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            finally
            {
                if(closeConn && conn != null)
                    conn.Close();
            }
        }

        public virtual async Task<bool> DeleteAsync(int id, SQLiteTransaction transaction = null)
        {
            bool closeConn = false;
            SQLiteConnection conn = null;
            try
            {
                if(transaction != null)
                {
                    conn = transaction.Connection;
                }
                else
                {
                    conn = CreateConnection();
                    await conn.OpenAsync();
                    closeConn = true;
                }

                string query = $"DELETE FROM {TableName} WHERE {PrimaryKeyColumn} = @id";
                using(var cmd = new SQLiteCommand(query, conn))
                {
                    if(transaction != null)
                        cmd.Transaction = transaction;
                    cmd.Parameters.AddWithValue("@id", id);
                    return await cmd.ExecuteNonQueryAsync() > 0;
                }
            }
            finally
            {
                if(closeConn && conn != null)
                    conn.Close();
            }
        }

        // ========== دوال مساعدة لتوليد SQL تلقائياً (يمكن تجاوزها) ==========
        protected virtual string GenerateInsertSql()
        {
            throw new NotImplementedException("يجب تجاوز GenerateInsertSql أو توفير INSERT SQL في الـ Repository المشتق");
        }

        protected virtual string GenerateUpdateSql()
        {
            throw new NotImplementedException("يجب تجاوز GenerateUpdateSql أو توفير UPDATE SQL في الـ Repository المشتق");
        }
    }
}
