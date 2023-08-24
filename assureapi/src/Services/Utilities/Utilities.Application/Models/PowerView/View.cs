namespace Utilities.Application.Models.PowerView
{
    public class View
    {
        /// <summary>
        /// View Class constructor
        /// </summary>
        public View()
        {
            Id = string.Empty;
            Name = string.Empty;
            Description = string.Empty;
            DataCollectionTemplate = default;
            PageMenu = string.Empty;
            HomePage = default;
            Language = default;
        }

        /// <summary>
        /// Get or Set View Id.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Get or Set View Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Get or Set View Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Get or Set View Is Incident Collection View or Not.
        /// </summary>
        public bool IsIncidentCollection { get; set; }

        /// <summary>
        /// Get or Set View Home Page url.
        /// </summary>
        public string HomePageURL { get; set; }

        /// <summary>
        /// Get or Set View Page Menu.
        /// </summary>
        public string PageMenu { get; set; }

        /// <summary>
        /// Get or Set View Data Collection Template.
        /// </summary>
        public Template DataCollectionTemplate { get; set; }

        /// <summary>
        /// Get or Set View Home Page.
        /// </summary>
        public HomePage HomePage { get; set; }

        /// <summary>
        /// Get or Set View Language.
        /// </summary>
        public Language Language { get; set; }
    }
}