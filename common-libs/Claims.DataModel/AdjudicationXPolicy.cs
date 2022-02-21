namespace Claims.DataModel
{
    using Claims.Common;
    /// <summary>
    /// Adjudication_X_Policy
    /// </summary>
    /// <seealso cref="DataObject" />
    [Claims.DataModel.Summary("ADJUDICATION_X_POLICY", "ADJUDICATION_X_POLICY_ROW_ID")]
    public class AdjudicationXPolicy : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"AdjudicationXPolicyRowId", "ADJUDICATION_X_POLICY_ROW_ID"},
                                                        {"AdjudicationRowId", "ADJUDICATION_ROW_ID"},                                                        
                                                        {"Alert", "ALERT"},
                                                        {"ReferredToInterpleader", "REFERRED_TO_INTERPLEADER"},
                                                        {"ClaimDeferred", "CLAIM_DEFERRED"},
                                                        {"SpecialRequirementHandling","SPECIAL_REQUIREMENT_HANDLING"},
                                                        {"ClientReviewRequired","CLIENT_REVIEW_REQUIRED"},
                                                        {"UnderInvestigation","UNDER_INVESTIGATION"},
                                                        {"CommonDisasterClause","COMMON_DISASTER_CLAUSE"},
                                                        {"UnderLegalReview","UNDER_LEGAL_REVIEW"},
                                                        {"CompromisedSettlement","COMPROMISED_SETTLEMENT"},
                                                        {"ViaticalClaim","VIATICAL_CLAIM"},
                                                        {"Contestable","CONTESTABLE"},
                                                        {"InvestorIdOrStock","INVESTOR_ID_OR_STOCK"},
                                                        {"AdjudicationDecision","ADJUDICATION_DECISION"},
                                                        {"AdminPaidDate","ADMIN_PAID_DATE"},
                                                        {"PolicyReportingStatus","POLICY_REPORTING_STATUS"},
                                                        {"StatusReason","STATUS_REASON"},
                                                        {"PendingUCPIndicator","PENDING_UCP_INDICATOR"},
                                                        {"Notes", "NOTES"},
                                                        {"PendingUCPDate","PENDING_UCP_DATE"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };  
        
        public int AdjudicationXPolicyRowId { get { return GetFieldInt("ADJUDICATION_X_POLICY_ROW_ID"); } set { SetField("ADJUDICATION_X_POLICY_ROW_ID", value); } }

        public int AdjudicationRowId { get { return GetFieldInt("ADJUDICATION_ROW_ID"); } set { SetField("ADJUDICATION_ROW_ID", value); } }
        
        public bool Alert { get { return GetFieldBool("ALERT"); } set { SetField("ALERT", value); } }
        public bool ReferredToInterpleader { get { return GetFieldBool("REFERRED_TO_INTERPLEADER"); } set { SetField("REFERRED_TO_INTERPLEADER", value); } }
        public bool ClaimDeferred { get { return GetFieldBool("CLAIM_DEFERRED"); } set { SetField("CLAIM_DEFERRED", value); } }
        public bool SpecialRequirementHandling { get { return GetFieldBool("SPECIAL_REQUIREMENT_HANDLING"); } set { SetField("SPECIAL_REQUIREMENT_HANDLING", value); } }
        public bool ClientReviewRequired { get { return GetFieldBool("CLIENT_REVIEW_REQUIRED"); } set { SetField("CLIENT_REVIEW_REQUIRED", value); } }
        public bool UnderInvestigation { get { return GetFieldBool("UNDER_INVESTIGATION"); } set { SetField("UNDER_INVESTIGATION", value); } }
        public bool CommonDisasterClause { get { return GetFieldBool("COMMON_DISASTER_CLAUSE"); } set { SetField("COMMON_DISASTER_CLAUSE", value); } }
        public bool UnderLegalReview { get { return GetFieldBool("UNDER_LEGAL_REVIEW"); } set { SetField("UNDER_LEGAL_REVIEW", value); } }
        public bool CompromisedSettlement { get { return GetFieldBool("COMPROMISED_SETTLEMENT"); } set { SetField("COMPROMISED_SETTLEMENT", value); } }
        public bool ViaticalClaim { get { return GetFieldBool("VIATICAL_CLAIM"); } set { SetField("VIATICAL_CLAIM", value); } }
        public bool Contestable { get { return GetFieldBool("CONTESTABLE"); } set { SetField("CONTESTABLE", value); } }
        public bool InvestorIdOrStock { get { return GetFieldBool("INVESTOR_ID_OR_STOCK"); } set { SetField("INVESTOR_ID_OR_STOCK", value); } }
        public int AdjudicationDecision { get { return GetFieldInt("ADJUDICATION_DECISION"); } set { SetField("ADJUDICATION_DECISION", value); } }
        public string AdminPaidDate { get { return GetFieldString("ADMIN_PAID_DATE"); } set { SetField("ADMIN_PAID_DATE", Conversion.GetDate(value)); } }
        public int PolicyReportingStatus { get { return GetFieldInt("POLICY_REPORTING_STATUS"); } set { SetField("POLICY_REPORTING_STATUS", value); } }
        public int StatusReason { get { return GetFieldInt("STATUS_REASON"); } set { SetField("STATUS_REASON", value); } }
        public int PendingUCPIndicator { get { return GetFieldInt("PENDING_UCP_INDICATOR"); } set { SetField("PENDING_UCP_INDICATOR", value); } }
        public string Notes { get { return GetFieldString("NOTES"); } set { SetField("NOTES", value); } }
        public string PendingUCPDate { get { return GetFieldString("PENDING_UCP_DATE"); } set { SetField("PENDING_UCP_DATE", Conversion.GetDate(value)); } }
        /// <summary>
        /// Gets or sets the date added. 
        /// </summary>
        /// <value>
        /// Added Date.
        /// </value>
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        /// <summary>
        /// Gets or sets the date updated. 
        /// </summary>
        /// <value>
        /// Updated Date.
        /// </value>
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        /// <summary>
        /// Gets or sets the user added. 
        /// </summary>
        /// <value>
        /// Added User.
        /// </value>
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        /// <summary>
        /// Gets or sets the user updated. 
        /// </summary>
        /// <value>
        /// Updated User.
        /// </value>
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        #endregion

        internal AdjudicationXPolicy(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        public override IDataModel Parent
        {
            get
            {
                if (base.Parent == null)
                {
                    base.Parent = Context.Factory.GetDataModelObject("Adjudication", true);
                    m_isParentStale = false;
                    if (this.AdjudicationRowId != 0)
                        (base.Parent as DataObject).MoveTo(this.AdjudicationRowId);
                }

                return base.Parent;
            }
            set
            {
                base.Parent = value;
            }
        }

        new private void Initialize()
        {
            this.m_sTableName = "ADJUDICATION_X_POLICY";
            this.KeyFieldName = "ADJUDICATION_X_POLICY_ROW_ID";
            this.m_sFilterClause = "";
            this.m_sParentClassName = "Adjudication";

            base.InitFields(sFields);

            if (this.GetType().Name == "Adjudication")
                base.Initialize();            
        }             
    }
}