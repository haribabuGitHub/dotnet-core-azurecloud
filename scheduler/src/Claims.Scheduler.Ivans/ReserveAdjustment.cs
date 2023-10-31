using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class ReserveAdjustment
    {
        [JsonProperty("reserveAdjustmentAmount")]
        public double? ReserveAdjustmentAmount { get; set; }
        [JsonProperty("reserveAdjustmentDt")]
        public string? ReserveAdjustmentDt { get; set; }
    }
}
