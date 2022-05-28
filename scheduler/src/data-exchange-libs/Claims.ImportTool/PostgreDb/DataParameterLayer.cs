using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace Claims.Db
{
    public static class DataParameterLayer
    {
        public static IDbDataParameter CreateParameter(string name, object value, NpgsqlDbType dbType, ParameterDirection direction = ParameterDirection.Input)
        {
            return CreateNpgSqlParameter(name, value, dbType, direction);

        }

        public static IDbDataParameter CreateParameter( string name, int size, object value, NpgsqlDbType dbType, ParameterDirection direction = ParameterDirection.Input)
        {
             return CreateNpgSqlParameter(name, size, value, dbType, direction);
        }
        

        private static IDbDataParameter CreateNpgSqlParameter(string name, object value, NpgsqlDbType dbType, ParameterDirection direction)
        {
            return new NpgsqlParameter
            {
                NpgsqlDbType = dbType,
                ParameterName = name,
                Direction = direction,
                Value = value
            };
        }

        private static IDbDataParameter CreateNpgSqlParameter(string name, int size, object value, NpgsqlDbType dbType, ParameterDirection direction)
        {
            return new NpgsqlParameter
            {
                NpgsqlDbType = dbType,
                Size = size,
                ParameterName = name,
                Direction = direction,
                Value = value
            };
        }
    }
}
