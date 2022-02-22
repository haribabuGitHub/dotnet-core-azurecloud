namespace Claims.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Common;
    using Claims.Db;

    /// <summary>
    /// Post Mortem Interest Detail
    /// </summary>
    /// <seealso cref="DataObject" />
    [Claims.DataModel.Summary("POST_MORTEM_INTEREST_DETAIL", "PMI_DETAIL_ROW_ID")]
    public class PostMortemInterestDetail : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"PmiDetailRowId", "PMI_DETAIL_ROW_ID"},
                                                        {"PmiRowId", "PMI_ROW_ID"},
                                                        {"Rate","RATE"},
                                                        {"NetBenefitIop", "NET_BENEFIT_IOP"},
                                                        {"ClaimCurrNetBenefitIop", "CLAIM_CURR_NET_BENEFIT_IOP"},
                                                        {"PolicyCurrNetBenefitIop", "POLICY_CURR_NET_BENEFIT_IOP"},
                                                        {"StartDate","START_DATE"},
                                                        {"EndDate","END_DATE"},
                                                        {"ClaimCurrencyCode", "CLAIM_CURR_CODE"},
                                                        {"PolicyCurrencyCode","POLICY_CURR_CODE"},
                                                        {"Tier","TIER"},
                                                        {"CurrencyConversionDate","CURRENCY_CONVERSION_DATE"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };

        /// <summary>
        /// Gets or sets the post mortem interest detail row identifier.
        /// </summary>
        /// <value>
        /// The post mortem interest detail row identifier.
        /// </value>
        public int PmiDetailRowId { get { return GetFieldInt("PMI_DETAIL_ROW_ID"); } set { SetField("PMI_DETAIL_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets the post mortem interest row identifier.
        /// </summary>
        /// <value>
        /// The post mortem interest row identifier.
        /// </value>
        public int PmiRowId { get { return GetFieldInt("PMI_ROW_ID"); } set { SetField("PMI_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets the rate.
        /// </summary>
        /// <value>
        /// The rate.
        /// </value>
        public double Rate { get { return GetFieldDouble("RATE"); } set { SetField("RATE", value); } }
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
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public string StartDate { get { return GetFieldString("START_DATE"); } set { SetField("START_DATE", Common.Conversion.GetDate(value)); } }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public string EndDate { get { return GetFieldString("END_DATE"); } set { SetField("END_DATE", Common.Conversion.GetDate(value)); } }
        /// <summary>
        /// Claim Currency code
        /// </summary>
        public int ClaimCurrencyCode { get { return GetFieldInt("CLAIM_CURR_CODE"); } set { SetField("CLAIM_CURR_CODE", value); } }
        /// <summary>
        /// Policy Currency Code
        /// </summary>
        public int PolicyCurrencyCode { get { return GetFieldInt("POLICY_CURR_CODE"); } set { SetField("POLICY_CURR_CODE", value); } }
        /// <summary>
        /// Gets or sets the tier.
        /// </summary>
        /// <value>
        /// The tier.
        /// </value>
        public int Tier { get { return GetFieldInt("TIER"); } set { SetField("TIER", value); } }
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

        /// <summary>
        /// Initializes a new instance of the <see cref="PostMortemInterestDetail"/> class.
        /// </summary>
        /// <param name="isLocked">if set to <c>true</c> [is locked].</param>
        /// <param name="context">The context.</param>
        internal PostMortemInterestDetail(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        new private void Initialize()
        {
            this.m_sTableName = "POST_MORTEM_INTEREST_DETAIL";
            this.KeyFieldName = "PMI_DETAIL_ROW_ID";
            this.m_sFilterClause = "";
            bool bMetaInfoFullyPrepared = MetaInfo.IsFullyPrepared;
            base.InitFields(sFields);

            if (this.GetType().Name == "PostMortemInterestDetail")
                base.Initialize();
            else
            {
                MetaInfo.IsFieldsPrepared = bMetaInfoFullyPrepared;
                MetaInfo.IsChildrenPrepared = bMetaInfoFullyPrepared;
            }
        }

        public override IDataModel Parent
        {
            get
            {
                if (base.Parent == null)
                {
                    base.Parent = Context.Factory.GetDataModelObject("PostMortemInterest", true);
                    m_isParentStale = false;
                    if (this.PmiRowId != 0)
                        (base.Parent as DataObject).MoveTo(this.PmiRowId);
                }

                return base.Parent;
            }
            set
            {
                base.Parent = value;
            }
        }

        protected override bool OnForceParentSave()
        {
            if (IsMigrationImport)
            {
                return false;
            }
            return base.OnForceParentSave();
        }

        public override void Save()
        {
            if (this.PmiRowId == 0)
                this.PmiRowId = (Parent as PostMortemInterest).PmiRowId;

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
                    { "rcRowId", (Parent as PostMortemInterest).RcRowId }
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