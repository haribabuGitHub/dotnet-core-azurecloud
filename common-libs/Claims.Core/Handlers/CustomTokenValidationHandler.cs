// <copyright file="CustomTokenValidationHandler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Core.Handlers
{
    using Claims.Db;
    using Claims.Models;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.IdentityModel.Tokens;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;

    /// <summary>
    /// CustomTokenValidationHandler Class to set token validate parameters dynamically.
    /// </summary>
    public class CustomTokenValidationHandler : JwtSecurityTokenHandler, ISecurityTokenValidator
    {
        /// <summary>
        /// IService Collection.
        /// </summary>
        private readonly IServiceCollection _services;
        
        /// <summary>
        /// List of valid audiences
        /// </summary>
        private static IDictionary<string, List<string>> validAudiences;

        /// <summary>
        /// lock object.
        /// </summary>
        private static readonly object lockObject = new object();

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="services">service collection.</param>
        public CustomTokenValidationHandler(IServiceCollection services)
        {            
            _services = services;
        }

        /// <summary>
        /// ValidateToken Method.
        /// </summary>
        /// <param name="token">token.</param>
        /// <param name="validationParameters">validationParameters.</param>
        /// <param name="validatedToken">validatedToken.</param>
        /// <returns>ClaimsPricipal.</returns>
        public override ClaimsPrincipal ValidateToken(string token, TokenValidationParameters validationParameters, out SecurityToken validatedToken)
        {            
            validationParameters.ValidAudiences = GetAudienceDetails();         
            return base.ValidateToken(token, validationParameters, out validatedToken);
        }

        /// <summary>
        /// Get Audience for each session database.
        /// </summary>
        /// <returns>Audience details.</returns>
        private List<string> GetAudienceDetails()
        {           
            IConnectionStringProvider connectionStringProvider = _services.BuildServiceProvider().GetService<IConnectionStringProvider>();
            ConnectionStrings connectionStrings = connectionStringProvider.GetConnectionStrings();
            LoadAudienceDetails(connectionStrings.SessionDataSource, connectionStrings);
            return validAudiences[connectionStrings.SessionDataSource];
        }

        /// <summary>
        /// LoadAudienceDetails.
        /// </summary>
        /// <param name="key">Key.</param>
        /// <param name="connectionStrings">connectionstrings.</param>
        private static void LoadAudienceDetails(string key, ConnectionStrings connectionStrings)
        {
            if (validAudiences is object && validAudiences.ContainsKey(key))
            {
                return;
            }

            lock (lockObject)
            {
                validAudiences = new Dictionary<string, List<string>>();
                List<string> activeAudiences = new List<string>();
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    { "ISACTIVE", "1" },
                };
                string queryString = $"SELECT NAME FROM JWT_AUDIENCE_CONFIG WHERE ACTIVE = ~ISACTIVE~";
                using (DbReader reader = DbFactory.ExecuteReader(connectionStrings.SessionDataSource, queryString, parameters))
                {
                    while (reader.Read())
                    {
                        activeAudiences.Add(reader.GetString("NAME"));
                    }                    
                }
                if (!validAudiences.ContainsKey(key))
                {
                    validAudiences.Add(key, activeAudiences);
                }
            }
        }        
    }
}
