using System.Collections.Generic;

namespace Utilities.Application.Models
{
    /// <summary>
    /// OSHA Reports Details class.
    /// </summary>
    public class OshaReportsList : ViewModel
    {
        public List<Job> OshaReportsSetups { get; set; }
    }

}