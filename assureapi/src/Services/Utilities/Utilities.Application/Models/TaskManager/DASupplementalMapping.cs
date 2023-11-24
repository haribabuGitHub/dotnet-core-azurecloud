using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Application.Models.TaskManager
{
    public class DASupplementalMapping
    {
        /// <summary>
        /// Gets or sets the Field Number
        /// </summary>
        public string FieldNum { get; set; }

        /// <summary>
        /// Gets or sets the User Field Name
        /// </summary>
        public string UserFieldName { get; set; }

        /// <summary>
        /// Gets or sets the Map Flag
        /// </summary>
        public int MapFlag { get; set; }

        /// <summary>
        /// Gets or sets the Field Type
        /// </summary>
        public int FieldType { get; set; }

        /// <summary>
        /// Gets or sets the Mapped Table
        /// </summary>
        public string MappedTable { get; set; }

        /// <summary>
        /// Gets or sets the Mapped Field
        /// </summary>
        public string MappedField { get; set; }

        /// <summary>
        /// Gets or sets the Null Flag
        /// </summary>
        public int NullFlag { get; set; }

        /// <summary>
        /// Gets or sets the Validate Flag
        /// </summary>
        public int ValidateFlag { get; set; }

        /// <summary>
        /// Gets or sets the Code Table
        /// </summary>
        public int CodeTableId { get; set; }
    }
}
