using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Claims.Scheduler.Ivans
{
    internal class ClaimantParty
    {
        public ClaimsPartyInfo ? ClaimsPartyInfo { get; set; }
        public ClaimsInjury ? ClaimsInjury { get; set; }
        public GeneralPartyInfo ? GeneralPartyInfo { get; set; }
    }
}
