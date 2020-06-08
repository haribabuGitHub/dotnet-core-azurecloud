using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClaimsAPI.Models
{
    public class SSOConfig
    {
        /// <summary>
        /// 
        /// </summary>
        public SSOConfigFields SSOConfigFields { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<SSOConfigFields> list { get; set; }

        /// <summary>
        /// Gets or sets the list of supported SSO Protocol types. Currently Supported types (SAML2.0, WS-Fed)
        /// </summary>
        /// <value>
        /// The SSO Protocol Type.
        /// </value>
        public List<SSOProtocolType> SSOProtocolType { get; set; }

        /// <summary>
        /// Gets or sets the list of supported binding type for a SSO Protocol
        /// </summary>
        /// <value>
        /// SSOBindingType
        /// </value>
        public List<SSOBindingType> SSOBindingType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether intrenal rmA authentication is also enabled along with SSO Providers
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnabledInternalAuth { get; set; }

        /// <summary>
        /// Gets or sets the additional parameters.
        /// </summary>
        /// <value>
        /// The additional parameters.
        /// </value>
        public AdditionalParams AdditionalParams { get; set; }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        public string State { get; set; }
        
        public bool UseSSO { get; set; }
    }
}
