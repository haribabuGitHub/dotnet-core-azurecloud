namespace Utilities.Application.Models.PowerView
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// Power view form edit
    /// </summary>
    public class PowerViewFormEdit
    {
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
        /// Gets or sets the base view.
        /// </summary>
        /// <value>
        /// The base view.
        /// </value>
        public string BaseView { get; set; }

        /// <summary>
        /// Gets or sets the user view.
        /// </summary>
        /// <value>
        /// The user view.
        /// </value>
        public string UserView { get; set; }

        /// <summary>
        /// Gets or sets the required fields.
        /// </summary>
        /// <value>
        /// The required fields.
        /// </value>
        public List<string> RequiredFields { get; set; }

        /// <summary>
        /// Gets or sets the readonly fields.
        /// </summary>
        /// <value>
        /// The readonly fields.
        /// </value>
        public List<string> ReadonlyFields { get; set; }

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
        //RMA-69353 starts
        /// <summary>
        /// Gets or sets the viewname.
        /// </summary>
        /// <value>
        /// The required fields.
        /// </value>
        public string CurViewName { get; set; }
        //RMA-69353 ends

        /// <summary>
        /// Gets or sets the IsIncident Flag.
        /// </summary>
        /// <value>
        /// The required fields.
        /// </value>
        public bool IsIncidentFlag { get; set; }

        /// <summary>
        /// The options object.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }

}