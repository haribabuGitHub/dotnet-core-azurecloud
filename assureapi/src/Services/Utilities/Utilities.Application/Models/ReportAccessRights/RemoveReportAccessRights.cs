using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.ReportAccessRights
{
    /// <summary>
    /// RemoveReport
    /// </summary>
    [XmlRoot(ElementName = "RemoveReportAccessRights")]
    public class RemoveReportAccessRights : ViewModel
    {
        /// <summary>Gets or sets the UserId.</summary>
        /// <value>The UserId.</value>
        [XmlElement(ElementName = "UserId")]
        public int UserId { get; set; }

        /// <summary>Gets or sets the UserName.</summary>
        /// <value>The UserName in string.</value>
        [XmlElement(ElementName = "UserName")]
        public string UserName { get; set; }

        /// <summary>Gets or sets the Report identifier.</summary>
        /// <value>The Report identifier.</value>
        [XmlElement(ElementName = "ReportId")]
        public int ReportId { get; set; }

        /// <summary>Gets or sets the ReportName.</summary>
        /// <value>The ReportName in string.</value>
        [XmlElement(ElementName = "ReportName")]
        public string ReportName { get; set; }

        /// <summary>Gets or sets the ReportDesc.</summary>
        /// <value>The ReportDesc in string.</value>
        [XmlElement(ElementName = "ReportDesc")]
        public string ReportDesc { get; set; }

        /// <summary>
        /// Gets or sets UserList.
        /// </summary>
        [XmlElement(ElementName="UserList")]
        public List<UserList> UserList { get; set; }

        /// <summary>
        /// Gets or sets ReportList.
        /// </summary>
        [XmlElement(ElementName="ReportList")]
        public string [] ReportList { get; set; }
    }
}