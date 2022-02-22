namespace Claims.Models
{
    public class UserLookup
    {

        /// <summary>
        /// Initializes a new instance of the user lookup.
        /// </summary>
        public UserLookup()
        {
            this.groupID = 0;
            this.userID = 0;
            this.name = string.Empty;
            this.type = string.Empty;
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier of group.
        /// </value>
        public int groupID { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier of user.
        /// </value>
        public int userID { get; set; }


        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// Name of user or group.
        /// </value>
        public string name { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The type, whether user or group.
        /// </value>
        public string type { get; set; }
    }
}