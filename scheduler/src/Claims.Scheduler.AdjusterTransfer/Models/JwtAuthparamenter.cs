using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.Scheduler.AdjusterTransfer.Models
{
    public class JwtAuthparamenter
    {
        public string ClientId { get; set; }
        public string DsnName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string RiskmasterBaseUrl { get; set; }
        public Double TimeOut { get; set; }
        public string LanguageCode { get; set; }
    }
}
