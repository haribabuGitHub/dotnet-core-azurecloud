// <copyright file="ServiceConfiguration.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Security.Cryptography;
    using System.Threading.Tasks;
    using Claims.Db;
    using Claims.JwtAuthenticator;
    using Claims.Models;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.IdentityModel.Tokens;
    using Org.BouncyCastle.Crypto.Parameters;
    using Org.BouncyCastle.OpenSsl;
    using Org.BouncyCastle.Security;

    /// <summary>
    /// ServiceConfiguration class.
    /// </summary>
    public static class ServiceConfiguration
    {
        /// <summary>
        /// Configures the services.
        /// </summary>
        /// <param name="services">The services.</param>
        /// <param name="configuration">The configuration.</param>
        public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<IISServerOptions>(options =>
            {
                options.AutomaticAuthentication = false;
            });

            if (configuration.GetValue<bool>("CloudDeployed"))
            {
                services.AddScoped<IConnectionStringProvider, MTConnectionStringProvider>();
            }
            else
            {
                services.AddSingleton<IConnectionStringProvider, ConnectionStringProvider>();
            }
        }

        /// <summary>
        /// Setups the JWT services.
        /// </summary>
        /// <param name="services">The services.</param>
        /// <param name="configuration">The configuration.</param>
        internal static void SetupJWTServices(this IServiceCollection services, IConfiguration configuration)
        {
            IConnectionStringProvider connectionStringProvider = services.BuildServiceProvider().GetService<IConnectionStringProvider>();
            ConnectionStrings connectionStrings = connectionStringProvider.GetConnectionStrings();
            CustomJwtFormat customJwtFormat = new CustomJwtFormat(default(int), configuration, connectionStrings);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        string sessionId = context.Principal.Identity.Name;
                        GetUserDetails(sessionId, connectionStrings, out string userName, out string dsnName);

                        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(dsnName))
                        {
                            context.Fail(new UnauthorizedAccessException("Unauthorized"));
                            return Task.CompletedTask;
                        }

                        context.HttpContext.Request.Headers.Add("userName", userName);
                        context.HttpContext.Request.Headers.Add("dsnName", dsnName);
                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Add("Token-Expired", "true");
                        }

                        return Task.CompletedTask;
                    },
                };
                options.RequireHttpsMetadata = false;
                options.SaveToken = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuer = "http://www.riskmaster.com",
                    ValidAudience = "rmAUX",
                    IssuerSigningKey = new RsaSecurityKey(ReadPublicKey()),
                };
            });
        }

        /// <summary>
        /// Reads the public key.
        /// </summary>
        /// <returns>object of RSACryptoServiceProvider class.</returns>
        /// <exception cref="Exception">Could not read RSA public key.</exception>
        private static RSACryptoServiceProvider ReadPublicKey()
        {
            RSAParameters rsaParams;
            using (var tr = new StringReader(RSAKeys.Instance.PublicKey))
            {
                var pemReader = new PemReader(tr);
                var publicKeyParms = pemReader.ReadObject() as RsaKeyParameters;
                if (publicKeyParms == null)
                {
                    throw new Exception("Could not read RSA public key");
                }

                rsaParams = DotNetUtilities.ToRSAParameters(publicKeyParms);
            }

            RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048);
            rSACryptoServiceProvider.ImportParameters(rsaParams);
            return rSACryptoServiceProvider;
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="sessionId">The session identifier.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        private static void GetUserDetails(string sessionId, ConnectionStrings connectionStrings, out string userName, out string dsnName)
        {
            int dsnId = default;
            userName = string.Empty;
            dsnName = string.Empty;
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("SID", sessionId);
            parameters.Add("EXPIRESUTC", DateTime.UtcNow.ToString("yyyyMMddHHmmss"));
            string queryString = $"SELECT LOGIN_NAME, DSNID FROM SESSIONS JOIN JWT ON SID = CLIENT_ID WHERE SID = ~SID~ AND EXPIRES_UTC >= ~EXPIRESUTC~";
            using (DbReader reader = DbFactory.ExecuteReader(connectionStrings.SessionDataSource, queryString, parameters))
            {
                if (reader.Read())
                {
                    userName = reader.GetString("LOGIN_NAME");
                    dsnId = reader.GetInt("DSNID");
                }
            }

            if (!dsnId.Equals(default))
            {
                parameters.Clear();
                parameters.Add("DSNID", dsnId);
                queryString = "SELECT DSN FROM DATA_SOURCE_TABLE WHERE DSNID = ~DSNID~";
                using (DbReader reader = DbFactory.ExecuteReader(connectionStrings.RMXSecurity, queryString, parameters))
                {
                    if (reader.Read())
                    {
                        dsnName = reader.GetString("DSN");
                    }
                }
            }
        }
    }
}