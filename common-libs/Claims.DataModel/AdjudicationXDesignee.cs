using Claims.Common;

namespace Claims.DataModel
{
    /// <summary>
    /// Adjudication_X_Designee
    /// </summary>
    /// <seealso cref="DataObject" />
    [Claims.DataModel.Summary("ADJUDICATION_X_DESIGNEE", "DESIGNEE_ROW_ID")]
    public class AdjudicationXDesignee : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"DesigneeRowId", "DESIGNEE_ROW_ID"},
                                                        {"AdjudicationRowId", "ADJUDICATION_ROW_ID"},
                                                        {"PiRowId", "PI_ROW_ID"},
                                                        {"ParentPiRowId", "PARENT_PI_ROW_ID"},
                                                        {"ClaimantRowId", "CLAIMANT_ROW_ID"},
                                                        {"Percentage","PERCENTAGE"},
                                                        {"ComputeType","COMPUTE_TYPE"},
                                                        {"LevelOfDesignee","LEVEL_OF_DESIGNEE"},
                                                        {"SplitEqually","SPLIT_EQUALLY"},
                                                        {"TotalAmount","TOTAL_AMOUNT"},
                                                        {"RcRowId","RC_ROW_ID"},                                                        
                                                        {"ClaimCurrTotalAmount","CLAIM_CURRENCY_TOTAL_AMOUNT" },
                                                        {"PolicycurrTotalAmount","POLICY_CURRENCY_TOTAL_AMOUNT" },
                                                        {"ClaimCurrencyCode", "CLAIM_CURR_CODE"},
                                                        {"PolicyCurrencyCode","POLICY_CURR_CODE"},
                                                        {"CurrencyConversionDate","CURRENCY_CONVERSION_DATE"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };               

        /// <summary>
        /// Gets or sets the designee row identifier.
        /// </summary>
        /// <value>
        /// The designee row identifier.
        /// </value>
        public int DesigneeRowId { get { return GetFieldInt("DESIGNEE_ROW_ID"); } set { SetField("DESIGNEE_ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the adjudication detail row identifier.
        /// </summary>
        /// <value>
        /// The adjudication detail row identifier.
        /// </value>
        public int AdjudicationRowId
        {
            get { return GetFieldInt("ADJUDICATION_ROW_ID"); }
            set
            {
                int prevId = this.AdjudicationRowId;
                SetField("ADJUDICATION_ROW_ID", value);
                m_isParentStale |= (this.AdjudicationRowId != prevId);
            }
        }
        /// <summary>
        /// Gets or sets the pi row identifier.
        /// </summary>
        /// <value>
        /// The pi row identifier.
        /// </value>
        public int PiRowId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets the parent pi row identifier.
        /// </summary>
        /// <value>
        /// The parent pi row identifier.
        /// </value>
        public int ParentPiRowId { get { return GetFieldInt("PARENT_PI_ROW_ID"); } set { SetField("PARENT_PI_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets the claimant row identifier.
        /// </summary>
        /// <value>
        /// The claimant row identifier.
        /// </value>
        public int ClaimantRowId { get { return GetFieldInt("CLAIMANT_ROW_ID"); } set { SetField("CLAIMANT_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets the percentage.
        /// </summary>
        /// <value>
        /// The percentage.
        /// </value>
        public double Percentage { get { return GetFieldDouble("PERCENTAGE"); } set { SetField("PERCENTAGE", value); } }
        /// <summary>
        /// Gets or sets the compute type.
        /// </summary>
        /// <value>
        /// The compute type.
        /// </value>
        public int ComputeType { get { return GetFieldInt("COMPUTE_TYPE"); } set { SetField("COMPUTE_TYPE", value); } }
        //LevelOfDesignee ------- 0 -> Normal Designee(Base Level) and 1 -> Designee Under Designee(Level 1)
        /// <summary>
        /// Gets or sets the level of designee.
        /// </summary>
        /// <value>
        /// The level of designee.
        /// </value>
        public int LevelOfDesignee { get { return GetFieldInt("LEVEL_OF_DESIGNEE"); } set { SetField("LEVEL_OF_DESIGNEE", value); } }
        /// <summary>
        /// Gets or sets a value indicating whether [split equally].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [split equally]; otherwise, <c>false</c>.
        /// </value>
        public bool SplitEqually { get { return GetFieldBool("SPLIT_EQUALLY"); } set { SetField("SPLIT_EQUALLY", value); } }
        /// <summary>
        /// Gets or sets the total amount.
        /// </summary>
        /// <value>
        /// The total amount.
        /// </value>
        public double TotalAmount { get { return GetFieldDouble("TOTAL_AMOUNT"); } set { SetField("TOTAL_AMOUNT", value); } }
        /// <summary>
        /// Gets or sets the rc row identifier.
        /// </summary>
        /// <value>
        /// The rc row identifier.
        /// </value>
        public int RcRowId { get { return GetFieldInt("RC_ROW_ID"); } set { SetField("RC_ROW_ID", value); } }        
        /// <summary>
        /// Gets or sets the total amount in claim currency.
        /// </summary>
        /// <value>
        /// The amount.
        /// </value>
        public double ClaimCurrTotalAmount { get { return GetFieldDouble("CLAIM_CURRENCY_TOTAL_AMOUNT"); } set { SetField("CLAIM_CURRENCY_TOTAL_AMOUNT", value); } }
        /// <summary>
        /// Gets or sets the total amount in Policy currency.
        /// </summary>
        /// <value>
        /// The amount.
        /// </value>
        public double PolicyCurrTotalAmount { get { return GetFieldDouble("POLICY_CURRENCY_TOTAL_AMOUNT"); } set { SetField("POLICY_CURRENCY_TOTAL_AMOUNT", value); } }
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
            if ((this as IDataModel).DataObjectState == DataObjectState.IsSaving)
            {
                if (this.AdjudicationRowId == 0)
                {
                    this.AdjudicationRowId = (Parent as Adjudication).AdjudicationRowId;
                }

                ModifyCurrencyData();
                base.Save();
                return;
            }

            if (this.AdjudicationRowId == 0)
            {
                this.AdjudicationRowId = (Parent as Adjudication).AdjudicationRowId;
            }

            ModifyCurrencyData();
            base.Save();
        }

        internal AdjudicationXDesignee(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "ADJUDICATION_X_DESIGNEE";
            this.KeyFieldName = "DESIGNEE_ROW_ID";
            this.m_sFilterClause = "";
            this.m_sParentClassName = "Adjudication";
            
            base.InitFields(sFields);
                base.Initialize(); 
        }

        public double ClaimToBaseCurrRate { get; set; } = 0;
        public double ClaimToPolicyCurrRate { get; set; } = 0;

        private void ModifyCurrencyData()
        {          
            string sConnectionString = Context.DbConn.ConnectionString;
            Claim objClaim = (Claim)Context.Factory.GetDataModelObject("Claim", false);

            if (objClaim != null && (Parent as Adjudication).ClaimId != 0)
            {               
                objClaim.MoveTo((Parent as Adjudication).ClaimId);
            }               

            if (this.Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
            {
                if (objClaim != null)
                {
                    if (objClaim.CurrencyType > 0)
                    {
                        ClaimCurrencyCode = objClaim.CurrencyType;
                    }
                    else
                    {
                        ClaimCurrencyCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
                    }

                    PolicyCurrencyCode = CommonFunctions.GetPolicyCurrencyCode(objClaim.ClaimId, sConnectionString, this.Context.ClientId);

                    if (PolicyCurrencyCode <= 0)
                    {
                        PolicyCurrencyCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
                    }

                    CurrencyConversionDate = Conversion.ToDbDateTime(System.DateTime.Now);
                }
            }
            else
            {
                TotalAmount = PolicyCurrTotalAmount = ClaimCurrTotalAmount;
                ClaimCurrencyCode = PolicyCurrencyCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
            }
                     
        }
    }
}