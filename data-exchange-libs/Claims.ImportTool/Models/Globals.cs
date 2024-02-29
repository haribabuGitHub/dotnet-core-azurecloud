using Claims.Models;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ImportTools.Models
{
    public class AppsettingsConfig
    {
        public double HttpClientTimeOut { get; set; }
        public string rmAApiUrl { get; set; }
		public string claimsApiUrl { get; set; }
        public string filedownloadpath { get; set; }


    }
    //sbose34 makes global class static to non static
    public class Globals
    {
        public string StagingDatabaseName { get; set; }

        public ConcurrentDictionary<string, ProcessLogObject> ProcessLogList { get; set; }
        
        public string OptionSetFile { get; set; }

        public string StagingConnectionString { get; set; }
        public bool IsSilentmode { get; set; }
        public bool DataVerification { get; set; }

        public dynamic ImportToolsOptionset { get; set; }

        public string Mode { get; set; } //sbose34 changes for 100727
        public const string ImportErrors = "importerrors";
        public const string ImportWarnings = "importwarnings";
        public const string ProcessLog = "processlog";
        public const string ValidationErrors = "validationerrors";
        public const string ValidationWarnings = "validationwarnings";
        public string Inputfilename { get; set; }
        public string UploadId { get; set; }
        public int importerrorcount { get; set; }
        public int importwarningcount { get; set; }
        public int validationerrorcount { get; set; }


        public string FileFormat { get; set; }
        public string FileName { get; set; }
        public string ImportType { get; set; }

        public string ImportTaskType { get; set; }

        public dynamic OptionsetName { get; set; }

        public dynamic PerformDataVerification { get; set; }

        public bool AllowParallelProcessing { get; set; }

        public int ExcludedProcessorCount { get;set; }

        public bool IndexCreated { get; set; }

        public MappingConfigMetadataContent Metadata { get; set; }
        public List<MappingConfigField> RawConfig { get; set; }

        //sbose34 added for RMA-RMA-99987 -start
        public HeaderMappingConfigMedataContent HeaderMetadata { get; set; }
        public TrailerMappingConfigMedataContent TrailerMetadata { get; set; }
        public List<MappingConfigField> HeaderRawConfig { get; set; }
        public List<MappingConfigField> TrailerRawConfig { get; set; }

        public List<MappingConfigField> DynamicSupplementals { get; set; } = new List<MappingConfigField>();
        //sbose34 added for RMA-RMA-99987 -end

        public bool ImportTaskSpecific { get; set; }
        public string ClientId { get; set; }
        public string FileLocation { get; set; }
        public string FileLocationType { get; set; }
        public string ReadFileFrom { get; set; }
        public string AuthToken { get; set; }
        public const string Audience = "rmAUXTools";
        public string DSNName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public AppsettingsConfig appsettingsConfig { get; set; }
        public int JobId { get; set; }
        public int OptionSetId { get; set; }
        public string FieldMappingfile { get; set; }

        public bool UseBRS { get; set; }

        public string DatabaseType { get; set; }

        public string RiskmasterAPI { get; set; }
        public string ClaimsAPI { get; set; }
        public string HTTPClientTimeOut { get; set; }
        public string ImportToolFileDownLoadPath { get; set; }

        public Microsoft.Extensions.Logging.ILogger Logger { get; set; }

        public string S3Bucket { get; set; }
        public string S3Region { get; set; }

        public string S3FileLocation { get; set; }

        public string S3AccessKey { get; set; }
        public string S3SecretKey { get; set; }
        public string LanguageCode { get; set; }
        public bool DiaryNotificationToAdj { get; set; }
        public bool DiaryNotificationToUser { get; set; }
        public List<UserGroup> DiaryUser { get; set; }
        public ImportToolDataModel ImportToolDataModel { get; set; }
        public int Detailscount { get; set; } = -1;
        public List<IDictionary<string, dynamic>> DetailsJson { get; set; }

        public string SupplementalMappingType { get; set; }

        public List<FieldMapping> FieldsMapping { get; set; }

        public string ImportToolAPI { get; set; }
        public string AssureClaimsFileUploadAPI { get; set; }

    }
}
