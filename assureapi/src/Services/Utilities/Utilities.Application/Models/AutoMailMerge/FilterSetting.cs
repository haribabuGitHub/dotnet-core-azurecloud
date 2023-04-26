// <copyright file="FilterSetting.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// FilterSetting struct.
    /// </summary>
    public struct FilterSetting
    {
        public FilterSetting()
        {
            Name = string.Empty;
            Data = string.Empty;
            Number = 0;
        }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        public string Name{ get; set; }
       
        /// <summary>
        /// Gets or sets Number.
        /// </summary>
        public int Number { get; set; }
        
        /// <summary>
        /// Gets or sets Data.
        /// </summary>
        public string Data { get; set; }
    }
}
