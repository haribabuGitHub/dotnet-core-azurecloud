using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Claims.UtilitiesAPI.Models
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
}
