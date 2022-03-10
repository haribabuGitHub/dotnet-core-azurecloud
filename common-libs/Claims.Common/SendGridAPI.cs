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
        public string Email { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class Cc
    {
        /// <summary>
        /// 
        /// </summary>
        public string Email { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class Bcc
    {
        /// <summary>
        /// 
        /// </summary>
        public string Email { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class Personalization
    {
        /// <summary>
        /// 
        /// </summary>
        public List<To> To { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Cc> Cc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Bcc> Bcc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Subject { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class From
    {
        /// <summary>
        /// 
        /// </summary>
        public string Email { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class Content
    {
        /// <summary>
        /// 
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Value { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class EmailAttachment
    {
        /// <summary>
        /// 
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Filename { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Disposition { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class SendGridApi
    {
        /// <summary>
        /// 
        /// </summary>
        public List<Personalization> Personalizations { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public From From { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Content> Content { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<EmailAttachment> Attachments { get; set; }
    }
}