using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Models
{
    /// <summary>
    /// The codes class.
    /// </summary>
    public class Codes
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Codes"/> class.
        /// </summary>
        public Codes()
        {
            Id = 0;
            ShortCode = string.Empty;
            Desc = string.Empty;
            CodeTable = string.Empty;
            RelatedShortCode = string.Empty;
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the short code.
        /// </summary>
        /// <value>
        /// The short code.
        /// </value>
        public string ShortCode { get; set; }

        /// <summary>
        /// Gets or sets the desc.
        /// </summary>
        /// <value>
        /// The desc.
        /// </value>
        public string Desc { get; set; }

        /// <summary>
        /// Gets or sets the code table.
        /// </summary>
        /// <value>
        /// The code table.
        /// </value>
        public string CodeTable { get; set; }
        /// <summary>
        /// Gets or sets the related short code.
        /// </summary>
        /// <value>
        /// The short code.
        /// </value>
        public string RelatedShortCode { get; set; }
    }
}
