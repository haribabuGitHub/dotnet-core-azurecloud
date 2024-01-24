using System.Collections.Generic;

namespace Utilities.Application.Models
{
    public class WebLinksDropdownList : ViewModel
    {
        public List<IDictionary<string, object>> SelectParameterList { get; set; }
        public List<IDictionary<string, object>> SelectFunctionList { get; set; }
        public List<IDictionary<string, object>> UrlTypeList { get; set; }

    }
}