
namespace Utilities.Application.Models.ActivityLogs
{
    using Microsoft.AspNetCore.Mvc; 
    using System.Collections.Generic;

    public class ActivityLogSearch : ViewModel
    {
        [FromQuery(Name = "patientLastName")]
        [Mapping(rmARef = "/Document/SearchParam/PatientLastName")]
        public string PatientLastName { get; set; } = string.Empty;

        [FromQuery(Name = "patientFirstName")]
        [Mapping(rmARef = "/Document/SearchParam/PatientFirstName")]
        public string PatientFirstName { get; set; } = string.Empty;

        [FromQuery(Name = "operation")]
        [Mapping(rmARef = "/Document/SearchParam/Operation")]
        public string Operation { get; set; } = "0";

        [FromQuery(Name = "accesstype")]
        [Mapping(rmARef = "/Document/SearchParam/AccessType")]
        public string AccessType { get; set; } = "0";

        [FromQuery(Name = "fromdate")]
        [Mapping(rmARef = "/Document/SearchParam/FromDate")]
        public string FromDate { get; set; }

        [FromQuery(Name = "todate")]
        [Mapping(rmARef = "/Document/SearchParam/ToDate")]
        public string ToDate { get; set; }

        [FromQuery(Name = "alpha")]
        [Mapping(rmARef = "/Document/SearchParam/UserLogin")]
        public string UserLogin { get; set; } = "0";

        [Mapping(rmARef = "/Document/SearchParam/FirstTime")]
        public string FirstTime { get; set; }

        [Mapping(rmARef = "/Document/SearchParam/PageNumber")]
        public string PageNumber { get; set; }

        public List<Operation> Operations { get; set; }

        public List<Accesstype> Accesstypes { get; set; }

        public List<Userlogin> UserLogins { get; set; }

    }
}
