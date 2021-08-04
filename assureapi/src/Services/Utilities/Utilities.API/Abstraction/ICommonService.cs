using Claims.Security;

namespace Utilities.API
{
    public interface ICommonService
    {
        public string ProcessRequest(string xmlRequest, UserLogin userLogin);
    }
}