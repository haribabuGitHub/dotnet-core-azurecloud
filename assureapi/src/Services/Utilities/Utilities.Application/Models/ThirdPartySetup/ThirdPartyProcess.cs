namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// ThirdPartyProcess.
    /// </summary>
    public class ThirdPartyProcess
    {
        /// <summary>
        /// Gets or sets ProcessNamesValue.
        /// </summary>
        public string ProcessNamesValue { get; set; }

        /// <summary>
        /// Gets or sets TPAImportNamesValue.
        /// </summary>
        public string TPAImportNamesValue { get; set; }

        /// <summary>
        /// Gets or sets RMCodesValue.
        /// </summary>
        public int RMCodesValue { get; set; }

        /// <summary>
        /// Gets or sets TPASysCodesValue.
        /// </summary>
        public int TPASysCodesValue { get; set; }

        /// <summary>
        /// Gets or sets CodeTypeValue.
        /// </summary>
        public string CodeTypeValue { get; set; }

        /// <summary>
        /// Gets or sets RMCodeTypeValue.
        /// </summary>
        public string RMCodeTypeValue { get; set; }

        /// <summary>
        /// Gets or sets RMCodeType.
        /// </summary>
        public List<ComboItems> RMCodeType { get; set; }

        /// <summary>
        /// Gets or sets ProcessNames.
        /// </summary>
        public List<ComboItems> ProcessNames { get; set; }

        /// <summary>
        /// Gets or sets TPAImportNames.
        /// </summary>
        public List<ComboItems> TPAImportNames { get; set; }

        /// <summary>
        /// Gets or sets CodeType.
        /// </summary>
        public List<ComboItems> CodeType { get; set; }

        /// <summary>
        /// Gets or sets TPASysCodes.
        /// </summary>
        public List<ComboItems> TPASysCodes { get; set; }

        /// <summary>
        /// Gets or sets ProcessNamesText.
        /// </summary>
        public string ProcessNamesText { get; set; }

        /// <summary>
        /// Gets or sets AvailableProcess.
        /// </summary>
        public List<ProcessItems> AvailableProcess { get; set; }

        /// <summary>
        /// Gets or sets ValidateKeyValue.
        /// </summary>
        public string ValidateKeyValue { get; set; }

        /// <summary>
        /// Gets or sets MappedCodes.
        /// </summary>
        public List<MappedCode> MappedCodes { get; set; }
    }
}
