namespace Claims.JwtAuthenticator
{
    using System.ComponentModel.DataAnnotations;

    public class Audience
    {
        [Key]
        [MaxLength(32)]
        public string AudienceId { get; set; }

        [MaxLength(80)]
        [Required]
        public string EncryptedSecret { get; set; }//Base64Secret

        [MaxLength(100)]
        [Required]
        public string Name { get; set; }

        [Required]
        public double LifeTime { get; set; }

        [Required]
        public string AllowedOrigin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is active; otherwise, <c>false</c>.
        /// </value>
        [Required]
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance Is RMDataCollection; otherwise, <c>false</c>.
        /// </value>
        [Required]
        public bool IsRMDataCollection { get; set; }
    }
}
