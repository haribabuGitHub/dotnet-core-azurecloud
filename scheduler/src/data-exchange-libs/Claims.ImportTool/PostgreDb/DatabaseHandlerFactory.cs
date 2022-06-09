

namespace Claims.Postgre
{
    public class DatabaseHandlerFactory
    {
         readonly string  connectionString;

        public DatabaseHandlerFactory(string connectionStringValue)
        {
            connectionString = connectionStringValue;
        }

        public IDatabaseHandler CreateDatabase()
        {
            IDatabaseHandler database;

            database = new NpgSqlDataAccess(connectionString);
            return database;
        }
    }
}

