
namespace Utilities.Application.Models.PowerView
{
    using System.Collections.Generic;
    public class PVDefinition
    {
        /// <summary>
        /// Gets or sets the power view group.
        /// </summary>
        /// <value>
        /// The power view group.
        /// </value>
        public List<PVGroup> Client { get; set; }

        /// <summary>
        /// Gets or sets the avail users.
        /// </summary>
        /// <value>
        /// The avail users.
        /// </value>
        public List<AvailableUsers> AvailUsers { get; set; }

        /// <summary>
        /// Gets or sets the avail forms.
        /// </summary>
        /// <value>
        /// The avail forms.
        /// </value>
        public List<AvailableForms> AvailForms { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        /// <value>
        /// The is tab view.
        /// </value>
        public bool IsIncidentCollection { get; set; }

        /// <summary>
        /// Gets or sets the form list.
        /// </summary>
        /// <value>
        /// The form list.
        /// </value>
        public List<FormList> FormList { get; set; }

    }
}
