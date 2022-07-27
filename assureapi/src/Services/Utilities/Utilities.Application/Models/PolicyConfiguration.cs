namespace Utilities.Application.Models
{
    public class PolicyConfigurationModel : ViewModel
    {
        public bool UsePolicyInterface { get; set; }
        public bool IsFinancialkeyPolicyType { get; set; }
        public bool AllowPolicySearch { get; set; }
        public bool NoReqFieldsForPolicySearch { get; set; }
        public int PolicySearchCount { get; set; }
        public bool UseCodeMapping { get; set; }
        public bool UploadCheckTotal { get; set; }
        public bool AllowAutoLogin { get; set; }
        public bool EnableTPAAccess { get; set; }
        public int SearchExternalPolicy { get; set; }
        public bool ShowMediaViewButton { get; set; }
        public bool OpenPointPolicy { get; set; }
    }
}
