using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Utilities.Application.Models
{
    public class MappingAttribute : Attribute
    {
        /// <summary>
        /// Gets or sets the reference.
        /// </summary>
        /// <value>
        /// The reference.
        /// </value>
        public string rmARef { get; set; }

        /// <summary>
        /// Gets or sets the name of the row node.
        /// </summary>
        /// <value>
        /// The name of the row node.
        /// </value>
        public string RowNodeName { get; set; }

        /// <summary>
        /// Gets or sets the value mode.
        /// </summary>
        /// <value>
        /// The value mode.
        /// </value>
        public BindingMode BindingMode { get; set; }

        /// <summary>
        /// Gets or sets the default value.
        /// </summary>
        /// <value>
        /// The default value.
        /// </value>
        public string DefaultValue { get; set; }
    }
    public enum BindingMode : int
    {
        None,
        Element,
        Attribute,
        Both
    }
}
