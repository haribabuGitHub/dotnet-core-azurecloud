using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.Scheduler.AdjusterTransfer.Models
{
        public class TaskManagerLogsModel
    {
            public string FileName { get; set; }
            public string FileContent { get; set; }
            public int JobId { get; set; }
            public string FileExtension { get; set; }
    }
}
