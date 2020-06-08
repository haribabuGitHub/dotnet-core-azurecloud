using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Claims.Logging.Model
{
    /// <summary>
    /// Log view model.
    /// </summary>
    public class LogViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LogViewModel"/> class.
        /// </summary>
        public LogViewModel()
        {
            this.LogType = "API";
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LogViewModel"/> class.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        public LogViewModel(string logType)
        {
            this.LogType = logType;
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [BsonElement("_id")]
        [JsonIgnore]
        public ObjectId Id { get; set; }

        /// <summary>
        /// Gets or sets the date.
        /// </summary>
        /// <value>
        /// The date.
        /// </value>
        [BsonElement("Date")]
        [JsonIgnore]
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        [BsonElement("Level")]
        public string Level { get; set; }

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        [BsonElement("Logger")]
        [JsonIgnore]
        public string Logger { get; set; }

        /// <summary>
        /// Gets or sets the log identifier.
        /// </summary>
        /// <value>
        /// The log identifier.
        /// </value>
        [JsonIgnore]
        public int LogId { get; set; }

        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        /// <value>
        /// The priority.
        /// </value>
        [BsonElement("priority")]
        public int Priority { get; set; }

        /// <summary>
        /// Gets or sets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        [BsonElement("clientid")]
        [JsonIgnore]
        public int ClientId { get; set; }

        /// <summary>
        /// Gets or sets the caller identifier.
        /// </summary>
        /// <value>
        /// The caller identifier.
        /// </value>
        [BsonElement("callerid")]
        public string CallerId { get; set; }

        /// <summary>
        /// Gets or sets the target DSN.
        /// </summary>
        /// <value>
        /// The target DSN.
        /// </value>
        [BsonElement("targetdsn")]
        public string TargetDSN { get; set; }

        /// <summary>
        /// Gets or sets the severity.
        /// </summary>
        /// <value>
        /// The severity.
        /// </value>
        [BsonElement("severity")]
        public string Severity { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [BsonElement("title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        [BsonElement("timestamp")]
        public string Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the timestamp text.
        /// </summary>
        /// <value>
        /// The timestamp text.
        /// </value>
        public string TimestampText { get; set; }

        /// <summary>
        /// Gets or sets the name of the machine.
        /// </summary>
        /// <value>
        /// The name of the machine.
        /// </value>
        [BsonElement("machinename")]
        public string MachineName { get; set; }

        /// <summary>
        /// Gets or sets the name of the application domain.
        /// </summary>
        /// <value>
        /// The name of the application domain.
        /// </value>
        [BsonElement("appdomainname")]
        public string AppDomainName { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [BsonElement("Message")]
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the formatted message.
        /// </summary>
        /// <value>
        /// The formatted message.
        /// </value>
        [BsonElement("stacktrace")]
        public string StackTrace { get; set; }

        /// <summary>
        /// Gets or sets the type of the log.
        /// </summary>
        /// <value>
        /// The type of the log.
        /// </value>
        [BsonElement("logtype")]
        public string LogType { get; set; }

        /// <summary>
        /// Gets or sets the properties.
        /// </summary>
        /// <value>
        /// The properties.
        /// </value>
        [BsonElement("Properties")]
        [JsonIgnore]
        public Dictionary<object, object> Properties { get; set; }
    }
}
