using MongoDB.Driver.Core.Misc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.Scheduler.Ivans
{
    internal class Root
    {
        
        public string ? ClaimNumber { get; set; }
        public string ? ClaimReportedDt { get; set; }
        public string ? ClaimStatusCd { get; set; }
        public List<ClaimantParty>? ClaimantParties { get; set; }
        public string? ClaimsActivityCd { get; set; }
        
      
    }
}
