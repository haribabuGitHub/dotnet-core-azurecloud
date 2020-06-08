using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Claims.UtilitiesAPI.Models
{
    public class RMAdaptors
    {
        public string Name { get; set; }

        public string Assembly { get; set; }

        public string Class { get; set; }

        public string Method { get; set; }

        public bool BypassSecurity { get; set; }

        public bool trustedonly { get; set; }
    }
}
