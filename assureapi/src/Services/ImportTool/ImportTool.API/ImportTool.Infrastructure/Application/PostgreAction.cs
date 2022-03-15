using Claims.Models;
using Claims.Security;
using ImportTool.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ImportTool.API.ImportTool.Infrastructure.Application
{
    public class PostgreAction
    {

        private readonly ConnectionStrings _connectionStringKeys;
        private readonly UserLogin _userLogin = null;
        private readonly ILogger _logger = null;
        private readonly IConfiguration _configKeys;


        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreAction"/> class.
        /// </summary>
        /// <param name="logger">logger.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        public PostgreAction(ILogger logger, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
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
            PostgreQuery objPostgreQuery = new PostgreQuery(_logger, _userLogin, _configKeys, _connectionStringKeys);
            
            return objPostgreQuery.CreateTables(postgreParm);
        }

    }
}
