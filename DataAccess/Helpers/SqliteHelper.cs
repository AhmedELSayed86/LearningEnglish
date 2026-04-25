using System;

namespace DataAccess.Helpers
{
    public static class SqliteHelper
    {
        public static T GetValue<T>(object value, T defaultValue = default(T))
        {
            if(value == DBNull.Value || value == null)
                return defaultValue;
            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return defaultValue;
            }
        }
    }
}