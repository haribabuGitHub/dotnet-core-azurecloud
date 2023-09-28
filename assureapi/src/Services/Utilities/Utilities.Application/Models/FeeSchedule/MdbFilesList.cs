using System.Collections.Generic;

namespace Utilities.Application.Models.FeeSchedule
{
    public class MdbFilesList: ViewModel
    {
        public MdbFilesList()
        {
            MdbList = new List<MdbFileModel>();
        }

        public List<MdbFileModel> MdbList { get; set; }
    }
}
