// <copyright file="Field.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Application.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// This is a Class.
    /// </summary>
    public class Field
    {
        /// <summary>
        /// Gets or sets the Field Id.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        [JsonIgnore]
        public string FieldId { get; set; }

        /// <summary>
        /// Gets or sets the Pattern.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        [JsonIgnore]
        public string Pattern { get; set; }

        /// <summary>
        /// Gets or sets the Is Pattern.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        [JsonIgnore]
        public string IsPattern { get; set; }

        /// <summary>
        /// Gets or sets the File ID.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        [JsonIgnore]
        public string FileID { get; set; }

        /// <summary>
        /// Gets or sets the Item Type.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        [JsonIgnore]
        public string ItemType { get; set; }

        /// <summary>
        /// Gets or sets the Field Id.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        [JsonIgnore]
        public string DisplayCat { get; set; }

        /// <summary>
        /// Gets or sets the Field Id.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        [JsonIgnore]
        public int SeqNum { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        [JsonIgnore]
        public string FieldType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the supplemental.
        /// </summary>
        /// <value>
        /// The supplemental.
        /// </value>
        [JsonIgnore]
        public bool IsSupp { get; set; }

        /// <summary>
        /// Gets or sets the FieldLink.
        /// </summary>
        /// <value>
        /// The table.
        /// </value>
        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        public string FieldLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the FieldDescription.
        /// </summary>
        /// <value>
        /// The  FieldDescription.
        /// </value>
        public string FieldDescription { get; set; }

        /// <summary>
        /// Gets or sets the table.
        /// </summary>
        /// <value>
        /// The table.
        /// </value>
        public string Table { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the operation.
        /// </summary>
        /// <value>
        /// The operation.
        /// </value>
        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        public string Operation { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the code table.
        /// </summary>
        /// <value>
        /// The code table.
        /// </value>
        public string CodeTable { get; set; }

        /// <summary>
        /// Gets or sets the code identifier.
        /// </summary>
        /// <value>
        /// The code identifier.
        /// </value>
        public string CodeId { get; set; }

        /// <summary>
        /// Gets or sets the code identifier.
        /// </summary>
        /// <value>
        /// The code identifier.
        /// </value>
        [JsonIgnore]
        public string ShortCode { get; set; }

        /// <summary>
        /// Gets or sets the table identifier.
        /// </summary>
        /// <value>
        /// The table identifier.
        /// </value>
        public string TableID { get; set; }

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>
        /// The first name.
        /// </value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the mask.
        /// </summary>
        /// <value>
        /// The mask.
        /// </value>
        public string Mask { get; set; }

        /// <summary>
        /// Gets or sets the start currency.
        /// </summary>
        /// <value>
        /// The start currency.
        /// </value>
        public string StartCurrency { get; set; }

        /// <summary>
        /// Gets or sets the end currency.
        /// </summary>
        /// <value>
        /// The end currency.
        /// </value>
        public string EndCurrency { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public string StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        /// <value>
        /// The start time.
        /// </value>
        public string StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        public string EndTime { get; set; }

        /// <summary>
        /// Gets or sets the code list.
        /// </summary>
        /// <value>
        /// The code list.
        /// </value>
        [JsonIgnore]
        public string CodeList { get; set; }

        /// <summary>
        /// Gets or sets the table value.
        /// </summary>
        /// <value>
        /// The table value.
        /// </value>
        public List<TableValue> TableValues { get; set; }

        /// <summary>
        /// Gets or sets the Tab Index.
        /// </summary>
        /// <value>
        /// The  Tab Index.
        /// </value>
        [JsonIgnore]
        public string TabIndex { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the Required.
        /// </summary>
        /// <value>
        /// The  Required.
        /// </value>
        public bool Required { get; set; }

        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        /// <value>
        /// The  Id.
        /// </value>
        [JsonIgnore]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the Currency Symbol.
        /// </summary>
        /// <value>
        /// The  Currency Symbol.
        /// </value>
        [JsonIgnore]
        public string CurrencySymbol { get; set; }

        /// <summary>
        /// Gets or sets the Cols.
        /// </summary>
        /// <value>
        /// The  Cols.
        /// </value>
        [JsonIgnore]
        public string Cols { get; set; }

        /// <summary>
        /// Gets or sets the Rows.
        /// </summary>
        /// <value>
        /// The  Rows.
        /// </value>
        [JsonIgnore]
        public string Rows { get; set; }

        /// <summary>
        /// Gets or sets the Label.
        /// </summary>
        /// <value>
        /// The  Label.
        /// </value>
        [JsonIgnore]
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the Params.
        /// </summary>
        /// <value>
        /// The  Params.
        /// </value>
        [JsonIgnore]
        public dynamic Params { get; set; }

        /// <summary>
        /// Gets or sets the Level.
        /// </summary>
        /// <value>
        /// The  Level.
        /// </value>
        [JsonIgnore]
        public string Level { get; set; }

        /// <summary>
        /// Gets or sets the TableId.
        /// </summary>
        /// <value>
        /// The  TableId.
        /// </value>
        [JsonIgnore]
        public string TableId { get; set; }

        /// <summary>
        /// Gets or sets the MultiSelect.
        /// </summary>
        /// <value>
        /// The  MultiSelect.
        /// </value>
        public string MultiSelect { get; set; }

        /// <summary>
        /// Gets or sets the SubTable.
        /// </summary>
        /// <value>
        /// The  SubTable.
        /// </value>
        public string SubTable { get; set; }

        /// <summary>
        /// Gets or sets the UserGroups.
        /// </summary>
        /// <value>
        /// The  UserGroups.
        /// </value>
        public string UserGroups { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the Group.
        /// </summary>
        /// <value>
        /// The  Group.
        /// </value>
        [JsonIgnore]
        public bool Group { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the User.
        /// </summary>
        /// <value>
        /// The  User.
        /// </value>
        [JsonIgnore]
        public bool User { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the First.
        /// </summary>
        /// <value>
        /// Gets or Sets The  First.
        /// </value>
        [JsonIgnore]
        public bool First { get; set; }

        /// <summary>
        /// Gets or sets the SearchInputValue.
        /// </summary>
        /// <value>
        /// The  SearchInputValue.
        /// </value>
        public string SearchInputValue { get; set; }

        /// <summary>
        /// Gets or sets the SearchInputArray.
        /// </summary>
        /// <value>
        /// The  SearchInputArray.
        /// </value>
        public List<SearchInputValues> SearchInputArray { get; set; }

        /// <summary>
        /// Gets or sets the SearchInputValue.
        /// </summary>
        /// <value>
        /// The  SearchInputValue.
        /// </value>
        public List<CodeValue> CodeValues { get; set; }

        /// <summary>
        /// Gets or sets the CodeIDValues.
        /// </summary>
        public List<CodeIdValues> CodeIDValues { get; set; }

        /// <summary>
        /// ShouldSerializeCodeIDValues.
        /// </summary>
        /// <returns>SetPropCodeIdValues.</returns>
        public bool ShouldSerializeCodeIDValues()
        {
            return this.SetPropCodeIdValues();
        }

        /// <summary>
        /// ShouldSerializeStartCurrency.
        /// </summary>
        /// <returns>SetPropCurrency.</returns>
        public bool ShouldSerializeStartCurrency()
        {
            return this.SetPropCurrency();
        }

        /// <summary>
        /// ShouldSerializeEndCurrency.
        /// </summary>
        /// <returns>SetPropCurrency.</returns>
        public bool ShouldSerializeEndCurrency()
        {
            return this.SetPropCurrency();
        }

        /// <summary>
        /// ShouldSerializeCodeValues.
        /// </summary>
        /// <returns>SetPropCodeValues.</returns>
        public bool ShouldSerializeCodeValues()
        {
            return this.SetPropCodeValues();
        }

        /// <summary>
        /// ShouldSerializeCodeValues.
        /// </summary>
        /// <returns>SetPropCodeValues.</returns>
        public bool ShouldSerializeIsCommaListRequired()
        {
            return this.SetPropCodeValues();
        }

        /// <summary>
        /// ShouldSerializeSearchInputValue.
        /// </summary>
        /// <returns>SetPropSearchInputValue.</returns>
        public bool ShouldSerializeSearchInputValue()
        {
            return this.SetPropSearchInputValue();
        }

        /// <summary>
        /// Sho.uldSerializeStartTime.
        /// </summary>
        /// <returns>SetPropTime.</returns>
        public bool ShouldSerializeStartTime()
        {
            return this.SetPropTime();
        }

        /// <summary>
        /// ShouldSerializeEndTime.
        /// </summary>
        /// <returns>SetPropTime.</returns>
        public bool ShouldSerializeEndTime()
        {
            return this.SetPropTime();
        }

        /// <summary>
        /// ShouldSerializeStartDate.
        /// </summary>
        /// <returns>SetPropDate.</returns>
        public bool ShouldSerializeStartDate()
        {
            return this.SetPropDate();
        }

        /// <summary>
        /// ShouldSerializeEndDate.
        /// </summary>
        /// <returns>SetPropDate.</returns>
        public bool ShouldSerializeEndDate()
        {
            return this.SetPropDate();
        }

        /// <summary>
        /// ShouldSerializeSearchInputArray.
        /// </summary>
        /// <returns>SetPropSearchInputArray.</returns>
        public bool ShouldSerializeSearchInputArray()
        {
            return this.SetPropSearchInputArray();
        }

        /// <summary>
        /// SetPropDate.
        /// </summary>
        /// <param name="sFieldType">sFieldType.</param>
        /// <returns>true/false.</returns>
        private bool SetPropDate()
        {
            if (!this.IsSupp)
            {
                return this.FieldType == "7";
            }
            else
            {
                return this.FieldType == "3";
            }
        }

        /// <summary>
        /// SetPropCodeIdValues.
        /// </summary>
        /// <param name="sFieldType">sFieldType.</param>
        /// <returns>true/false.</returns>
        private bool SetPropCodeIdValues()
        {
            if (!this.IsSupp)
            {
                switch (this.FieldType)
                {
                    case "14":
                        return this.CodeTable.ToUpper() == "ACCOUNT";
                    case "4":
                        return true;
                    default:
                        return false;
                }
            }
            else
            {
                switch (this.FieldType)
                {
                    case "8":
                        return true;
                    default:
                        return false;
                }
            }
        }

        /// <summary>
        /// SetPropCurrency.
        /// </summary>
        /// <param name="sFieldType">sFieldType.</param>
        /// <returns>true/false.</returns>
        private bool SetPropCurrency()
        {
            return this.FieldType == "2";
        }

        /// <summary>
        /// SetPropCodeValues.
        /// </summary>
        /// <param name="sFieldType">sFieldType.</param>
        /// <returns>true/false.</returns>
        private bool SetPropCodeValues()
        {
            if (!this.IsSupp && this.CodeTable.ToUpper() != "ACCOUNT")
            {
                switch (this.FieldType)
                {
                    case "14":
                    case "15":
                    case "16":
                    case "3":
                    case "6":
                    case "9":
                        return true;
                    default:
                        return false;
                }
            }
            else if (this.IsSupp)
            {
                switch (this.FieldType)
                {
                    case "14":
                    case "15":
                    case "16":
                    case "6":
                    case "22":
                    case "9":
                        return true;
                    default:
                        return false;
                }
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// SetPropSearchInputValue.
        /// </summary>
        /// <param name="sFieldType">sFieldType.</param>
        /// <returns>true/false.</returns>
        private bool SetPropSearchInputValue()
        {
            if (!this.IsSupp)
            {
                switch (this.FieldType)
                {
                    case "0": //// Text
                    case "1":
                    case "5":
                    case "10":
                    case "11":
                    case "12":
                    case "13":
                    case "18":
                    case "19":
                    case "42":
                    case "21":
                    case "31":
                        return true;
                    default:
                        return false;
                }
            }
            else
            {
                switch (this.FieldType)
                {
                    case "5":
                    case "8":
                    case "0":
                    case "10":
                    case "11":
                    case "21":
                    case "16":
                    case "1":
                    case "12":
                    case "13":
                    case "18":
                    case "19":
                    case "42":
                    case "31":
                        return true;
                    default:
                        return false;
                }
            }
        }

        /// <summary>
        /// SetPropTime.
        /// </summary>
        /// <param name="sFieldType">sFieldType.</param>
        /// <returns>true/false.</returns>
        private bool SetPropTime()
        {
            if (!this.IsSupp)
            {
                return this.FieldType == "35";
            }
            else if (this.IsSupp)
            {
                return this.FieldType == "4";
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// SetPropSearchInputArray.
        /// </summary>
        /// <returns>true/false.</returns>
        private bool SetPropSearchInputArray()
        {
            if (this.IsSupp)
            {
                switch (this.FieldType)
                {
                    case "1":
                        return true;
                    default:
                        return false;
                }
            }
            else
            {
                switch (this.FieldType)
                {
                    case "11":
                        return true;
                    default:
                        return false;
                }
            }
        }
    }
}
