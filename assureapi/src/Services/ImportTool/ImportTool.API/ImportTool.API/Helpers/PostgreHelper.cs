using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Claims.Settings;
using ImportTool.Application.Models;
using ImportTool.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;

namespace ImportTool.API.Helpers
{
    public class PostgreHelper: IPostgreHelper
    {
         DBManager database;

        /// <summary>
        /// Create postGre tables .
        /// </summary>
        /// <param name="dicParm">dicParm.</param>
        /// <param name="logger">logger.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns>resultStatus.</returns>
        public bool CreateTables(PostgreTables dicParm, ILogger logger, UserLogin userLogin,IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            this.PostgreDatabaseInitilize( userLogin, configKeys, connectionStringKeys);
            bool resultStatus=false;

            foreach (var tableStr in dicParm.ReqBody)
            {
                try
                {
                    string tableName = tableStr["Table"];
                    string sqlCmd = "Create table " + tableName + "(data jsonb)";
                    int resultdFag = database.ExecuteNonQuery(sqlCmd, System.Data.CommandType.Text, null);
                    if (resultdFag == -1)
                    {
                        resultStatus = true;
                    }
                }
                catch(Exception ex)
                {
                    if (ex.Message.Contains("42P07"))
                    {
                        logger.LogError(ex, ex.Message);
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return resultStatus;
        }

        private void PostgreDatabaseInitilize(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string m_sConnectionString = userLogin.objRiskmasterDatabase.ConnectionString;
            SysSettings objSettings = new SysSettings(m_sConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
            string StagingConnectionString = objSettings.ImportToolStagingConnectionStr;
            string StagingDatabaseName = objSettings.ImportToolStagingDatabase;
            database= new DBManager(StagingConnectionString + "Database=" + StagingDatabaseName);
        }
    }
}
