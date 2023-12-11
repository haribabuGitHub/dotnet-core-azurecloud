using Claims.Models;
using Claims.Security;
using ImportTool.Application.Models;
using ImportTool.Infrastructure.Application;
using ImportTool.Infrastructure.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ImportTool.API.Helpers
{
    public class ValidateDataHelper : IValidate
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
        public ValidateDataModel ImportToolValidateData(ValidateDataModel inputobject, ILogger logger, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            
            return ValidateData.DataValidation(inputobject, userLogin, configKeys, connectionStringKeys);
        }
    }
}
