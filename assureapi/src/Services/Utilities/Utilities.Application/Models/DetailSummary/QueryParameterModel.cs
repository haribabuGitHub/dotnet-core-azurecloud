using Newtonsoft.Json;
using System.Collections.Generic;

namespace Utilities.Application.Models.DetailSummary
{
    /// <summary>
    /// Gets State Result.
    /// </summary>
    public class QueryParameterModel
    {
        public enum DBType
        {
            Main = 0,
            Security = 1,
            Session = 2,
            TM = 3
        }

        /// <summary>
        /// Source XML name
        /// </summary>
        [JsonProperty("source")]
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Filter parameters
        /// </summary>
        [JsonProperty("dicParameters")]
        public Dictionary<string, object> DicParameters { get; set; }

        /// <summary>
        /// Data base type
        /// </summary>
        public DBType DatabaseType { get; set; }
    }
}