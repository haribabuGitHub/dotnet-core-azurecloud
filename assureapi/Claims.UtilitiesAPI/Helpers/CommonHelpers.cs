using System;
using Claims.Model;
using Claims.JwtAuthenticator;
using Microsoft.Extensions.Configuration;

namespace Claims.UtilitiesAPI.Helpers
{
    public class CommonHelpers
    {
        /// <summary>
        /// Gets the session identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="p_iClientId">The p i client identifier.</param>
        /// <returns></returns>
        public static string TryGetSessionId(string authKey, IConfiguration configuration, ConnectionStrings connectionStringKeys, int p_iClientId = 0)
        {
            string sessionId = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(authKey))
                {
                    sessionId = GetSessionIdFromToken(p_iClientId, configuration, connectionStringKeys, authKey);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return sessionId;
        }

        /// <summary>
        /// Gets the session identifier from token.
        /// </summary>
        /// <param name="p_iClientId">The p i client identifier.</param>
        /// <param name="securityConStr">Security Connection String</param>
        /// <param name="sessionConStr">Session Connection String</param>
        /// <param name="token">The token.</param>
        /// <returns></returns>
        public static string GetSessionIdFromToken(int p_iClientId, IConfiguration configuration, ConnectionStrings connectionStringKeys, string token)
        {
            string sessionId;
            RMJwtManager objRRMJwtManager = new RMJwtManager(configuration, connectionStringKeys);
            sessionId = objRRMJwtManager.GetSessionFromJwt(token.Replace("bearer ", ""), p_iClientId);
            return sessionId;
        }
    }
}
