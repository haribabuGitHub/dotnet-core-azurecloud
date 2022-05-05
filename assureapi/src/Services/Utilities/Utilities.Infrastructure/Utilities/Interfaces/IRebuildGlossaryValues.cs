// <copyright file="IRebuildGlossaryValues.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure.Interfaces
{
    using Claims.Security;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// The interface for RebuildGlossaryValues.
    /// </summary>
    public interface IRebuildGlossaryValues
    {
        /// <summary>
        /// This function xml containing data to be shown on screen
        /// </summary>       
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <param name="userLogin">User Login.</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public RebuildGlossaryValues RebuildGrossValues(ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);
    }
}