using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClaimsAPI.Models
{
    public class Captcha
    {
        public bool ShowCaptcha { get; set; }
        public string CaptchaImg { get; set; }
        public string Info { get; set; }
    }
}
