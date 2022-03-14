using Claims.Models;
using Claims.Security;
using ImportTool.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Dynamic;

namespace ImportTool.Infrastructure
{
  public interface IPostgreHelper
    {
        /// <summary>
        /// Createtable.
        /// </summary>
        /// <param name="dicParm">dicParm.</param>
        /// <returns>resultStatus</returns>
        public bool CreateTables(PostgreTables dicParm, ILogger logger, UserLogin userLogin,int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys);
    }
}
