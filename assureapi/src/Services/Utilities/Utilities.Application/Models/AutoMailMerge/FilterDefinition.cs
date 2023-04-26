// <copyright file="FilterDefinition.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// FilterDefinition Class.
    /// </summary>
    public struct FilterDefinition
    {
        public FilterDefinition()
        {
            TemplateId = 0;
            Name = string.Empty;
            ID = 0;
            FilterType = 0;
            FilterMax = 0;
            FilterMin = 0;
            DefValue = string.Empty;
            Table = string.Empty;
            SQLFill = string.Empty;
            SQLFrom = string.Empty;
            SQLWhere = string.Empty;
            Database = string.Empty;
        }

        /// <summary>
        /// Gets or sets TemplateId.
        /// </summary>
        public int TemplateId { get; set; }
        
        /// <summary>
        /// Gets oe sets name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Id.
        /// </summary>
        public int ID { get; set; }
        
        /// <summary>
        /// Gets or sets FilterType.
        /// </summary>
        public int FilterType { get; set; }
        
        /// <summary>
        /// Gets or sets FilterMin.
        /// </summary>
        public long FilterMin { get; set; }
        
        /// <summary>
        /// Gets or sets FilterMax.
        /// </summary>
        public long FilterMax { get; set; }
        
        /// <summary>
        /// Gets or sets DefValue.
        /// </summary>
        public string DefValue { get; set; }
        
        /// <summary>
        /// Gets or sets table.
        /// </summary>
        public string Table { get; set; }
        
        /// <summary>
        /// Gets or sets SQLFill.
        /// </summary>
        public string SQLFill { get; set; }
        
        /// <summary>
        /// Gets or sets SQLFrom.
        /// </summary>
        public string SQLFrom { get; set; }
        
        /// <summary>
        /// Gets or Sets SQLWhere.
        /// </summary>
        public string SQLWhere { get; set; }
        
        /// <summary>
        /// Gets or sets Database.
        /// </summary>
        public string Database { get; set; }
    }
}
