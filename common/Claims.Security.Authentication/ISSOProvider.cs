using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Security.Authentication
{
    interface ISSOProvider
    {
        string AdminPwd { get; set; }
        string AdminUserName { get; set; }
        string ConnectionString { get; set; }
        string ConnectionType { get; set; }
        string HostName { get; set; }
        bool IsEnabled { get; set; }
        int ProviderID { get; set; }
    }
}
