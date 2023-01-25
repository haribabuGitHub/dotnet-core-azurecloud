namespace Claims.Scheduler.HistoryTrackingScheduler.Models
{
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using System;

    public class AppGlobal
    {
        public int JobId { get; internal set; }

        public IConfiguration ConfigJson { get; set; }

        public ConnectionStrings ConnectionStrings { get; set; }

        public string User { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string DSN { get; set; } = string.Empty;

        public string DBOUserId { get; set; } = string.Empty;


        public string CDCAdminUID { get; set; } = string.Empty;

        public string CDCAdminPwd { get; set; } = string.Empty;
        public string ClaimsDBConnstring { get; set; } = string.Empty;

        public string ClaimsAdminConnstring { get; set; } = string.Empty;

        /// <summary>
        /// Gets an ADO.Net based Admin Tracking connection string
        /// </summary>
        public string ClaimsAdminADONetConnString
        {
            get
            {
                return Common.TranslateConnectionStringToNative(ClaimsAdminConnstring, this);
            }
        }

        /// <summary>
        /// Gets an ADO.Net based for History Tracking connection string
        /// </summary>
        public string ClaimsHistADONetConnString => Common.TranslateConnectionStringToNative(this.ConnectionStrings.HistoryDataSource, this);

        public string RMDatabaseName { get; set; } = string.Empty;


        public eDatabaseType DatabaseType { get; set; } = 0;

        public bool IsSilentMode { get; set; } = false;

        public bool IsError { get; set; } = false;

        public int RMDatabaseId { get; set; } = 0;

        public string SubTaskValue { get; set; } = string.Empty;

        public int ClientId { get; set; } = 0;

        public ILogger Logger { get; set; } = null;
        public UserLogin UserLogin { get; set; }

        public string GlobalString(string resourceKey) => $" {Globalization.GetString(resourceKey, UserLogin.ClientId, UserLogin.objUser.NlsCode.ToString())} ";

        public void Log(string resourceKey, Mode currentMode) => Logger.LogInformation($"{(currentMode == Mode.Status ? "0 ^*^*^" : "1001 ^*^*^")} {GlobalString(resourceKey)}");
        public void LogMessage(string message, Mode currentMode) => Logger.LogInformation($"{(currentMode == Mode.Status ? "0 ^*^*^" : "1001 ^*^*^")} {message}");

        public string SecurityDSN() => ConnectionStrings.RMXSecurity;
    }
}
