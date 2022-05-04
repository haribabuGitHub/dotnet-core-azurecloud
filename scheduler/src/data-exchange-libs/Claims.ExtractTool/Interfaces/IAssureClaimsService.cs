using System.Net.Http;
using System.Threading.Tasks;

namespace Claims.ExtractTool.Interfaces
{
    public interface IAssureClaimsService
    {
        Task<T> CallAssureClaimsAPI<T>(string uri, HttpMethod method, object data = null);
        Task<T> CallRiskmasterAPI<T>(string uri, HttpMethod method, object data = null);
    }
}
