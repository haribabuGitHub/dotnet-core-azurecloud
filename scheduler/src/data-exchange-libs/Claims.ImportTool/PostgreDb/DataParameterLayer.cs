using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace Claims.Postgre
{
    //sbose34 changes static class to non static class
    public class DataParameterLayer
    {

        public IDbDataParameter CreateParameter(string name, object value, NpgsqlDbType dbType, ParameterDirection direction = ParameterDirection.Input)
        {
            return CreateNpgSqlParameter(name, value, dbType, direction);

        }

        public IDbDataParameter CreateParameter(string name, int size, object value, NpgsqlDbType dbType, ParameterDirection direction = ParameterDirection.Input)
        {
             return CreateNpgSqlParameter(name, size, value, dbType, direction);
        }
        

        private IDbDataParameter CreateNpgSqlParameter(string name, object value, NpgsqlDbType dbType, ParameterDirection direction)
        {
            return new NpgsqlParameter
            {
                NpgsqlDbType = dbType,
                ParameterName = name,
                Direction = direction,
                Value = value
            };
        }

        private IDbDataParameter CreateNpgSqlParameter(string name, int size, object value, NpgsqlDbType dbType, ParameterDirection direction)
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
