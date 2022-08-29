// <copyright file="ReserveMappingModel.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
using Microsoft.AspNetCore.Mvc;

namespace Utilities.Application.Models
{
    public class ReserveMappingModel : ViewModel
    {
        /// <summary>
        /// Covergae loss row id identifier.
        /// </summary>
        public int RowID { get; set; }

        /// <summary>
        /// Reserve type identifier.
        /// </summary>
        public int ReserveType { get; set; }

        /// <summary>
        /// Reserve amount.
        /// </summary>
        public float ReserveAmount { get; set; }
    }
}