using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.LocalizationSetup
{
    /// <summary>
    ///  global Format Class.
    /// </summary>
    public class GlobalFormat : ViewModel
    {
        /// <summary>
        /// Gets or sets the ZipCode List.
        /// </summary>
        /// <value>
        /// The ZipCode List.
        /// </value>
        public List<IDictionary<string, object>> ZipCodeList { get; set; }

        /// <summary>
        /// Gets or sets the Phone Format List.
        /// </summary>
        /// <value>
        /// The Phone Format List.
        /// </value>
        public List<IDictionary<string, object>> PhoneFormatList { get; set; }

        /// <summary>
        /// Gets or sets the SSN Format List.
        /// </summary>
        /// <value>
        /// The SSN Format List.
        /// </value>
        public List<IDictionary<string, object>> SSNFormatList { get; set; }

        /// <summary>
        /// Gets or sets the Mask Direction options.
        /// </summary>
        /// <value>
        /// The Mask Direction options.
        /// </value>
        public List<IDictionary<string, object>> MaskDirection { get; set; }
    }
}
