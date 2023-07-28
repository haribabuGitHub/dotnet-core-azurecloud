using Claims.Security;

namespace Claims.Infrastructure
{
    public interface IBusinessAdaptor
    {
        /// <summary>
        /// Sets security context (i.e. user and login) into the business adaptor.
        /// </summary>
        /// <param name="userLogin">Authenticated Riskmaster.Security.userLogin object for use by the business adaptor.</param>
        void SetSecurityInfo(UserLogin userLogin);
    }
}