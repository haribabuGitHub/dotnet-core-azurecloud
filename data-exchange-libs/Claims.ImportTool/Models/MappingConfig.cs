
using System.Collections.Generic;

namespace ImportTools.Models
{
    public class MappingConfigField
    {
        /// <summary>
        /// Gets or sets the Map Flag.
        /// </summary>
        public bool MapFlag { get; set; }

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
        /// Gets or sets Type of data fields for example if the fields are string/date/number or supplemental fields.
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
        /// Gets or sets ShowOnUI.
        /// </summary>
        public bool ShowOnUI { get; set; }

        /// <summary>
        /// Gets or sets Format.
        /// </summary>
        public string Format { get; set; }

        //sbose34 added for PPY 

        /// <summary>
        /// Gets or sets Length.
        /// </summary>
        public string Length { get; set; }


        //sbose34 added for Supplemental Fields
        /// <summary>
        /// Gets or sets Caption of Supplemental Fields.
        /// </summary>
        public string Caption { get; set; }

        //sbose34 added for Supplemental Fields
        /// <summary>
        /// Gets or sets Delimeter of Supplemental Fields.
        /// </summary>
        public string Delimeter { get; set; }

        //sbose34 added for date converion 
        /// <summary>
        /// Gets or sets whether dateconverion is required or not
        /// </summary>
        public string Dateconversion { get; set; }

        /// <summary>
        /// Gets or sets for SuppTableName for dynamic supplemental fields
        /// </summary>
        public string SuppTableName { get; set; }

        /// <summary>
        /// Gets or sets the PositiveCriteria for a boolean to become true.
        /// </summary>
        public string PositiveCriteria { get; set; }

        /// <summary>
        /// Gets or sets for Databasefieldsize for dynamic supplemental fields from supp dictionary
        /// </summary>
        public int DataBaseFieldSize { get; set; } = 0;

        /// <summary>
        /// Gets or sets for key true by default for dynamic supplemental fields
        /// </summary>
        public bool DynamicSupplemental { get; set; }

        /// <summary>
        /// Gets or sets value for DynamicSuppCatId.
        /// </summary>
        public List<DynamicSuppCategoriesFromMapping> DynamicSuppCategories { get; set; } = new List<DynamicSuppCategoriesFromMapping>();

        /// <summary>
        /// Gets or sets value for FieldTypeId.
        /// </summary>
        public int FieldTypeId { get; set; }

        /// <summary>
        /// Gets or sets whether ByPassValidation is required or not
        /// </summary>
        public bool ByPassValidation { get; set; }

        /// <summary>
        /// Gets or sets Maximum Length for Supplemental Type Number
        /// </summary>
        public int SuppTypeMaxLength { get; set; }
    }

    public class DynamicSuppCategoriesFromMapping
    {
        /// <summary>
        /// Gets or Sets the Category Id for dynamic suplementals.
        /// </summary>
        public int SuppCatId { get; set; }

        /// <summary>
        /// Gets or Sets the Category Name for dynamic suplementals.
        /// </summary>
        public string SuppCatName { get; set; }
    }
    public class MappingConfigMetadataContent
    {
        public string TableName { get; set; }
        public string Primarykey { get; set; }
        public string JoinTables { get; set; }
        public string JoinColumn { get; set; }
        public string SourceErrorField { get; set; }
        public string SourceErrorValue { get; set; }
        ////sbose34 added for PPY
        public string sURL { get; set; }
        public string HTTPMethods { get; set; }

        public string Keyname { get; set; }
        //sbose34 added for BEAKON
        public string XPath { get; set; }

        //sbose34 added for Generic API
        public string Bodykey { get; set; }

        //sbose34 added for RMA-97360
        public string PostRuleEngineMethod { get; set; }

        public string PreImportApiCall { get; set; }
        public string PreImportApiCallHTTPMethod { get; set; }
        public string PreImportApiCallUrl { get; set; }

        public string HeaderIdentifier { get; set; }
        public string LineItemIdentifier { get; set; }

        //psable added for RMA-102437
        public string AttachTableToDiary { get; set; }

        public string DiaryActivityDesc { get; set; }

        // sbose34 added for get or set the APICategory
        public string APICategory { get; set; }

        public string AdvancedHeaderTrailerAuthentication { get; set; }
        public char Seperator { get; set; }

        public string MultiCodeSeperator { get; set; } // denotes the seprator for multiplecode look up for dynamic
        
        public string GenericValidation { get; set; } // added for API calling for custom validation which are generic in nature

        public string DateFormat { get; set; } // added for DateFormat identification for dynamic fields for example dynamic supplemental fields

        public List<SourceFileModification> SourceFileModification { get; set; } = new List<SourceFileModification>();

    }
    public class HeaderMappingConfigMedataContent
    {
        public string SourceFieldname { get; set; }

        public string Sourcekeyname { get; set; }
    }

    public class TrailerMappingConfigMedataContent
    {
        public string SourceFieldname { get; set; }

        public string Sourcekeyname { get; set; }
    }

    public class FieldMapping
    {
        public string FieldName { get; set; }
        public string PropertyName { get; set; }
        public string ParentProperty { get; set; }
    }

    public class SourceFileModification
    {
        public string LTrim { get; set; }
        public string RTrim { get; set; }
    }
}
