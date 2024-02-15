using Claims.Models;
using System.Collections.Generic;

namespace ImportTools.Models
{
    public class ImportToolsOptionset
    {
        public bool MigrationImport { get; set; }
        
        public string OptionsetName { get; set; }
        public bool AllowParallelProcessing { get; set; }
        public string ImportTaskType { get; set; }
        public Codes FileFormat { get; set; }
        public Codes ModeType { get; set; }
        public string ImportType { get; set; }
        public string FileName { get; set; }
        public string UploadId { get; set; }

        public bool BypassScriptEditor { get; set; }
        public bool BypassActivityLogs { get; set; }
        public bool PerformDataVerification { get; set; }
        public bool DiaryNotificationToAdj { get; set; }
        public bool DiaryNotificationToUser { get; set; }
        public List<UserGroup> DiaryUser { get; set; }
        public int ExcludedProcessorCount { get; set; }
        public string SupplementalMappingType { get; set; }
    }
    public class Codes
    {
        public int Id { get; set; }
        public string ShortCode { get; set; }
        public string Desc { get; set; }
        public string CodeTable { get; set; }
        public string RelatedShortCode { get; set; }
    }
   
}
