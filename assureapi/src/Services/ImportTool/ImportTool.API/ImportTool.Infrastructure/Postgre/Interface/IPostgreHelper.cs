using Claims.Models;
using Claims.Security;
using ImportTool.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Dynamic;

namespace ImportTool.Infrastructure.Interface
{
  public interface IPostgreHelper
    {
        /// <summary>
        /// Createtable.
        /// </summary>
        /// <param name="dicParm">dicParm.</param>
        /// <param name="logger">logger.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns>resultStatus</returns>
        public bool CreateTables(PostgreTables dicParm, ILogger logger, UserLogin userLogin,IConfiguration configKeys, ConnectionStrings connectionStringKeys);
    }
}
