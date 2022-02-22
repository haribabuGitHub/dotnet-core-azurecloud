namespace Claims.DataModel
{
    /// <summary>
    /// Proceed Calculation Details
    /// </summary>
    /// <seealso cref="DataObject" />
    [Claims.DataModel.Summary("PROCEED_CALC_DETAILS", "PROCEED_ROW_ID")]
    public class ProceedCalcDetails : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"ProceedRowId", "PROCEED_ROW_ID"},
                                                        {"CalcOptionCode","CALC_OPTION_CODE"},
                                                        {"RcRowId", "RC_ROW_ID"},
                                                        {"ClaimantRowId", "CLAIMANT_ROW_ID"},
                                                        {"Status", "STATUS"},
                                                        {"State", "STATE"},
                                                        {"NetBenefitIop", "NET_BENEFIT_IOP"},
                                                        {"BenResState","BEN_RES_STATE"},
                                                        {"IssueState","ISSUE_STATE"},
                                                        {"InsResState","INS_RES_STATE"},
                                                        {"CalculationDate","CALCULATION_DATE"},
                                                        {"ProofOfDeath","PROOF_OF_DEATH"},
                                                        {"Tier","TIER"},
                                                        {"ProductType","PRODUCT_TYPE"},
                                                        {"Rate","RATE"},
                                                        {"TaxWithholdingRateType","TAX_WITHHOLDING_RATE_TYPE"},
                                                        {"ClaimCurrNetBenefitIop", "CLAIM_CURRENCY_NET_BENEFIT_IOP"},
                                                        {"PolicyCurrNetBenefitIop", "POLICY_CURRENCY_NET_BENEFIT_IOP"},
                                                        {"CurrencyConversionDate","CURRENCY_CONVERSION_DATE"},
                                                        {"ClaimCurrencyCode", "CLAIM_CURR_CODE"},
                                                        {"PolicyCurrencyCode","POLICY_CURR_CODE"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };

        /// <summary>
        /// Gets or sets the proceed row identifier.
        /// </summary>
        /// <value>
        /// The proceed row identifier.
        /// </value>
        public int ProceedRowId { get { return GetFieldInt("PROCEED_ROW_ID"); } set { SetField("PROCEED_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets the calculate option code.
        /// </summary>
        /// <value>
        /// The calculate option code.
        /// </value>
        public string CalcOptionCode { get { return GetFieldString("CALC_OPTION_CODE"); } set { SetField("CALC_OPTION_CODE", value); } }
        /// <summary>
        /// Gets or sets the rc row identifier.
        /// </summary>
        /// <value>
        /// The rc row identifier.
        /// </value>
        public int RcRowId { get { return GetFieldInt("RC_ROW_ID"); } set { SetField("RC_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets the claimant row identifier.
        /// </summary>
        /// <value>
        /// The claimant row identifier.
        /// </value>
        public int ClaimantRowId { get { return GetFieldInt("CLAIMANT_ROW_ID"); } set { SetField("CLAIMANT_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="PmiDetails"/> is status.
        /// </summary>
        /// <value>
        ///   <c>true</c> if status; otherwise, <c>false</c>.
        /// </value>
        public bool Status { get { return GetFieldBool("STATUS"); } set { SetField("STATUS", value); } }
        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        public int State { get { return GetFieldInt("STATE"); } set { SetField("STATE", value); } }
        /// <summary>
        /// Gets or sets the net benefit iop.
        /// </summary>
        /// <value>
        /// The net benefit iop.
        /// </value>
        public double NetBenefitIop { get { return GetFieldDouble("NET_BENEFIT_IOP"); } set { SetField("NET_BENEFIT_IOP", value); } }
        /// <summary>
        /// Gets or sets the state of the ben resource.
        /// </summary>
        /// <value>
        /// The state of the ben resource.
        /// </value>
        public int BenResState { get { return GetFieldInt("BEN_RES_STATE"); } set { SetField("BEN_RES_STATE", value); } }
        /// <summary>
        /// Gets or sets the state of the issue.
        /// </summary>
        /// <value>
        /// The state of the issue.
        /// </value>
        public int IssueState { get { return GetFieldInt("ISSUE_STATE"); } set { SetField("ISSUE_STATE", value); } }
        /// <summary>
        /// Gets or sets the state of the ins resource.
        /// </summary>
        /// <value>
        /// The state of the ins resource.
        /// </value>
        public int InsResState { get { return GetFieldInt("INS_RES_STATE"); } set { SetField("INS_RES_STATE", value); } }
        /// <summary>
        /// Gets or sets the calculation date.
        /// </summary>
        /// <value>
        /// The calculation date.
        /// </value>
        public string CalculationDate { get { return GetFieldString("CALCULATION_DATE"); } set { SetField("CALCULATION_DATE", Common.Conversion.GetDate(value)); } }
        /// <summary>
        /// Gets or sets the proof of death.
        /// </summary>
        /// <value>
        /// The proof of death.
        /// </value>
        public string ProofOfDeath { get { return GetFieldString("PROOF_OF_DEATH"); } set { SetField("PROOF_OF_DEATH", Common.Conversion.GetDate(value)); } }
        /// <summary>
        /// Gets or sets the tier.
        /// </summary>
        /// <value>
        /// The tier.
        /// </value>
        public int Tier { get { return GetFieldInt("TIER"); } set { SetField("TIER", value); } }
        /// <summary>
        /// Gets or sets the type of the product.
        /// </summary>
        /// <value>
        /// The type of the product.
        /// </value>
        public int ProductType { get { return GetFieldInt("PRODUCT_TYPE"); } set { SetField("PRODUCT_TYPE", value); } }
        /// <summary>
        /// Gets or sets the rate.
        /// </summary>
        /// <value>
        /// The rate.
        /// </value>
        public double Rate { get { return GetFieldDouble("RATE"); } set { SetField("RATE", value); } }
        /// <summary>
        /// Gets or sets the type of the tax withholding rate.
        /// </summary>
        /// <value>
        /// The type of the tax withholding rate.
        /// </value>
        public int TaxWithholdingRateType { get { return GetFieldInt("TAX_WITHHOLDING_RATE_TYPE"); } set { SetField("TAX_WITHHOLDING_RATE_TYPE", value); } }
        /// <summary>
        /// Gets or sets the net benefit iop in claim cur.
        /// </summary>
        /// <value>
        /// The net benefit iop.
        /// </value>
        public double ClaimCurrNetBenefitIop { get { return GetFieldDouble("CLAIM_CURRENCY_NET_BENEFIT_IOP"); } set { SetField("CLAIM_CURRENCY_NET_BENEFIT_IOP", value); } }
        /// <summary>
        /// Gets or sets the net benefit iop in pol cur.
        /// </summary>
        /// <value>
        /// The net benefit iop.
        /// </value>
        public double PolicyCurrNetBenefitIop { get { return GetFieldDouble("POLICY_CURRENCY_NET_BENEFIT_IOP"); } set { SetField("POLICY_CURRENCY_NET_BENEFIT_IOP", value); } }
        /// <summary>
        /// Gets or Sets Currency Conversion date
        /// </summary>
        public string CurrencyConversionDate { get { return GetFieldString("CURRENCY_CONVERSION_DATE"); } set { SetField("CURRENCY_CONVERSION_DATE", Common.Conversion.GetDateTime(value)); } }
        /// <summary>
        /// Claim Curr code
        /// </summary>
        public int ClaimCurrencyCode { get { return GetFieldInt("CLAIM_CURR_CODE"); } set { SetField("CLAIM_CURR_CODE", value); } }
        /// <summary>
        /// Policy Curr Code
        /// </summary>
        public int PolicyCurrencyCode { get { return GetFieldInt("POLICY_CURR_CODE"); } set { SetField("POLICY_CURR_CODE", value); } }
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

        /// <summary>
        /// Initializes a new instance of the <see cref="ProceedCalcDetails"/> class.
        /// </summary>
        /// <param name="isLocked">if set to <c>true</c> [is locked].</param>
        /// <param name="context">The context.</param>
        internal ProceedCalcDetails(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        new private void Initialize()
        {
            this.m_sTableName = "PROCEED_CALC_DETAILS";
            this.KeyFieldName = "PROCEED_ROW_ID";
            this.m_sFilterClause = "";
            bool bMetaInfoFullyPrepared = MetaInfo.IsFullyPrepared;
            base.InitFields(sFields);
            if (this.GetType().Name == "ProceedCalcDetails")
                base.Initialize();
            else
            {
                MetaInfo.IsFieldsPrepared = bMetaInfoFullyPrepared;
                MetaInfo.IsChildrenPrepared = bMetaInfoFullyPrepared;
            }
        }

        #region Supplemental Fields Exposed
        /// <summary>
        /// Gets the supplementals.
        /// </summary>
        /// <value>
        /// The supplementals.
        /// </value>
        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }
        #endregion
    }
}