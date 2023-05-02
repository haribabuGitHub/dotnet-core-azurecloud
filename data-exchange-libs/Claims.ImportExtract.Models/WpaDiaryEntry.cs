
namespace Claims.ImportExtract.Models
{
    public class WpaDiaryEntry
    {
        public string? LegacyUniqueIdentifier { get; set; }
        public int AttFormCode { get; set; }
        public int AttFormScrty { get; set; }
        public int AttParentCode { get; set; }
        public int AttSecRecId { get; set; }
        public int AutoId { get; set; }
        public bool DiaryDeleted { get; set; }
        public bool DiaryVoid { get; set; }
        public double EstimateTime { get; set; }
        public bool NotifyFlag { get; set; }
        public bool RouteFlag { get; set; }
        public int EntryId { get; set; }
        public string? EntryName { get; set; }
        public string? EntryNotes { get; set; }
        public string? CreateDate { get; set; }
        public string? CompleteTime { get; set; }
        public string? CompleteDate { get; set; }
        public int Priority { get; set; }
        public bool StatusOpen { get; set; }
        public bool AutoConfirm { get; set; }
        public string? ResponseDate { get; set; }
        public string? Response { get; set; }
        public string? AssignedUser { get; set; }
        public string? AssigningUser { get; set; }
        public string? AssignedGroup { get; set; }
        public bool IsAttached { get; set; }
        public string? AttachTable { get; set; }
        public int AttachRecordid { get; set; }
        public string? Regarding { get; set; }
        public bool TeTracked { get; set; }
        public string? TeStartTime { get; set; }
        public string? TeEndTime { get; set; }
        public double TeTotalHours { get; set; }
        public double TeExpenses { get; set; }
        public string? CompletedByUser { get; set; }
        public bool AutoLateNotify { get; set; }
        public bool NonRouteFlag { get; set; }
        public bool NonRollFlag { get; set; }
        public string? CalledBy { get; set; }
        public int IssuePeriod { get; set; }
        public int IssueTillDays { get; set; }
        public string?[]? ActivityList { get; set; }
        public string? EmailNotifyFlag { get; set; }
        public string? AddedByUser { get; set; }
        public string? UpdatedByUser { get; set; }
        public string? DttmRcdAdded { get; set; }
        public string? DttmRcdLastUpd { get; set; }
        public int DIARYSTATUS { get; set; }
        public SysExData? sysExData { get; set; }

    }
   
}
