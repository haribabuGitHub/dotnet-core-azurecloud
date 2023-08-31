
namespace Utilities.Application.Models.PowerView
{
    using System.Collections.Generic;

    public class PVGroup
    {
        /// <summary>
        /// Gets or sets the name of the group.
        /// </summary>
        /// <value>
        /// The name of the group.
        /// </value>
        public string Text { get; set; }

        public string Icon { get; set; }

        public TreeNodeState State { get; set; }
        public string Checked { get; set; }

        /// <summary>
        /// Gets or sets the avail forms.
        /// </summary>
        /// <value>
        /// The avail forms.
        /// </value>
        public List<AvailableForms> Children { get; set; }
    }
}