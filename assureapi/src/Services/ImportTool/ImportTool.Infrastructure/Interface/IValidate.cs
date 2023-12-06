using Claims.Models;
using Claims.Security;
using ImportTool.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ImportTool.Infrastructure.Interface
{
    public interface IValidate
    {
        /// <summary>
        /// Validate Data for Import Tool.
        /// </summary>
        /// <param name="inputobject">inputobject</param>
        /// <param name="logger">logger.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns></returns>
        public ValidateDataModel ImportToolValidateData(ValidateDataModel inputobject, ILogger logger, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys);
    }
}
