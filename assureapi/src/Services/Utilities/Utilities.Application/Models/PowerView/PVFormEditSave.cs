
namespace Utilities.Application.Models.PowerView
{
    public class PVFormEditSave
    {
        /// <summary>
        /// Gets or sets the user view.
        /// </summary>
        /// <value>
        /// The user view.
        /// </value>
        public dynamic UserView { get; set; }

        /// <summary>
        /// Gets or sets the is base edit allow.
        /// </summary>
        /// <value>
        /// The is base edit allow.
        /// </value>
        public string IsBaseEditAllow { get; set; }

        /// <summary>
        /// Gets or sets the only top down layout.
        /// </summary>
        /// <value>
        /// The only top down layout.
        /// </value>
        public string OnlyTopDownLayout { get; set; }

        /// <summary>
        /// Gets or sets the read only form.
        /// </summary>
        /// <value>
        /// The read only form.
        /// </value>
        public string ReadOnlyForm { get; set; }

        /// <summary>
        /// Gets or sets the is top down layout.
        /// </summary>
        /// <value>
        /// The is top down layout.
        /// </value>
        public string IsTopDownLayout { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        /// <value>
        /// The is tab view.
        /// </value>
        public string IsTabView { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        /// <value>
        /// The is tab view.
        /// </value>
        public bool IsTabViewForAllForms { get; set; }
    }
}