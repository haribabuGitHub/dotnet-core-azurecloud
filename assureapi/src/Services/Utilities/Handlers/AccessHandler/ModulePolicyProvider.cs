// <copyright file="ModulePolicyProvider.cs" company="DXc">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Handlers.AccessHandler
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.Extensions.Options;

    /// <summary>
    /// AccessPolicyProvider.
    /// </summary>
    public class ModulePolicyProvider : IAuthorizationPolicyProvider
    {
        private const string POLICYPREFIX = "AccessType";

        /// <summary>
        /// Initializes a new instance of the <see cref="ModulePolicyProvider"/> class.
        /// </summary>
        /// <param name="options">options.</param>
        public ModulePolicyProvider(IOptions<AuthorizationOptions> options)
        {
            this.FallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
        }

        /// <summary>
        /// Gets fallbackPolicyProvider.
        /// </summary>
        public DefaultAuthorizationPolicyProvider FallbackPolicyProvider { get; }

        /// <summary>
        /// Get Default Policy Async.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
        {
            return this.FallbackPolicyProvider.GetDefaultPolicyAsync();
        }

        /// <inheritdoc/>
        public Task<AuthorizationPolicy> GetFallbackPolicyAsync()
        {
            return this.FallbackPolicyProvider.GetFallbackPolicyAsync();
        }

        // Policies are looked up by string name, so expect 'parameters' (like age)
        // to be embedded in the policy names. This is abstracted away from developers
        // by the more strongly-typed attributes derived from AuthorizeAttribute
        // (like [MinimumAgeAuthorize] in this sample)

        /// <inheritdoc/>
        public Task<AuthorizationPolicy> GetPolicyAsync(string policyName)
        {
            if (policyName.StartsWith(POLICYPREFIX, StringComparison.OrdinalIgnoreCase))
            {
                var policy = new AuthorizationPolicyBuilder();
                policy.AddRequirements(new ModulePolicyRequirement(policyName.Substring(POLICYPREFIX.Length)));
                return Task.FromResult(policy.Build());
            }

            // If the policy name doesn't match the format expected by this policy provider,
            // try the fallback provider. If no fallback provider is used, this would return
            // Task.FromResult<AuthorizationPolicy>(null) instead.
            return this.FallbackPolicyProvider.GetPolicyAsync(policyName);
        }
    }
}