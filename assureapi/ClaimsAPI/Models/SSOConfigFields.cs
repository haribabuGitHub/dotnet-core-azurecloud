using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClaimsAPI.Models
{
    public class SSOConfigFields
    {
        /// <summary>
        /// Gets or sets the user attribute.
        /// </summary>
        /// <value>
        /// The user attribute.
        /// </value>
        public string UserAttribute { get; set; }

        /// <summary>
        /// Gets or sets the AuthProviderID
        /// </summary>
        /// <value>
        /// AuthProviderID
        /// </value>
        public int AuthProviderID { get; set; }

        /// <summary>
        /// Gets or sets the url of the Identity Provider.
        /// </summary>
        /// <value>
        /// The url of the Identity Provider
        /// </value>
        public string IdpDisplayName { get; set; }
        /// <summary>
        /// Gets or sets SSOProtocol ID
        /// </summary>
        /// <value>
        /// SSOProtocol
        /// </value>
        public string SSOProtocolId { get; set; }

        /// <summary>
        /// Gets or sets SSOProtocol NAme
        /// </summary>
        /// <value>
        /// SSOProtocol
        /// </value>
        public string SSOProtocolName { get; set; }

        /// <summary>
        /// Gets or sets the url of the Identity Provider.
        /// </summary>
        /// <value>
        /// The url of the Identity Provider
        /// </value>
        public string IdpURL { get; set; }

        /// <summary>
        /// Gets or sets SSOBinding Name
        /// </summary>
        /// <value>
        /// SSOBinding
        /// </value>
        public string SSOBindingName { get; set; }

        /// <summary>
        /// Gets or sets SSOBinding ID
        /// </summary>
        /// <value>
        /// SSOBinding
        /// </value>
        public string SSOBindingId { get; set; }

        /// <summary>
        /// Gets or sets the IDP Issuer
        /// </summary>
        /// <value>
        /// The IDP Issuer
        /// </value>
        public string Issuer { get; set; }

        /// <summary>
        /// Gets or sets the Service Provider Issuer
        /// </summary>
        /// <value>
        /// The Service Provider Issuer
        /// </value>
        public string SPIssuer { get; set; }

        /// <summary>
        /// Gets or sets SSOBinding 
        /// </summary>
        /// <value>
        /// SSOBinding
        /// </value>
        ///         
        public string SSOBindingURI { get; set; }

        /// <summary>
        /// Gets or sets Certificate Name 
        /// </summary>
        /// <value>
        /// SSOBinding
        /// </value>
        ///         
        public string CertificateName { get; set; }

        /// <summary>
        /// Gets or sets Enable Single Log Out
        /// </summary>
        /// <value>
        /// SSOBinding
        /// </value>


        public string CertificatePassword { get; set; }

        /// <summary>
        /// Gets or sets Enable Single Log Out
        /// </summary>
        /// <value>
        /// SSOBinding
        /// </value>

        public bool EnableSingleLogout { get; set; }

        /// <summary>
        /// Gets or sets Enable Single Log Out
        /// </summary>
        /// <value>
        /// SSOBinding
        /// </value>
        ///         
        public string SingleLogOutUrl { get; set; }

        /// <summary>
        /// Gets or sets the Name Attribute to Email Id 
        /// </summary>
        public bool MatchNameIDWithEmail { get; set; }
        /// <summary>
        /// Gets or sets Generate Self signed Certificate
        /// </summary>
        public bool GenerateSelfsignedCertificate { get; set; }

        /// <summary>
        /// Gets or sets open SSl ExePath
        /// </summary>
        public string OpenSSlExePath { get; set; }

        /// <summary>
        /// Gets or sets Certificate Generate Here
        /// </summary>
        public string CertificateGenerateHere { get; set; }

        /// <summary>
        /// Gets or sets  Certificate Validity Days
        /// </summary>
        public int CertificateValidityDays { get; set; }
        /// Gets or sets the file stream.
        /// </summary>
        /// <value>
        /// The file stream.
        /// </value>
        public byte[] FileStream { get; set; }

    }
}
