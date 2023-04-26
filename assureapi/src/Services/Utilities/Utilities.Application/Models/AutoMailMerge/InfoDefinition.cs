// <copyright file="InfoDefinition.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// InfoDefinition class.
    /// </summary>
    public class InfoDefinition
    {

        public InfoDefinition()
        {
            FilterDef = new FilterDefinition[182];
        }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets ID.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets AttachTable.
        /// </summary>
        public string AttachTable { get; set; }

        /// <summary>
        /// Gets or sets AttachCol.
        /// </summary>
        public string AttachCol { get; set; }

        /// <summary>
        /// Gets or sets AttachDesc.
        /// </summary>
        public string AttachDesc { get; set; }

        /// <summary>
        /// Gets or sets tmpSQL.
        /// </summary>
        public string TmpSQL { get; set; }

        /// <summary>
        /// Gets or sets NumFilters.
        /// </summary>
        public int NumFilters { get; set; }

        /// <summary>
        /// Gets or sets FilterDefinitions.
        /// </summary>
        public FilterDefinition[] FilterDef { get; set; }
    }
}
