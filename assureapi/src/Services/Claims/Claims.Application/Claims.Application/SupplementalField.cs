using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Claims.Application
{
    public class SupplementalField
    {
        public string Caption { get; set; }
        public string FieldName { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public SupplementalFieldTypesDto FieldType { get; set; }

        public string HTMLContents { get; set; }
        public object Value { get; set; }
        public object Values { get; set; }
    }
}