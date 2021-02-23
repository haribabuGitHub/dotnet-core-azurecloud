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
    public class ImportTool : ImportToolJob
    {
        /// <summary>
        /// Gets or sets InputObject.
        /// </summary>
        public ExpandoObject InputObject { get; set; }

        /// <summary>
        /// Gets or sets Optionset.
        /// </summary>
        public Optionset Optionset { get; set; }

        /// <summary>
        /// Gets or sets ValidatingMachineId.
        /// </summary>
        public string ValidatingMachineId { get; set; }

        /// <summary>
        /// Gets or sets ImportingMachineId.
        /// </summary>
        public string ImportingMachineId { get; set; }

        /// <summary>
        /// Gets or sets Errors.
        /// </summary>
        public Dictionary<string, List<string>> Errors { get; set; } = new Dictionary<string, List<string>>(); //reinitialised with empty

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
        /// Gets or sets SourceObject.
        /// </summary>
        public List<MappingConfigField> sourceobject { get; set; }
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

        /// <summary>
        /// Gets or sets ShowOnUI.
        /// </summary>
        public bool ShowOnUI { get; set; }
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
