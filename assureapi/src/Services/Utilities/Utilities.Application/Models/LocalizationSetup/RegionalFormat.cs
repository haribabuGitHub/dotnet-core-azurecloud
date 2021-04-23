// <copyright file="RegionalFormat.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.LocalizationSetup
{
    using System.Collections.Generic;
    using Claims.Models;
    using Utilities.Application.Models;
    /// <summary>
    /// Regional Format Resource modal class.
    /// </summary>
    public class RegionalFormat : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RegionalFormat"/> class.
        /// </summary>
        public RegionalFormat()
        {
            this.SSNFormatId = new List<int>();
        }

        /// <summary>
        /// Gets or sets the RowId.
        /// </summary>
        /// <value>
        /// The RowId.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='RowId']")]
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the Country Name.
        /// </summary>
        /// <value>
        /// The Country Name.
        /// </value>
        public string CountryName { get; set; }

        /// <summary>
        /// Gets or sets the ZipCode Format Id.
        /// </summary>
        /// <value>
        /// The ZipCode Format Id.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='ZipCodeFormats']")]
        public int ZipCodeFormatId { get; set; }

        /// <summary>
        /// Gets or sets the ZipCode Format.
        /// </summary>
        /// <value>
        /// The ZipCode Format.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='ZipCodeFormatsValue']")]
        public string ZipCodeFormat { get; set; }

        /// <summary>
        /// Gets or sets the Phone Format Id.
        /// </summary>
        /// <value>
        /// The Phone Format Id.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PhoneFormats']")]
        public int PhoneFormatId { get; set; }

        /// <summary>
        /// Gets or sets the Phone Format.
        /// </summary>
        /// <value>
        /// The Phone Format.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='PhoneFormatsValue']")]
        public string PhoneFormat { get; set; }

        /// <summary>
        /// Gets or sets the SSN Format Ids.
        /// </summary>
        /// <value>
        /// The SSN Format Ids.
        /// </value>
        public List<int> SSNFormatId { get; set; }

        /// <summary>
        /// Gets or sets the SSN Format Codes list.
        /// </summary>
        /// <value>
        /// The SSN Format Codes list.
        /// </value>
        public List<Codes> SSNFormatCodes { get; set; }

        /// <summary>
        /// Gets or sets the SSN Format.
        /// </summary>
        /// <value>
        /// The SSN Format.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='SSNFormats']")]
        public string SSNFormat { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Is Numeric].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Is Numeric]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='isNumeric']")]
        public bool IsNumeric { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Is Numeric].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Is Numeric]; otherwise, <c>false</c>.
        /// </value>
        public string IsNumericColumn { get; set; }

        /// <summary>
        /// Gets or sets the Mask Direction Id.
        /// </summary>
        /// <value>
        /// The Mask Direction Id.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='MaskDirectionId']")]
        public int MaskDirectionId { get; set; }

        /// <summary>
        /// Gets or sets the Mask Direction.
        /// </summary>
        /// <value>
        /// The Mask Direction.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='MaskDirection']")]
        public string MaskDirection { get; set; }

        /// <summary>
        /// Gets or sets the Mask Length.
        /// </summary>
        /// <value>
        /// The Mask Length.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='MaskLength']")]
        public int MaskLength { get; set; }

        /// <summary>
        /// Gets or sets the Mask Length.
        /// </summary>
        /// <value>
        /// The Mask Length.
        /// </value>
        public string MaskLengthColumn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use GST].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use GST]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='UseGST']")]
        public bool UseGST { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use GST].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use GST]; otherwise, <c>false</c>.
        /// </value>
        public string UseGSTColumn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AutoCalc DescAdj].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AutoCalc DescAdj]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='AutoCalcDescAdj']")]
        public bool AutoCalcDescAdj { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [AutoCalc DescAdj].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [AutoCalc DescAdj]; otherwise, <c>false</c>.
        /// </value>
        public string AutoCalcDescAdjColumn { get; set; }

        /// <summary>
        /// Gets or sets the GSTN Length.
        /// </summary>
        /// <value>
        /// The GSTN Length.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='GSTNLength']")]
        public int GSTNLength { get; set; }

        /// <summary>
        /// Gets or sets the GSTN Length.
        /// </summary>
        /// <value>
        /// The GSTN Length.
        /// </value>
        public string GSTNLengthColumn { get; set; }

        /// <summary>
        /// Gets or sets the GST Rate.
        /// </summary>
        /// <value>
        /// The GST Rate.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='GSTRate']")]
        public string GSTRate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DefaultCountry].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DefaultCountry]; otherwise, <c>false</c>.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/control[@name='DefaultCountry']")]
        public bool DefaultCountry { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [DefaultCountry].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [DefaultCountry]; otherwise, <c>false</c>.
        /// </value>
        public string DefaultCountryColumn { get; set; }
    }
}
