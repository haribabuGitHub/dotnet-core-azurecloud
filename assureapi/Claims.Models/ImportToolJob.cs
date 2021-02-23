using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Claims.Models
{
    /// <summary>
    /// ImportToolJob.
    /// </summary>
    public class ImportToolJob
    {
        /// <summary>
        /// Gets or sets Id.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets JobId.
        /// </summary>
        public int JobId { get; set; }

        public string OptionsetName { get; set; }
        /// <summary>
        /// Gets or sets TaskType.
        /// </summary>
        public string TaskType { get; set; }

        /// <summary>
        /// Gets or sets FileFormat.
        /// </summary>
        public string FileFormat { get; set; }

        /// <summary>
        /// Gets or sets ImportType.
        /// </summary>
        public string ImportType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether importtool object is valid or not.
        /// </summary>
        public bool IsValidObject { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether record is imported.
        /// </summary>
        public bool RecordImported { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether import was successful or not.
        /// </summary>
        public bool ImportError { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether validation is in process.
        /// </summary>
        public bool IsValidating { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether validation is done.
        /// </summary>
        public bool ValidationDone { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether import is in process.
        /// </summary>
        public bool IsImporting { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether import process gave any warning.
        /// </summary>
        public bool ImportWarning { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Revalidate is true.
        /// </summary>
        public bool Revalidate { get; set; }

        /// <summary>
        ///  Gets or sets a value indicating whether DataVerification is true.
        /// </summary>
        public bool DataVerification { get; set; }

        /// <summary>
        /// Gets or sets DateOfExecution.
        /// </summary>
        [BsonIgnore]
        public string DateOfExecution { get; set; }

        /// <summary>
        /// Gets or sets the options.
        /// </summary>
        /// <value>
        /// The errors.
        /// </value>
        [BsonIgnore]
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}
