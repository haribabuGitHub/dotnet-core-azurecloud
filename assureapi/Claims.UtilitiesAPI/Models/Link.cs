using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Claims.UtilitiesAPI.Models
{
    public class Link
    {
        public string Href { get; set; }

        public string Rel { get; set; }
        public string Method { get; set; }
        public int RecordId { get; set; }

        public object Schema { get; set; }

        public string Title { get; set; }
    }
}