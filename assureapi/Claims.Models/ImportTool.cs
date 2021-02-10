namespace Claims.Models
{
    using System.Collections.Generic;
    using System.Dynamic;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using Newtonsoft.Json;

    /// <summary>
    /// ImportTool model.
    /// </summary>
    public class ImportTool
    {
        /// <summary>
        /// Gets or sets Id.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets InputObject.
        /// </summary>
        public ExpandoObject InputObject { get; set; }

        /// <summary>
        /// Gets or sets Optionset.
        /// </summary>
        public Optionset Optionset { get; set; }

        /// <summary>
        /// Gets or sets TaskType.
        /// </summary>
        public string TaskType { get; set; }

        /// <summary>
        /// Gets or sets ValidatingMachineId.
        /// </summary>
        public string ValidatingMachineId { get; set; }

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
        public Dictionary<string, List<string>> Errors { get; set; } = new Dictionary<string, List<string>>(); //reinitialised with empty

        /// <summary>
        /// Gets or sets JobId.
        /// </summary>
        public int JobId { get; set; } // = 0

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
        /// Gets or sets ClaimsRefId.
        /// </summary>
        public int ClaimsRefId { get; set; }

        /// <summary>
        /// Gets or sets ClientId.
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// Gets or sets ClaimsDsnName.
        /// </summary>
        public string ClaimsDsnName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Revalidate is true.
        /// </summary>
        public bool Revalidate { get; set; }

        /// <summary>
        /// Gets or sets SourceObject.
        /// </summary>
        public List<MappingConfigField> SourceObject { get; set; }

        /// <summary>
        ///  Gets or sets a value indicating whether DataVerification is true.
        /// </summary>
        public bool DataVerification { get; set; }
    }

    /// <summary>
    /// Optionset model.
    /// </summary>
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

    public class MappingConfigField
    {
        /// <summary>
        /// Gets or sets SupplementalField.
        /// </summary>
        public SupplementalField SupplementalField { get; set; }

        /// <summary>
        /// Gets or sets SourceFieldName.
        /// </summary>
        public string SourceFieldName { get; set; }

        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets PropertyName.
        /// </summary>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets Type.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets CodesTable.
        /// </summary>
        public string CodesTable { get; set; }

        /// <summary>
        /// Gets or sets Fieldlink.
        /// </summary>
        public string Fieldlink { get; set; }

        /// <summary>
        /// Gets or sets SearchArea.
        /// </summary>
        public string SearchArea { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Required is true.
        /// </summary>
        public bool Required { get; set; }

        /// <summary>
        /// Gets or sets ParentProperty.
        /// </summary>
        public string ParentProperty { get; set; }

        /// <summary>
        /// Gets or sets IsList.
        /// </summary>
        public string IsList { get; set; }

        /// <summary>
        /// Gets or sets Format.
        /// </summary>
        public string Format { get; set; }
    }

    /// <summary>
    /// SupplementalField.
    /// </summary>
    public class SupplementalField
    {
        /// <summary>
        /// Gets or sets FieldName.
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// Gets or sets FieldType.
        /// </summary>
        public string FieldType { get; set; }

        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        public ExpandoObject Value { get; set; }
    }
}
