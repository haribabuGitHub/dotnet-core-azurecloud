using Claims.ExtractTool.Interfaces;
using Claims.ImportExtract.Models;
using System.Collections.Generic;
using Claims.Models;
using Microsoft.Extensions.Configuration;
namespace Claims.ExtractTool.Models
{
    public class Globals
    {
        public string OptionSetFile { get; set; }
        public string MappingFile { get; set; }
        public string ProcessLogFileName { get; set; }
        public string ValidationLogFileName { get; set; }
        public string InformationLogFileName { get; set; }
        public bool IsSilentmode { get; set; }
        public string OptionsetJson { get; set; }
        public List<ExtractOptionset> OptionSetCollection { get; set; }
        public ExtractOptionset OptionSet { get; set; }
        public string Module { get; set; }
        public AppSettingsConfig AppSettings { get; set; }
        public ExtractToolOptions ExtractToolOptions { get; set; }
        public string ClientId { get; set; }
        public string EncryptedClientId { get; set; }
        public string FileLocation { get; set; }
        public string FileLocationDetails { get; set; }
        public string FileLocationType { get; set; }
        public string AuthToken { get; set; }
        public const string Audience = "rmAUXTools";
        public string DSN { get; set; }
        public string UserName { get; set; }
        public string UserId { get; set; }
        public string LanguageCode { get; set; }
        public string Password { get; set; }
        public int JobId { get; set; }
        public string OptionSetId { get; set; }       
        public string SubModule { get; set; }
        public string OutputFileName { get; set; }
        public string JobDirectory { get; set; }
        public string S3Bucket { get; set; }
        public string S3Region { get; set; }
        public string S3AccessKey { get; set; }
        public string S3SecretKey { get; set; }
        public string SftpServer { get; set; }
        public string SftpUserId { get; set; }
        public string SftpPass { get; set; }
        public string SftpFolder { get; set; }
        public int TotalRows { get; set; }
        public const string IgnoreFieldInExtract = "IgnoreFieldInExtract";
        public bool TimeStampAppendedToFile { get; set; }
        public delegate IFormatterService FormatterServiceResolver(string exportType);        
        public List<FileDetails> ExtractFileDetails { get; set; }
        
        /// <summary>
        /// to Temporarily store the process log untill log service is initialized
        /// </summary>
        public List<string> ProcessLogCollection { get; set; }
        
        /// <summary>
        /// to Temporarily store the validation log untill log service is initialized
        /// </summary>
        public List<string> ValidationLogCollection { get; set; }
        /// <summary>
        /// Sets the current export format like FIXEDLENGTH,EXCEL,CSV or JSON
        /// </summary>
        public string CurrentExportFormat { get; set; }
        public string TimeStamp { get; set; }
        /// <summary>
        /// Sets true if request came through API
        /// </summary>
        public bool IsAPIExport { get; set; }
        /// <summary>
        /// holds the response, processlogs and validationlogs data
        /// </summary>
        public Dictionary<string, ExtractToolResponse> APIResponse { get; set; }

        /// <summary>
        /// Stores the instance of current mapping object from mapping collection
        /// </summary>
        public Mapping CurrentMappingObject { get; set; }

        /// <summary>
        /// Completion Codes for Exytract Tool through out execution. if error code failure is added ateleast once by any of the routines, we will amrk the execution as error in job staus.
        /// </summary>
        public List<SchedulerJobStatusCodes> ExtractToolCompletionCodes { get; set; } = new List<SchedulerJobStatusCodes>();
        public List<string> ExtractValidationLogKeys { get; set; } = new List<string>{"preExtractValidationLogs", "postExtractValidationLogs"};
        public List<string> ExtractInformationLogKeys { get; set; } = new List<string>{ "preExtractInformationLogs", "postExtractInformationLogs" };
		public ConnectionStrings ConnectionStrings { get; set; }
        public IConfiguration Configuration { get; set; }
		/// <summary>
        /// Gets or Sets the Last Run Date For the Option Set.
        /// </summary>
    }

}
