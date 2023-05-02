
namespace Claims.ImportExtract.Models
{
    public class SysExData
    {
        public string? AttachTable { get; set; }
        public int AttachRecordid { get; set; }
        public List<LookupAssignedUser>? AssignedUserList { get; set; }
        public List<LookupValue>? ActivityList { get; set; }        
        public string? CalledBy { get; set; }
    }
}
