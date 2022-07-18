namespace Utilities.Application.Models.LocalizationSetup
{
    /// <summary>
    /// The resource item.
    /// </summary>
    public class ResourceItem
    {
        /// <summary>
        /// Gets or sets the Resource Id.
        /// </summary>
        /// <value>
        /// The Resource Id.
        /// </value>
        public int ResourceId { get; set; }

        /// <summary>
        /// Gets or sets the Resource Type.
        /// </summary>
        /// <value>
        /// The Resource Type.
        /// </value>
        public int ResourceType { get; set; }

        /// <summary>
        /// Gets or sets the Resource Key.
        /// </summary>
        /// <value>
        /// The Resource Key.
        /// </value>
        public string ResourceKey { get; set; }

        /// <summary>
        /// Gets or sets the Resource Value.
        /// </summary>
        /// <value>
        /// The Resource Value.
        /// </value>
        public string ResourceValue { get; set; }
    }
}