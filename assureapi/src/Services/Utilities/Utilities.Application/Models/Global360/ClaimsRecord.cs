using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Utilities.Application.Models.Global360
{
    public class ClaimsRecord
    {
        /// <summary>
        /// Gets or sets assure claims refernce id.
        /// </summary>
        public string ClaimsIdentifier { get; set; }

        /// <summary>
        ///  Gets or sets a value indicating whether meeting is DummyMeeting or not.
        /// </summary>
        public bool DummyMeeting { get; set; }

        /// <summary>
        /// Gets or sets assure claims parent.
        /// </summary>
        public string Parentname { get; set; }

        /// <summary>
        /// Gets or sets Global 360 Meeting Link.
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether record is saved or not.
        /// </summary>
        public bool RecordSaved { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether record is saved or not.
        /// </summary>
        public bool RecordAlreadyExists { get; set; }
    }
}
