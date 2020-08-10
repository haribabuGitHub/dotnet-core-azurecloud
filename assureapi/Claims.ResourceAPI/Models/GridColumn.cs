// <copyright file="GridColumn.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// GridColumn model class.
    /// </summary>
    public class GridColumn
    {
        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the col identifier.
        /// </summary>
        /// <value>
        /// The col identifier.
        /// </value>
        public string ColId { get; set; }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the width.
        /// </summary>
        /// <value>
        /// The width.
        /// </value>
        public string Width { get; set; }

        /// <summary>
        /// Gets or sets the minimum width.
        /// </summary>
        /// <value>
        /// The minimum width.
        /// </value>
        public string MinWidth { get; set; }

        /// <summary>
        /// Gets or sets the maximum width.
        /// </summary>
        /// <value>
        /// The maximum width.
        /// </value>
        public string MaxWidth { get; set; }

        /// <summary>
        /// Gets or sets the flex.
        /// </summary>
        /// <value>
        /// The flex.
        /// </value>
        public string Flex { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="GridColumn"/> is filter.
        /// </summary>
        /// <value>
        ///   <c>true</c> if filter; otherwise, <c>false</c>.
        /// </value>
        public bool Filter { get; set; }

        /// <summary>
        /// Gets or sets the filter parameters.
        /// </summary>
        /// <value>
        /// The filter parameters.
        /// </value>
        public string FilterParams { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="GridColumn"/> is hide.
        /// </summary>
        /// <value>
        ///   <c>true</c> if hide; otherwise, <c>false</c>.
        /// </value>
        public bool Hide { get; set; }

        /// <summary>
        /// Gets or sets the pinned.
        /// </summary>
        /// <value>
        /// The pinned.
        /// </value>
        public string Pinned { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [lock pinned].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [lock pinned]; otherwise, <c>false</c>.
        /// </value>
        public bool LockPinned { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [lock visible].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [lock visible]; otherwise, <c>false</c>.
        /// </value>
        public bool LockVisible { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [lock position].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [lock position]; otherwise, <c>false</c>.
        /// </value>
        public bool LockPosition { get; set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the resizable.
        /// </summary>
        /// <value>
        /// The resizable.
        /// </value>
        public string Resizable { get; set; }

        /// <summary>
        /// Gets or sets the header tooltip.
        /// </summary>
        /// <value>
        /// The header tooltip.
        /// </value>
        public string HeaderTooltip { get; set; }

        /// <summary>
        /// Gets or sets the tooltip field.
        /// </summary>
        /// <value>
        /// The tooltip field.
        /// </value>
        public string TooltipField { get; set; }

        /// <summary>
        /// Gets or sets the checkbox selection.
        /// </summary>
        /// <value>
        /// The checkbox selection.
        /// </value>
        public string CheckboxSelection { get; set; }

        /// <summary>
        /// Gets or sets the cell style.
        /// </summary>
        /// <value>
        /// The cell style.
        /// </value>
        public string CellStyle { get; set; }

        /// <summary>
        /// Gets or sets the cell class.
        /// </summary>
        /// <value>
        /// The cell class.
        /// </value>
        public string CellClass { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="GridColumn"/> is editable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if editable; otherwise, <c>false</c>.
        /// </value>
        public bool Editable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [automatic height].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [automatic height]; otherwise, <c>false</c>.
        /// </value>
        public bool AutoHeight { get; set; }
    }
}
