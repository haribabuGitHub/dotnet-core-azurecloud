
namespace Utilities.Application.Models.PowerView
{
    public class ChildrenNode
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
        public string Checked { get; set; }

    }
}