using Claims.Db;
using Claims.Models;
using Claims.Security;
using ImportTool.API.ImportTool.Infrastructure.Application;
using ImportTool.Application.Models;
using ImportTool.Infrastructure.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ImportTool.API.Helpers
{
    public class PostgreHelper: IPostgreHelper
    {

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
            PostgreAction postgreAction = new PostgreAction(logger, userLogin, configKeys, connectionStringKeys);
            return postgreAction.CreatePostgreTables(dicParm);
        }
    }
}
