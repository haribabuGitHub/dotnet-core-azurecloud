namespace Claims.JwtAuthenticator
{
    using System;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.IO;
    using System.Security.Cryptography;
    using Microsoft.IdentityModel.Tokens;
    using Org.BouncyCastle.Crypto;
    using Org.BouncyCastle.Crypto.Parameters;
    using Org.BouncyCastle.OpenSsl;
    using Org.BouncyCastle.Security;
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.Extensions.Configuration;
    using Claims.Models;
    using Claims.ExceptionTypes;

    /// <summary>
    /// ISecureDataFormat methods Protect and UnProtect used for JWT creation and validation
    /// </summary>
    public class CustomJwtFormat : ISecureDataFormat<AuthenticationTicket>
    {
        #region "Variables"

        private const string AudiencePropertyKey = "audience";
        private readonly string _issuer = string.Empty;
        private string SessionConnectionString => connectionStrings.SessionDataSource;

        #endregion

        #region "public methods"

        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// 
        /// </summary>
        public bool IsRMDataCollection { get; private set; }

        public CustomJwtFormat() { }

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Initializes a new instance of the CustomJwtFormat class.
        /// Set ConnectionString and issuer
        /// </summary>
        /// <param name="issuer">www.riskmaster.com</param>
        /// <param name="connectionString">SessionDB</param>
        public CustomJwtFormat(string issuer, ConnectionStrings connectionStrings, IConfiguration configuration)
        {
            _issuer = issuer;
            this.connectionStrings = connectionStrings;
            RsaKeys.ConnectionString = configuration.GetValue<bool>("CloudDeployed") ? configuration.GetValue<string>("rmATenantSecurity") : configuration.GetConnectionString("RMXSecurity");
        }

        public CustomJwtFormat(ConnectionStrings connectionStrings, IConfiguration configuration)
        {
            this.connectionStrings = connectionStrings;
            RsaKeys.ConnectionString = configuration.GetValue<bool>("CloudDeployed") ? configuration.GetValue<string>("rmATenantSecurity") : configuration.GetConnectionString("RMXSecurity");
        }

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Creates JWT Token here, using AuthenticationTicket
        /// </summary>
        /// <param name="data">Microsoft.Owin.Security.AuthenticationTicket</param>
        /// <returns>string</returns>
        public string Protect(AuthenticationTicket data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            string audienceId = data.Properties.Items.TryGetValue(AudiencePropertyKey, out string audiencePropertyKey) ? audiencePropertyKey : null;

            if (string.IsNullOrWhiteSpace(audienceId))
            {
                throw new InvalidOperationException("AuthenticationTicket.Properties does not include audience");
            }

            if (data.Properties.Items["clientId"] == null)
            {
                throw new InvalidOperationException("AuthenticationTicket.Properties does not include clientId");
            }

            JwtAuthHelper objJwtAuthHelper = new JwtAuthHelper(this.SessionConnectionString);
            Audience audience = objJwtAuthHelper.FindAudience(audienceId);

            if (audience != null)
            {
                RSACryptoServiceProvider publicAndPrivate = ReadPrivateKey();
                SigningCredentials signingCredentials = new SigningCredentials(new RsaSecurityKey(publicAndPrivate), SecurityAlgorithms.RsaSha256, SecurityAlgorithms.RsaSha256);
                var issued = data.Properties.IssuedUtc;
                var expires = audience.LifeTime.Equals(-1) ? DateTime.MaxValue.ToUniversalTime() : issued.Value.UtcDateTime.AddMinutes(audience.LifeTime);
                var token = new JwtSecurityToken(_issuer, audienceId, data.Principal.Claims, issued.Value.UtcDateTime, expires, signingCredentials);
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.WriteToken(token);
                JwtModel objJWTModel = JwtAuthHelper.GetJWTModelInstance(data.Principal.Identity.Name, jwt, audienceId, audience.LifeTime);
                var saveJWTInDB = objJwtAuthHelper.SaveJWT(objJWTModel);
                return saveJWTInDB.Result ? jwt : string.Empty;
            }

            return string.Empty;
        }
        
        public string Protect(AuthenticationTicket data, string purpose)
        {
            throw new NotImplementedException();
        }

        /// <summary>Reads the private key.</summary>
        /// <returns>The RSACryptoServiceProvider instance for private key.</returns>
        /// <exception cref="Exception">Could not read RSA private key</exception>
        private static RSACryptoServiceProvider ReadPrivateKey()
        {
            RSAParameters rsaParams;
            using (var tr = new StringReader(RsaKeys.Instance.PrivateKey))
            {
                var pemReader = new PemReader(tr);
                if (!(pemReader.ReadObject() is AsymmetricCipherKeyPair keyPair))
                {
                    throw new RMAppException("Could not read RSA private key");
                }
                var privateRsaParams = keyPair.Private as RsaPrivateCrtKeyParameters;
                rsaParams = DotNetUtilities.ToRSAParameters(privateRsaParams);
            }

            RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048);
            rSACryptoServiceProvider.ImportParameters(rsaParams);
            return rSACryptoServiceProvider;
        }

        /// <summary>Reads the public key.</summary>
        /// <returns>The RSACryptoServiceProvider instance for public key.</returns>
        /// <exception cref="Exception">Could not read RSA public key</exception>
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

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// UnProtect ticket : Validates JWT
        /// </summary>
        /// <param name="protectedText">string</param>
        /// <returns>AuthenticationTicket</returns>
        public AuthenticationTicket Unprotect(string protectedText)
        {
            if (!string.IsNullOrEmpty(protectedText) && !protectedText.ToLower().Equals("null"))
            {
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken tokenReceived = new JwtSecurityToken(protectedText);

                    var issuer = tokenReceived.Issuer;
                    IEnumerable<System.Security.Claims.Claim> lstClaims = tokenReceived.Claims;
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                foreach (var item in lstClaims)
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
                {
                        if (item.Type.Equals("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata"))
                        {
                            break;
                        }
                    }

                    JwtAuthHelper objJwtAuthHelper = new JwtAuthHelper(this.SessionConnectionString);//pass clientId here //Add-merge by ksingh50 for RMA-34243
                    List<string> strAudience = (List<string>)tokenReceived.Audiences;
                    var audience = strAudience.Count > 0 ? strAudience[0].ToString() : string.Empty;
                    Audience audForContext = objJwtAuthHelper.FindAudience(audience);

                    if (audForContext is null)
                    {
                        throw new RMAppException("Unable to find active audience.");
                    }

                    this.IsRMDataCollection = audForContext.IsRMDataCollection;

                    var validationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
                    {
                        ValidAudience = audience,
                        IssuerSigningKey = new RsaSecurityKey(ReadPublicKey()),
                        ValidIssuer = issuer,
                        RequireExpirationTime = false
                    };
                System.Security.Claims.ClaimsPrincipal claimsPrincipal = tokenHandler.ValidateToken(protectedText, validationParameters, out _);

                var props = new AuthenticationProperties(new Dictionary<string, string> { { "audience", audience } });
                    var ticket = new AuthenticationTicket(claimsPrincipal, props, string.Empty);
                    return ticket;
                
            }
            else
            {
                return null;
            }
        }

        
        public AuthenticationTicket Unprotect(string protectedText, string purpose)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}