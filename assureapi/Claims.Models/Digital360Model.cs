using System.Collections.Generic;
using System.Dynamic;

namespace Claims.Models
{
    public class Digital360Model
    {
        public ExpandoObject InputObject { get; set; }

        public ExpandoObject MeetingObject { get; set; }

        public string MeetingID { get; set; }

    }
}
