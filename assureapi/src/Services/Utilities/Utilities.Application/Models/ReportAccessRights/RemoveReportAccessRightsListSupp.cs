namespace Utilities.Application.Models.ReportAccessRights
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// RemoveReportAccessRightsList.
    /// </summary>
    [XmlRoot(ElementName = "RemoveReportAccessRightsListSupp")]
    public class RemoveReportAccessRightsListSupp
    {
        /// <summary>Gets or sets the Remove Report Access Rights.</summary>
        /// <value>The Remove Report Access Rights.</value>
        [XmlElement(ElementName = "RemoveReportAccessRights")]
        public List<RemoveReportAccessRights> RemoveReportAccessRights { get; set; }
    }
}