namespace Claims.Scheduler
{
    using Claims.Db;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using System.Collections.Generic;

    public class MTConnectionStringProvider : ISchedulerConnectionStringProvider
    {
        private static Dictionary<int, ConnectionStrings> mtConnectionStrings;

        public MTConnectionStringProvider(IConfiguration configuration)
        {
            if (mtConnectionStrings == null)
            {
                LoadConnectionStrings(configuration);
            }
        }

        private static void LoadConnectionStrings(IConfiguration configuration)
        {
            mtConnectionStrings = new Dictionary<int, ConnectionStrings>();
            string mtConnctionString = configuration.GetValue<string>("rmATenantSecurity");
            using DbReader dBReader = DbFactory.ExecuteReader(mtConnctionString, "SELECT CD.Client_id, CD.RMXSecurity, CD.SessionDataSource, CD.ViewDataSource, CD.TaskManagerDataSource, CD.HistoryDataSource FROM CLIENT_DETAIL CD JOIN CLIENT C ON CD.CLIENT_ID = C.CLIENT_ID");
            while (dBReader.Read())
            {
                ConnectionStrings connection = new ConnectionStrings
                {
                    RMXSecurity = dBReader.GetString("RMXSecurity"),
                    SessionDataSource = dBReader.GetString("SessionDataSource"),
                    ViewDataSource = dBReader.GetString("ViewDataSource"),
                    TaskManagerDataSource = dBReader.GetString("TaskManagerDataSource"),
                    HistoryDataSource = dBReader.GetString("HistoryDataSource"),
                };
                mtConnectionStrings.Add(dBReader.GetInt("Client_id"), connection);
            }
        }

        public Dictionary<int, ConnectionStrings> GetConnectionStrings()
        {
            return mtConnectionStrings;
        }
    }
}