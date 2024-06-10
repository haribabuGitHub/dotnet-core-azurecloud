using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.Scheduler.AdjusterTransfer.Interface
{
    public interface IRiskmasterApiCall
    {
        public dynamic CallRiskmasterAPI(string sUrl, string methodtype, dynamic inputobject, string tokenkey, string baseurl, int ClientId);
    }
}
