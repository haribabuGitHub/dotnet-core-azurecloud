namespace Claims.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Claims.Common;
    using Claims.Db;

    /// <summary>
    /// Post Mortem Interest
    /// </summary>
    /// <seealso cref="DataObject" />
    [Claims.DataModel.Summary("POST_MORTEM_INTEREST", "PMI_ROW_ID")]
    public class PostMortemInterest : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"PmiRowId", "PMI_ROW_ID"},
                                                        {"RcRowId", "RC_ROW_ID"},
                                                        {"ClaimantRowId", "CLAIMANT_ROW_ID"},
                                                        {"Status", "STATUS"},
                                                        {"State", "STATE"},
                                                        {"BenResState","BEN_RES_STATE"},
                                                        {"InsResState","INS_RES_STATE"},
                                                        {"IssueState","ISSUE_STATE"},
                                                        {"NetBenefitIop", "NET_BENEFIT_IOP"},
                                                        {"ClaimCurrNetBenefitIop", "CLAIM_CURR_NET_BENEFIT_IOP"},
                                                        {"PolicyCurrNetBenefitIop", "POLICY_CURR_NET_BENEFIT_IOP"},
                                                        {"CalculationDate","CALCULATION_DATE"},
                                                        {"ProofOfDeathDate","PROOF_OF_DEATH_DATE"},
                                                        {"ProofOfLossDate","PROOF_OF_LOSS_DATE"},
                                                        {"ClaimCurrencyCode", "CLAIM_CURR_CODE"},
                                                        {"PolicyCurrencyCode","POLICY_CURR_CODE"},
                                                        {"ProductType","PRODUCT_TYPE"},
                                                        {"CurrencyConversionDate","CURRENCY_CONVERSION_DATE"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };

        /// <summary>
        /// Gets or sets the post mortem interest row identifier.
        /// </summary>
        /// <value>
        /// The post mortem interest row identifier.
        /// </value>
        public int PmiRowId { get { return GetFieldInt("PMI_ROW_ID"); } set { SetField("PMI_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets the reserve row identifier.
        /// </summary>
        /// <value>
        /// The reserve row identifier.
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
        /// Gets or sets a value indicating whether this <see cref="PostMortemInterest"/> is status.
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
        /// Gets or sets the beneficiary resident state.
        /// </summary>
        /// <value>
        /// The beneficiary resident state.
        /// </value>
        public int BenResState { get { return GetFieldInt("BEN_RES_STATE"); } set { SetField("BEN_RES_STATE", value); } }
        /// <summary>
        /// Gets or sets the insured resident state.
        /// </summary>
        /// <value>
        /// The insured resident state.
        /// </value>
        public int InsResState { get { return GetFieldInt("INS_RES_STATE"); } set { SetField("INS_RES_STATE", value); } }
        /// <summary>
        /// Gets or sets the issue state.
        /// </summary>
        /// <value>
        /// The issue state.
        /// </value>
        public int IssueState { get { return GetFieldInt("ISSUE_STATE"); } set { SetField("ISSUE_STATE", value); } }
        /// <summary>
        /// Gets or sets the net benefit iop.
        /// </summary>
        /// <value>
        /// The net benefit iop.
        /// </value>
        public double NetBenefitIop { get { return GetFieldDouble("NET_BENEFIT_IOP"); } set { SetField("NET_BENEFIT_IOP", value); } }
        /// <summary>
        /// Gets or sets the net benefit iop in claim currency.
        /// </summary>
        /// <value>
        /// The net benefit iop in claim currency.
        /// </value>
        public double ClaimCurrNetBenefitIop { get { return GetFieldDouble("CLAIM_CURR_NET_BENEFIT_IOP"); } set { SetField("CLAIM_CURR_NET_BENEFIT_IOP", value); } }
        /// <summary>
        /// Gets or sets the net benefit iop in policy currency.
        /// </summary>
        /// <value>
        /// The net benefit iop in policy currency.
        /// </value>
        public double PolicyCurrNetBenefitIop { get { return GetFieldDouble("POLICY_CURR_NET_BENEFIT_IOP"); } set { SetField("POLICY_CURR_NET_BENEFIT_IOP", value); } }
        /// <summary>
        /// Gets or sets the calculation date.
        /// </summary>
        /// <value>
        /// The calculation date.
        /// </value>
        public string CalculationDate { get { return GetFieldString("CALCULATION_DATE"); } set { SetField("CALCULATION_DATE", Conversion.GetDateTime(value)); } }
        /// <summary>
        /// Gets or sets the proof of death date.
        /// </summary>
        /// <value>
        /// The proof of death date.
        /// </value>
        public string ProofOfDeathDate { get { return GetFieldString("PROOF_OF_DEATH_DATE"); } set { SetField("PROOF_OF_DEATH_DATE", Common.Conversion.GetDate(value)); } }
        /// <summary>
        /// Gets or sets the proof of loss date.
        /// </summary>
        /// <value>
        /// The proof of loss date.
        /// </value>
        public string ProofOfLossDate { get { return GetFieldString("PROOF_OF_LOSS_DATE"); } set { SetField("PROOF_OF_LOSS_DATE", Common.Conversion.GetDate(value)); } }
        /// <summary>
        /// Claim Currency code
        /// </summary>
        public int ClaimCurrencyCode { get { return GetFieldInt("CLAIM_CURR_CODE"); } set { SetField("CLAIM_CURR_CODE", value); } }
        /// <summary>
        /// Policy Currency Code
        /// </summary>
        public int PolicyCurrencyCode { get { return GetFieldInt("POLICY_CURR_CODE"); } set { SetField("POLICY_CURR_CODE", value); } }
        /// <summary>
        /// Gets or sets the type of the product.
        /// </summary>
        /// <value>
        /// The type of the product.
        /// </value>
        public int ProductType { get { return GetFieldInt("PRODUCT_TYPE"); } set { SetField("PRODUCT_TYPE", value); } }
        /// <summary>
        /// Gets or Sets Currency Conversion date
        /// </summary>
        public string CurrencyConversionDate { get { return GetFieldString("CURRENCY_CONVERSION_DATE"); } set { SetField("CURRENCY_CONVERSION_DATE", Common.Conversion.GetDateTime(value)); } }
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

        private readonly string[,] sChildren = { { "PostMortemInterestDetailList", "PostMortemInterestDetailList" } };

        public PostMortemInterestDetailList PostMortemInterestDetailList
        {
            get
            {
                PostMortemInterestDetailList objList = base.m_Children["PostMortemInterestDetailList"] as PostMortemInterestDetailList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostMortemInterest"/> class.
        /// </summary>
        /// <param name="isLocked">if set to <c>true</c> [is locked].</param>
        /// <param name="context">The context.</param>
        internal PostMortemInterest(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        new private void Initialize()
        {
            this.m_sTableName = "POST_MORTEM_INTEREST";
            this.KeyFieldName = "PMI_ROW_ID";
            this.m_sFilterClause = "";
            bool bMetaInfoFullyPrepared = MetaInfo.IsFullyPrepared;

            //Add all obect Fields into the Field Collection from our Field List.
            base.InitFields(sFields);
            //Add all object Children into the Children collection from our "sChildren" list.
            base.InitChildren(sChildren);
            this.m_sParentClassName = "";
            base.Initialize();

            //This conditional logic deals with derivation and proper population of MetaInfo.
            // Leaves the MetaInfo class ready to recieve the derived children & fields
            // if necessary.
            if (this.GetType().Name == "PostMortemInterest")
                base.Initialize();
            else
            {
                MetaInfo.IsFieldsPrepared = bMetaInfoFullyPrepared;
                MetaInfo.IsChildrenPrepared = bMetaInfoFullyPrepared;
            }
        }

        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {
                case "PostMortemInterestDetailList":
                    if (isNew)
                        foreach (PostMortemInterestDetail item in (childValue as PostMortemInterestDetailList))
                            item.PmiRowId = this.PmiRowId;
                    (childValue as IPersistence).Save();
                    break;
                default:
                    if (childValue is IPersistence)
                        (childValue as IPersistence).Save();
                    break;
            }
        }

        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "PostMortemInterestDetailList":
                    itemValue.Parent = this;
                    (itemValue as PostMortemInterestDetail).PmiRowId = this.PmiRowId;
                    (itemValue as PostMortemInterestDetail).Parent = this;
                    break;
            }
        }

        public override void Save()
        {
            ModifyCurrencyData();
            base.Save();
        }

        private void ModifyCurrencyData()
        {
            int ClaimId = default;

            if (this.Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
            {
                StringBuilder sbSQL = new StringBuilder();
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>
                {
                    { "rcRowId", RcRowId },
                };
                sbSQL.Append("SELECT C.CLAIM_CURR_CODE,C.CLAIM_ID FROM CLAIM C INNER JOIN RESERVE_CURRENT RC ON RC.CLAIM_ID = C.CLAIM_ID WHERE RC.RC_ROW_ID = ~rcRowId~");
                using (DbReader objReader = DbFactory.ExecuteReader(Context.DbConn.ConnectionString, sbSQL.ToString(), sqlParameters))
                {
                    if (objReader.Read())
                    {
                        ClaimId = objReader.GetInt("CLAIM_ID");
                        ClaimCurrencyCode = objReader.GetInt("CLAIM_CURR_CODE");
                    }
                }

                if (ClaimCurrencyCode <= 0)
                {
                    ClaimCurrencyCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
                }

                PolicyCurrencyCode = CommonFunctions.GetPolicyCurrencyCode(ClaimId, Context.DbConn.ConnectionString, Context.ClientId);

                if (PolicyCurrencyCode <= 0)
                {
                    PolicyCurrencyCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
                }

                double ClaimToBaseCurrRate = CommonFunctions.ExchangeRateSrc2Dest(ClaimCurrencyCode, this.Context.InternalSettings.SysSettings.BaseCurrencyType, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration);
                double ClaimToPolicyCurrRate = CommonFunctions.ExchangeRateSrc2Dest(ClaimCurrencyCode, PolicyCurrencyCode, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration);

                NetBenefitIop = Math.Round(ClaimCurrNetBenefitIop * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                PolicyCurrNetBenefitIop = Math.Round(ClaimCurrNetBenefitIop * ClaimToPolicyCurrRate, 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                NetBenefitIop = PolicyCurrNetBenefitIop = ClaimCurrNetBenefitIop;
                ClaimCurrencyCode = PolicyCurrencyCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
            }
            CurrencyConversionDate = Conversion.ToDbDateTime(System.DateTime.Now);
        }

        /// <summary>
        /// Clone existing Post Mortem Interest Detail Object.
        /// </summary>
        public PostMortemInterest CreatePostMortemInterestClone()
        {
            PostMortemInterest objPostMortemInterest = Context.Factory.GetDataModelObject("PostMortemInterest", true) as PostMortemInterest;
            foreach (var sFieldName in from string sFieldName in this.m_Fields
                                       where objPostMortemInterest.m_Fields.ContainsField(sFieldName)
                                       select sFieldName)
            {
                objPostMortemInterest.m_Fields[sFieldName] = this.m_Fields[sFieldName];
            }

            return objPostMortemInterest;
        }

        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 
        //Entity exposes Supplementals.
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
