namespace Utilities.Application.Models.PowerView
{
    public class HomePage
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the view home page.
        /// </summary>
        /// <value>
        /// The home page view.
        /// </value>
        public HomePageView HomePageViews { get; set; }
    }
}