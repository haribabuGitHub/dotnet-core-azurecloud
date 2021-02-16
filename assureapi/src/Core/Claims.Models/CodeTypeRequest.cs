using Newtonsoft.Json;

namespace Claims.Models
{
    public class CodeTypeRequest
    {
        [JsonProperty("claimid")]
        /// <summary>
        /// This is ClaimId
        /// </summary>
        public string ClaimId { get; set; }

        [JsonProperty("lookupstring")]
        /// <summary>
        /// Gets or sets the lookup string.
        /// </summary>
        /// <value>
        /// The lookup string.
        /// </value>
        public string LookupString { get; set; }

        [JsonProperty("_sort")]
        /// <summary>
        /// Gets or sets the sort column.
        /// </summary>
        /// <value>
        /// The sort column.
        /// </value>
        public string Sort { get; set; }

        [JsonProperty("dependentid")]
        /// <summary>
        /// DependentId.
        /// </summary>
        public string DependentId { get; set; }

        [JsonProperty("shortcode")]
        /// <summary>
        /// DependentId.
        /// </summary>
        public string ShortCode { get; set; }

        [JsonProperty("desc")]
        /// <summary>
        /// DependentId.
        /// </summary>
        public string Desc { get; set; }

        [JsonProperty("parent")]
        /// <summary>
        /// ParentCode.
        /// </summary>
        public string Parent { get; set; }
        [JsonProperty("_num")]
        public int Num { get; set; }

        [JsonProperty("_start")]
        public int Start { get; set; }
    }

