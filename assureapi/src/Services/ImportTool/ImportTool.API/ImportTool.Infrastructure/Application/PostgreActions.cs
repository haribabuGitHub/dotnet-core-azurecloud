using Claims.Db;
using Claims.Models;
using Claims.Security;
using Claims.Settings;
using ImportTool.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;

namespace ImportTool.Infrastructure.Application
{
    public class PostgreActions
    {
        DBManager database;
        private readonly ConnectionStrings _connectionStringKeys;
        private readonly UserLogin _userLogin = null;
        private readonly ILogger _logger = null;
        private readonly IConfiguration _configKeys;


        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreActions"/> class.
        /// </summary>
        /// <param name="logger">logger.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        public PostgreActions(ILogger logger, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            _logger = logger;
            _userLogin = userLogin;
            _configKeys = configKeys;
            _connectionStringKeys = connectionStringKeys;
        }
        /// <summary>
        /// CreateTables
        /// </summary>
        /// <param name="postgreParm">postgreParm.</param>
        /// <returns>resultStatus.</returns>
        public bool CreatePostgreTables(PostgreTables postgreParm)
        {
            this.PostgreDatabaseInitilize();
            bool resultStatus = false; 
            int inxflag = 0; 
            foreach (var tableStr in postgreParm.ReqBody)
            {
                try
                {
                    string tableName = tableStr["Table"];
                    string sqlCmd = "Create table " + tableName + "(data jsonb)";
                    int resultdFag = database.ExecuteNonQuery(sqlCmd, System.Data.CommandType.Text, null);
                    string[] str = { "funds", "claimantmmsea", "generalclaims", "clearcheck" }; 
                    int index = Array.IndexOf(str, tableName); 
                    if (index > -1) 
                    { 
                        string sqlCommand = "CREATE INDEX IDX_" +tableName + " ON " + "" + tableName + " USING gin(data)"; 
                        inxflag = database.ExecuteNonQuery(sqlCommand, System.Data.CommandType.Text, null); 
                    } 
                    if (resultdFag == -1 && inxflag == -1) 
                    { resultStatus = true; 
                    } 
                } 
                catch (Exception ex) 
                { 
                    if (ex.Message.Contains("42P07")) 
                    { _logger.LogError(ex, ex.Message); 
                    } 
                    else 
                    {
                        throw;
                    }
                }
            }
            return resultStatus;
        }
        private void PostgreDatabaseInitilize()
        {
            string m_sConnectionString = _userLogin.objRiskmasterDatabase.ConnectionString;
            SysSettings objSettings = new SysSettings(m_sConnectionString, _userLogin.ClientId, _configKeys, _connectionStringKeys);
            string postgreConnectionString = objSettings.ImportToolStagingConnectionStr;
            string postgreDatabaseName = objSettings.ImportToolStagingDatabase;
            database = new DBManager(postgreConnectionString + "Database=" + postgreDatabaseName);
        }
    }
}
