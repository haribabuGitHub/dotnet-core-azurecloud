using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Claims.JwtAuthenticator
{
    public class JwtRequirement 
    {
        [DataMember]
        public string Session_Id { get; set; }
        [DataMember]
        public string Client_Id { get; set; }

        [DataMember]
        public string UserName { get; set; }
        
        [DataMember]
        public string DSN { get; set; }
        /// <summary>
        /// Gets or sets the audience.
        /// </summary>
        /// <value>
        /// The audience.
        /// </value>
        [DataMember]
        public string Audience { get; set; }
    }
}
