using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.Scheduler.Ivans
{
    internal class ClaimsPartyInfo
    {
        public int ? ClaimsPartyReferenceNumber { get; set; }
        public string ? ClaimsPartyRoleCd { get; set; }
        public string ? Involvementdesc { get; set; }
        public string ? ReportedBy { get; set; }
        public string ? ReportedDate { get; set; }
    }
}
