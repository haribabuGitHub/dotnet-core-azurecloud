using Claims.Models;
using System.Collections.Generic;

namespace Utilities.Application.Models
{
    public class WebLinksSetup
    {
        public string URLType { get; set; }
        public int RowId { get; set; }
        public string URLShortName { get; set; }
        public string UseAsSupplementalLink { get; set; }
        public string URLString { get; set; }
        public List<UserGroup> UserList { get; set; }
        public string Users { get; set; }
        public string SelectParameter { get; set; }
        public string SelectFunction { get; set; }
    }
}