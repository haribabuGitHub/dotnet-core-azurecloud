using Claims.Common;
using Claims.Db;
using System.Collections.Generic;
using System.Text;

namespace Claims.DataModel
{
    /// <summary>
    /// Adjudication Detail
    /// </summary>
    /// <seealso cref="DataObject" /> 
    [Claims.DataModel.Summary("ADJUDICATION_CLAIM_AMOUNTS", "ADJUDICATION_AMOUNT_ID")]
    public class AdjudicationClaimAmounts : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {                                                        
                                                        {"AdjudicationAmountId", "ADJUDICATION_AMOUNT_ID" },
                                                        {"AdjudicationRowId", "ADJUDICATION_ROW_ID"},
                                                        {"DesigneeRowId", "DESIGNEE_ROW_ID"},
                                                        {"ClaimantRowId", "CLAIMANT_ROW_ID" },
                                                        {"ClaimAmountItemType","CLAIM_AMOUNT_ITEM_TYPE"},
                                                        {"Credit","CREDIT"},
                                                        {"Debit","DEBIT"},
                                                        {"Account","ACCOUNT"},
                                                        {"CreditOrDebit","CREDIT_OR_DEBIT"},
                                                        {"ClaimCurrCredit","CLAIM_CURRENCY_CREDIT"},
                                                        {"PolicyCurrCredit","POLICY_CURRENCY_CREDIT"},
                                                        {"ClaimCurrDebit","CLAIM_CURRENCY_DEBIT"},
                                                        {"PolicyCurrDebit","POLICY_CURRENCY_DEBIT"},
                                                        {"ClaimCurrencyCode", "CLAIM_CURR_CODE"},
                                                        {"PolicyCurrencyCode","POLICY_CURR_CODE"},
                                                        {"CurrencyConversionDate","CURRENCY_CONVERSION_DATE"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };

        /// <summary>
        /// Gets or sets the adjudication detail id identifier.
        /// </summary>
        /// <value>
        /// The adjudication detail id identifier.
        /// </value>
        public int AdjudicationAmountId { get { return GetFieldInt("ADJUDICATION_AMOUNT_ID"); } set { SetField("ADJUDICATION_AMOUNT_ID", value); } }

        /// <summary>
        /// Gets or sets the adjudication row identifier.
        /// </summary>
        /// <value>
        /// The adjudication row identifier.
        /// </value>
        public int AdjudicationRowId { get { return GetFieldInt("ADJUDICATION_ROW_ID"); } set { SetField("ADJUDICATION_ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the designee row identifier.
        /// </summary>
        /// <value>
        /// The designee row identifier.
        /// </value>
        public int DesigneeRowId { get { return GetFieldInt("DESIGNEE_ROW_ID"); } set { SetField("DESIGNEE_ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the claimant row identifier.
        /// </summary>
        /// <value>
        /// The claimant row identifier.
        /// </value>
        public int ClaimantRowId { get { return GetFieldInt("CLAIMANT_ROW_ID"); } set { SetField("CLAIMANT_ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the gross amount.
        /// </summary>
        /// <value>
        /// The gross amount.
        /// </value>
        public int ClaimAmountItemType { get { return GetFieldInt("CLAIM_AMOUNT_ITEM_TYPE"); } set { SetField("CLAIM_AMOUNT_ITEM_TYPE", value); } }

        /// <summary>
        /// Gets or sets the credit amount.
        /// </summary>
        /// <value>
        /// The credit amount.
        /// </value>
        public double Credit { get { return GetFieldDouble("CREDIT"); } set { SetField("CREDIT", value); } }

        /// <summary>
        /// Gets or sets the net amount.
        /// </summary>
        /// <value>
        /// The net amount.
        /// </value>
        public double Debit { get { return GetFieldDouble("DEBIT"); } set { SetField("DEBIT", value); } }

        /// <summary>
        /// Gets or sets the claim amount item type.
        /// </summary>
        /// <value>
        /// The level of claim amount item type.
        /// </value>
        public string Account { get { return GetFieldString("ACCOUNT"); } set { SetField("ACCOUNT", value); } }

        /// <summary>
        /// Gets or sets the credit or debit.
        /// </summary>
        /// <value>
        /// The credit or debit.
        /// </value>
        public int CreditOrDebit { get { return GetFieldInt("CREDIT_OR_DEBIT"); } set { SetField("CREDIT_OR_DEBIT", value); } }

        /// <summary>
        /// Gets or sets the credit amount.
        /// </summary>
        /// <value>
        /// The credit amount.
        /// </value>
        public double ClaimCurrCredit { get { return GetFieldDouble("CLAIM_CURRENCY_CREDIT"); } set { SetField("CLAIM_CURRENCY_CREDIT", value); } }

        /// <summary>
        /// Gets or sets the credit amount.
        /// </summary>
        /// <value>
        /// The credit amount.
        /// </value>
        public double PolicyCurrCredit { get { return GetFieldDouble("POLICY_CURRENCY_CREDIT"); } set { SetField("POLICY_CURRENCY_CREDIT", value); } }

        /// <summary>
        /// Gets or sets the net amount.
        /// </summary>
        /// <value>
        /// The net amount.
        /// </value>
        public double ClaimCurrDebit { get { return GetFieldDouble("CLAIM_CURRENCY_DEBIT"); } set { SetField("CLAIM_CURRENCY_DEBIT", value); } }

        /// <summary>
        /// Gets or sets the net amount.
        /// </summary>
        /// <value>
        /// The net amount.
        /// </value>
        public double PolicyCurrDebit { get { return GetFieldDouble("POLICY_CURRENCY_DEBIT"); } set { SetField("POLICY_CURRENCY_DEBIT", value); } }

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

        internal AdjudicationClaimAmounts(bool isLocked, Context context)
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

        public override void Save()
        {
            ModifyCurrencyData();
            base.Save();
        }

        private void ModifyCurrencyData()
        {
            int ClaimId = 0;
            if (this.Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
            {
                StringBuilder sbSQL = new();
                Dictionary<string, object> sqlParameters = new()
                {
                     { "AdjudicationRowId", AdjudicationRowId }
                };
                sbSQL.Append("SELECT C.CLAIM_CURR_CODE,C.CLAIM_ID FROM CLAIM C INNER JOIN ADJUDICATION A ON A.CLAIM_ID = C.CLAIM_ID ")
                    .Append("WHERE A.ADJUDICATION_ROW_ID= ~AdjudicationRowId~  ");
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

                PolicyCurrencyCode = CommonFunctions.GetPolicyCurrencyCode(ClaimId, Context.DbConn.ConnectionString);

                if (PolicyCurrencyCode <= 0)
                {
                    PolicyCurrencyCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
                }
               
            }
            else
            {
            Credit = PolicyCurrCredit = ClaimCurrCredit;
            Debit = PolicyCurrDebit = ClaimCurrDebit;
            ClaimCurrencyCode = PolicyCurrencyCode = Context.InternalSettings.SysSettings.BaseCurrencyType;       
            }
            CurrencyConversionDate = Conversion.ToDbDateTime(System.DateTime.Now);

        }

        new private void Initialize()
        {
            this.m_sTableName = "ADJUDICATION_CLAIM_AMOUNTS";
            this.KeyFieldName = "ADJUDICATION_AMOUNT_ID";
            this.m_sFilterClause = "";
            this.m_sParentClassName = "Adjudication";
            base.InitFields(sFields);
            base.Initialize();
        }       
    }
}