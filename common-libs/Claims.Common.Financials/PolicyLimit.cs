using Riskmaster.Db;
using Riskmaster.ExceptionTypes;
using Riskmaster.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Riskmaster.Common.Financials
{
    public class PolicyLimit
    {
        private string m_sConnStr = string.Empty;
        private int m_iClientId = 0;
        private UserLogin m_objUserLogin = null;
        private bool m_bPolicyLimitExceeded = false;
        //private bool m_bCovOccLimitExceeded = false;
        //private bool m_bPolAggLimitExceeded = false;
        //private bool m_bPolOccLimitExceeded = false;
        public bool PolicyLimitExceeded
        {
            get
            {
                return m_bPolicyLimitExceeded;
            }
            set
            {
                m_bPolicyLimitExceeded = value;
            }
        }
        private bool m_bPerClaimPerPolicyPayLimitExceeded = false;
        public bool PerClaimPerPolicyPayLimitExceeded
        {
            get
            {
                return m_bPerClaimPerPolicyPayLimitExceeded;
            }
            set
            {
                m_bPerClaimPerPolicyPayLimitExceeded = value;
            }
        }

        private bool m_bPerClaimPerCoveragePayLimitExceeded = false;
        public bool PerClaimPerCoveragePayLimitExceeded
        {
            get
            {
                return m_bPerClaimPerCoveragePayLimitExceeded;
            }
            set
            {
                m_bPerClaimPerCoveragePayLimitExceeded = value;
            }
        }
        private bool m_bUseDedTracking = false;
        public bool UseDedTracking
        {
            get
            {
                return m_bUseDedTracking;
            }
            set
            {
                m_bUseDedTracking = value;
            }
        }

        private int m_iPolicyLOB = 0;
        public int PolicyLOB
        {
            get
            {
                return m_iPolicyLOB;
            }
            set
            {
                m_iPolicyLOB = value;
            }
        }

        

        private double m_dblFundsAmount = 0;
        public double FundsAmount
        {
            get
            {
                return m_dblFundsAmount;
            }
            set
            {
                m_dblFundsAmount = value;
            }
        }

        private double m_dblTotalFundsAmount = 0;
        public double TotalFundsAmount
        {
            get
            {
                return m_dblTotalFundsAmount;
            }
            set
            {
                m_dblTotalFundsAmount = value;
            }
        }

        private double m_dblUserLimitAmount = 0;
        public double UserLimitAmount
        {
            get
            {
                return m_dblUserLimitAmount;
            }
            set
            {
                m_dblUserLimitAmount = value;
            }
        }

        //public bool CovOccLimitExceeded
        //{
        //    get
        //    {
        //        return m_bCovOccLimitExceeded;
        //    }
        //    set
        //    {
        //        m_bCovOccLimitExceeded = value;
        //    }
        //}



        //public bool PolAggLimitExceeded
        //{
        //    get
        //    {
        //        return m_bPolAggLimitExceeded;
        //    }
        //    set
        //    {
        //        m_bPolAggLimitExceeded = value;
        //    }
        //}



        //public bool PolOccLimitExceeded
        //{
        //    get
        //    {
        //        return m_bPolOccLimitExceeded;
        //    }
        //    set
        //    {
        //        m_bPolOccLimitExceeded = value;
        //    }
        //}

        public PolicyLimit(int iClientid, string sConnStr)
        {
            m_sConnStr= sConnStr;
            m_iClientId = iClientid;
        }

        public PolicyLimit(int iClientid, string sConnStr, UserLogin objUserlogin)
        {
            m_sConnStr = sConnStr;
            m_iClientId = iClientid;
            m_objUserLogin = objUserlogin;
        }

        public void GetDataForPolicyLimit(int iCovId, ref string sCovIdsFromPolicy, ref  string sCovIdsFromCoverage, ref  string sExternalPolicyKey, ref  string sCovKey, ref string sCovIdsonPolicy)
        {
            int iPolicyId = 0;
            string sSQL = string.Empty;
            string sCovSeqNum = string.Empty;
            string sTransSeqNum = string.Empty;

            try
            {
                GetPolicyDetails(iCovId, out iPolicyId, out sCovKey);
                GetPolicyLobFromPolicyId(iPolicyId);

                sExternalPolicyKey = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnStr, "SELECT EXTERNAL_POLICY_KEY FROM POLICY WHERE POLICY_ID=" + iPolicyId));

                sCovIdsFromPolicy = GetCoverageIdsFromPolicyKey(sExternalPolicyKey);
                sCovIdsFromCoverage = GetCoverageIdsFromCoverageKey(sExternalPolicyKey, sCovKey);
                sCovIdsonPolicy = GetCoverageIdsFromPolicyId(iPolicyId);
            }
            catch (Exception e)
            {
                throw e;
            }


        }
        public string GetCoverageIdsFromPolicyId(int iPolicyId)
        {
            string sCovids = string.Empty;

            string sSQL = string.Empty;

            try
            {
                sSQL = "SELECT POLICY_X_CVG_TYPE.POLCVG_ROW_ID FROM POLICY_X_UNIT, POLICY_X_CVG_TYPE WHERE POLICY_X_UNIT.POLICY_ID=" + iPolicyId + " AND  POLICY_X_UNIT.POLICY_UNIT_ROW_ID= POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID";

                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    while (objRdr.Read())
                    {
                        if (string.IsNullOrEmpty(sCovids))
                        {
                            sCovids = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                        }
                        else
                        {
                            sCovids = sCovids + "," + Conversion.ConvertObjToStr(objRdr.GetValue(0));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetCoverageIdfromPolicy", m_iClientId), e);
            }
            return sCovids;
        }
        public string GetCoverageIdsFromPolicyKey(string sPolicyKey)
        {
            string sCovids = string.Empty;

            string sSQL = string.Empty;

            try
            {
                sSQL = "SELECT POLICY_X_CVG_TYPE.POLCVG_ROW_ID FROM POLICY,POLICY_X_UNIT, POLICY_X_CVG_TYPE WHERE POLICY.EXTERNAL_POLICY_KEY='" + sPolicyKey + "' AND POLICY.POLICY_ID=POLICY_X_UNIT.POLICY_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID= POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID";

                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    while (objRdr.Read())
                    {
                        if (string.IsNullOrEmpty(sCovids))
                        {
                            sCovids = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                        }
                        else
                        {
                            sCovids = sCovids + "," + Conversion.ConvertObjToStr(objRdr.GetValue(0));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetCoverageIdfromPolicy", m_iClientId), e);
            }
            return sCovids;
        }


        public string GetCoverageIdsFromCoverageKey(string sPolicyKey, string sCoverageKey, int policyid = 0)
        {
            string sCovids = string.Empty;

            string sSQL = string.Empty;

            try
            {
                sSQL = "SELECT POLICY_X_CVG_TYPE.POLCVG_ROW_ID FROM POLICY,POLICY_X_UNIT, POLICY_X_CVG_TYPE WHERE POLICY.EXTERNAL_POLICY_KEY='" + sPolicyKey + "' AND  POLICY.POLICY_ID=POLICY_X_UNIT.POLICY_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID= POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID AND POLICY_X_CVG_TYPE.COVERAGE_KEY='" + sCoverageKey + "'";

                if (policyid > 0)
                {
                    sSQL = sSQL + " AND POLICY.POLICY_ID=" + policyid;
                }
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    while (objRdr.Read())
                    {
                        if (string.IsNullOrEmpty(sCovids))
                        {
                            sCovids = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                        }
                        else
                        {
                            sCovids = sCovids + "," + Conversion.ConvertObjToStr(objRdr.GetValue(0));
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetCoverageIdsFromCoverageKey", m_iClientId));
            }
            return sCovids;
        }
        public double GetCollectiononDeductibleReserve(string sCovIds, bool UseDedLimitTracking, int iLOB,int claimid=0)
        {
            string sSQL = string.Empty;
            string sDedResvTypeCode = string.Empty;
            StringBuilder sbSql = null;

            try
            {
                if (UseDedLimitTracking)
                {


                    //sSQL = "SELECT DISTINCT DED_REC_RESERVE_TYPE FROM SYS_PARMS_LOB  WHERE LINE_OF_BUS_CODE=" + iLOB;
                    sSQL = "SELECT DISTINCT DED_RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING  WHERE LOB_CODE = " + iLOB;
                    using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                    {
                        while (objRdr.Read())
                        {
                            if (string.IsNullOrEmpty(sDedResvTypeCode))
                            {
                                sDedResvTypeCode = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                            }
                            else
                            {
                                sDedResvTypeCode = sDedResvTypeCode + "," + Conversion.ConvertObjToStr(objRdr.GetValue(0));
                            }

                        }
                    }

                    //sSQL = "SELECT SUM(POLICY_CURR_COLLECTION_TOTAL) FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID AND RESERVE_TYPE_CODE IN (" + sDedResvTypeCode + ")";
                    //if (claimid > 0)
                    //{
                    //    sSQL = sSQL + " AND CLAIM_ID=" + claimid;
                    //}

                    sbSql = new StringBuilder();
                    sbSql.Append("SELECT SUM(F.POLICY_CURRENCY_AMOUNT) FROM FUNDS F ")
                    .Append("INNER JOIN FUNDS_TRANS_SPLIT FTS ON F.TRANS_ID = FTS.TRANS_ID ")
                    //.Append("WHERE F.DEDUCTIBLE_CATEGORY = 0 AND F.COLLECTION_FLAG = -1 AND F.VOID_FLAG = 0 ")
                    .Append("WHERE F.DEDUCTIBLE_CATEGORY = 0 AND F.COLLECTION_FLAG = -1 AND F.VOID_FLAG = 0 AND (F.STOP_PAY_FLAG = 0 OR F.STOP_PAY_FLAG IS NULL) ")//stop pay void IC changes
                    .Append("AND FTS.RC_ROW_ID IN (SELECT RC_ROW_ID FROM RESERVE_CURRENT, COVERAGE_X_LOSS ")
                    .AppendFormat("WHERE COVERAGE_X_LOSS.POLCVG_ROW_ID IN ({0}) ", sCovIds)
                    .Append("AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ")
                    .AppendFormat("AND RESERVE_TYPE_CODE IN ({0}) ", sDedResvTypeCode);
                    if (claimid > 0)
                        sbSql.AppendFormat("AND CLAIM_ID = {0} ", claimid);
                    sbSql.AppendFormat(")");

                    return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);
                }

                else
                {
                    return 0;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public double GetPaidAmountonCoverage(string sCovIds, string sRsvTypeCode, int iClaimId = 0)
        {
            string sSQL = string.Empty;
            double dblPaidAmount = 0;
            try
            {
                if (!string.IsNullOrEmpty(sRsvTypeCode))
                {
                    sSQL = "SELECT SUM(POLICY_CURR_PAID_TOTAL)  FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE RESERVE_TYPE_CODE IN (" + sRsvTypeCode + ") AND    COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID";

                    if (iClaimId > 0)
                    {
                        sSQL = sSQL + " AND CLAIM_ID=" + iClaimId;
                    }

                    dblPaidAmount = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
                }

            }
            catch (Exception e)
            {
                throw e;
            }

            return dblPaidAmount;

        }

        public double GetBaseCurrencyPaidAmountOnCoverages(string sCovIds, int iClaimId = 0)
        {
            try
            {
                StringBuilder sbSQL = new StringBuilder();
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>();

                sbSQL.AppendFormat("SELECT SUM(PAID_TOTAL) FROM RESERVE_CURRENT RC JOIN COVERAGE_X_LOSS CXL ON CXL.CVG_LOSS_ROW_ID = RC.POLCVG_LOSS_ROW_ID WHERE CXL.POLCVG_ROW_ID IN ({0}) ", sCovIds);

                if (iClaimId > 0)
                {
                    sqlParameters.Add("ClaimId", iClaimId);
                    sbSQL.Append("AND CLAIM_ID = ~ClaimId~");
                }

                return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSQL.ToString(), sqlParameters), m_iClientId);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public double GetCollectionAmountonCoverage(string sCovIds, string sRsvTypeCode, int iClaimId = 0)
        {
            string sSQL = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(sRsvTypeCode))
                {
                    sSQL = "SELECT SUM(POLICY_CURR_COLLECTION_TOTAL) FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE RESERVE_TYPE_CODE IN (" + sRsvTypeCode + ") AND   COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID";
                    if (iClaimId > 0)
                    {
                        sSQL = sSQL + " AND CLAIM_ID=" + iClaimId;
                    }
                    return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
                }
                return 0;
            }
            catch (Exception e)
            {
                throw e;
            }


        }
        public double GetTolalReserve(string sCovIds, string sRsvTypeCode, int iClaimId)
        {
            string sSQL = string.Empty;
            try
            {
                LocalCache objCache = new LocalCache(m_sConnStr, m_iClientId);

                if (!string.IsNullOrEmpty(sRsvTypeCode))
                {
                    sSQL = "SELECT SUM(POLICY_CURRENCY_BALANCE_AMOUNT) FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE RESERVE_TYPE_CODE IN (" + sRsvTypeCode + ") AND  COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID AND RESERVE_TYPE_CODE NOT IN (" + objCache.GetChildCodeIds(objCache.GetTableId("RESERVE_TYPE"), objCache.GetCodeId("R", "MASTER_RESERVE")) + ")";

                    if (iClaimId > 0)
                    {
                        sSQL = sSQL + " AND CLAIM_ID=" + iClaimId;

                    }

                    return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
                }
                return 0;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public void GetPolicyCoverageLimits(string sPolicyKey, string sCoverageKey, string sCovIdsFromPolicyKey, string sCovIdsfromCoverageKey, int iCurrentCoverageId, string sCovIdsonPolicy, string sMappedPolicyLimitTypes)
        {

            //double dblOccurenceLimit = 0;
            //double dblAggregateLimit = 0;

            double dblAggregateAmountonPolicy = 0;
            double dblAggregateAmountonCoverage = 0;
            double dblDedCollAggOnPol = 0;
            double dblDedCollAggOnCvg = 0;
            double dblDedCollOccOnPol = 0;
            double dblDedCollOccOnCvg = 0;
            double dblOccurenceAmountonPolicy = 0;
            double dblOccurenceAmountonCoverage = 0;
            LocalCache objCache = null;
            string sRsvTypeCode = string.Empty;
            string sFPCvgIdsFromPolicyKey = string.Empty;
            string sFPCvgIdsFromCoverageKey = string.Empty;
            string sFPCvgIdsOnPolicy = string.Empty;
            int iFPTypeCode = default(int);
            int iDedTypeCode= default(int);

            try
            {
                objCache = new LocalCache(m_sConnStr, m_iClientId);
                iFPTypeCode = objCache.GetCodeId("FP", "DEDUCTIBLE_TYPE");

                foreach (string sCvgIdTemp in sCovIdsFromPolicyKey.Trim(',').Split(','))
                {
                    if (!string.IsNullOrEmpty(sCvgIdTemp))
                    iDedTypeCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT DED_TYPE_CODE FROM CLAIM_X_POL_DED WHERE POLCVG_ROW_ID = " + sCvgIdTemp), m_iClientId);

                    if (iDedTypeCode == iFPTypeCode)
                    {
                        if (string.IsNullOrEmpty(sFPCvgIdsFromPolicyKey))
                            sFPCvgIdsFromPolicyKey = sCvgIdTemp;
                        else
                            sFPCvgIdsFromPolicyKey = sFPCvgIdsFromPolicyKey + "," + sCvgIdTemp;
                    }
                }

                foreach (string sCvgIdTemp in sCovIdsfromCoverageKey.Trim(',').Split(','))
                {
                    if (!string.IsNullOrEmpty(sCvgIdTemp))
                    iDedTypeCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT DED_TYPE_CODE FROM CLAIM_X_POL_DED WHERE POLCVG_ROW_ID = " + sCvgIdTemp), m_iClientId);

                    if (iDedTypeCode == iFPTypeCode)
                    {
                        if (string.IsNullOrEmpty(sFPCvgIdsFromCoverageKey))
                            sFPCvgIdsFromCoverageKey = sCvgIdTemp;
                        else
                            sFPCvgIdsFromCoverageKey = sFPCvgIdsFromCoverageKey + "," + sCvgIdTemp;
                    }
                }

                foreach (string sCvgIdTemp in sCovIdsonPolicy.Trim(',').Split(','))
                {
                    if (!string.IsNullOrEmpty(sCvgIdTemp))
                    iDedTypeCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT DED_TYPE_CODE FROM CLAIM_X_POL_DED WHERE POLCVG_ROW_ID = " + sCvgIdTemp), m_iClientId);

                    if (iDedTypeCode == iFPTypeCode)
                    {
                        if (string.IsNullOrEmpty(sFPCvgIdsOnPolicy))
                            sFPCvgIdsOnPolicy = sCvgIdTemp;
                        else
                            sFPCvgIdsOnPolicy = sFPCvgIdsOnPolicy + "," + sCvgIdTemp;
                    }
                }

                if (!string.IsNullOrEmpty(sFPCvgIdsFromPolicyKey))
                    dblDedCollAggOnPol = GetCollectiononDeductibleReserve(sFPCvgIdsFromPolicyKey, UseDedTracking, PolicyLOB);
                if (!string.IsNullOrEmpty(sFPCvgIdsFromCoverageKey))
                    dblDedCollAggOnCvg = GetCollectiononDeductibleReserve(sFPCvgIdsFromCoverageKey, UseDedTracking, PolicyLOB);
                if (!string.IsNullOrEmpty(sFPCvgIdsOnPolicy))
                    dblDedCollOccOnPol = GetCollectiononDeductibleReserve(sFPCvgIdsOnPolicy, UseDedTracking, PolicyLOB);
                if (iCurrentCoverageId != default(int))
                {
                    iDedTypeCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT DED_TYPE_CODE FROM CLAIM_X_POL_DED WHERE POLCVG_ROW_ID = " + iCurrentCoverageId), m_iClientId);

                    if (iDedTypeCode == iFPTypeCode)
                        dblDedCollOccOnCvg = GetCollectiononDeductibleReserve(iCurrentCoverageId.ToString(), UseDedTracking, PolicyLOB);
                }

                string sSQL = "SELECT * FROM POL_COV_LIMIT WHERE LIMIT_TYPE_CODE IN (" + sMappedPolicyLimitTypes + ") AND  POLICY_KEY = '" + sPolicyKey + "' AND (COVERAGE_KEY IN ('','" + sCoverageKey + "') OR COVERAGE_KEY IS NULL )";

                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    while (objRdr.Read())
                    {

                        using (DbReader objrdr1 = DbFactory.GetDbReader(m_sConnStr, "SELECT CODE1 FROM CODE_X_CODE WHERE DELETED_FLAG=0 AND CODE2=" + Conversion.ConvertObjToInt(objRdr.GetValue("LIMIT_TYPE_CODE"), m_iClientId) + " AND REL_TYPE_CODE=" + objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE")))
                        {
                            while (objrdr1.Read())
                            {
                                if (string.IsNullOrEmpty(sRsvTypeCode))
                                {
                                    sRsvTypeCode = Conversion.ConvertObjToStr(objrdr1.GetValue(0));
                                }
                                else
                                {
                                    sRsvTypeCode = sRsvTypeCode + "," + Conversion.ConvertObjToStr(objrdr1.GetValue(0));
                                }
                            }
                        }

                        dblAggregateAmountonPolicy = GetPaidAmountonCoverage(sCovIdsFromPolicyKey, sRsvTypeCode) - dblDedCollAggOnPol + FundsAmount;
                        dblAggregateAmountonCoverage = GetPaidAmountonCoverage(sCovIdsfromCoverageKey, sRsvTypeCode) - dblDedCollAggOnCvg + FundsAmount;

                        dblOccurenceAmountonPolicy = GetPaidAmountonCoverage(sCovIdsonPolicy, sRsvTypeCode) - dblDedCollOccOnPol + FundsAmount;
                        dblOccurenceAmountonCoverage = GetPaidAmountonCoverage(iCurrentCoverageId.ToString(), sRsvTypeCode) - dblDedCollOccOnCvg + FundsAmount;

                        switch (objCache.GetRelatedShortCode(Conversion.ConvertObjToInt(objRdr.GetValue("LIMIT_TYPE_CODE"), m_iClientId)))
                        {
                            case "OCC":

                                //if (bPolAggLimitMapped)
                                //{
                                if (string.IsNullOrEmpty(Conversion.ConvertObjToStr(objRdr.GetValue("COVERAGE_KEY"))))
                                {
                                    if (Conversion.ConvertObjToDouble(objRdr.GetValue("LIMIT_AMOUNT"), m_iClientId) < (dblOccurenceAmountonPolicy))
                                    {

                                        PolicyLimitExceeded = true;
                                        return;

                                    }
                                }
                                else
                                {
                                    if (Conversion.ConvertObjToDouble(objRdr.GetValue("LIMIT_AMOUNT"), m_iClientId) < (dblOccurenceAmountonCoverage))
                                    {

                                        PolicyLimitExceeded = true;
                                        return;

                                    }
                                }
                                //}

                                break;
                            case "AGG":
                                //if (bPolOccLimitMapped)
                                //{
                                if (string.IsNullOrEmpty(Conversion.ConvertObjToStr(objRdr.GetValue("COVERAGE_KEY"))))
                                {
                                    if (Conversion.ConvertObjToDouble(objRdr.GetValue("LIMIT_AMOUNT"), m_iClientId) < (dblAggregateAmountonPolicy))
                                    {

                                        PolicyLimitExceeded = true;
                                        return;

                                    }
                                }
                                else
                                {
                                    if (Conversion.ConvertObjToDouble(objRdr.GetValue("LIMIT_AMOUNT"), m_iClientId) < (dblAggregateAmountonCoverage))
                                    {

                                        PolicyLimitExceeded = true;
                                        return;

                                    }
                                }


                                //}
                                break;

                        }
                    }
                }

            }
            catch (RMAppException rmexp)
            {
                throw rmexp;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetPolicyCoverageLimits", m_iClientId), e);
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                }
            }


        }

        private void CheckPerClaimPerPolicyPayLimit(int iLineOfBusiness, string sCovIdsonPolicy, int iClaimId = 0)
        {
            bool amountInUserLimit = default(bool);

            try
            {
                StringBuilder sbSQL = new StringBuilder();
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>();

                TotalFundsAmount = GetBaseCurrencyPaidAmountOnCoverages(sCovIdsonPolicy, iClaimId) + FundsAmount;

                sqlParameters.Add("GroupId", m_objUserLogin.GroupId);
                sqlParameters.Add("UserId", m_objUserLogin.objUser.UserId);
                sqlParameters.Add("PolicyLOB", this.PolicyLOB);
                sqlParameters.Add("LineOfBusiness", iLineOfBusiness);

                sbSQL.Append("SELECT MAX_AMOUNT FROM PER_CLAIM_PER_POL_PAY_LIMITS WHERE (GROUP_ID = ~GroupId~ OR USER_ID = ~UserId~) AND (POL_LOB IN (0,~PolicyLOB~)) AND LINE_OF_BUS_CODE = ~LineOfBusiness~ ORDER BY USER_ID DESC");
                using (DbReader objReader = DbFactory.ExecuteReader(m_sConnStr, sbSQL.ToString(), sqlParameters))
                {
                    if (objReader != null && objReader.Read())
                    {
                        UserLimitAmount = objReader.GetDouble("MAX_AMOUNT");
                        if (UserLimitAmount < TotalFundsAmount)
                            PerClaimPerPolicyPayLimitExceeded = true;
                        else
                            amountInUserLimit = true;
                    }
                }

                if (!PerClaimPerPolicyPayLimitExceeded && !amountInUserLimit)
                {
                    sbSQL.Clear();
                    sqlParameters.Clear();

                    sqlParameters.Add("LineOfBusiness", iLineOfBusiness);

                    sbSQL.Append("SELECT POL_LMT_USR_FLAG FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE = ~LineOfBusiness~");
                    bool RestrictUnSpecifiedUserForPerClmPerPolPayLimit = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(m_sConnStr, sbSQL.ToString(), sqlParameters), m_iClientId);

                    if (RestrictUnSpecifiedUserForPerClmPerPolPayLimit)
                    {
                        UserLimitAmount = default(double);

                        if (UserLimitAmount < TotalFundsAmount)
                        {
                            PerClaimPerPolicyPayLimitExceeded = true;
                        }
                    }
                }

                if (PerClaimPerPolicyPayLimitExceeded)
                {
                    sbSQL.Clear();
                    sqlParameters.Clear();

                    sqlParameters.Add("UserId", m_objUserLogin.objUser.UserId);
                    sqlParameters.Add("TotalFundsAmount", TotalFundsAmount);
                    sqlParameters.Add("LineOfBusiness", iLineOfBusiness);

                    sbSQL.Append("SELECT USER_ID FROM LOB_SUP_APPROVAL WHERE USER_ID = ~UserId~ AND ((POLICY_MAX > ~TotalFundsAmount~ AND LOB_CODE = ~LineOfBusiness~) OR LOB_CODE = -1)");

                    using (DbReader objReader = DbFactory.ExecuteReader(m_sConnStr, sbSQL.ToString(), sqlParameters))
                    {
                        if (objReader != null && objReader.Read())
                        {
                            PerClaimPerPolicyPayLimitExceeded = false;
                        }
                    }
                }
            }
            catch (RMAppException rmexp)
            {
                throw rmexp;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetPolicyCoverageLimits", m_iClientId), e);
            }
        }

        public void CheckPerClaimPerCoveragePayLimit(int iLineOfBusiness, int iCovIdonPolicy, int iClaimId = 0)
        {
            bool amountInUserLimit = default(bool);

            try
            {
                StringBuilder sbSQL = new StringBuilder();
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>();

                TotalFundsAmount = GetBaseCurrencyPaidAmountOnCoverages(iCovIdonPolicy.ToString(), iClaimId) + FundsAmount;

                sqlParameters.Add("GroupId", m_objUserLogin.GroupId);
                sqlParameters.Add("UserId", m_objUserLogin.objUser.UserId);
                sqlParameters.Add("LineOfBusiness", iLineOfBusiness);
                sqlParameters.Add("CoverageType", iCovIdonPolicy);

                sbSQL.Append("SELECT MAX_AMOUNT FROM PER_CLAIM_PER_COV_PAY_LIMITS, POLICY_X_CVG_TYPE WHERE (GROUP_ID = ~GroupId~ OR USER_ID = ~UserId~) AND (COVERAGE_TYPE IN (0, POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE)) AND LINE_OF_BUS_CODE = ~LineOfBusiness~ ")
                    .Append("AND POLICY_X_CVG_TYPE.POLCVG_ROW_ID = ~CoverageType~ ");

                using (DbReader objReader = DbFactory.ExecuteReader(m_sConnStr, sbSQL.ToString(), sqlParameters))
                {
                    if (objReader != null && objReader.Read())
                    {
                        UserLimitAmount = objReader.GetDouble("MAX_AMOUNT");
                        
                        if (UserLimitAmount < TotalFundsAmount)
                            PerClaimPerCoveragePayLimitExceeded = true;
                        else
                            amountInUserLimit = true;
                    }
                }

                if (!PerClaimPerCoveragePayLimitExceeded && !amountInUserLimit)
                {
                    sbSQL.Clear();
                    sqlParameters.Clear();

                    sqlParameters.Add("LineOfBusiness", iLineOfBusiness);

                    sbSQL.Append("SELECT POL_COV_LMT_USR_FLAG FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE = ~LineOfBusiness~");
                    bool RestrictUnSpecifiedUserForPerClmPerCovPayLimit = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(m_sConnStr, sbSQL.ToString(), sqlParameters), m_iClientId);

                    if (RestrictUnSpecifiedUserForPerClmPerCovPayLimit)
                    {
                        UserLimitAmount = default(double);

                        if (UserLimitAmount < TotalFundsAmount)
                        {
                            PerClaimPerCoveragePayLimitExceeded = true;
                        }
                    }
                }

                if (PerClaimPerCoveragePayLimitExceeded)
                {
                    sbSQL.Clear();
                    sqlParameters.Clear();

                    sqlParameters.Add("UserId", m_objUserLogin.objUser.UserId);
                    sqlParameters.Add("TotalFundsAmount", TotalFundsAmount);
                    sqlParameters.Add("LineOfBusiness", iLineOfBusiness);

                    sbSQL.Append("SELECT USER_ID FROM LOB_SUP_APPROVAL WHERE USER_ID = ~UserId~ AND ((COVERAGE_MAX > ~TotalFundsAmount~ AND LOB_CODE = ~LineOfBusiness~) OR LOB_CODE = -1)");

                    using (DbReader objReader = DbFactory.ExecuteReader(m_sConnStr, sbSQL.ToString(), sqlParameters))
                    {
                        if (objReader != null && objReader.Read())
                        {
                            PerClaimPerCoveragePayLimitExceeded = false;
                        }
                    }
                }
            }
            catch (RMAppException rmexp)
            {
                throw rmexp;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetPolicyCoverageLimits", m_iClientId), e);
            }
        }

        public double GetCollectiononDeductibleReserve(string sCovIds)
        {
            //string sSQL = string.Empty;
            //string sDedResvTypeCode = string.Empty;
            StringBuilder sbSQL = null;

            try
            {
                //sSQL = "SELECT DISTINCT DED_REC_RESERVE_TYPE FROM SYS_PARMS_LOB  WHERE LINE_OF_BUS_CODE=" + PolicyLOB;
                //using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                //{
                //    while (objRdr.Read())
                //    {
                //        if (string.IsNullOrEmpty(sDedResvTypeCode))
                //        {
                //            sDedResvTypeCode = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                //        }
                //        else
                //        {
                //            sDedResvTypeCode = sDedResvTypeCode + "," + Conversion.ConvertObjToStr(objRdr.GetValue(0));
                //        }

                //    }
                //}

                //sSQL = "SELECT SUM(POLICY_CURR_COLLECTION_TOTAL) FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID AND RESERVE_TYPE_CODE IN (" + sDedResvTypeCode + ")";

                //Deduct only SIR deductible/collections while calculating coverage/policy limits.
                sbSQL = new StringBuilder();
                sbSQL.Append("SELECT SUM(CXD.SIR_DED_AMT) ");
                sbSQL.Append("FROM RESERVE_CURRENT RC INNER JOIN COVERAGE_X_LOSS CL ON CL.CVG_LOSS_ROW_ID= RC.POLCVG_LOSS_ROW_ID ");
                sbSQL.Append("INNER JOIN CLAIM_X_POL_DED CXD ON CXD.POLCVG_ROW_ID = CL.POLCVG_ROW_ID ");
                sbSQL.Append("INNER JOIN DED_RESERVE_MAPPING MAP ON RC.RESERVE_TYPE_CODE=MAP.DED_RESERVE_TYPE_CODE ");
                sbSQL.Append("INNER JOIN CODES C ON CXD.DED_TYPE_CODE = C.CODE_ID ");
                sbSQL.Append("WHERE CL.POLCVG_ROW_ID IN (" + sCovIds + ") AND C.SHORT_CODE IN ('SIR') AND MAP.LOB_CODE = " + PolicyLOB);


                return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSQL.ToString()), m_iClientId);
            }
            catch (Exception)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetCollectiononDeductibleReserve", m_iClientId));
            }

        }
        public double GetPaidAmountonCoverage(string sCovIds)
        {
            string sSQL = string.Empty;
            try
            {
                sSQL = "SELECT SUM(POLICY_CURR_PAID_TOTAL) FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID";



                return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetPaidAmountonCoverage", m_iClientId), e);
            }

        }

        //private double GetPaidAmountonAllClaims(string sCovIds)
        //{
        //    return GetPaidAmountonCoverage(sCovIds);
        //}
        //private double GetPaidAmountonCurrentClaim(string sCovIds)
        //{
        //    return GetPaidAmountonCoverage(sCovIds);
        //}

        //This function is deprecated. 
        public void GetPolicyLob(int iPolicyId)
        {
            int iPolicyLOB = 0;
            StringBuilder sbSQL = null;
            Dictionary<string, object> sqlParameters = null;

            try
            {
                sbSQL = new StringBuilder();
                sqlParameters = new Dictionary<string, object>();

                sqlParameters.Add("PolicyId", iPolicyId);
                sbSQL.Append("SELECT POLICY_LOB_CODE FROM POLICY WHERE POLICY_ID = ~PolicyId~");

                iPolicyLOB = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sbSQL.ToString(),sqlParameters), m_iClientId);
                
                sbSQL.Clear();
                sqlParameters.Clear();

                sqlParameters.Add("PolicyLOB", iPolicyLOB);
                sbSQL.Append("SELECT LINE_OF_BUS_CODE FROM CODES WHERE CODE_ID = ~PolicyLOB~");

                this.PolicyLOB = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sbSQL.ToString(),sqlParameters), m_iClientId);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public void GetPolicyLobFromPolicyId(int iPolicyId)
        {
            try
            {
                StringBuilder sbSQL = new StringBuilder();
                Dictionary<string, object>  sqlParameters = new Dictionary<string, object>();

                sqlParameters.Add("PolicyId", iPolicyId);
                sbSQL.Append("SELECT POLICY_LOB_CODE FROM POLICY WHERE POLICY_ID = ~PolicyId~");

                this.PolicyLOB = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sbSQL.ToString(), sqlParameters), m_iClientId);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public void CheckPolicyLimits(int iCoverageId, int iReserveTypeCode)
        {
            string sCovIdsFromPolicyKey = string.Empty;
            string sCovIdsfromCoverageKey = string.Empty;
            string sExternalPolicyKey = string.Empty;
            string sCoverageKey = string.Empty;
            //bool bCovOccLimitMapped = false;
            //bool bCovAggLimitMapped = false;
            //bool bPolOccLimitMapped = false;
            //bool bPolAggLimitMapped = false;
            string sMappedLimitTypes = string.Empty;
            LocalCache objCache = null;
            string sCovIdsonPolicy = string.Empty;
            try
            {
                objCache = new LocalCache(m_sConnStr, m_iClientId);

                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT CODE2 FROM CODE_X_CODE WHERE DELETED_FLAG=0 AND CODE1=" + iReserveTypeCode + " AND REL_TYPE_CODE=" + objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE")))
                {
                    while (objRdr.Read())
                    {

                        if (string.IsNullOrEmpty(sMappedLimitTypes))
                        {
                            sMappedLimitTypes = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                        }
                        else
                        {
                            sMappedLimitTypes = sMappedLimitTypes + "," + Conversion.ConvertObjToStr(objRdr.GetValue(0));
                        }

                    }
                }

                if (!string.IsNullOrEmpty(sMappedLimitTypes))
                {
                    GetDataForPolicyLimit(iCoverageId, ref sCovIdsFromPolicyKey, ref sCovIdsfromCoverageKey, ref sExternalPolicyKey, ref sCoverageKey,ref sCovIdsonPolicy);


                    GetPolicyCoverageLimits(sExternalPolicyKey, sCoverageKey, sCovIdsFromPolicyKey, sCovIdsfromCoverageKey, iCoverageId,sCovIdsonPolicy,sMappedLimitTypes);

                }
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                }
            }
        }

        public void CheckPerClaimPerPolicyPayLimit(int iCoverageId, int iLineOfBusiness, int iClaimId = 0)
        {
            string sCovIdsFromPolicyKey = string.Empty;
            string sCovIdsfromCoverageKey = string.Empty;
            string sExternalPolicyKey = string.Empty;
            string sCoverageKey = string.Empty;
            string sCovIdsonPolicy = string.Empty;
            
            try
            {
                GetDataForPolicyLimit(iCoverageId, ref sCovIdsFromPolicyKey, ref sCovIdsfromCoverageKey, ref sExternalPolicyKey, ref sCoverageKey, ref sCovIdsonPolicy);
                CheckPerClaimPerPolicyPayLimit(iLineOfBusiness, sCovIdsonPolicy, iClaimId);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public int GetPolicyDetails(int iCoverageId,  out int iPolicyID, out string sCoverageKey)       //Ankit Start : Worked on MITS - 34297
        {
            int iResult = 0;
            DbReader objReader = null;
            string sSql = string.Empty;
            iPolicyID = 0;
            sCoverageKey = string.Empty;        //Ankit Start : Worked on MITS - 34297

            try
            {
                //rupal:start, policy system interface
                //sSql = string.Format("SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID,COVERAGE_TYPE_CODE , POLICY_X_UNIT.POLICY_ID FROM POLICY_X_CVG_TYPE , POLICY_X_UNIT WHERE POLCVG_ROW_ID = {0} AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID = POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID", iCoverageId);
                sSql = string.Format("SELECT  POLICY_X_UNIT.POLICY_ID, POLICY_X_CVG_TYPE.COVERAGE_KEY FROM POLICY_X_CVG_TYPE , POLICY_X_UNIT WHERE POLCVG_ROW_ID = {0} AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID = POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID", iCoverageId);
                //rupal:end

                if (iCoverageId != 0)
                {
                    objReader = DbFactory.GetDbReader(m_sConnStr, sSql);
                    if (objReader.Read())
                    {

                        iPolicyID = objReader.GetInt32(0);

                        sCoverageKey = Conversion.ConvertObjToStr(objReader.GetValue(1));       //Ankit Start : Worked on MITS - 34297
                    }
                    objReader.Close();
                }
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetPolicyDetails", m_iClientId), p_objException);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Dispose();
                    objReader = null;
                }
                
            }
            return iResult;
        }


        
    }
}
