using Claims.Models;
using System.Collections.Generic;

namespace Utilities.Application.Models.TimeandExpenseRate
{
    public class RateTable
    {
        public string Id { get; set; }
        public string TransactionType { get; set; }
        public Codes Transaction { get; set; }
        public string UnitType { get; set; }
        public Codes Unit { get; set; }
        public int Rate { get; set; }
    }
}