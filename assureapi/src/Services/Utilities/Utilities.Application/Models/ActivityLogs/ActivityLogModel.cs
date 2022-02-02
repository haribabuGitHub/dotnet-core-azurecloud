namespace Utilities.Application.Models.ActivityLogs
{
	using System;

	[Serializable]
	public class ActivityLogModel
    {
        public string PatientLastName { get; set; }
        public string PatientFirstName { get; set; }
        public string Operation { get; set; }
        public string AccessType { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string UserLogin { get; set; }
        public string FirstTime { get; set; }
        public string PageNumber { get; set; }
    }
}
