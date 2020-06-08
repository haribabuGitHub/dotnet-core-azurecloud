
namespace Claims.UtilitiesAPI.Models
{
    public class RegionalFormat
    {
        public int RowId { get; set; }

        public string CountryName { get; set; }

        public string ZipCodeFormat { get; set; }

        public string PhoneFormat { get; set; }

        public string SSNFormat { get; set; }

        public string MaskDirection { get; set; }

        public int MaskLength { get; set; }

        public bool UseGST { get; set; }

        public bool AutoCalcDescAdj { get; set; }

        public int GSTNLength { get; set; }

        public string GSTRate { get; set; }

        public bool DefaultCountry { get; set; }
    }
}
