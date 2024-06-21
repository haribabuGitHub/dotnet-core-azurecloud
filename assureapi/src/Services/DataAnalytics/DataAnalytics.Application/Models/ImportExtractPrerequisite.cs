namespace DataAnalytics.Application.Models
{
    public class ImportExtractPrerequisite
    {
        public ImportExtractPrerequisite()
        {
            this.Message = string.Empty;
            this.Result = false;
        }
        /// <summary>
        /// Gets or sets the Message.
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// Gets or sets the Result.
        /// </summary>
        public bool Result { get; set; }
    }
}
