// <copyright file="TemplateFilterSetting.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// Struct FilterSetting.
    /// </summary>
    public struct TemplateFilterSetting
    {
        public TemplateFilterSetting()
        {
            Number = 0;
            Data = string.Empty;
        }

        /// <summary>
        /// Gets oe sets Number.
        /// </summary>
        public int Number { get; set; }
        
        /// <summary>
        /// Gets or sets Data.
        /// </summary>
        public string Data { get; set; }
    }
}
