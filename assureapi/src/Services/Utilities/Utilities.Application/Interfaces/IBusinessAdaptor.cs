// <copyright file="IBusinessAdaptor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Interfaces
{
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Interface for communication from the common web service into the business adaptor.
    /// All business adaptors must implement this interface.
    /// </summary>
    public interface IBusinessAdaptor
    {
        /// <summary>
        /// Sets security context (i.e. user and login) into the business adaptor.
        /// </summary>
        /// <param name="userLogin">Authenticated Riskmaster.Security.userLogin object for use by the business adaptor.</param>
        void SetSecurityInfo(UserLogin userLogin, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
    }
}
