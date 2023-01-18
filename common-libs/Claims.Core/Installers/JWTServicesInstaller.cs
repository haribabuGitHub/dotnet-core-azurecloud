namespace Claims.Core.Installers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Threading.Tasks;
    using Claims.Core.Handlers;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.JwtAuthenticator;
    using Claims.Models;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.IdentityModel.Tokens;
    using Org.BouncyCastle.Crypto.Parameters;
    using Org.BouncyCastle.OpenSsl;
    using Org.BouncyCastle.Security;

    public class JwtServicesInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            if (configuration.GetValue<bool>("UseCognitoAuthentication"))
            {
                this.CognitoAuthentication(services, configuration);
            }
            else
            {
                this.ClaimsAuthentication(services, configuration);
            }
        }

        private void ClaimsAuthentication(IServiceCollection services, IConfiguration configuration)
        {
            _ = new CustomJwtFormat(default,null,configuration);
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
                                        ConnectionStrings connectionStrings;
                                        IConnectionStringProvider connectionStringProvider = context.HttpContext.RequestServices.GetService<IConnectionStringProvider>();
                                        connectionStrings = connectionStringProvider.GetConnectionStrings();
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
                                    IssuerSigningKey = new RsaSecurityKey(ReadPublicKey()),
                                };
                                options.SecurityTokenValidators.Clear();
                                options.SecurityTokenValidators.Add(new CustomTokenValidationHandler(services));
                            });
        }

        private void CognitoAuthentication(IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                            .AddJwtBearer("Bearer", options =>
                            {
                                options.TokenValidationParameters = new TokenValidationParameters
                                {
                                    ValidateIssuer = false,
                                    ValidateAudience = false,
                                    ClockSkew = TimeSpan.Zero,
                                    ValidateIssuerSigningKey = true,
                                    IssuerSigningKey = new RsaSecurityKey(GetCognitoKey(configuration)),
                                };

                                options.Events = new JwtBearerEvents
                                {
                                    OnTokenValidated = context =>
                                    {
                                        ConnectionStrings connectionStrings;
                                        IConnectionStringProvider connectionStringProvider = context.HttpContext.RequestServices.GetService<IConnectionStringProvider>();
                                        connectionStrings = connectionStringProvider.GetConnectionStrings();
                                        string token = context.HttpContext.Request.Headers["Authorization"].ToString().Replace("bearer", string.Empty).Trim();
                                        string userName = context.Principal.Claims.First(x => x.Type.Equals("username")).Value;
                                        string dsnName = this.GetDsnForCognito(token, connectionStrings.SessionDataSource);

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
                            });
        }

        private static RSACryptoServiceProvider ReadPublicKey()
        {
            RSAParameters rsaParams;
            using (var tr = new StringReader(RsaKeys.Instance.PublicKey))
            {
                var pemReader = new PemReader(tr);
                if (!(pemReader.ReadObject() is RsaKeyParameters publicKeyParms))
                {
                    throw new RMAppException("Could not read RSA public key");
                }

                rsaParams = DotNetUtilities.ToRSAParameters(publicKeyParms);
            }

            RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048);
            rSACryptoServiceProvider.ImportParameters(rsaParams);
            return rSACryptoServiceProvider;
        }

        private static void GetUserDetails(string sessionId, ConnectionStrings connectionStrings, out string userName, out string dsnName)
        {
            int dsnId = default;
            userName = string.Empty;
            dsnName = string.Empty;
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "SID", sessionId },
                { "EXPIRESUTC", DateTime.UtcNow.ToString("yyyyMMddHHmmss") },
            };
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
                using DbReader reader = DbFactory.ExecuteReader(connectionStrings.RMXSecurity, queryString, parameters);
                if (reader.Read())
                {
                    dsnName = reader.GetString("DSN");
                }
            }
        }

        private string GetDsnForCognito(string token, string sessionConnectionString)
        { 
            string queryString = "SELECT RMA_DSN FROM JWT WHERE ACCESS_TOKEN = ~ACCESS_TOKEN~ ";
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "ACCESS_TOKEN", token }
            };
            string dsnName = string.Empty;

            using (DbReader reader = DbFactory.ExecuteReader(sessionConnectionString, queryString, parameters))
            {
                if (reader.Read())
                {
                    dsnName = RMCryptography.DecryptString(reader.GetString("RMA_DSN"));
                }
            }

            return dsnName;
        }

        private static byte[] FromBase64Url(string base64Url)
        {
            string padded = base64Url.Length % 4 == 0
                    ? base64Url : base64Url + "===="[(base64Url.Length % 4)..];
            string base64 = padded.Replace("_", "/")
                                      .Replace("-", "+");
            return Convert.FromBase64String(base64);
        }

        private readonly Func<IConfiguration, RSACryptoServiceProvider> GetCognitoKey = (configuration) =>
         {
#pragma warning disable S4426 // Cryptographic keys should be robust
             RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
#pragma warning restore S4426 // Cryptographic keys should be robust
             rsa.ImportParameters(
                           new RSAParameters()
                           {
                               Modulus = FromBase64Url(configuration.GetValue<string>("PublicKey")),
                               Exponent = FromBase64Url("AQAB")
                           });
             return rsa;
         };
    }
}