using System.Collections.Generic;

namespace Search.Application.Models
{
    /// <summary>
    /// Model to render the search view
    /// </summary>
    public class SearchRender
    {

        /// <summary>
        /// Gets or sets the permission errors.
        /// </summary>
        /// <value>
        /// The permission errors.
        /// </value>
        public List<string> PermissionErrors { get; set; }

        /// <summary>
        /// The search fields
        /// </summary>
        public List<Field> SearchFields { get; set; }

        /// <summary>
        /// The display fields
        /// </summary>
        public List<Field> DisplayFields { get; set; }

        /// <summary>
        /// The views
        /// </summary>
        public dynamic Views { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the table restrict.
        /// </summary>
        /// <value>
        /// The table restrict.
        /// </value>
        public string TableRestrict { get; set; }

        /// <summary>
        /// Gets or sets the DSN identifier.
        /// </summary>
        /// <value>
        /// The DSN identifier.
        /// </value>
        public string DsnId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the admin table.
        /// </summary>
        /// <value>
        /// The admin table.
        /// </value>
        public string AdmTable { get; set; }

        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public int ViewID { get; set; }

        /// <summary>
        /// Gets or sets the default checkbox value.
        /// </summary>
        /// <value>
        /// The default checkbox value.
        /// </value>
        public string DefaultCheckboxValue { get; set; }

        /// <summary>
        /// Gets or sets the cat identifier.
        /// </summary>
        /// <value>
        /// The cat identifier.
        /// </value>
        public string CatId { get; set; }

        /// <summary>
        /// Gets or sets the sound like words.
        /// </summary>
        /// <value>
        /// The sound like words.
        /// </value>
        public string Soundex { get; set; }

        /// <summary>
        /// Gets or sets the name of the form.
        /// </summary>
        /// <value>
        /// The name of the form.
        /// </value>
        public string FormName { get; set; }

        /// <summary>
        /// Gets or sets the name of the search.
        /// </summary>
        /// <value>
        /// The name of the search.
        /// </value>
        public string SearchName { get; set; }

        /// <summary>
        /// Get user date format
        /// </summary>
        public string UserDateFormat { get; set; }

        /// <summary>
        /// Allow View List
        /// </summary>
        public bool IsAllowView { get; set; }
        
        /// <summary>
        /// Get Language Code
        /// </summary>
        public string LangCode { get; set; }

        /// <summary>
        /// Get Page Id
        /// </summary>
        public string PageId { get; set; }
    }

}
