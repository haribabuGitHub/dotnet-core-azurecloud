using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Models
{
    public class SecurityModel
    {
        public string SecurityKey { get; set; }
        public string Token { get; set; }
    }

    public class AppSettings
    {
        public string Secret { get; set; }
    }
}
