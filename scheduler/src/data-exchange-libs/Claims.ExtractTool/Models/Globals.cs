using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
#pragma warning disable S1118 // Utility classes should not have public constructors
    public class Globals
#pragma warning restore S1118 // Utility classes should not have public constructors
    {        
        public static string OptionSetFile { get; set; }
        public static string MappingFile { get; set; }
        public static string ProcessLogFileName { get; set; }
        public static string ValidationLogFileName { get; set; }        
        public static bool IsSilentmode { get; set; }        
        public static string OptionsetJson { get; set; }
        public static Optionset OptionSet { get; set; }
        public static string Module { get; set; }
        public static AppSettingsConfig AppSettings { get; set; }
        public static ExtractToolOptions ExtractToolOptions { get; set; }
        public static string ClientId { get; set; }
        public static string FileLocation { get; set; }
        public static string FileLocationDetails { get; set; }        
        public static string FileLocationType { get; set; }
        public static string AuthToken { get; set; }
        public const string Audience = "rmAUXTools";
        public static string DSN { get; set; }
        public static string UserName { get; set; }
        public static string Password { get; set; }        
        public static int JobId { get; set; }
        public static string OptionSetId { get; set; }
        public static List<string> ProcessLogCollection { get; set; }
        public static List<string> ValidationLogCollection { get; set; }
        public static string SubModule { get; set; }
        public static string OutputFileName { get; set; }
        public static string SubDirForLog { get; set; }
        public static string S3Bucket { get; set; }
        public static string S3Region { get; set; }
        public static string S3AccessKey { get; set; }
        public static string S3SecretKey { get; set; }
        public static string SftpServer { get; set; }
        public static string SftpUserId { get; set; }
        public static string SftpPass { get; set; }
        public static string SftpFolder { get; set; }
        public static int TotalRows { get; set; }
    }
}
