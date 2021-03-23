using Claims.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Utilities.Application.Models
{
    public class DeductibleReserveMapping
    {
        public int MappingRowId { get; set; }

        public int ReserveTypeId { get; set; }

        public string ReserveType { get; set; }

        public int DeductibleReserveTypeId { get; set; }

        public string DeductibleReserveType { get; set; }

        public int ReserveSubTypeId { get; set; }

        public string ReserveSubType { get; set; }

        public int TransactionTypeId { get; set; }

        public string TransactionType { get; set; }
    }

    public class ReserveMappingList
    {
        public List<DeductibleReserveMapping> DeductibleReserves { get; set; }
    }

    public class ReserveMapping
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReserveMapping"/> class.
        /// </summary>
        public ReserveMapping()
        {
            this._embedded = new ReserveMappingList();
            this._links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public ReserveMappingList _embedded { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks _links { get; set; }
    }
}
