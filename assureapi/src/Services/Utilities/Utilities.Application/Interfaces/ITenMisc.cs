// <copyright file="ITenMisc.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Taskmanager Interface.
    /// </summary>
    public interface ITenMisc
    {
        /// <summary>
        /// Process Request.
        /// </summary>
        /// <param name="tMModel"></param>
        /// <param name="cronExpressionString"></param>
        /// <param name="objUser"></param>
        /// <param name="configKeys"></param>
        /// <param name="connectionStrings"></param>
        /// <returns></returns>
        public bool ProcessRequest(ref TMModel tMModel, string cronExpressionString, string cronType, UserLogin objUser, IConfiguration configKeys, ConnectionStrings connectionStrings);
    }
}
