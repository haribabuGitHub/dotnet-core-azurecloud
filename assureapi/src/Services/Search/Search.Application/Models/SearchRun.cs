// <copyright file="SearchRun.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Application.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Model describing search fields/display fields of a search.
    /// </summary>
    public class SearchRun
    {
        /// <summary>
        /// Gets or sets the page no.
        /// </summary>
        /// <value>
        /// The page no.
        /// </value>
        [JsonIgnore]
        public string PageNo { get; set; }

        /// <summary>
        /// Gets or sets the row Start.
        /// </summary>
        /// <value>
        /// The row start.
        /// </value>
        [JsonIgnore]
        public string RowStart { get; set; }

        /// <summary>
        /// Gets or sets the total records.
        /// </summary>
        /// <value>
        /// The total records.
        /// </value>
        [JsonIgnore]
        public string TotalRecords { get; set; }

        /// <summary>
        /// Gets or sets the look up identifier.
        /// </summary>
        /// <value>
        /// The look up identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public string LookUpId { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        [JsonIgnore]
        public string PageSize { get; set; }

        /// <summary>
        /// Gets or sets the maximum results.
        /// </summary>
        /// <value>
        /// The maximum results.
        /// </value>
        [JsonIgnore]
        public string MaxResults { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        public int ViewId { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        public int CatId { get; set; }

        /// <summary>
        /// Gets or sets the view Name.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public string ViewName { get; set; }

        /// <summary>
        /// Gets or sets the name of the form.
        /// </summary>
        /// <value>
        /// The name of the form.
        /// </value>
        [JsonIgnore]
        public string FormName { get; set; }

        /// <summary>
        /// Gets or sets get user date format.
        /// </summary>
        /// <value>
        /// The user date format.
        /// </value>
        public string UserDateFormat { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        public string TableRestrict { get; set; }

        /// <summary>
        /// Gets or sets the code field restrict.
        /// </summary>
        /// <value>
        /// The code field restrict.
        /// </value>
        public string CodeFieldRestrict { get; set; }

        /// <summary>
        /// Gets or sets the code field restrict identifier.
        /// </summary>
        /// <value>
        /// The code field restrict identifier.
        /// </value>
        public string CodeFieldRestrictId { get; set; }

        /// <summary>
        /// Gets or sets the system ex.
        /// </summary>
        /// <value>
        /// The system ex.
        /// </value>
        public string SysEx { get; set; }

        /// <summary>
        /// Gets or sets the table identifier.
        /// </summary>
        /// <value>
        /// The table identifier.
        /// </value>
        public string TableId { get; set; }

        /// <summary>
        /// Gets or sets the sound ex.
        /// </summary>
        /// <value>
        /// The sound ex.
        /// </value>
        public string IsSoundexEnabled { get; set; }

        /// <summary>
        /// Gets or sets the display fields.
        /// </summary>
        /// <value>
        /// The display fields.
        /// </value>
        public string SortFields { get; set; }

        /// <summary>
        /// Gets or sets the search fields.
        /// </summary>
        /// <value>
        /// The search fields.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public List<Field> SearchFields { get; set; }

        /// <summary>
        /// Gets or sets the search fields.
        /// </summary>
        /// <value>
        /// The search fields.
        /// </value>
        public List<Field> ViewSearchFields { get; set; }

        /// <summary>
        /// Gets or sets the search fields.
        /// </summary>
        /// <value>
        /// The search fields.
        /// </value>
        public List<DisplayField> DisplayFields { get; set; }

        /// <summary>
        /// Gets or sets the name of the search.
        /// </summary>
        /// <value>
        /// The name of the search.
        /// </value>
        public string QuickLookupValue { get; set; }

        /// <summary>
        /// Gets or sets the name of the search.
        /// </summary>
        /// <value>
        /// The name of the search.
        /// </value>
        [JsonIgnore]
        public string Criteria { get; set; }

        /// <summary>
        /// Gets or sets the name of the search.
        /// </summary>
        /// <value>
        /// The name of the search.
        /// </value>
        [JsonIgnore]
        public long EntityTableRestrict { get; set; }

        /// <summary>
        /// Gets or sets the name of the search.
        /// </summary>
        /// <value>
        /// The name of the search.
        /// </value>
        [JsonIgnore]
        public string SearchJustFieldNames { get; set; }

        /// <summary>
        /// Gets or sets the name of the search.
        /// </summary>
        /// <value>
        /// The name of the search.
        /// </value>
        [JsonIgnore]
        public string SearchQueryFields { get; set; }

        // Properties that not used as of now

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        [JsonIgnore]
        public string UseFullEntitySearch { get; set; }

        /// <summary>
        /// Gets or sets the default search.
        /// </summary>
        /// <value>
        /// The default search.
        /// </value>
        [JsonIgnore]
        public string DefaultSearch { get; set; }

        /// <summary>
        /// Gets or sets the default view identifier.
        /// </summary>
        /// <value>
        /// The default view identifier.
        /// </value>
        [JsonIgnore]
        public string DefaultViewId { get; set; }

        /// <summary>
        /// Gets or sets the search cat.
        /// </summary>
        /// <value>
        /// The search cat.
        /// </value>
        [JsonIgnore]
        public string SearchCat { get; set; }

        /// <summary>
        /// Gets or sets the admin table.
        /// </summary>
        /// <value>
        /// The admin table.
        /// </value>
        [JsonIgnore]
        public string AdmTable { get; set; }

        /// <summary>
        /// Gets or sets the entity table identifier.
        /// </summary>
        /// <value>
        /// The entity table identifier.
        /// </value>
        [JsonIgnore]
        public string EntityTableId { get; set; }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        [JsonIgnore]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the type of the look up.
        /// </summary>
        /// <value>
        /// The type of the look up.
        /// </value>
        [JsonIgnore]
        public string LookUpType { get; set; }

        /// <summary>
        /// Gets or sets the select org levels.
        /// </summary>
        /// <value>
        /// The select org levels.
        /// </value>
        [JsonIgnore]
        public string SelOrgLevels { get; set; }

        /// <summary>
        /// Gets or sets the set to default.
        /// </summary>
        /// <value>
        /// The set to default.
        /// </value>
        [JsonIgnore]
        public string SetToDefault { get; set; }

        /// <summary>
        /// Gets or sets the allow policy search.
        /// </summary>
        /// <value>
        /// The allow policy search.
        /// </value>
        [JsonIgnore]
        public string AllowPolicySearch { get; set; }

        /// <summary>
        /// Gets or sets the language identifier.
        /// </summary>
        /// <value>
        /// The language identifier.
        /// </value>
        [JsonIgnore]
        public string LangId { get; set; }

        /// <summary>
        /// Gets or sets the pi parent comp.
        /// </summary>
        /// <value>
        /// The pi parent comp.
        /// </value>
        [JsonIgnore]
        public string PiParentComp { get; set; }

        /// <summary>
        /// Gets or sets the display field.
        /// </summary>
        /// <value>
        /// The display field.
        /// </value>
        [JsonIgnore]
        public string AdminTrackDisplayFld { get; set; }

        /// <summary>
        /// Gets or sets the views.
        /// </summary>
        /// <value>
        /// The views.
        /// </value>
        [JsonIgnore]
        public string Views { get; set; }

        /// <summary>
        /// Gets or sets the event date.
        /// </summary>
        /// <value>
        /// The event date.
        /// </value>
        [JsonIgnore]
        public string EventDate { get; set; }

        /// <summary>
        /// Gets or sets the claim date.
        /// </summary>
        /// <value>
        /// The claim date.
        /// </value>
        [JsonIgnore]
        public string ClaimDate { get; set; }

        /// <summary>
        /// Gets or sets the policy date.
        /// </summary>
        /// <value>
        /// The policy date.
        /// </value>
        [JsonIgnore]
        public string PolicyDate { get; set; }

        /// <summary>
        /// Gets or sets the filter.
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        [JsonIgnore]
        public string Filter { get; set; }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [JsonIgnore]
        public string RowId { get; set; }

        /// <summary>
        /// Gets or sets the name of the table.
        /// </summary>
        /// <value>
        /// The name of the table.
        /// </value>
        [JsonIgnore]
        public string TableName { get; set; }

        /// <summary>
        /// Gets or sets the order.
        /// </summary>
        /// <value>
        /// The order.
        /// </value>
        [JsonIgnore]
        public string Order { get; set; }

        /// <summary>
        /// Gets or sets if back.
        /// </summary>
        /// <value>
        /// If back.
        /// </value>
        [JsonIgnore]
        public string IfBack { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the name of the form.
        /// </summary>
        /// <value>
        /// The name of the form.
        /// </value>
        [JsonIgnore]
        public bool IsPayAdvanceSearch { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        [JsonIgnore]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        [JsonIgnore]
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        [JsonIgnore]
        public string Settings { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        public string FieldRestrict { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        [JsonIgnore]
        public string LangCode { get; set; }

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        [JsonIgnore]
        public string PageId { get; set; } // remove as no ref found

        /// <summary>
        /// Gets or sets the type of the field.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        [JsonIgnore]
        public string ScreenFlag { get; set; } // remove as no ref found

        /// <summary>
        /// Gets or sets a value indicating whether.
        /// </summary>
        /// <value>
        /// The type of the field.
        /// </value>
        [JsonIgnore]
        public bool HideGlobalSearch { get; set; }

        /// <summary>
        /// Gets or sets if look up.
        /// </summary>
        /// <value>
        /// If look up.
        /// </value>
        [JsonIgnore]
        public string IfLookUp { get; set; }

        /// <summary>
        /// Gets or sets the in process.
        /// </summary>
        /// <value>
        /// The in process.
        /// </value>
        [JsonIgnore]
        public string InProcess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the Ignore DynamiSearch SsnMask.
        /// </summary>
        /// <value>
        /// The Ignore DynamiSearch SsnMask.
        /// </value>
        public bool IgnoreDynamiSearchSsnMask { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the Donot FormatCurrency.
        /// </summary>
        /// <value>
        /// The Donot FormatCurrency.
        /// </value>
        public bool DoNotFormatCurrencyAmount { get; set; }

        /// <summary>
        ///  Gets or sets a value indicating whether gets or sets the Include Deleted Entities.
        /// </summary>
        /// <value>    
        /// The Include deleted Entities.
        /// </value>
        public bool IncludeDeletedEntities { get; set; }


        /// <summary>
        /// Gets or sets the list containg column alias for currency code fields for respective currency amounts fields in serach.
        /// </summary>
        /// <value>
        /// The Donot FormatCurrency.
        /// </value>
        [JsonIgnore]
        public List<string> MultiCurrencyCodeFields { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the Send All Results.
        /// </summary>
        /// <value>
        /// The Send All Results.
        /// </value>
        public bool SendAllResults { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the request is for Grid State.
        /// </summary>
        /// <value>
        /// The request is for Grid State.
        /// </value>
        [JsonIgnore]
        public bool IsForGridState { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationItems Links { get; set; }
    }
}