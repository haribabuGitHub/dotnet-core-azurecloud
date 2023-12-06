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
        public string UserFieldName { get; set; } //sourcefieldname

        /// <summary>
        /// Gets or sets the Map Flag
        /// </summary>
        public bool MapFlag { get; set; }//add new

        /// <summary>
        /// Gets or sets the Field Type
        /// </summary>
        public int FieldType { get; set; } //Type

        /// <summary>
        /// Gets or sets the Mapped Table
        /// </summary>
        public string MappedTable { get; set; } //SuppTableName

        /// <summary>
        /// Gets or sets the Mapped Field
        /// </summary>]
        public string MappedField { get; set; }//Fieldlink

        /// <summary>
        /// Gets or sets the Null Flag
        /// </summary>
        public bool NullFlag { get; set; } //Required

        /// <summary>
        /// Gets or sets the Validate Flag
        /// </summary>
        public bool ValidateFlag { get; set; } //NR

        /// <summary>
        /// Gets or sets the Code Table
        /// </summary>
        public int CodeTableId { get; set; } //NR

        //new databasefieldsize, format
    }
}
