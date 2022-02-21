using Claims.Common;
using Claims.Db;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.DataModel
{
    /// <summary>
    /// Tax Witholding
    /// </summary>
    /// <seealso cref="DataObject" />
    [Claims.DataModel.Summary("TAX_WITHHOLDING", "TAX_WITHHOLDING_ROW_ID")]
    public class TaxWithholding : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"TaxWithholdingRowId", "TAX_WITHHOLDING_ROW_ID"},
                                                        {"RcRowId", "RC_ROW_ID"},
                                                        {"ClaimantRowId", "CLAIMANT_ROW_ID"},
                                                        {"CalcOptionCode", "CALC_OPTION_CODE"},
                                                        {"TaxWithholdingRateType","TAX_WITHHOLDING_RATE_TYPE"},
                                                        {"Rate","RATE"},
                                                        {"WithholdingAmt", "WITHHOLDING_AMT"},
                                                        {"ClaimCurrWithholdingAmt", "CLAIM_CURR_WITHHOLDING_AMT"},
                                                        {"PolicyCurrWithholdingAmt", "POLICY_CURR_WITHHOLDING_AMT"},
                                                        {"ProcessDate","PROCESS_DATE"},
                                                        {"ClaimCurrCode", "CLAIM_CURR_CODE"},
                                                        {"PolicyCurrCode","POLICY_CURR_CODE"},
                                                        {"CurrencyConversionDate","CURRENCY_CONVERSION_DATE"},
                                                        {"WithholdingEOBText","WITHHOLDING_EOB_TEXT"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };

        /// <summary>
        /// Gets or sets the tax withholding row identifier.
        /// </summary>
        /// <value>
        /// The tax withholding row identifier.
        /// </value>
        public int TaxWithholdingRowId { get { return GetFieldInt("TAX_WITHHOLDING_ROW_ID"); } set { SetField("TAX_WITHHOLDING_ROW_ID", value); } }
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
        /// Gets or sets the calculation option code.
        /// </summary>
        /// <value>
        /// The calculation option code.
        /// </value>
        public string CalcOptionCode { get { return GetFieldString("CALC_OPTION_CODE"); } set { SetField("CALC_OPTION_CODE", value); } }
        /// <summary>
        /// Gets or sets the type of the tax withholding rate.
        /// </summary>
        /// <value>
        /// The type of the tax withholding rate.
        /// </value>
        public int TaxWithholdingRateType { get { return GetFieldInt("TAX_WITHHOLDING_RATE_TYPE"); } set { SetField("TAX_WITHHOLDING_RATE_TYPE", value); } }
        /// <summary>
        /// Gets or sets the rate.
        /// </summary>
        /// <value>
        /// The rate.
        /// </value>
        public double Rate { get { return GetFieldDouble("RATE"); } set { SetField("RATE", value); } }
        /// <summary>
        /// Gets or sets the withholding amount.
        /// </summary>
        /// <value>
        /// The withholding amount.
        /// </value>
        public double WithholdingAmt { get { return GetFieldDouble("WITHHOLDING_AMT"); } set { SetField("WITHHOLDING_AMT", value); } }
        /// <summary>
        /// Gets or sets the withholding amount in claim currency.
        /// </summary>
        /// <value>
        /// The withholding amount in claim currency.
        /// </value>
        public double ClaimCurrWithholdingAmt { get { return GetFieldDouble("CLAIM_CURR_WITHHOLDING_AMT"); } set { SetField("CLAIM_CURR_WITHHOLDING_AMT", value); } }
        /// <summary>
        /// Gets or sets the withholding amount in policy currency.
        /// </summary>
        /// <value>
        /// The withholding amount in policy currency.
        /// </value>
        public double PolicyCurrWithholdingAmt { get { return GetFieldDouble("POLICY_CURR_WITHHOLDING_AMT"); } set { SetField("POLICY_CURR_WITHHOLDING_AMT", value); } }
        /// <summary>
        /// Gets or sets the process date.
        /// </summary>
        /// <value>
        /// The process date.
        /// </value>
        public string ProcessDate { get { return GetFieldString("PROCESS_DATE"); } set { SetField("PROCESS_DATE", Common.Conversion.GetDate(value)); } }
        /// <summary>
        /// Claim Currency code
        /// </summary>
        public int ClaimCurrCode { get { return GetFieldInt("CLAIM_CURR_CODE"); } set { SetField("CLAIM_CURR_CODE", value); } }
        /// <summary>
        /// Policy Currency Code
        /// </summary>
        public int PolicyCurrCode { get { return GetFieldInt("POLICY_CURR_CODE"); } set { SetField("POLICY_CURR_CODE", value); } }
        /// <summary>
        /// Gets or Sets Currency Conversion date.
        /// </summary>
        /// <value>
        /// The Currency Conversion date.
        /// </value>
        public string CurrencyConversionDate { get { return GetFieldString("CURRENCY_CONVERSION_DATE"); } set { SetField("CURRENCY_CONVERSION_DATE", Common.Conversion.GetDateTime(value)); } }
        /// <summary>
        /// Gets or sets the withholding eob text.
        /// </summary>
        /// <value>
        /// The withholding eob text.
        /// </value>
        public string WithholdingEOBText { get { return GetFieldString("WITHHOLDING_EOB_TEXT"); } set { SetField("WITHHOLDING_EOB_TEXT", value); } }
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
        /// Initializes a new instance of the <see cref="TaxWithholding"/> class.
        /// </summary>
        /// <param name="isLocked">if set to <c>true</c> [is locked].</param>
        /// <param name="context">The context.</param>
        internal TaxWithholding(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        new private void Initialize()
        {
            this.m_sTableName = "TAX_WITHHOLDING";
            this.KeyFieldName = "TAX_WITHHOLDING_ROW_ID";
            this.m_sFilterClause = "";
            bool bMetaInfoFullyPrepared = MetaInfo.IsFullyPrepared;
            base.InitFields(sFields);
            if (this.GetType().Name == "TaxWithholding")
            {
                base.Initialize();
            }
            else
            {
                MetaInfo.IsFieldsPrepared = bMetaInfoFullyPrepared;
                MetaInfo.IsChildrenPrepared = bMetaInfoFullyPrepared;
            }
        }

        public override void Save()
        {
            ModifyCurrencyData();
            base.Save();
        }

        private void ModifyCurrencyData()
        {

            if (this.Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
            {
                StringBuilder sbSQL = new StringBuilder();
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>
                {
                    { "rcRowId", RcRowId },
                };
                sbSQL.Append("SELECT CLAIM_ID FROM RESERVE_CURRENT WHERE RC_ROW_ID = ~rcRowId~");
                int iClaimId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sbSQL.ToString(), sqlParameters), Context.ClientId);

                using (Claim objClaim = (Claim)Context.Factory.GetDataModelObject("Claim", false))
                {
                    objClaim.MoveTo(iClaimId);

                    if (objClaim.CurrencyType > 0)
                    {
                        ClaimCurrCode = objClaim.CurrencyType;
                    }
                    else
                    {
                        ClaimCurrCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
                    }

                    PolicyCurrCode = CommonFunctions.GetPolicyCurrencyCode(objClaim.ClaimId, Context.DbConn.ConnectionString, Context.ClientId);
                }
                if (PolicyCurrCode <= 0)
                {
                    PolicyCurrCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
                }

                double ClaimToBaseCurrRate = CommonFunctions.ExchangeRateSrc2Dest(ClaimCurrCode, this.Context.InternalSettings.SysSettings.BaseCurrencyType, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration);
                double ClaimToPolicyCurrRate = CommonFunctions.ExchangeRateSrc2Dest(ClaimCurrCode, PolicyCurrCode, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration);

                WithholdingAmt = Math.Round(ClaimCurrWithholdingAmt * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                PolicyCurrWithholdingAmt = Math.Round(ClaimCurrWithholdingAmt * ClaimToPolicyCurrRate, 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                WithholdingAmt = PolicyCurrWithholdingAmt = ClaimCurrWithholdingAmt;
                ClaimCurrCode = PolicyCurrCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
            }
            CurrencyConversionDate = Conversion.ToDbDateTime(System.DateTime.Now);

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
