
namespace Utilities.Application.Models
{
    using Newtonsoft.Json;
    public class ActivationCodeParams : ViewModel
    {
		/// <summary>
        /// Gets or sets the ModuleName.
        /// </summary>
        /// <value>
        /// The ModuleName.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Label']")]
        public string ModuleName { get; set; }

		/// <summary>
        /// Gets or sets the ActivationCode.
        /// </summary>
        /// <value>
        /// The ActivationCode.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Password']")]
        public string ActivationCode { get; set; }
		
		/// <summary>
        /// Gets or sets a value indicating whether [ActivationCode is valid].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ActivationCode is valid]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Success']")]
        public bool IsValidCode { get; set; }

		/// <summary>
        /// Gets or sets the Lob ShortCode.
        /// </summary>
        /// <value>
        /// The Lob ShortCode.
        /// </value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='LOB']")]
        public string LobShortCode { get; set; }

        /// <summary>
        /// Gets or sets the Activation Value
        /// </summary>
        /// <value>
        /// The Activation Value
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Value']")]
        public string ActivationValue { get; set; }

        /// <summary>
        /// ShouldSerialize method for Options property.
        /// </summary>
        /// <returns>True if Serialize.</returns>
        public override bool ShouldSerializeOptions()
        {
            return false;
        }

    }
}
