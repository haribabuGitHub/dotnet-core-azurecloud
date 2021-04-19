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

    /// <summary>
    /// ISecureDataFormat methods Protect and UnProtect used for JWT creation and validation
    /// </summary>
    public class CustomJwtFormat : ISecureDataFormat<AuthenticationTicket>
    {
        #region "Variables"

        private const string AudiencePropertyKey = "audience";
        private readonly string _issuer = string.Empty;
        private string sessionConnectionString => connectionStrings.SessionDataSource;

        #endregion

        #region "public methods"

        private int clientId = 0;//Add-merge by ksingh50 for RMA-34243	
        private IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// 
        /// </summary>
        public bool IsRMDataCollection { get; private set; }

        /// <summary>
        /// Initializes a new instance of the CustomJwtFormat class
        /// </summary>
        /// <param name="issuer"></param>
        //Add-merge by ksingh50 for RMA-34243
        public CustomJwtFormat(int clientToken) 
        {
            clientId = clientToken;
        }

        public CustomJwtFormat() { }

        /// <summary>
        /// Author : vbisht7
        /// Date : 29 June, 2016
        /// Initializes a new instance of the CustomJwtFormat class.
        /// Set ConnectionString and issuer
        /// </summary>
        /// <param name="issuer">www.riskmaster.com</param>
        /// <param name="connectionString">SessionDB</param>
        public CustomJwtFormat(string issuer, string clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            _issuer = issuer;
            int.TryParse(clientId, out int iclientId);
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            RSAKeys.ConnectionString = configuration.GetValue<bool>("CloudDeployed") ? configuration.GetValue<string>("rmATenantSecurity") : configuration.GetConnectionString("RMXSecurity");
        }

        public CustomJwtFormat(int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.clientId = clientId;
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            RSAKeys.ConnectionString = configuration.GetValue<bool>("CloudDeployed") ? configuration.GetValue<string>("rmATenantSecurity") : configuration.GetConnectionString("RMXSecurity");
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
            try
            {
                if (data == null)
                {
                    throw new ArgumentNullException("data");
                }

                string audienceId = data.Properties.Items.ContainsKey(AudiencePropertyKey) ? data.Properties.Items[AudiencePropertyKey] : null;

                if (string.IsNullOrWhiteSpace(audienceId))
                {
                    throw new InvalidOperationException("AuthenticationTicket.Properties does not include audience");
                }

                if (data.Properties.Items["clientId"] == null)
                {
                    throw new InvalidOperationException("AuthenticationTicket.Properties does not include clientId");
                }

                JwtAuthHelper objJwtAuthHelper = new JwtAuthHelper(data.Properties.Items["clientId"], this.sessionConnectionString);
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
                    JWTModel objJWTModel = objJwtAuthHelper.GetJWTModelInstance(data.Principal.Identity.Name, jwt, audienceId, audience.LifeTime);
                    var saveJWTInDB = objJwtAuthHelper.SaveJWT(objJWTModel);
                    return saveJWTInDB.Result ? jwt : string.Empty;
                }

                return string.Empty;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>Reads the private key.</summary>
        /// <returns>The RSACryptoServiceProvider instance for private key.</returns>
        /// <exception cref="Exception">Could not read RSA private key</exception>
        private RSACryptoServiceProvider ReadPrivateKey()
        {
            RSAParameters rsaParams;
            using (var tr = new StringReader(RSAKeys.Instance.PrivateKey))
            {
                var pemReader = new PemReader(tr);
                var keyPair = pemReader.ReadObject() as AsymmetricCipherKeyPair;
                if (keyPair == null)
                {
                    throw new Exception("Could not read RSA private key");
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
        private RSACryptoServiceProvider ReadPublicKey()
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
                System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                System.Security.Claims.ClaimsPrincipal claimsPrincipal;

                try
                {
                    System.IdentityModel.Tokens.Jwt.JwtSecurityToken tokenReceived = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(protectedText);

                    var issuer = tokenReceived.Issuer; //"http://www.riskmaster.com";
                    IEnumerable<System.Security.Claims.Claim> lstClaims = tokenReceived.Claims;
                    foreach (var item in lstClaims)
                    {
                        if (item.Type.Equals("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata"))
                        {
                            clientId = Convert.ToInt32(item.Value);//Add-merge by ksingh50 for RMA-34243
                            break;
                        }
                    }

                    JwtAuthHelper objJwtAuthHelper = new JwtAuthHelper(clientId.ToString(), this.sessionConnectionString);//pass clientId here //Add-merge by ksingh50 for RMA-34243
                    List<string> strAudience = (List<string>)tokenReceived.Audiences;
                    var audience = strAudience.Count > 0 ? strAudience[0].ToString() : string.Empty;//"rmAUX";
                    Audience audForContext = objJwtAuthHelper.FindAudience(audience);

                    if (object.ReferenceEquals(audForContext, null))
                    {
                        throw new Exception("Unable to find active audience.");
                    }

                    this.IsRMDataCollection = audForContext.IsRMDataCollection;

                    var validationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
                    {
                        ValidAudience = audience,
                        IssuerSigningKey = new RsaSecurityKey(ReadPublicKey()),
                        ValidIssuer = issuer,
                        RequireExpirationTime = false
                    };

                    Microsoft.IdentityModel.Tokens.SecurityToken validatedToken;
                    claimsPrincipal = tokenHandler.ValidateToken(protectedText, validationParameters, out validatedToken);

                    var props = new AuthenticationProperties(new Dictionary<string, string> { { "audience", audience } });
                    var ticket = new AuthenticationTicket(claimsPrincipal, props, string.Empty);
                    string dataCollection = string.Empty;

                    //if (!(objJwtAuthHelper.RenewJWT(ticket.Principal.Identity.Name, Convert.ToInt32(clientId),ref dataCollection)))
                    //{
                    //        throw new Exception("Jwt renewal failed. Session expired. ");
                    //}
                    //else
                    //{
                    return ticket;
                    //}
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return null;
            }
        }

        public string Protect(AuthenticationTicket data, string purpose)
        {
            throw new NotImplementedException();
        }

        public AuthenticationTicket Unprotect(string protectedText, string purpose)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}