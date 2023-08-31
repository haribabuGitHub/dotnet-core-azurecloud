
namespace Utilities.Application.Models.PowerView
{
    using System.Collections.Generic;
    public class AvailableForms
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        public string Icon { get; set; }

        public TreeNodeState State { get; set; }
        public bool Checked { get; set; }


        public List<ChildrenNode> Children { get; set; }

    }
}