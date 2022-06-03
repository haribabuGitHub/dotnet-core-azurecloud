using System.Collections.Generic;

namespace ImportTools.Models
{
    public class AppsettingsConfig
    {
        public double HttpClientTimeOut { get; set; }
        public string rmAApiUrl { get; set; }
        public string filedownloadpath { get; set; }
        
        
    }
    public static class Globals
    {
        public static string StagingDatabaseName { get; set; }
        
        public static Dictionary<string, ProcessLogObject> ProcessLogList{ get;set; }
        public static string OptionSetFile { get; set; }

        public static string StagingConnectionString { get; set; }
        public static bool IsSilentmode { get; set; }
        public static bool DataVerification { get; set; }
        
        public static ImportToolsOptionset ImportToolsOptionset { get; set; }
        public const string ImportErrors = "importerrors";
        public const string ImportWarnings = "importwarnings";
        public const string ProcessLog = "processlog";
        public const string ValidationErrors = "validationerrors";
        public static string Inputfilename { get; set; }

        public static int importerrorcount { get; set; }
        public static int importwarningcount { get; set; }
        public static int validationerrorcount { get; set; }

        
        public static string FileFormat { get; set; }
        public static string FileName { get; set; }
        public static string ImportType { get; set; }
        public static bool IndexCreated { get; set; }

        public static MappingConfigMetadataContent Metadata { get; set; }
        public static List<MappingConfigField> RawConfig { get; set; }
       
        public static bool ImportTaskSpecific { get; set; }
        public static string ClientId { get; set; }
        public static string FileLocation { get; set; }
        public static string FileLocationType { get; set; }
        public static string AuthToken { get; set; }
        public const string Audience = "rmAUXTools";
        public static string DSNName { get; set; }
        public static string UserName { get; set; }
        public static string Password { get; set; }
        public static AppsettingsConfig appsettingsConfig { get; set; }
        public static int JobId { get; set; }
        public static int OptionSetId { get; set; }
        public static string FieldMappingfile { get; set; }

        public static bool UseBRS { get; set; }

        public static string DatabaseType { get; set; }

        public static string RiskmasterAPI { get; set; }
        public static string ClaimsAPI { get; set; }
        public static string HTTPClientTimeOut { get; set; }
        public static string ImportToolFileDownLoadPath { get; set; }

        public static string S3Bucket { get; set; }
        public static string S3Region { get; set; }

        public static string S3FileLocation { get; set; }

        public static string S3AccessKey { get; set; }
        public static string S3SecretKey { get; set; }

        public static Microsoft.Extensions.Logging.ILogger Logger { get; set; }

    }
}
