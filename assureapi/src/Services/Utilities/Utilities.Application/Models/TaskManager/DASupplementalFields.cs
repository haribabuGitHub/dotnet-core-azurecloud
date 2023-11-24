using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Application.Models.TaskManager
{
    public class DASupplementalFields
    {
        /// <summary>
        /// Gets or sets the Field Identifier
        /// </summary>
        public int FieldId { get; set; }

        /// <summary>
        /// Gets or sets the Field Name
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// Gets or sets the Supplemental Table Name
        /// </summary>
        public string SuppTableName { get; set; }
    }
}
