namespace Claims.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;

    /// <summary>
    /// ClaimXLifeClaimCoverage
    /// </summary>
    /// 
    [Claims.DataModel.Summary("CLAIM_X_LC_COVERAGE", "CLMCVG_ROW_ID")]
    public class ClaimXLifeClaimCoverage: DataObject
    {
        private readonly string[,] sFields = {
                                                        {"ClaimCoverageRowID","CLMCVG_ROW_ID"},
                                                        {"PolcvgRowId","POLCVG_ROW_ID"},
                                                        {"FaceAmount", "FACE_AMOUNT"},
                                                        {"Dividends","DIVIDENDS" },
                                                        {"PaidUpAdds","PAID_UP_ADDS" },
                                                        {"AccidentDeathBenefit","ACCID_DEATH_BENEFIT" },                                                       
                                                        {"AnnuityDateOfDeath","ANNUITY_DATE_OF_DEATH" },
                                                        {"AnnuityAsOfDate","ANNUITY_AS_OF_DATE" },
                                                        {"DODValue","DOD_VALUE" },
                                                        {"AsOfValue","AS_OF_VALUE" },
                                                        {"Principal","PRINCIPAL" },
                                                        {"CurrentValuePercentTotal","CURRENT_VALUE_PERCENT_TOTAL" },
                                                        {"PolicyCurrentValue","POLICY_CURRENT_VALUE" },
                                                        {"PolicyAsOfDate","POLICY_AS_OF_DATE" },                                                      
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD" },
                                                        {"updatedByUser","UPDATED_BY_USER" },
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED" },
                                                        {"AddedByUser","ADDED_BY_USER" },
                                                        {"ClaimCurrencyFaceAmount","CLAIM_CURRENCY_FACE_AMOUNT" },
                                                        {"ClaimCurrencyDividends","CLAIM_CURRENCY_DIVIDENDS" },
                                                        {"ClaimCurrencyPaidUpAdds","CLAIM_CURRENCY_PAID_UP_ADDS" },
                                                        {"ClaimCurrencyDodValue","CLAIM_CURRENCY_DOD_VALUE" },
                                                        {"ClaimCurrencyAsOfValue","CLAIM_CURRENCY_AS_OF_VALUE" },
                                                        {"ClaimCurrencyPrincipal","CLAIM_CURRENCY_PRINCIPAL" },
                                                        {"ClaimCurrencyAccidentDeathBenefit","CLAIM_CURRENCY_ACCID_DEATH_BENEFIT" },
                                                        {"ClaimCurrencyCurrentValuePercentTotal","CLAIM_CURRENCY_CUR_VAL_PER_TOTAL" },
                                                        {"ClaimCurrencyPolicyCurrentValue","CLAIM_CURRENCY_POLICY_CUR_VAL" },
                                                        {"BaseCurrencyFaceAmount","BASE_CURRENCY_FACE_AMOUNT" },
                                                        {"BaseCurrencyDividends","BASE_CURRENCY_DIVIDENDS" },
                                                        {"BaseCurrencyPaidUpAdds","BASE_CURRENCY_PAID_UP_ADDS" },
                                                        {"BaseCurrencyDodValue","BASE_CURRENCY_DOD_VALUE" },
                                                        {"BaseCurrencyAsOfValue","BASE_CURRENCY_AS_OF_VALUE" },
                                                        {"BaseCurrencyPrincipal","BASE_CURRENCY_PRINCIPAL" },
                                                        {"BaseCurrencyAccidentDeathBenefit","BASE_CURRENCY_ACCID_DEATH_BENEFIT" },
                                                        {"BaseCurrencyCurrentValuePercentTotal","BASE_CURRENCY_CUR_VAL_PER_TOTAL" },
                                                        {"BaseCurrencyPolicyCurrentValue","BASE_CURRENCY_POLICY_CUR_VAL" },
                                                        {"ClaimCurrencyCode","CLAIM_CURR_CODE" },
                                                        {"BaseCurrencyCode","BASE_CURR_CODE" },
                                                        {"PolicyCurrencyCode","POLICY_CURR_CODE" },
                                                        {"CurrencyConversionDate","CURRENCY_CONVERSION_DATE"}


        };

        /// <summary>
        /// Gets or sets the include Coverage Identifier.
        /// </summary>
        /// <value>The include Coverage Identifier.</value>
        public int ClaimCoverageRowID { get { return GetFieldInt("CLMCVG_ROW_ID"); } set { SetField("CLMCVG_ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the policy Coverage Identifier.
        /// </summary>
        /// <value>The policy Coverage Identifier.</value>
        public int PolcvgRowId { get { return GetFieldInt("POLCVG_ROW_ID"); } set { SetField("POLCVG_ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the FaceAmount.
        /// </summary>
        /// <value>The FaceAmount.</value>
        public double FaceAmount { get { return GetFieldDouble("FACE_AMOUNT"); } set { SetField("FACE_AMOUNT", value); } }

        /// <summary>
        /// Gets or sets the Dividends.
        /// </summary>
        /// <value>The Dividends.</value>
        public double Dividends { get { return GetFieldDouble("DIVIDENDS"); } set { SetField("DIVIDENDS", value); } }

        /// <summary>
        /// Gets or sets the PaidUpAdds.
        /// </summary>
        /// <value>The PaidUpAdds.</value>
        public double PaidUpAdds { get { return GetFieldDouble("PAID_UP_ADDS"); } set { SetField("PAID_UP_ADDS", value); } }

        /// <summary>
        /// Gets or sets the AccidentDeathBenefit.
        /// </summary>
        /// <value>The AccidentDeathBenefit.</value>
        public double AccidentDeathBenefit { get { return GetFieldDouble("ACCID_DEATH_BENEFIT"); } set { SetField("ACCID_DEATH_BENEFIT", value); } }

        /// <summary>
        /// Gets or sets the DODValue.
        /// </summary>
        /// <value>The DODValue.</value>
        public double DODValue { get { return GetFieldDouble("DOD_VALUE"); } set { SetField("DOD_VALUE", value); } }

        /// <summary>
        /// Gets or sets the AsOfValue.
        /// </summary>
        /// <value>The AsOfValue.</value>
        public double AsOfValue { get { return GetFieldDouble("AS_OF_VALUE"); } set { SetField("AS_OF_VALUE", value); } }

        /// <summary>
        /// Gets or sets the Principal.
        /// </summary>
        /// <value>The Principal.</value>
        public double Principal { get { return GetFieldDouble("PRINCIPAL"); } set { SetField("PRINCIPAL", value); } }

        /// <summary>
        /// Gets or sets the CurrentValuePercentTotal.
        /// </summary>
        /// <value>The CurrentValuePercentTotal.</value>
        public double CurrentValuePercentTotal { get { return GetFieldDouble("CURRENT_VALUE_PERCENT_TOTAL"); } set { SetField("CURRENT_VALUE_PERCENT_TOTAL", value); } }

        /// <summary>
        /// Gets or sets the PolicyCurrentValue.
        /// </summary>
        /// <value>The PolicyCurrentValue.</value>
        public double PolicyCurrentValue { get { return GetFieldDouble("POLICY_CURRENT_VALUE"); } set { SetField("POLICY_CURRENT_VALUE", value); } }

        /// <summary>
        /// Gets or sets the AnnuityDateOfDeath.
        /// </summary>
        /// <value>The AnnuityDateOfDeath.</value>
        public string AnnuityDateOfDeath { get { return GetFieldString("ANNUITY_DATE_OF_DEATH"); } set { SetField("ANNUITY_DATE_OF_DEATH", Conversion.GetDate(value)); } }

        /// <summary>
        /// Gets or sets the AnnuityAsOfDate.
        /// </summary>
        /// <value>The AnnuityAsOfDate.</value>
        public string AnnuityAsOfDate { get { return GetFieldString("ANNUITY_AS_OF_DATE"); } set { SetField("ANNUITY_AS_OF_DATE", Conversion.GetDate(value)); } }

        /// <summary>
        /// Gets or sets the PolicyAsOfDate.
        /// </summary>
        /// <value>The PolicyAsOfDate.</value>
        public string PolicyAsOfDate { get { return GetFieldString("POLICY_AS_OF_DATE"); } set { SetField("POLICY_AS_OF_DATE", Conversion.GetDate(value)); } }

        /// <summary>
        /// Gets or sets the DttmRcdAdded.
        /// </summary>
        /// <value>The DttmRcdAdded.</value>
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }

        /// <summary>
        /// Gets or sets the DttmRcdLastUpd.
        /// </summary>
        /// <value>The DttmRcdLastUpd.</value>
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }

        /// <summary>
        /// Gets or sets the AddedByUser.
        /// </summary>
        /// <value>The AddedByUser.</value>
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }

        /// <summary>
        /// Gets or sets the UpdatedByUser.
        /// </summary>
        /// <value>The UpdatedByUser.</value>
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }

        /// <summary>
        /// Gets or sets the ClaimCurrencyFaceAmount.
        /// </summary>
        /// <value>The ClaimCurrencyFaceAmount.</value>
        public double ClaimCurrencyFaceAmount { get { return GetFieldDouble("CLAIM_CURRENCY_FACE_AMOUNT"); } set { SetField("CLAIM_CURRENCY_FACE_AMOUNT", value); } }

        /// <summary>
        /// Gets or sets the ClaimCurrencyDividends.
        /// </summary>
        /// <value>The ClaimCurrencyDividends.</value>
        public double ClaimCurrencyDividends { get { return GetFieldDouble("CLAIM_CURRENCY_DIVIDENDS"); } set { SetField("CLAIM_CURRENCY_DIVIDENDS", value); } }

        /// <summary>
        /// Gets or sets the ClaimCurrencyPaidUpAdds.
        /// </summary>
        /// <value>The ClaimCurrencyPaidUpAdds.</value>
        public double ClaimCurrencyPaidUpAdds { get { return GetFieldDouble("CLAIM_CURRENCY_PAID_UP_ADDS"); } set { SetField("CLAIM_CURRENCY_PAID_UP_ADDS", value); } }

        /// <summary>
        /// Gets or sets the ClaimCurrencyDodValue.
        /// </summary>
        /// <value>The ClaimCurrencyDodValue.</value>
        public double ClaimCurrencyDodValue { get { return GetFieldDouble("CLAIM_CURRENCY_DOD_VALUE"); } set { SetField("CLAIM_CURRENCY_DOD_VALUE", value); } }

        /// <summary>
        /// Gets or sets the ClaimCurrencyAsOfValue.
        /// </summary>
        /// <value>The ClaimCurrencyAsOfValue.</value>
        public double ClaimCurrencyAsOfValue { get { return GetFieldDouble("CLAIM_CURRENCY_AS_OF_VALUE"); } set { SetField("CLAIM_CURRENCY_AS_OF_VALUE", value); } }

        /// <summary>
        /// Gets or sets the ClaimCurrencyPrincipal.
        /// </summary>
        /// <value>The ClaimCurrencyPrincipal.</value>
        public double ClaimCurrencyPrincipal { get { return GetFieldDouble("CLAIM_CURRENCY_PRINCIPAL"); } set { SetField("CLAIM_CURRENCY_PRINCIPAL", value); } }

        /// <summary>
        /// Gets or sets the ClaimCurrencyAccidentDeathBenefit.
        /// </summary>
        /// <value>The ClaimCurrencyAccidentDeathBenefit.</value>
        public double ClaimCurrencyAccidentDeathBenefit { get { return GetFieldDouble("CLAIM_CURRENCY_ACCID_DEATH_BENEFIT"); } set { SetField("CLAIM_CURRENCY_ACCID_DEATH_BENEFIT", value); } }

        /// <summary>
        /// Gets or sets the ClaimCurrencyCurrentValuePercentTotal.
        /// </summary>
        /// <value>The ClaimCurrencyCurrentValuePercentTotal.</value>
        public double ClaimCurrencyCurrentValuePercentTotal { get { return GetFieldDouble("CLAIM_CURRENCY_CUR_VAL_PER_TOTAL"); } set { SetField("CLAIM_CURRENCY_CUR_VAL_PER_TOTAL", value); } }

        /// <summary>
        /// Gets or sets the policy Coverage Identifier.
        /// </summary>
        /// <value>The policy Coverage Identifier.</value>
        public double ClaimCurrencyPolicyCurrentValue { get { return GetFieldDouble("CLAIM_CURRENCY_POLICY_CUR_VAL"); } set { SetField("CLAIM_CURRENCY_POLICY_CUR_VAL", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyFaceAmount.
        /// </summary>
        /// <value>The BaseCurrencyFaceAmount.</value>
        public double BaseCurrencyFaceAmount { get { return GetFieldDouble("BASE_CURRENCY_FACE_AMOUNT"); } set { SetField("BASE_CURRENCY_FACE_AMOUNT", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyDividends.
        /// </summary>
        /// <value>The BaseCurrencyDividends.</value>
        public double BaseCurrencyDividends { get { return GetFieldDouble("BASE_CURRENCY_DIVIDENDS"); } set { SetField("BASE_CURRENCY_DIVIDENDS", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyPaidUpAdds.
        /// </summary>
        /// <value>The BaseCurrencyPaidUpAdds.</value>
        public double BaseCurrencyPaidUpAdds { get { return GetFieldDouble("BASE_CURRENCY_PAID_UP_ADDS"); } set { SetField("BASE_CURRENCY_PAID_UP_ADDS", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyDodValue.
        /// </summary>
        /// <value>The BaseCurrencyDodValue.</value>
        public double BaseCurrencyDodValue { get { return GetFieldDouble("BASE_CURRENCY_DOD_VALUE"); } set { SetField("BASE_CURRENCY_DOD_VALUE", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyAsOfValue.
        /// </summary>
        /// <value>The BaseCurrencyAsOfValue.</value>
        public double BaseCurrencyAsOfValue { get { return GetFieldDouble("BASE_CURRENCY_AS_OF_VALUE"); } set { SetField("BASE_CURRENCY_AS_OF_VALUE", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyPrincipal.
        /// </summary>
        /// <value>The BaseCurrencyPrincipal.</value>
        public double BaseCurrencyPrincipal { get { return GetFieldDouble("BASE_CURRENCY_PRINCIPAL"); } set { SetField("BASE_CURRENCY_PRINCIPAL", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyAccidentDeathBenefit.
        /// </summary>
        /// <value>The BaseCurrencyAccidentDeathBenefit.</value>
        public double BaseCurrencyAccidentDeathBenefit { get { return GetFieldDouble("BASE_CURRENCY_ACCID_DEATH_BENEFIT"); } set { SetField("BASE_CURRENCY_ACCID_DEATH_BENEFIT", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyCurrentValuePercentTotal.
        /// </summary>
        /// <value>The BaseCurrencyCurrentValuePercentTotal.</value>
        public double BaseCurrencyCurrentValuePercentTotal { get { return GetFieldDouble("BASE_CURRENCY_CUR_VAL_PER_TOTAL"); } set { SetField("BASE_CURRENCY_CUR_VAL_PER_TOTAL", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyPolicyCurrentValue.
        /// </summary>
        /// <value>The BaseCurrencyPolicyCurrentValue.</value>
        public double BaseCurrencyPolicyCurrentValue { get { return GetFieldDouble("BASE_CURRENCY_POLICY_CUR_VAL"); } set { SetField("BASE_CURRENCY_POLICY_CUR_VAL", value); } }

        /// <summary>
        /// Gets or sets the ClaimCurrencyCode.
        /// </summary>
        /// <value>The ClaimCurrencyCode.</value>
        public int ClaimCurrencyCode { get { return GetFieldInt("CLAIM_CURR_CODE"); } set { SetField("CLAIM_CURR_CODE", value); } }

        /// <summary>
        /// Gets or sets the BaseCurrencyCode.
        /// </summary>
        /// <value>The BaseCurrencyCode.</value>
        public int BaseCurrencyCode { get { return GetFieldInt("BASE_CURR_CODE"); } set { SetField("BASE_CURR_CODE", value); } }

        /// <summary>
        /// Gets or sets the PolicyCurrencyCode.
        /// </summary>
        /// <value>The PolicyCurrencyCode.</value>
        public int PolicyCurrencyCode { get { return GetFieldInt("POLICY_CURR_CODE"); } set { SetField("POLICY_CURR_CODE", value); } }

        /// <summary>
        /// Gets or sets the CurrencyConversionDate.
        /// </summary>
        /// <value>The CurrencyConversionDate.</value>
        public string CurrencyConversionDate { get { return GetFieldString("CURRENCY_CONVERSION_DATE"); } set { SetField("CURRENCY_CONVERSION_DATE", value); } }

        /// <summary>
        /// Parent
        /// </summary>
        public override IDataModel Parent
        {
            get
            {
                if (base.Parent == null)
                {
                    base.Parent = Context.Factory.GetDataModelObject("PolicyXCvgType", true);
                    m_isParentStale = false;
                    if (this.PolcvgRowId != 0)
                        (base.Parent as DataObject).MoveTo(this.PolcvgRowId);
                }

                return base.Parent;
            }
            set
            {
                base.Parent = value;
            }
        }

        /// <summary>
        /// Save
        /// </summary>
        public override void Save()
        {
            ModifyCurrencyData();
            base.Save();
        }

        private void ModifyCurrencyData()
        {            
            int ClaimId = 0;

            try
            {
                if (this.Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                {
                    StringBuilder sbSQL = new StringBuilder();
                    Dictionary<string, object> sqlParameters = new Dictionary<string, object>
                    {
                        { "PolcvgRowId", PolcvgRowId }
                    };
                    sbSQL.Append(" SELECT C.CLAIM_CURR_CODE,C.CLAIM_ID FROM CLAIM C INNER JOIN CLAIM_X_POLICY CP ON CP.CLAIM_ID= C.CLAIM_ID ")
                    .Append(" INNER JOIN POLICY_X_CVG_TYPE PCVG ON PCVG.POLICY_ID=CP.POLICY_ID WHERE PCVG.POLCVG_ROW_ID= ~PolcvgRowId~");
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
                    double PolicyToClaimCurrRate = CommonFunctions.ExchangeRateSrc2Dest(PolicyCurrencyCode, ClaimCurrencyCode, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration);

                    ClaimCurrencyFaceAmount = Math.Round(FaceAmount * PolicyToClaimCurrRate, 2, MidpointRounding.AwayFromZero);
                    ClaimCurrencyDividends = Math.Round(Dividends * PolicyToClaimCurrRate, 2, MidpointRounding.AwayFromZero);
                    ClaimCurrencyPaidUpAdds = Math.Round(PaidUpAdds * PolicyToClaimCurrRate, 2, MidpointRounding.AwayFromZero);
                    ClaimCurrencyDodValue = Math.Round(DODValue * PolicyToClaimCurrRate, 2, MidpointRounding.AwayFromZero);
                    ClaimCurrencyAsOfValue = Math.Round(AsOfValue * PolicyToClaimCurrRate, 2, MidpointRounding.AwayFromZero);
                    ClaimCurrencyPrincipal = Math.Round(Principal * PolicyToClaimCurrRate, 2, MidpointRounding.AwayFromZero);
                    ClaimCurrencyAccidentDeathBenefit = Math.Round(AccidentDeathBenefit * PolicyToClaimCurrRate, 2, MidpointRounding.AwayFromZero);
                    ClaimCurrencyCurrentValuePercentTotal = Math.Round(CurrentValuePercentTotal * PolicyToClaimCurrRate, 2, MidpointRounding.AwayFromZero);
                    ClaimCurrencyPolicyCurrentValue = Math.Round(PolicyCurrentValue * PolicyToClaimCurrRate, 2, MidpointRounding.AwayFromZero);

                    BaseCurrencyFaceAmount = Math.Round(ClaimCurrencyFaceAmount * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                    BaseCurrencyDividends = Math.Round(ClaimCurrencyDividends * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                    BaseCurrencyPaidUpAdds = Math.Round(ClaimCurrencyPaidUpAdds * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                    BaseCurrencyDodValue = Math.Round(ClaimCurrencyDodValue * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                    BaseCurrencyAsOfValue = Math.Round(ClaimCurrencyAsOfValue * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                    BaseCurrencyPrincipal = Math.Round(ClaimCurrencyPrincipal * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                    BaseCurrencyAccidentDeathBenefit = Math.Round(ClaimCurrencyAccidentDeathBenefit * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                    BaseCurrencyCurrentValuePercentTotal = Math.Round(ClaimCurrencyCurrentValuePercentTotal * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);
                    BaseCurrencyPolicyCurrentValue = Math.Round(ClaimCurrencyPolicyCurrentValue * ClaimToBaseCurrRate, 2, MidpointRounding.AwayFromZero);

                    BaseCurrencyCode = Context.InternalSettings.SysSettings.BaseCurrencyType;
                }
                else
                {
                    ClaimCurrencyFaceAmount = BaseCurrencyFaceAmount = FaceAmount;
                    ClaimCurrencyDividends = BaseCurrencyDividends = Dividends;
                    ClaimCurrencyPaidUpAdds = BaseCurrencyPaidUpAdds = PaidUpAdds;
                    ClaimCurrencyDodValue = BaseCurrencyDodValue = DODValue;
                    ClaimCurrencyAsOfValue = BaseCurrencyAsOfValue = AsOfValue;
                    ClaimCurrencyPrincipal = BaseCurrencyPrincipal = Principal;
                    ClaimCurrencyAccidentDeathBenefit = BaseCurrencyAccidentDeathBenefit = AccidentDeathBenefit;
                    ClaimCurrencyCurrentValuePercentTotal = BaseCurrencyCurrentValuePercentTotal = CurrentValuePercentTotal;
                    ClaimCurrencyPolicyCurrentValue = BaseCurrencyPolicyCurrentValue = PolicyCurrentValue;

                    ClaimCurrencyCode = BaseCurrencyCode = PolicyCurrencyCode;
                }
                CurrencyConversionDate = Conversion.ToDbDateTime(System.DateTime.Now);
            }           
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }           
        }


        internal ClaimXLifeClaimCoverage(bool isLocked, Context context)
           : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_X_LC_COVERAGE";
            this.KeyFieldName = "CLMCVG_ROW_ID";
            this.m_sFilterClause = "";
            this.m_sParentClassName = "PolicyXCvgType";

            base.InitFields(sFields);
            base.Initialize();
        }
    }
}
