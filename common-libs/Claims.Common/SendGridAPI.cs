using System.Collections.Generic;

namespace Claims.Common
{
    /// <summary>
    /// 
    /// </summary>
    public class To
    {
        /// <summary>
        /// 
        /// </summary>
        public string email { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class Cc
    {
        /// <summary>
        /// 
        /// </summary>
        public string email { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class Bcc
    {
        /// <summary>
        /// 
        /// </summary>
        public string email { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class Personalization
    {
        /// <summary>
        /// 
        /// </summary>
        public List<To> to { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Cc> cc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Bcc> bcc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string subject { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class From
    {
        /// <summary>
        /// 
        /// </summary>
        public string email { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class Content
    {
        /// <summary>
        /// 
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string value { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class EmailAttachment
    {
        /// <summary>
        /// 
        /// </summary>
        public string content { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string filename { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string disposition { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class SendGridAPI
    {
        /// <summary>
        /// 
        /// </summary>
        public List<Personalization> personalizations { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public From from { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Content> content { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<EmailAttachment> attachments { get; set; }
    }
}
