using Claims.Db;
using Claims.Models;
using Claims.Security;
using Claims.Settings;
using ImportTool.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Text;
using System.Linq;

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
            int resultdFag = 0;
            Int64 count = 0;
            string sqlCmd;
            StringBuilder sb = new StringBuilder();
            string columnindexcreation;
            foreach (var tableStr in postgreParm.ReqBody) 
            { 
                try 
                {
                    //sbose34 changes for RMA-100724 -start
                    sqlCmd = string.Empty;
                    sb.Clear();
                    columnindexcreation = string.Empty;
                    
                    if (tableStr.ContainsKey("indexandcolumncreation"))
                    {
                        columnindexcreation = tableStr["indexandcolumncreation"];
                    }

                    if(columnindexcreation=="yes")
                    {
                        sqlCmd = string.Format("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '" + tableStr["Table"] + "'");
                        count = ((Int64)database.GetScalarValue(sqlCmd, System.Data.CommandType.Text, null));

                        if (count == 1)
                        {
                            sqlCmd = string.Format("DROP TABLE " + tableStr["Table"]);
                            database.ExecuteNonQuery(sqlCmd, System.Data.CommandType.Text, null);
                        }
                        string[] str = { "id", "dsnname", "clientid", "jobid", "validatingmachineid", "importingmachineid", "validationdone", "isvalidating", "isvalidobject", "recordimported", "isimporting", "importwarning", "importerror", "claimrefid" };
                        string datatype = "character varying";

                        foreach (var item in str.AsQueryable().SkipLast(1))
                        {
                            sb.Append(item + " ");
                            sb.Append(datatype + ",");
                        }

                        sb.Append(str.AsQueryable().Last() + " ");
                        sb.Append(datatype + ") ");

                        sqlCmd = string.Format("CREATE TABLE " + tableStr["Table"] + " (data jsonb,{0}",sb);
                        resultdFag = database.ExecuteNonQuery(sqlCmd, System.Data.CommandType.Text, null);
                        foreach (var item in str)
                        {
                            sqlCmd = string.Empty;
                            sqlCmd = "CREATE INDEX IDX_" + item + "_" + tableStr["Table"] + " ON " + tableStr["Table"] + "(" + item + ")";
                            resultdFag = database.ExecuteNonQuery(sqlCmd, System.Data.CommandType.Text, null);
                        }
                    }
                    else
                    {
                        sqlCmd = "Create table " + tableStr["Table"] + "(data jsonb)";
                        resultdFag = database.ExecuteNonQuery(sqlCmd, System.Data.CommandType.Text, null);
                    }
                    //sbose34 changes for RMA-100724-end
                    if (resultdFag == -1)
                    {
                        resultStatus = true;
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
