using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Claims.Scheduler.Ivans
{
    internal class GeneralPartyInfo
    {
        public Address ? Address { get; set; }
        public string ? Commercialname { get; set; }
        public Communication ? Communication { get; set; }
        public Name ? Name { get; set; }
    }
}
