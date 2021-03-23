
namespace Utilities.Application.Models
{
    public class RegionalFormat
    {
		/// <summary>
        /// Gets or sets the RowId.
        /// </summary>
        /// <value>
        /// The RowId.
        /// </value>
        public int RowId { get; set; }

		/// <summary>
        /// Gets or sets the Country Name.
        /// </summary>
        /// <value>
        /// The Country Name.
        /// </value>
        public string CountryName { get; set; }

		/// <summary>
        /// Gets or sets the ZipCode Format.
        /// </summary>
        /// <value>
        /// The ZipCode Format.
        /// </value>
        public string ZipCodeFormat { get; set; }

		/// <summary>
        /// Gets or sets the Phone Format.
        /// </summary>
        /// <value>
        /// The Phone Format.
        /// </value>
        public string PhoneFormat { get; set; }

		/// <summary>
        /// Gets or sets the SSN Format.
        /// </summary>
        /// <value>
        /// The SSN Format.
        /// </value>
        public string SSNFormat { get; set; }

		/// <summary>
        /// Gets or sets the Mask Direction.
        /// </summary>
        /// <value>
        /// The Mask Direction.
        /// </value>
        public string MaskDirection { get; set; }

		/// <summary>
        /// Gets or sets the Mask Length.
        /// </summary>
        /// <value>
        /// The Mask Length.
        /// </value>
        public int MaskLength { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [use GST].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use GST]; otherwise, <c>false</c>.
        /// </value>
        public bool UseGST { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [AutoCalc DescAdj].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AutoCalc DescAdj]; otherwise, <c>false</c>.
        /// </value>
        public bool AutoCalcDescAdj { get; set; }

		/// <summary>
        /// Gets or sets the GSTN Length.
        /// </summary>
        /// <value>
        /// The GSTN Length.
        /// </value>
        public int GSTNLength { get; set; }

		/// <summary>
        /// Gets or sets the GST Rate.
        /// </summary>
        /// <value>
        /// The GST Rate.
        /// </value>
        public string GSTRate { get; set; }

		/// <summary>
        /// Gets or sets a value indicating whether [DefaultCountry].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DefaultCountry]; otherwise, <c>false</c>.
        /// </value>
        public bool DefaultCountry { get; set; }
    }
}