    public class CodeTypeRequestParam : CodeTypeRequest
    {
        /// <summary>
        /// Gets or sets a value indicating whether [b is mobile adjuster].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [b is mobile adjuster]; otherwise, <c>false</c>.
        /// </value>
        public bool bIsMobileAdjuster { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [b is mobility adjuster].
        /// </summary>
        /// <value>
        /// <c>true</c> if [b is mobility adjuster]; otherwise, <c>false</c>.
        /// </value>
        public bool bIsMobilityAdjuster { get; set; }

        /// <summary>
        /// Gets or sets the name of the field.
        /// </summary>
        /// <value>
        /// The name of the field.
        /// </value>
        public string FieldName { get; set; }

        /// <summary>
        /// Gets or sets the name of the form.
        /// </summary>
        /// <value>
        /// The name of the form.
        /// </value>
        public string FormName { get; set; }

        /// <summary>
        /// Gets or sets the is ff PMT.
        /// </summary>
        /// <value>
        /// The is ff PMT.
        /// </value>
        public string IsFFPmt { get; set; }

        /// <summary>
        /// Gets or sets the jurisdiction.
        /// </summary>
        /// <value>
        /// The jurisdiction.
        /// </value>
        public string Jurisdiction { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public string PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the parent code identifier.
        /// </summary>
        /// <value>
        /// The parent code identifier.
        /// </value>
        public string ParentCodeID { get; set; }

        /// <summary>
        /// Gets or sets the rc row identifier.
        /// </summary>
        /// <value>
        /// The rc row identifier.
        /// </value>
        public string RcRowId { get; set; }

        /// <summary>
        /// Gets or sets the record count.
        /// </summary>
        /// <value>
        /// The record count.
        /// </value>
        public string RecordCount { get; set; }

        /// <summary>
        /// Gets or sets the RSV status parent.
        /// </summary>
        /// <value>
        /// The RSV status parent.
        /// </value>
        public string RsvStatusParent { get; set; }

        /// <summary>
        /// Gets or sets the session claim identifier.
        /// </summary>
        /// <value>
        /// The session claim identifier.
        /// </value>
        public string SessionClaimId { get; set; }

        /// <summary>
        /// Gets or sets the session lob.
        /// </summary>
        /// <value>
        /// The session lob.
        /// </value>
        public bool SkipLobCheck { get; set; }

        /// <summary>
        /// Gets or sets the session lob.
        /// </summary>
        /// <value>
        /// The session lob.
        /// </value>
        public bool ExcludeRecoveryReserves { get; set; }

        /// <summary>
        /// Gets or sets the Only Recovery Reserves.
        /// </summary>
        /// <value>
        /// The Only Recovery Reserves.
        /// </value>
        public bool OnlyRecoveryReserves { get; set; }

        /// <summary>
        /// Gets or sets the show CheckBox.
        /// </summary>
        /// <value>
        /// The show CheckBox.
        /// </value>
        public string ShowCheckBox { get; set; }


        /// <summary>
        /// Gets or sets the pay col.
        /// </summary>
        /// <value>
        /// The s pay col.
        /// </value>
        public string sPayCol { get; set; }


        /// <summary>
        /// Gets or sets the name of the table.
        /// </summary>
        /// <value>
        /// The name of the table.
        /// </value>
        public string TableName { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the trans identifier.
        /// </summary>
        /// <value>
        /// The trans identifier.
        /// </value>
        public string TransId { get; set; }

        /// <summary>
        /// Gets or sets the trigger date.
        /// </summary>
        /// <value>
        /// The trigger date.
        /// </value>
        public string TriggerDate { get; set; }

        /// <summary>
        /// Gets or sets the type limits.
        /// </summary>
        /// <value>
        /// The type limits.
        /// </value>
        public string TypeLimits { get; set; }

        /// <summary>
        /// Gets or sets the key.
        /// </summary>
        /// <value>
        /// The key.
        /// </value>
        public string Key { get; set; }

        private bool IsShowCodesInMultiplePages = true;

        /// <summary>
        /// Gets or sets a value indicating whether [show codes in multiple pages].
        /// </summary>
        /// <value>
        /// <c>true</c> if [show codes in multiple pages]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowCodesInMultiplePages
        {
            get { return IsShowCodesInMultiplePages; }
            set { IsShowCodesInMultiplePages = value; }
        }

        /// <summary>
        /// This is incident field
        /// </summary>
        public bool IsIncident { get; set; }

        /// <summary>
        ///  Gets or sets Index.
        /// </summary>
        public string Index { get; set; }

        /// <summary>
        /// Gets or sets sFieldName.
        /// </summary>
        public string sFieldName { get; set; }

        /// <summary>
        /// Gets or sets the lob.
        /// </summary>
        /// <value>
        /// The lob.
        /// </value>
        public string LOB { get; set; }

        /// <summary>
        /// Gets or sets the claimant eid.
        /// </summary>
        /// <value>
        /// The claimant eid.
        /// </value>
        public string ClaimantEid { get; set; }

        /// <summary>
        /// Gets or sets the dept identifier.
        /// </summary>
        /// <value>
        /// The dept e identifier.
        /// </value>
        public string DeptEId { get; set; }

        /// <summary>
        /// Gets or sets the event date.
        /// </summary>
        /// <value>
        /// The event date.
        /// </value>
        public string EventDate { get; set; }

        /// <summary>
        /// Gets or sets the Claim date.
        /// </summary>
        /// <value>
        /// The event date.
        /// </value>
        public string ClaimDate { get; set; }

        /// <summary>
        /// Gets or sets the Policy date.
        /// </summary>
        /// <value>
        /// The event date.
        /// </value>
        public string PolicyDate { get; set; }

        /// <summary>
        /// Gets or sets the Split Date.
        /// </summary>
        /// <value>
        /// The event date.
        /// </value>
        public string SplitDate { get; set; }

        /// <summary>
        /// Gets or sets the policy identifier.
        /// </summary>
        /// <value>
        /// The policy identifier.
        /// </value>
        public string PolicyId { get; set; }

        /// <summary>
        /// Gets or sets the policy lob.
        /// </summary>
        /// <value>
        /// The policy lob.
        /// </value>
        public string PolicyLOB { get; set; }

        /// <summary>
        /// Gets or sets the insured eid.
        /// </summary>
        /// <value>
        /// The insured eid.
        /// </value>
        public string InsuredEid { get; set; }

        /// <summary>
        /// Gets or sets the Country ID.
        /// </summary>
        /// <value>
        /// The s Country ID.
        /// </value>
        public string CountryID { get; set; }

        /// <summary>
        /// Gets or sets the claimant eid.
        /// </summary>
        /// <value>
        /// The claim type.
        /// </value>
        public string ClaimType { get; set; }

        /// <summary>
        /// Gets or sets the coverage key.
        /// </summary>
        /// <value>
        /// The coverage key.
        /// </value>
        public string CoverageKey { get; set; }

        /// <summary>
        /// Gets or sets the covg seq number.
        /// </summary>
        /// <value>
        /// The covg seq number.
        /// </value>
        public string CovgSeqNum { get; set; }

        /// <summary>
        /// Gets or sets the cov type code identifier.
        /// </summary>
        /// <value>
        /// The cov type code identifier.
        /// </value>
        public string CovTypeCodeId { get; set; }

        /// <summary>
        /// Gets or sets the pol unit row identifier.
        /// </summary>
        /// <value>
        /// The pol unit row identifier.
        /// </value>
        public string PolUnitRowId { get; set; }

        /// <summary>
        /// Gets or sets the trans seq number.
        /// </summary>
        /// <value>
        /// The trans seq number.
        /// </value>
        public string TransSeqNum { get; set; }

        /// <summary>
        /// Gets or sets the loss type code identifier.
        /// </summary>
        /// <value>
        /// The loss type code identifier.
        /// </value>
        public string LossTypeCodeId { get; set; }

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public string EventId { get; set; }

        /// <summary>
        /// Gets or sets the sort column.
        /// </summary>
        /// <value>
        /// The sort column.
        /// </value>
        public string SortColumn { get; set; }

        /// <summary>
        /// Gets or sets the sort order.
        /// </summary>
        /// <value>
        /// The sort order.
        /// </value>
        public string SortOrder { get; set; }

        /// <summary>
        /// Gets or sets the filter.
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        public string Filter { get; set; }

        /// <summary>
        /// Gets or sets the Related Code Id
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        public string RelatedCodeId { get; set; }
             
    }
}