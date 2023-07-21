// <copyright file="HasScopeHandler.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Core.Handlers.CustomDefaultPolicyHandler
{
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;

    /// <summary>
    /// The scope handler class.
    /// </summary>
    public class HasScopeHandler : AuthorizationHandler<HasScopeRequirement>
    {
        private const string ScopeClaimType = "http://schemas.microsoft.com/identity/claims/scope";

        /// <summary>
        /// The requirement handler.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="requirement">The scope requirements.</param>
        /// <returns>The context task.</returns>
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, HasScopeRequirement requirement)
        {
            string[] scopes = System.Array.Empty<string>();

            // Split the scopes string into an array
            if (context.User.HasClaim(c => c.Type == "scope"))
            {
                scopes = context.User.FindFirst(c => c.Type == "scope").Value.Split(' ');
            }
            else if (context.User.HasClaim(c => c.Type == ScopeClaimType))
            {
                scopes = context.User.FindAll(c => c.Type == ScopeClaimType).Select(x => x.Value).ToArray();
            }

            // Succeed if the scope array contains the required scope
            if (scopes.Any(s => s == requirement.Scope))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
