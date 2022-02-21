using System;
using System.Text;
using Claims.Common;
using Claims.Db;
using System.Linq;
using System.Diagnostics;
using Claims.ExceptionTypes;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("CLAIM_X_POL_DED", "CLM_X_POL_DED_ID")]
    public class ClaimXPolDed : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"ClmXPolDedId", "CLM_X_POL_DED_ID"},
                                        {"PolicyId", "POLICY_ID"},
                                        {"ClaimId", "CLAIM_ID"},
                                        {"UnitRowId", "POLICY_UNIT_ROW_ID"},
                                        {"PolcvgRowId","POLCVG_ROW_ID"},
                                        {"DedTypeCode", "DED_TYPE_CODE"},
                                        {"ExcludeExpenseFlag", "EXCLUDE_EXPENSE_FLAG"},
                                        {"SirDedAmt", "SIR_DED_AMT"},
                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                        {"DttmRcdLastUpdated","DTTM_RCD_LAST_UPD"},
                                        {"AddedByUser","ADDED_BY_USER"},
                                        {"UpdatedByUser","UPDATED_BY_USER"},
                                        {"DiminishingTypeCode","DIMNSHNG_TYPE_CODE"},                                       
                                        {"DimPercentNum","DIM_PERCENT_NUM"},
                                        {"DimEvaluationDate","COV_EVALUATION_DATE"},
                                        {"CustomerNum","CUSTOMER_NUM"},
                                        {"PolicyLobCode","POLICY_LOB_CODE"},
                                        {"PolicyXInslineGroupId","POLICY_X_INSLINE_GROUP_ID"},
                                        {"EventId","EVENT_ID"},
                                        {"UnitStateRowId","UNIT_STATE_ROW_ID"},
                                        {"IsParent","IS_PARENT"}, //Deductibile merge
                                        {"RestrictPaymentsFlag", "RESTRICT_PAYMENTS_FLAG"}
                                    };

        public int ClmXPolDedId { get { return GetFieldInt("CLM_X_POL_DED_ID"); } set { SetField("CLM_X_POL_DED_ID", value); } }
        public int PolicyId { get { return GetFieldInt("POLICY_ID"); } set { SetField("POLICY_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        public int UnitRowId { get { return GetFieldInt("POLICY_UNIT_ROW_ID"); } set { SetField("POLICY_UNIT_ROW_ID", value); } }
        public int PolcvgRowId { get { return GetFieldInt("POLCVG_ROW_ID"); } set { SetField("POLCVG_ROW_ID", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DEDUCTIBLE_TYPE")]
        public int DedTypeCode { get { return GetFieldInt("DED_TYPE_CODE"); } set { SetField("DED_TYPE_CODE", value); } }
        public bool ExcludeExpenseFlag { get { return GetFieldBool("EXCLUDE_EXPENSE_FLAG"); } set { SetField("EXCLUDE_EXPENSE_FLAG", value); } }
        public double SirDedAmt { get { return GetFieldDouble("SIR_DED_AMT"); } set { SetField("SIR_DED_AMT", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpdated { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DIMINISHING_TYPE")]
        public int DiminishingTypeCode { get { return GetFieldInt("DIMNSHNG_TYPE_CODE"); } set { SetField("DIMNSHNG_TYPE_CODE", value); } }
        public double DimPercentNum { get { return GetFieldDouble("DIM_PERCENT_NUM"); } set { SetField("DIM_PERCENT_NUM", value); } }
        public string DimEvaluationDate { get { return GetFieldString("COV_EVALUATION_DATE"); } set { SetField("COV_EVALUATION_DATE", value); } }
        public string CustomerNum { get { return GetFieldString("CUSTOMER_NUM"); } set { SetField("CUSTOMER_NUM", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "POLICY_CLAIM_LOB")]
        public int PolicyLobCode { get { return GetFieldInt("POLICY_LOB_CODE"); } set { SetField("POLICY_LOB_CODE", value); } }
        public int PolicyXInslineGroupId { get { return GetFieldInt("POLICY_X_INSLINE_GROUP_ID"); } set { SetField("POLICY_X_INSLINE_GROUP_ID", value); } }
        public int EventId { get { return GetFieldInt("EVENT_ID"); } set { SetField("EVENT_ID", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "STATES")]
        public int UnitStateRowId { get { return GetFieldInt("UNIT_STATE_ROW_ID"); } set { SetField("UNIT_STATE_ROW_ID", value); } }
        public bool IsExcludeExpenseFlagModified { get; set; }
        public bool IsParent { get { return GetFieldBool("IS_PARENT"); } set { SetField("IS_PARENT", value); } }//Deductibile merge
        public bool RestrictPaymentsFlag { get { return GetFieldBool("RESTRICT_PAYMENTS_FLAG"); } set { SetField("RESTRICT_PAYMENTS_FLAG", value); } }
        #endregion


        #region Child Implementation
        private readonly string[,] sChildren = {
                                            {"ClaimXPolDedExclusionList", "ClaimXPolDedExclusionList"},//Deductibile merge
                                          {"ClaimXPolDedHistList", "ClaimXPolDedHistList"}
                                      };
        

        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "ClaimXPolDedHistList":
                    (itemValue as ClaimXPolDedHist).ClmXPolDedId = this.ClmXPolDedId;
                    break;
                case "ClaimXPolDedExclusionList":
                    (itemValue as ClaimXPolDedExclusion).ClmXPolDedId = this.ClmXPolDedId;
                    break;
            }
        }

        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }

        private void UpdateHistory()
        {
            ClaimXPolDedHist objHist = ClaimXPolDedHistList.LastStatusChange();

            if (objHist == null || !objHist.IsNew)
            {
                objHist = this.ClaimXPolDedHistList.AddNew();
            }
            objHist.ClmXPolDedId = this.ClmXPolDedId;
            objHist.DateDedctblChgd = Conversion.ToDbDateTime(Conversion.GetOverRideDate(this.Context.ClientId, this.Context.Configuration, this.Context.ConnectionStrings));
            objHist.DedctblChgdBy = this.UpdatedByUser;
            objHist.DedTypeCode = this.DedTypeCode;
            objHist.IsParent = this.IsParent;//Deductibile merge
            objHist.RestrictPaymentsFlag = this.RestrictPaymentsFlag;
            objHist.SirDedAmt = this.SirDedAmt;
            objHist.DiminishingTypeCode = this.DiminishingTypeCode;           
            objHist.DimPercentNum = this.DimPercentNum;
        }

        internal override void OnChildPostSave(string childName, IDataModel childValue, bool isNew) //Deductibile merge 
        {
            switch (childName)
            {
                case "ClaimXPolDedHistList":
                    if (isNew)
                    {
                        //BSB 09.21.2004 Fix for query looking for "last change id" run against the list during save.
                        //Most child list items do not need their filter set before calling save.
                        (childValue as ClaimXPolDedHistList).SQLFilter = String.Format("{0}={1}", "CLM_X_POL_DED_ID", this.ClmXPolDedId);
                        foreach (ClaimXPolDedHist item in (childValue as ClaimXPolDedHistList))
                            item.ClmXPolDedId = this.ClmXPolDedId;
                        this.UpdateHistory();
                    }
                    (childValue as IPersistence).Save();
                    break;
                //Deductibile merge 
                case "ClaimXPolDedExclusionList":
                    if (isNew)
                        foreach (ClaimXPolDedExclusion item in (childValue as ClaimXPolDedExclusionList))
                            item.ClmXPolDedId = this.ClmXPolDedId;
                    (childValue as IPersistence).Save();
                    break;
                //Deductibile merge 
            }
        }
        //Deductibile merge 
        public ClaimXPolDedExclusionList ClaimXPolDedExclusionList
        {
            get
            {
                ClaimXPolDedExclusionList objList = base.m_Children["ClaimXPolDedExclusionList"] as ClaimXPolDedExclusionList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = String.Format("{0}={1}", "CLM_POL_DED_ID", this.ClmXPolDedId);
                return objList;
            }
        }
        //Deductibile merge 
        public ClaimXPolDedHistList ClaimXPolDedHistList
        {
            get
            {
                ClaimXPolDedHistList objList = base.m_Children["ClaimXPolDedHistList"] as ClaimXPolDedHistList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = String.Format("{0}={1}", "CLM_X_POL_DED_ID", this.ClmXPolDedId);
                return objList;
            }
        }
        #endregion

        public override void Save()
        {
            this.UpdateHistory();

            if (this.FiringScriptFlag == 0)
            {
                this.FiringScriptFlag = 2;
            }

            Context.OnPostTransCommit += new Context.PostTransCommitHandler(UpdateExclusionHistory); //Deductibile merge
            base.Save();
        }
        //Deductibile merge
        private int GetDedHistId
        {
            get
            {
                return this.ClaimXPolDedHistList.Cast<ClaimXPolDedHist>().Max(a => a.ClmXPolDedHistId);
            }
        }
        private void UpdateExclusionHistory()
        {
            foreach (ClaimXPolDedExclusion oClaimXPolDedExclusion in this.ClaimXPolDedExclusionList)
            {
                ClaimXPolDedExclHist objExlHist = Context.Factory.GetDataModelObject("ClaimXPolDedExclHist", true) as ClaimXPolDedExclHist;
                objExlHist.ClmXPolDedHistId = this.GetDedHistId;
                objExlHist.ClmXPolDedExclId = oClaimXPolDedExclusion.ClmXPolDedExclId;
                objExlHist.ClmXPolDedId = this.ClmXPolDedId;
                objExlHist.ClmXPolDedExclId = oClaimXPolDedExclusion.ClmXPolDedExclId;
                objExlHist.ReserveTypeCode = oClaimXPolDedExclusion.ReserveTypeCode;
                objExlHist.Save();
            }

        }
        //Deductibile merge

        internal ClaimXPolDed(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_X_POL_DED";
            this.KeyFieldName = "CLM_X_POL_DED_ID";
            this.m_sFilterClause = "";

            base.InitFields(sFields);

            //Add all object Children into the Children collection from our "sChildren" list.
            base.InitChildren(sChildren);
            base.Initialize();

        }
        /// <summary>
        /// Added by Nitin goel, to update the exclude expense payment flag of other coverages sharing the same group.
        /// </summary>
        protected override void OnPostCommitSave()
        {
            base.OnPostCommitSave();
        }
        
        /// <summary>
        /// 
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
        /// calculates remaining deductible amount. Use this method when Coverage Group Id is present (p_iCovGroupCode>0).
        /// </summary>
        /// <param name="p_dSirDedAmt">Deductible Per Event</param>
        /// <param name="p_iClaimId">Claim Id</param>
        /// <param name="p_iCovGroupCode">Coverage Group Id</param>
        /// <param name="p_bSkipAggregateCalc">send true to skip Aggregate Calculation</param>
        /// <returns>Remaining Amount</returns>
        public double CalculateRemainingAmount(double p_dSirDedAmt, int p_iClaimId, int p_iCovGroupCode, bool p_bSkipAggregateCalc)
        {
            int iTPDedCode = Context.LocalCache.GetCodeId("TP", "DEDUCTIBLE_TYPE");
            int iSirDedCode = Context.LocalCache.GetCodeId("SIR", "DEDUCTIBLE_TYPE");

            Claim objClaim = Context.Factory.GetDataModelObject("Claim", false) as Claim;
            objClaim.MoveTo(p_iClaimId);
            StringBuilder sbSQL = new StringBuilder();
            sbSQL.Append(" SELECT SUM(COLLECTION_TOTAL) AS DED_APPLIED_AMT ");
            sbSQL.Append(" FROM RESERVE_CURRENT RC ");
            sbSQL.Append(" INNER JOIN COVERAGE_X_LOSS CXL ON CXL.CVG_LOSS_ROW_ID=RC.POLCVG_LOSS_ROW_ID ");
            sbSQL.Append(" INNER JOIN CLAIM_X_POL_DED CXD ON CXD.CLAIM_ID = RC.CLAIM_ID AND CXD.POLCVG_ROW_ID =CXL.POLCVG_ROW_ID ");
                sbSQL.Append(" LEFT OUTER JOIN POLICY_X_INSLINE_GROUP PXIG ON PXIG.POLICY_X_INSLINE_GROUP_ID=CXD.POLICY_X_INSLINE_GROUP_ID ");

                sbSQL.Append(string.Format(" WHERE CXD.EVENT_ID={0} ", objClaim.EventId));//Deductibile merge
                string sReserveTypeCodes = CommonFunctions.GetDedReserveValues(Context.DbConn.ConnectionString, this.Context.ClientId, objClaim.LineOfBusCode);
                if (!String.IsNullOrEmpty(sReserveTypeCodes))
                {
                    sbSQL.Append(" AND RC.RESERVE_TYPE_CODE IN (" + sReserveTypeCodes + ")");
                }
            sbSQL.Append(" AND PXIG.COV_GROUP_CODE=").Append(p_iCovGroupCode);
            sbSQL.Append(" AND (CXD.DED_TYPE_CODE=").Append(iTPDedCode);
            sbSQL.Append(" OR CXD.DED_TYPE_CODE=").Append(iSirDedCode).Append(")");
            double dDeductibleApplied = Context.DbConnLookup.ExecuteDouble(sbSQL.ToString());
            double dRemainingAmt = p_dSirDedAmt - dDeductibleApplied;
            dRemainingAmt = Math.Round(dRemainingAmt, 2, MidpointRounding.AwayFromZero); 

            if (p_iCovGroupCode > 0 && !p_bSkipAggregateCalc)
            {
                double dAggregateBalance = GetAgregateBalance(p_iCovGroupCode, objClaim.LineOfBusCode, out p_bSkipAggregateCalc);
                if (dRemainingAmt > dAggregateBalance && !p_bSkipAggregateCalc)
                {
                    dRemainingAmt = dAggregateBalance;
                }
            }

            if (dRemainingAmt < 0)
            {
                dRemainingAmt = 0d;
            }
            if (dRemainingAmt > p_dSirDedAmt)
            {
                dRemainingAmt = p_dSirDedAmt;
            }

            return dRemainingAmt;
        }


        /// <summary>
        /// calculates remaining deductible amount. Use this method when Coverage Group Id is not defined.
        /// </summary>
        /// <param name="p_dSirDedAmt">Reduced Deductible Amount</param>
        /// <param name="p_iClaimId">ClaimId</param>
        /// <param name="p_iPolCvgRowId">PolCvg_Row_Id</param>
        /// <param name="p_iDedTypeCode">Deductible Type Code</param>
        /// <returns>Remaining Amount</returns>
        public double CalculateRemainingAmount(double p_dSirDedAmt, int p_iClaimId, int p_iPolCvgRowId)
        {
            Claim objClaim = Context.Factory.GetDataModelObject("Claim", false) as Claim;
            objClaim.MoveTo(p_iClaimId);
            StringBuilder sbSQL = new StringBuilder();
            sbSQL.Append(" SELECT SUM(FTS.POLICY_CURRENCY_AMOUNT) AS TOTAL_PAID ");
            sbSQL.Append(" FROM FUNDS_TRANS_SPLIT FTS ");
            sbSQL.Append(" INNER JOIN FUNDS F ON FTS.TRANS_ID = F.TRANS_ID AND F.CLAIM_ID=").Append(p_iClaimId);
            sbSQL.Append(" INNER JOIN RESERVE_CURRENT RC ON FTS.RC_ROW_ID = RC.RC_ROW_ID ");
            sbSQL.Append(" INNER JOIN COVERAGE_X_LOSS CXL ON RC.POLCVG_LOSS_ROW_ID = CXL.CVG_LOSS_ROW_ID ");
            sbSQL.Append(" INNER JOIN CLAIM_X_POL_DED CXD ON CXD.POLCVG_ROW_ID = CXL.POLCVG_ROW_ID ");
            sbSQL.Append(" INNER JOIN CODES C ON RC.RESERVE_TYPE_CODE = C.CODE_ID ");
            sbSQL.Append(" INNER JOIN DED_RESERVE_MAPPING MAP ON RC.RESERVE_TYPE_CODE=MAP.DED_RESERVE_TYPE_CODE");
            sbSQL.Append(" WHERE (F.COLLECTION_FLAG IS NOT NULL AND F.COLLECTION_FLAG<>0) AND FTS.TRANS_TYPE_CODE=MAP.DED_TRANS_TYPE_CODE");
            sbSQL.Append(" AND (F.VOID_FLAG IS NULL OR F.VOID_FLAG = 0) AND (F.STOP_PAY_FLAG IS NULL OR F.STOP_PAY_FLAG = 0) AND CXD.CLAIM_ID = ").Append(p_iClaimId);//stop pay void IC changes
            sbSQL.Append(" AND CXD.POLCVG_ROW_ID = ").Append(p_iPolCvgRowId);
            double dSumOfDed = Context.DbConnLookup.ExecuteDouble(sbSQL.ToString());
            double dRemainingAmtOfDed = (p_dSirDedAmt) - dSumOfDed;
            double dRemainingAmount = Math.Round(dRemainingAmtOfDed, 2, MidpointRounding.AwayFromZero);

            if (dRemainingAmount < 0)
            {
                dRemainingAmount = 0d;
            }
            if (dRemainingAmount > p_dSirDedAmt)
            {
                dRemainingAmount = p_dSirDedAmt;
            }
            return dRemainingAmount;
        }

        /// <summary>
        /// calculates remaining deductible amount. Use this method when Coverage Group Id is present (p_iCovGroupCode>0) and Enable Deductible(Per Event) is not checked .  Nikhil
        /// </summary>
        /// <param name="p_dSirDedAmt">Reduced Deductible Amount</param>
        /// <param name="p_iClaimId">ClaimId</param>
        /// <param name="p_iPolCvgRowId">PolCvg_Row_Id</param>
        /// <param name="p_iDedTypeCode">Deductible Type Code</param>
        /// <param name="p_iCovGroupCode">Coverage Group Id</param>
        /// <param name="p_bSkipAggregateCalc">send true to skip Aggregate Calculation</param>
        /// <returns>Remaining Amount</returns>
        public double CalculateRemainingAmount(double p_dSirDedAmt, int p_iClaimId, int p_iPolCvgRowId, int p_iDedTypeCode, int p_iCovGroupCode, bool p_bSkipAggregateCalc)
        {
            double dRemainingAmount = CalculateRemainingAmount(p_dSirDedAmt, p_iClaimId, p_iPolCvgRowId);
            Claim objClaim = Context.Factory.GetDataModelObject("Claim", false) as Claim;
            objClaim.MoveTo(p_iClaimId);
               

            if (p_iCovGroupCode > 0 && !p_bSkipAggregateCalc)
            {
                double dAggregateBalance = GetAgregateBalance(p_iCovGroupCode, objClaim.LineOfBusCode, out p_bSkipAggregateCalc);
                if (dRemainingAmount > dAggregateBalance && !p_bSkipAggregateCalc)
                {
                    dRemainingAmount = dAggregateBalance;
                    dRemainingAmount = Math.Round(dRemainingAmount, 2, MidpointRounding.AwayFromZero);
                }
            }

            if (dRemainingAmount < 0)
            {
                dRemainingAmount = 0d;
            }
            if (dRemainingAmount > p_dSirDedAmt)
            {
                dRemainingAmount = p_dSirDedAmt;
            }

            return dRemainingAmount;
        }
        //NI- PCR changes by Nikhil,added overload method CalculateRemainingAmount to handle condition when Coverage Group Id is present (p_iCovGroupCode>0) and Enable Deductible(Per Event) is not checked  - End

        /// <summary>
        /// Calucates Reduced Deductible Amount
        /// </summary>
        /// <param name="iClaimId">ClaimId</param>
        /// <param name="iDiminishingTypeCode"></param>
        /// <param name="iDedTypeCode"></param>
        /// <param name="dSirDedAmount"></param>
        /// <param name="dDimPercent"></param>
        /// <param name="iClaimXPolDedId"></param>
        /// <returns></returns>
        public double CalculateReducedDeductibleAmount(int iClaimId, int iDiminishingTypeCode, int iDedTypeCode, double dSirDedAmount, double dDimPercent, int iClaimXPolDedId)
        {
            double dReducedAmt;
            if (iDiminishingTypeCode == 0)
            {
                dReducedAmt = dSirDedAmount;
            }
            else if (iDedTypeCode != this.Context.LocalCache.GetCodeId("FP", "DEDUCTIBLE_TYPE"))
            {
                throw new RMAppException(Globalization.GetString("DiminishingDeductible.NonFirstParty.Error", this.Context.ClientId));
            }
            
            else
            {
                dReducedAmt = CalculateReducedDeductibleAmount(dSirDedAmount, dDimPercent);
            }

            return dReducedAmt;
        }

        /// <summary>
        /// Calucates Reduced Deductible Amount
        /// </summary>
        /// <param name="dSirDedAmt"></param>
        /// <param name="dDimPercent"></param>
        /// <returns></returns>
        public double CalculateReducedDeductibleAmount(double dSirDedAmt, double dDimPercent)
        {
            double dReducedAmt = dSirDedAmt * (100d - dDimPercent) / 100d;

            if (dReducedAmt < 0d)
            {
                dReducedAmt = 0d;
            }

            return dReducedAmt;
        }

        /// <summary>
        /// Gets Remaining Aggregate Balance
        /// </summary>
        /// <param name="p_iCovGroupId"></param>
        /// <param name="p_iLobCode"></param>
        /// <returns></returns>
        public double GetAgregateBalance(int p_iCovGroupId, int p_iLobCode, out bool p_bSkipAggCalc)
        {
            double dAppliedAmt = 0d;
            double dAggLimit = Context.DbConnLookup.ExecuteDouble("SELECT AGG_LIMIT_AMT FROM CLAIM_X_POL_DED_AGG_LIMIT WHERE COV_GROUP_CODE=" + p_iCovGroupId);
            int iTPDedCode = Context.LocalCache.GetCodeId("TP", "DEDUCTIBLE_TYPE");
            int iSirDedCode = Context.LocalCache.GetCodeId("SIR", "DEDUCTIBLE_TYPE");
            if (dAggLimit == 0d)
            {
                p_bSkipAggCalc = true;
                return dAggLimit;
            }
            else
            {
                p_bSkipAggCalc = false;
            }

            StringBuilder sbSql = new StringBuilder();
            sbSql.Append(" SELECT SUM(COLLECTION_TOTAL) AS DED_APPLIED_AMT ");
            sbSql.Append(" FROM RESERVE_CURRENT RC ");
            sbSql.Append(" INNER JOIN COVERAGE_X_LOSS CXL ON CXL.CVG_LOSS_ROW_ID=RC.POLCVG_LOSS_ROW_ID ");
            sbSql.Append(" INNER JOIN CLAIM_X_POL_DED CXD ON RC.POLCVG_ROW_ID = CXD.POLCVG_ROW_ID AND RC.CLAIM_ID = CXD.CLAIM_ID ");
            sbSql.Append(" LEFT OUTER JOIN POLICY_X_INSLINE_GROUP PXG ON PXG.POLICY_X_INSLINE_GROUP_ID = CXD.POLICY_X_INSLINE_GROUP_ID ");
            sbSql.Append(" WHERE PXG.COV_GROUP_CODE = ").Append(p_iCovGroupId);
            sbSql.Append(" AND (CXD.DED_TYPE_CODE=").Append(iTPDedCode);
            sbSql.Append(" OR CXD.DED_TYPE_CODE=").Append(iSirDedCode).Append(")");
            string sReserveTypeCodes = CommonFunctions.GetDedReserveValues(Context.DbConn.ConnectionString, this.Context.ClientId, p_iLobCode);
            if (!String.IsNullOrEmpty(sReserveTypeCodes))
            {
                sbSql.Append(" AND RC.RESERVE_TYPE_CODE IN (" + sReserveTypeCodes + ")");
            }
            using (DbReader oDbReader = DbFactory.ExecuteReader(this.Context.DbConnLookup.ConnectionString, sbSql.ToString()))
            {
                if (oDbReader.Read() && oDbReader["DED_APPLIED_AMT"] != DBNull.Value && oDbReader["DED_APPLIED_AMT"] != null)
                {
                    dAppliedAmt = Conversion.CastToType<double>(oDbReader["DED_APPLIED_AMT"].ToString(), out bool bSuccess);
                }
            }

            double dAggBalance = dAggLimit - dAppliedAmt;
            return dAggBalance;
        }

        public static bool CheckCallingStack(string Key)
        {
            try
            {
                StackTrace stackTrace = new StackTrace();
                StackFrame[] frames = stackTrace.GetFrames();
                return frames.Any(x => x.GetMethod().DeclaringType.FullName.Contains(Key));
            }
            catch(Exception)
            {
                return false;
            }
        }
    }
}
