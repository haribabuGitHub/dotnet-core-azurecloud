namespace Claims.ExtractTool.Models
{
    public class AppSettingsConfig
    {
        public string AssureClaimsBaseUrl { get; set; }
        public string RiskmasterBaseUrl { get; set; }          
        public double HttpClientTimeOut { get; set; }
        public string OutputLogDirectory { get; set; }

    }
}
