using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClaimsAPI.Models
{
    public class LinkObject
    {
        public LinkObject(string href)
        {
            this.Href = href;
        }
        public string Href { get; set; }
    }
}
