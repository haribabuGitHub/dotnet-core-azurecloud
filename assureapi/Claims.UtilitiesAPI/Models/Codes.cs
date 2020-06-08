using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Claims.UtilitiesAPI.Models
{
    public class Codes
    {
        public int Id { get; set; }
        public string ShortCode { get; set; }
        public string Desc { get; set; }
        public string CodeTable { get; set; }
        public string RelatedShortCode { get; set; }
    }
}
