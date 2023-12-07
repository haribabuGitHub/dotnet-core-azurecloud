using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;
using System.Dynamic;

namespace ImportTools.Models
{
    public class Optionset
    {
        /// <summary>
        /// Gets or sets SelectedOptionset.
        /// </summary>
        public ExpandoObject SelectedOptionset { get; set; }

        /// <summary>
        /// Gets or sets OptionsetId.
        /// </summary>
        public int OptionsetId { get; set; }
    }
    public class ImportToolDataModel 
    {
        public ImportToolDataModel()
        {
            Errors = new  Dictionary<string, List<string>>();

            PreImportApiObject = new ExpandoObject();
        }

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string OptionsetName { get; set; }
        /// <summary>
        /// Gets or sets InputObject.
        /// </summary>
        public ExpandoObject InputObject { get; set; }

        /// <summary>
        /// Gets or sets PreImportApiObject.
        /// </summary>
        public ExpandoObject PreImportApiObject { get; set; }

        /// <summary>
        /// Gets or sets Optionset.
        /// </summary>
        public Optionset Optionset { get; set; }

        /// <summary>
        /// Gets or sets TaskType.
        /// </summary>
        public string TaskType { get; set; }
        /// <summary>
        /// Gets or sets Id.
        /// </summary>
        public int IncrementCount { get; set; }

        /// <summary>
        /// Gets or sets ValidatingMachineId.
        /// </summary>
        public string ValidatingMachineId { get; set; }

        /// <summary>
        /// Gets or sets ValidatingMachineId.
        /// </summary>
        public string InsertingMachineId { get; set; }


        /// <summary>
        /// Gets or sets ImportingMachineId.
        /// </summary>
        public string ImportingMachineId { get; set; }

        /// <summary>
        /// Gets or sets FileFormat.
        /// </summary>
        public string FileFormat { get; set; }

        /// <summary>
        /// Gets or sets ImportType.
        /// </summary>
        public string ImportType { get; set; }

        /// <summary>
        /// Gets or sets Errors.
        /// </summary>
        public Dictionary<string, List<string>> Errors { get; set; } //reinitialised with empty

        /// <summary>
        /// Gets or sets JobId.
        /// </summary>
        public int JobId { get; set; } // = 0

        /// <summary>
        /// Gets or sets a value indicating whether importtool object is valid or not.
        /// </summary>
        public bool IsValidObject { get; set; } //= false //false OR importerror is true

        /// <summary>
        /// Gets or sets a value indicating whether record is imported.
        /// </summary>
        public bool RecordImported { get; set; } //= false //false

        /// <summary>
        /// Gets or sets a value indicating whether import was successful or not.
        /// </summary>
        public bool ImportError { get; set; } //= false //

        /// <summary>
        /// Gets or sets a value indicating whether validation is in process.
        /// </summary>
        public bool IsValidating { get; set; } //= false //true

        /// <summary>
        /// Gets or sets a value indicating whether validation is done.
        /// </summary>
        public bool ValidationDone { get; set; } //= false //true

        /// <summary>
        /// Gets or sets a value indicating whether import is in process.
        /// </summary>
        public bool IsImporting { get; set; } //= false

        /// <summary>
        /// Gets or sets a value indicating whether import process gave any warning.
        /// </summary>
        public bool ImportWarning { get; set; } //= false

        /// <summary>
        /// Gets or sets ClaimsRefId.
        /// </summary>
        public string ClaimsRefId { get; set; }

        /// <summary>
        /// Gets or sets ClientId.
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// Gets or sets ClaimsDsnName.
        /// </summary>
        public string ClaimsDsnName { get; set; }

        /// <summary>
        /// Gets or sets Revalidate.
        /// </summary>
        public bool Revalidate { get; set; } //= true
        public List<MappingConfigField> Sourceobject { get; set; }
        public bool DataVerification { get; set; }

        //sbose34 added for HeaderTrailer File Processing -RMA-99987
        public IDictionary<string, dynamic> HeaderJson { get; set; }
        public IDictionary<string, dynamic> TrailerJson { get; set; }
        public List<IDictionary<string, dynamic>> DetailsJson { get; set; }
        public int DetailsCount { get; set; }

        public List<FieldMapping> FieldsMapping { get; set; }
    }
}
