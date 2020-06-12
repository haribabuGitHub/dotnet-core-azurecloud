
namespace Claims.UtilitiesAPI.Models
{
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
        public string LobShortCode { get; set; }
    }
}
