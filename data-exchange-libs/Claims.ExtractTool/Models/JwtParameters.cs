using System;

namespace Claims.ExtractTool.Models
{
    public class JwtParameters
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
