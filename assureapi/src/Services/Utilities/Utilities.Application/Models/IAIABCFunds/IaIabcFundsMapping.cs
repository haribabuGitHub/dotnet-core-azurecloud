using Claims.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using Utilities.Application.Models.Common;

namespace Utilities.Application.Models.IAIABCFunds
{
    public class IaIabcFundsMapping
    {
        public IaIabcFundsMapping()
        {
            this.Embedded = new IaIabcFundsList();
            this.Links = new NavigationLinks();
        }
        /// <summary>
        /// The IAIABCFunds list.
        /// </summary>
        [JsonProperty("_embedded")]
        public IaIabcFundsList Embedded { get; set; }

        /// <summary>
        /// BenefitsType dropdown
        /// </summary>
        public List<ComboItems> BenefitsType { get; set; }

        /// <summary>
        /// TransactionType dropdown.
        /// </summary>
        public List<ComboItems> TransactionType { get; set; }

        /// <summary>
        /// Paid to date dropdown.
        /// </summary>
        public List<ComboItems> PtdType { get; set; }

        /// <summary>
        /// Ptd Transaction Type dropdown.
        /// </summary>
        public List<ComboItems> PtdTransactionType { get; set; }

        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// The options list.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}
