using System.Collections.Generic;

namespace Utilities.Application.Models
{
    /// <summary>
    /// OSHA Reports Details class.
    /// </summary>
    public class OshaReports : ViewModel
    {
        public List<Job> JobDetails { get; set; }
    }

}