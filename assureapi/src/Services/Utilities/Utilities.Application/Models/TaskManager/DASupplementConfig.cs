using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Application.Models.TaskManager
{
    public class DASupplementConfig
    {
        /// <summary>
        /// Gets or Sets the SourceFieldName.
        /// </summary>
        public string SourceFieldName { get; set; }

        /// <summary>
        /// Gets or Sets the FieldLink.
        /// </summary>
        public string FieldLink { get; set; }

        /// <summary>
        /// Gets or Sets the field Type.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or Sets the Format.
        /// </summary>
        public string Format { get; set; }

        /// <summary>
        /// Gets or Sets the Required attribute.
        /// </summary>
        public bool Required { get; set; }

        /// <summary>
        /// Gets or Sets the SuppTableName.
        /// </summary>
        public string SuppTableName { get; set; }
    }
}
