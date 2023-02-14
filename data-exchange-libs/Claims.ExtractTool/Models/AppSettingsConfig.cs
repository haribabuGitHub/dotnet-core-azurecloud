namespace Claims.ExtractTool.Models
{
    public class AppSettingsConfig
    {
        public string AssureClaimsSearchUrl { get; set; }
        public string RiskmasterBaseUrl { get; set; }          
        public double HttpClientTimeOut { get; set; }
        public string OutputLogDirectory { get; set; }
		public string DataAnalyticsUrl { get; set; }

    }
}
