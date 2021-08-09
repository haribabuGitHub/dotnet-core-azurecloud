namespace Utilities.Application.Models
{
    /// <summary>
    /// FLMaxRateSetup
    /// </summary>
    public class FLMaxRate : ViewModel
    {
        /// <summary>Gets or sets the year.</summary>
        /// <value>The max rate year.</value>
        public string Year { get; set; }

        /// <summary>Gets or sets the identifier.</summary>
        /// <value>The maximum rate identifier.</value>
        public int Id { get; set; }

        /// <summary>Gets or sets the maxrate .</summary>
        /// <value>The maxrate in string.</value>
        public string MaxRateText { get; set; }
    }
}