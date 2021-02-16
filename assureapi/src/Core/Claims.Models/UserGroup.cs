using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Models
{
    public class UserGroup
    {
        /// <summary>
        /// Gets or sets the User Or Group identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the User Or Group name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Type whether User Or Group.
        /// </summary>
        public string Type { get; set; }
    }
}
