// <copyright file="HasScopeRequirement.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.Core.Handlers.CustomDefaultPolicyHandler
{
    using System;
    using Microsoft.AspNetCore.Authorization;

    /// <summary>
    /// The scope validation class.
    /// </summary>
    public class HasScopeRequirement : IAuthorizationRequirement
    {
        /// <summary>
        /// Gets the scope.
        /// </summary>
        public string Scope { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="HasScopeRequirement"/> class.
        /// The class constructor.
        /// </summary>
        /// <param name="scope">The scopes.</param>
        public HasScopeRequirement(string scope)
        {
            this.Scope = scope ?? throw new ArgumentNullException(nameof(scope));
        }
    }
}
