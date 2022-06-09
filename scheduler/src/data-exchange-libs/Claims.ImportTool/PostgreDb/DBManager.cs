using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Data;

namespace Claims.Postgre
{
    public class DBManager
    {
        readonly IDatabaseHandler database;
        readonly DataParameterLayer dataParam = null;
        public DBManager(string connectionString)
        {
            DatabaseHandlerFactory dbFactory;
            dbFactory = new DatabaseHandlerFactory(connectionString);
            database = dbFactory.CreateDatabase();
            dataParam = new DataParameterLayer();
        }

        public IDbConnection GetDatabaseConnection()
        {
            return database.CreateConnection();
        }

        public void CloseConnection(IDbConnection connection)
        {
            database.CloseConnection(connection);
        }

        public IDbDataParameter CreateParam(string name, object value, NpgsqlDbType dbType)
        {


            return dataParam.CreateParameter(name, value, dbType, ParameterDirection.Input);
        }

        public IDbDataParameter CreateParameter(string name, int size, object value, NpgsqlDbType dbType)
        {
            return dataParam.CreateParameter(name, size, value, dbType, ParameterDirection.Input);
        }

        public IDbDataParameter CreateParameter(string name, int size, object value, NpgsqlDbType dbType, ParameterDirection direction)
        {
            return dataParam.CreateParameter(name, size, value, dbType, direction);
        }

        public DataTable GetDataTable(string commandText, CommandType commandType, IDbDataParameter[] parameters=null )
        {
            using IDbConnection connection = database.CreateConnection();
            connection.Open();
            using var command = database.CreateCommand(commandText, commandType, connection);
            if (parameters != null)
            {
                foreach (var parameter in parameters)
                {
                    command.Parameters.Add(parameter);
                }
            }

            var dataset = new DataSet();
            var dataAdaper = database.CreateAdapter(command);
            dataAdaper.Fill(dataset);

            return dataset.Tables[0];

        }

        public DataSet GetDataSet(string commandText, CommandType commandType,IDbDataParameter[] parameters=null)
        {
            using IDbConnection connection = database.CreateConnection();
            connection.Open();
            using var command = database.CreateCommand(commandText, commandType, connection);
            if (parameters != null)
            {
                foreach (var parameter in parameters)
                {
                    command.Parameters.Add(parameter);
                }
            }

            var dataset = new DataSet();
            var dataAdaper = database.CreateAdapter(command);
            dataAdaper.Fill(dataset);

            return dataset;

        }

        


        public int ExecuteNonQuery(string commandText, CommandType commandType, IDbDataParameter[] parameters)
        {
            using IDbConnection connection = database.CreateConnection();
            connection.Open();
            using var command = database.CreateCommand(commandText, commandType, connection);
            if (parameters != null)
            {
                foreach (var parameter in parameters)
                {
                    command.Parameters.Add(parameter);
                }
            }

            return command.ExecuteNonQuery();

        }
        public object GetScalarValue(string commandText, CommandType commandType, IDbDataParameter[] parameters = null)
        {
            using IDbConnection connection = database.CreateConnection();
            connection.Open();
            using var command = database.CreateCommand(commandText, commandType, connection);
            if (parameters != null)
            {
                foreach (var parameter in parameters)
                {
                    command.Parameters.Add(parameter);
                }
            }

            return command.ExecuteScalar();

        }

        public IDataReader GetExecuteReader(string commandText, CommandType commandType, IDbDataParameter[] parameters)
        {
            IDataReader reader;
            IDbConnection connection = database.CreateConnection();
            connection.Open();

            using (var command = database.CreateCommand(commandText, commandType, connection))
            {
                if (parameters != null)
                {
                    foreach (var parameter in parameters)
                    {
                        command.Parameters.Add(parameter);
                    }
                }

                reader = command.ExecuteReader(CommandBehavior.CloseConnection);
            }
            return reader;

        }

        public IDataReader GetExecuteReader(string commandText, CommandType commandType, Dictionary<string, dynamic> objDictParams)
        {
               IDataReader reader = null;
               IDbConnection connection = database.CreateConnection();
               connection.Open();
                using (var command = database.CreateCommand(commandText, commandType, connection))
                {
                    foreach (string dictKey in objDictParams.Keys)
                    {
                        NpgsqlParameter dbParam = this.CreateParam(dictKey, objDictParams[dictKey], NpgsqlDbType.Varchar);
                        command.Parameters.Add(dbParam);
                    }

                    reader = command.ExecuteReader(CommandBehavior.CloseConnection);
                }
                return reader;
            
        }
    }
}
