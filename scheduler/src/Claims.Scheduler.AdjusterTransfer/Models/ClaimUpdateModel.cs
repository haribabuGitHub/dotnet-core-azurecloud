using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.Scheduler.AdjusterTransfer.Models
{
        public class ClaimUpdateModel
    {
            public string claimIds { get; set; }
            public string fromAdjusterId { get; set; }
            public string toAdjusterId { get; set; }
            public string curAdjClaimKey { get; set; }
            public string futureAdjusterId { get; set; }
            public string trnsfrOpnDiaries { get; set; }
            public string trnsfrCloseDiaries { get; set; }
            public string trnsfrEventDiaries { get; set; }
            public int rowId { get; set; }
        public bool IsfromTask { get; set; }          
            public string adjRowId { get; set; }
            public int futureAdjRmLoginId { get; set; }
    }
}
