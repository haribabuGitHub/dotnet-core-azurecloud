using Claims.Models;
using System.Collections.Generic;

namespace Claims.Scheduler.ImportFeeSchedule
{
    public class ChunkToUploadReponseList
    {
        public List<FileData> ChunkToUploadList { get; set; }
    }
}
