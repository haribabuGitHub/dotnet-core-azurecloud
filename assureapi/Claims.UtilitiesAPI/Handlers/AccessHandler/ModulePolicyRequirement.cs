// <copyright file="ModulePolicyRequirement.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Handlers.AccessHandler
{
    using Microsoft.AspNetCore.Authorization;

    /// <summary>
    /// AcessTypeRequirement.
    /// </summary>
    public class ModulePolicyRequirement : IAuthorizationRequirement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModulePolicyRequirement"/> class.
        /// </summary>
        /// <param name="permissionType">permissionType.</param>
        public ModulePolicyRequirement(string permissionType)
        {
            this.PermissionType = permissionType;
        }

        /// <summary>
        /// Gets permission type.
        /// </summary>
        public string PermissionType { get; private set; }
    }
}