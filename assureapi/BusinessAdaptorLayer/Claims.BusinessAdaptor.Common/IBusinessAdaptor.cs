using Claims.Security;
using Claims.Common;
using Microsoft.Extensions.Configuration;
using Claims.Models;
using Microsoft.Extensions.FileProviders;

namespace Claims.BusinessAdaptor.Common
{
    /// <summary>
    /// Interface for communication from the common web service into the business adaptor.
    /// All business adaptors must implement this interface.
    /// </summary>
    public interface IBusinessAdaptor
    {

        /// <summary>
        /// Sets security context (i.e. user and login) into the business adaptor.
        /// </summary>
        /// <param name="userLogin">Authenticated Riskmaster.Security.userLogin object for use by the business adaptor.</param>
        void SetSecurityInfo(UserLogin userLogin, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, IFileProvider fileProvider = null);
    }
}
