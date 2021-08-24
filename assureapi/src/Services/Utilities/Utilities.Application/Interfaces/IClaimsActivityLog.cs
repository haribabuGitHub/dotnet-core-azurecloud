// <copyright file="IClaimsActivityLog.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Interfaces
{
    using Claims.Cache;
    using Claims.Security;
    using System.Collections.Generic;
    using Utilities.Application.Models.ClaimActivityLog;

    /// <summary>
    ///   IClaimsActivityLog Interface.
    /// </summary>
    public interface IClaimsActivityLog
    {
        /// <summary>Gets the claims activity logs.</summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="objCache">The object cache.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        List<ClaimsActivityLog> GetClaimsActivityLogs(UserLogin userLogin, LocalCache objCache);

        /// <summary>
        /// Gets the claims activity log.
        /// </summary>
        /// <param name="logId">The log identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="objCache">The object cache.</param>
        /// <returns></returns>
        ClaimsActivityLog GetClaimsActivityLog(int logId, UserLogin userLogin, LocalCache objCache);

        /// <summary>Gets the claims activity log tables.</summary>
        /// <param name="userLogin">The user login.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        List<ClaimsActivityLogTable> GetClaimsActivityLogTables(UserLogin userLogin);

        /// <summary>Creates the claims activity log.</summary>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        ClaimsActivityLog CreateClaimsActivityLog(ClaimsActivityLog claimsActivityLog, UserLogin userLogin);

        /// <summary>Edits the claims activity log.</summary>
        /// <param name="logId">The log identifier.</param>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        ClaimsActivityLog EditClaimsActivityLog(int logId, ClaimsActivityLog claimsActivityLog, UserLogin userLogin);

        /// <summary>Deletes the claims activity log.</summary>
        /// <param name="logId">The log identifier.</param>
        /// <param name="userLogin">The user login.</param>
        void DeleteClaimsActivityLog(int logId, UserLogin userLogin);
    }
}