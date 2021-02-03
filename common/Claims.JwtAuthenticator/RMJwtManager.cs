using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace Claims.JwtAuthenticator
{
    /// <summary>
    /// Author : vbisht7
    /// Date : 29 June, 2016
    /// Creates all methods related to jwt creation and decryption here
    /// </summary>
    public class RMJwtManager
    {
        /// <summary>
        /// JWT issuer
        /// </summary>
        public const string JWT_ISSUER = "http://www.riskmaster.com";
        
        /// <summary>
        /// Authentication Type
        /// </summary>
        public const string AUTH_TYPE = "JWT";

        public bool IsRMDataCollection { get; private set; }

        private IConfiguration configuration;
        private ConnectionStrings connectionStrings;

        public RMJwtManager(IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
        }

        /// <summary>
        /// Get sessionid from encoded jwt
        /// </summary>
        /// <param name="jwt"></param>
        /// <returns></returns>
        public string GetSessionFromJwt(string jwt,int clientId)
        {
            try
            {
                string strSessionID;
                if (!string.IsNullOrEmpty(jwt))
                {
                    CustomJwtFormat objCustomJwtFormat = new CustomJwtFormat(clientId, configuration, connectionStrings);
                    var authTicket = objCustomJwtFormat.Unprotect(jwt);
                    this.IsRMDataCollection = objCustomJwtFormat.IsRMDataCollection;
                    if (authTicket != null && authTicket.Principal.Claims != null)
                    {
                        strSessionID = authTicket.Principal.Claims.ElementAt(0).Value;
                    }
                    else
                    {
                        strSessionID = null;
                    }
                }
                else
                {
                    strSessionID = null;
                }

                return strSessionID;
            }
            catch
            {
                throw;
            }
        }

        public bool TryGetUserDataFromJwt(string jwt, int clientId, out string userName, out string dsnName)
        {
            try
            {
                string strSessionID;
                if (!string.IsNullOrEmpty(jwt))
                {
                    CustomJwtFormat objCustomJwtFormat = new CustomJwtFormat(clientId, this.configuration, this.connectionStrings);
                    var authTicket = objCustomJwtFormat.Unprotect(jwt);
                    this.IsRMDataCollection = objCustomJwtFormat.IsRMDataCollection;
                    if (authTicket != null && authTicket.Principal.Claims != null)
                    {
                        userName = authTicket.Principal.Claims.FirstOrDefault(x => x.Type.Equals(ClaimTypes.Name)).Value;
                        dsnName = authTicket.Principal.Claims.FirstOrDefault(x => x.Type.Equals("DSN")).Value;
                    }
                    else
                    {
                        userName = string.Empty;
                        dsnName = string.Empty;
                    }
                }
                else
                {
                    userName = string.Empty;
                    dsnName = string.Empty;
                }

                return true;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Create JWT using SessionId and ClientId
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public string CreateJwt(JwtRequirement objJwtRequirement)
        {
            var jwt = string.Empty;

            try
            {
                int iClientId = default(int);
                int.TryParse(objJwtRequirement.Client_Id, out iClientId);

                // send sessionId and ConnectionString to RMAJwtAuthenticator dll
                CustomJwtFormat objCustomJwtFormat = new CustomJwtFormat(JWT_ISSUER, objJwtRequirement.Client_Id, this.configuration, this.connectionStrings);
                var ticket = GetAuthenticationTicket(objJwtRequirement);
                jwt = objCustomJwtFormat.Protect(ticket);
                return jwt;
            }
            catch
            {
                throw;
            }
        }

        ///// <summary>
        ///// Create Microsoft.Owin.Security.AuthenticationTicket
        ///// <param name="objJwtRequirement"></param>
        ///// <returns></returns>
        private Microsoft.AspNetCore.Authentication.AuthenticationTicket GetAuthenticationTicket(JwtRequirement objJwtRequirement)
        {
            var identity = new ClaimsIdentity(AUTH_TYPE);
            identity.AddClaim(new Claim(ClaimTypes.Name, objJwtRequirement.UserName));
            identity.AddClaim(new Claim(ClaimTypes.UserData, objJwtRequirement.Client_Id));
            identity.AddClaim(new Claim("DSN", objJwtRequirement.DSN));
            identity.Label = objJwtRequirement.Client_Id;
            var props = new Microsoft.AspNetCore.Authentication.AuthenticationProperties(new Dictionary<string, string> { { "audience", objJwtRequirement.Audience }, { "clientId", objJwtRequirement.Client_Id } });
            props.IssuedUtc = DateTime.UtcNow;

            return new Microsoft.AspNetCore.Authentication.AuthenticationTicket(new ClaimsPrincipal(identity), props, string.Empty);
        }
    }
}