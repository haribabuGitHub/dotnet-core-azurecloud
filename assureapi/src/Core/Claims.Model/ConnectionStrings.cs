using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Models
{
    public class ConnectionStrings
    {
        
        public string RMXSecurity { get; set; }
        
        public string SessionDataSource { get; set; }
        
        public string ViewDataSource { get; set; }
        
        public string TaskManagerDataSource { get; set; }
        
        public string ThirdPartyDataSource { get; set; }
        
        public string HistoryDataSource { get; set; }
        
        public string MDADataSource { get; set; }
 
        public string ReportServer_ConnectionString { get; set; }

        public string RMXStagingDataSource { get; set; }

        public string StagingDataSource { get; set; }

        public string AccessStagingDataSource { get; set; }
    }
}