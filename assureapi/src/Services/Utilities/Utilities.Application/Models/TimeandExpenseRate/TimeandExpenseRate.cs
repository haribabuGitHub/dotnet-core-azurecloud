using Claims.Models;
using System.Collections.Generic;

namespace Utilities.Application.Models.TimeandExpenseRate
{
    public class TimeandExpenseRate
    {
        public string RateTable { get; set; }
        public string CustId { get; set; }
        public Codes Client { get; set; }
        public string ClientName { get; set; }
        public string ExpirationDateId { get; set; }
        public string EffectiveDateId { get; set; }
        public string ExpirationDate { get; set; }
        public string EffectiveDate { get; set; }
    }
}