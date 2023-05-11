
namespace Utilities.Application.Models.TaxoffsetMapping
{
    using Utilities.Application.Models.Common;
    public class Federal
    {
        /// <summary>
        /// The Value.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// The TaxPercent.
        /// </summary>
        public double TaxPercent { get; set; }

        /// <summary>
        /// The TransTypeId.
        /// </summary>
        public int TransId { get; set; }

        /// <summary>
        /// The PayeeId.
        /// </summary>
        public SearchControlItem PayeeId { get; set; }

    }
}
