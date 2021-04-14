// <copyright file="SupplementalGrid.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Supplements
{
    using Claims.CodesAPI.Models;
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SupplementalGrid.
    /// </summary>
    public class SupplementalGridInput
    {
                /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public CodesList Embedded { get; set; }

        public string TableType { get; set; }

        public int RowId { get; set; }

        public string SysFieldName { get; set; }

        public string SysTableName { get; set; }

        public string UserPrompt { get; set; }

        public string Lob { get; set; }

        public string FieldType { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }


        private List<CodeType> objCodes = new List<CodeType>();

        public List<CodeType> Codes
        {
            get
            {
                return objCodes;
            }
            set
            {
                objCodes = value;
            }
        }

    }

}
