using ElasticSearchAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Services
{
    public interface ISecurityService
    {
        SecurityModel Authenticate(string securityKey, dynamic configModel);
    }
}
