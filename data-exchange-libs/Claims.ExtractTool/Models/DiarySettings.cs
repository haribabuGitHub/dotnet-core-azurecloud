using Claims.Models;
using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class DiarySettings
    {
        /// <summary>
        /// Gets or sets the SendDiaryCurrentAdj
        /// </summary>
        public bool SendDiaryCurrentAdj { get; set; }

        /// <summary>
        /// Gets or sets the DiaryNotificationToUser
        /// </summary>
        public bool DiaryNotificationToUser { get; set; }

        /// <summary>
        /// Gets or sets the DiaryUser
        /// </summary>
        public List<UserGroup> DiaryUser { get; set; }
    }
}
