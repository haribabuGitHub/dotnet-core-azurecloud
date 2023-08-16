namespace Claims.Infrastructure
{
    /// <summary>
    /// Form Mapping Cache Record Class.
    /// </summary>
    internal class FormMappingCacheRecord
    {
        /// <summary>
        /// Gets or sets the name of the base form.
        /// </summary>
        /// <value>
        /// The name of the base form.
        /// </value>
        internal string BaseFormName { get; set; }

        /// <summary>
        /// Gets or sets the name of the form.
        /// </summary>
        /// <value>
        /// The name of the form.
        /// </value>
        internal string FormName { get; set; }

        /// <summary>
        /// Gets or sets the name of the type.
        /// </summary>
        /// <value>
        /// The name of the type.
        /// </value>
        internal string TypeName { get; set; }

        /// <summary>
        /// Gets or sets the assembly.
        /// </summary>
        /// <value>
        /// The assembly.
        /// </value>
        internal string Assembly { get; set; }
    }
}