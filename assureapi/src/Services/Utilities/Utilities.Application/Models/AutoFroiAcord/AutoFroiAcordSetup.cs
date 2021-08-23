// <copyright file="AutoFroiAccordSetup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoFroiAccord
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    ///   AutoFroiAcordSetup.
    /// </summary>
    public class AutoFroiAcordSetup : ViewModel
    {
        /// <summary>Gets or sets the CHK email froi.</summary>
        /// <value>The CHK email froi.</value>
        [Mapping(rmARef = "/Instance/Document/Adjuster/control[@name='chkEmailFroi']")]
        public string ChkEmailFroi { get; set; }


        /// <summary>Gets or sets the CHK email acord.</summary>
        /// <value>The CHK email acord.</value>
        [Mapping(rmARef = "/Instance/Document/Adjuster/control[@name='chkEmailAcord']")]
        public string ChkEmailAcord { get; set; }

        /// <summary>Gets or sets the email from.</summary>
        /// <value>The email from.</value>
        [Mapping(rmARef = "/Instance/Document/Adjuster/control[@name='EmailFrom']")]
        public string EmailFrom { get; set; }

        /// <summary>Gets or sets the exc adjusters.</summary>
        /// <value>The exc adjusters.</value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/Adjuster/control[@name='ExcAdjusters']")]
        public string ExcAdjusters { get; set; }

        /// <summary>Gets or sets the inc adjusters.</summary>
        /// <value>The inc adjusters.</value>
        [JsonIgnore]
        [Mapping(rmARef = "/Instance/Document/Adjuster/control[@name='IncAdjusters']")]
        public string IncAdjusters { get; set; }

        /// <summary>
        /// Gets or sets ExcAdjustersList.
        /// </summary>
        public List<Option> ExcAdjustersList { get; set; }

        /// <summary>
        /// Gets or sets IncAdjustersList.
        /// </summary>
        public List<Option> IncAdjustersList { get; set; }

    }
}