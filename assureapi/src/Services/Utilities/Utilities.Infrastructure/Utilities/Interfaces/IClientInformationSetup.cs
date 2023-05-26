// <copyright file="IClientInformationSetup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System.Collections.Generic;
    using Utilities.Application.Models;

    /// <summary>Client Information Setup Interface</summary>
    public interface IClientInformationSetup
    {
        /// <summary>
        /// Get MMSEA Medicare List.
        /// </summary>
        /// <param name="oUserLogin">oUserLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns></returns>
        public List<CmmseaModel> GetMMSEAMedicareList(UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Delete MMSEAMedicare Row.
        /// </summary>
        /// <param name="rowId">rowId.</param>
        /// <param name="oUserLogin">oUserLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns></returns>
        public bool DeleteMMSEAMedicareRow(int rowId, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Create MMSEAMedicare List.
        /// </summary>
        /// <param name="objMmsea">objMmsea.</param>
        /// <param name="oUserLogin">oUserLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns></returns>
        public bool CreateMMSEAMedicareList(CmmseaModel objMmsea, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Check RRE for All Lob.
        /// </summary>
        /// <param name="objMmsea">objMmsea.</param>
        /// <param name="oUserLogin">oUserLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns></returns>
        public void CheckClientRRE(CmmseaModel objMmsea, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Save MMSEAMedicare List.
        /// </summary>
        /// <param name="objMmsea">objMmsea.</param>
        /// <param name="oUserLogin">oUserLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns></returns>
        public bool SaveMMSEAMedicareList(CmmseaModel objMmsea, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);
    }
}
