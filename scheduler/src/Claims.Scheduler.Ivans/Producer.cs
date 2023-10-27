using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.Scheduler.Ivans
{
    internal class Producer
    {
        [JsonProperty("contractcode")]
        public string? ContractCode { get; set; }

        public Producer()
        {
            this.ContractCode = "ivans_test";
            
        }
    }
}
