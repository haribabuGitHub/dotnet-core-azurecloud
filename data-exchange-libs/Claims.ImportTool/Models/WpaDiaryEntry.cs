using System.Collections.Generic;

namespace ImportTools.Models
{
    public class WpaDiaryEntry 
    {

        public string LegacyUniqueIdentifier { get; set; }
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
        public string EntryName { get; set; }
        public string EntryNotes { get; set; }
        public string CreateDate { get; set; }
        public string CompleteTime { get; set; }
        public string CompleteDate { get; set; }
        public int Priority { get; set; }
        public bool StatusOpen { get; set; }
        public bool AutoConfirm { get; set; }
        public string ResponseDate { get; set; }
        public string Response { get; set; }
        public string AssignedUser { get; set; }
        public string AssigningUser { get; set; }
        public string AssignedGroup { get; set; }
        public bool IsAttached { get; set; }
        public string AttachTable { get; set; }
        public int AttachRecordid { get; set; }
        public string Regarding { get; set; }
        public bool TeTracked { get; set; }
        public string TeStartTime { get; set; }
        public string TeEndTime { get; set; }
        public double TeTotalHours { get; set; }
        public double TeExpenses { get; set; }
        public string CompletedByUser { get; set; }
        //Added by amitosh for QBE Enhacment of OverDue Diary Notify
        public bool AutoLateNotify { get; set; }
        //igupta3 Jira-439
        public bool NonRouteFlag { get; set; }
        public bool NonRollFlag { get; set; }
        public string CalledBy { get; set; }
        public int IssuePeriod { get; set; }
        public int IssueTillDays { get; set; }
        public string[] ActivityList { get; set; }
        public string EmailNotifyFlag { get; set; }
        //JIRA rmA-12160 Raman Bhatia : Start
        //Adding tracking date-time columns
        public string AddedByUser { get; set; }
        public string UpdatedByUser { get; set; }
        public string DttmRcdAdded { get; set; }
        public string DttmRcdLastUpd { get; set; }
        //JIRA rmA-12160 Raman Bhatia : End
        public int DIARYSTATUS { get; set; }//RMA-16768
        
        public SysExData sysExData { get; set; }


    }

    public class SysExData
    {
        public string AttachTable { get; set; }
        public int attachRecordid { get; set; }
        public List<LookupAssignedUser> AssignedUserList { get; set; }
        public List<LookupValue> ActivityList { get; set; }
        public string CalledBy { get; set; }
    }

    public class LookupAssignedUser
    {
        public string name { get; set; }
        public string userID { get; set; }
        public string groupID { get; set; }
        public string email { get; set; }
        public string type { get; set; }
    }

    public class LookupValue
    {
        public string Id { get; set; }
        public string desc { get; set; }
    }
}
