namespace Claims.Models
{
    public class Lookups
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="Codes"/> class.
        /// </summary>
        public Lookups()
        {
            this.Id = 0;
            this.desc = string.Empty;
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }


        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string desc { get; set; }
    }
}