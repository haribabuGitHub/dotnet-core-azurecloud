using Claims.Cache;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Common.Financials
{
    public class PolicyLimit
    {
        private readonly string m_sConnStr;
        private readonly int m_iClientId = 0;
        public bool PolicyLimitExceeded { get; set; }
        public bool UseDedTracking { get; set; }
        public int PolicyLOB { get; set; }
        public double FundsAmount { get; set; } = 0;
        public PolicyLimit(int iClientid, string sConnStr)
        {
            m_sConnStr = sConnStr;
            m_iClientId = iClientid;
        }

        public void GetDataForPolicyLimit(int iCovId, ref string sCovIdsFromPolicy, ref string sCovIdsFromCoverage, ref string sExternalPolicyKey, ref string sCovKey, ref string sCovIdsonPolicy)
        {
            GetPolicyDetails(iCovId, out int iPolicyId, out sCovKey);
            GetPolicyLob(iPolicyId);
            sExternalPolicyKey = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnStr, "SELECT EXTERNAL_POLICY_KEY FROM POLICY WHERE POLICY_ID=" + iPolicyId));
            sCovIdsFromPolicy = GetCoverageIdsFromPolicyKey(sExternalPolicyKey);
            sCovIdsFromCoverage = GetCoverageIdsFromCoverageKey(sExternalPolicyKey, sCovKey);
            sCovIdsonPolicy = GetCoverageIdsFromPolicyId(iPolicyId);
        }

        public string GetCoverageIdsFromPolicyId(int iPolicyId)
        {
            IList<string> coverageIds = new List<string>();
            string sCovids;
            try
            {
                string sSQL = $"SELECT POLICY_X_CVG_TYPE.POLCVG_ROW_ID FROM POLICY_X_UNIT JOIN POLICY_X_CVG_TYPE ON POLICY_X_UNIT.POLICY_UNIT_ROW_ID= POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID WHERE POLICY_X_UNIT.POLICY_ID = {iPolicyId }";

                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    while (objRdr.Read())
                    {
                        coverageIds.Add(Conversion.ConvertObjToStr(objRdr.GetValue("POLCVG_ROW_ID")));
                    }
                }

                sCovids = string.Join(",", coverageIds);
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
            try
            {
                string sSQL = "SELECT POLICY_X_CVG_TYPE.POLCVG_ROW_ID FROM POLICY,POLICY_X_UNIT, POLICY_X_CVG_TYPE WHERE POLICY.EXTERNAL_POLICY_KEY='" + sPolicyKey + "' AND POLICY.POLICY_ID=POLICY_X_UNIT.POLICY_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID= POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID";
                using DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                while (objRdr.Read())
                {
                    if (string.IsNullOrEmpty(sCovids))
                    {
                        sCovids = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                    }
                    else
                    {
                        sCovids = $"{sCovids},{Conversion.ConvertObjToStr(objRdr.GetValue(0))}";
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
            try
            {
                string sSQL = "SELECT POLICY_X_CVG_TYPE.POLCVG_ROW_ID FROM POLICY,POLICY_X_UNIT, POLICY_X_CVG_TYPE WHERE POLICY.EXTERNAL_POLICY_KEY='" + sPolicyKey + "' AND  POLICY.POLICY_ID=POLICY_X_UNIT.POLICY_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID= POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID AND POLICY_X_CVG_TYPE.COVERAGE_KEY='" + sCoverageKey + "'";
                if (policyid > 0)
                {
                    sSQL = sSQL + " AND POLICY.POLICY_ID=" + policyid;
                }
                using DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                while (objRdr.Read())
                {
                    if (string.IsNullOrEmpty(sCovids))
                    {
                        sCovids = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                    }
                    else
                    {
                        sCovids = $"{sCovids},{Conversion.ConvertObjToStr(objRdr.GetValue(0))}";
                    }
                }
            }
            catch (Exception)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetCoverageIdsFromCoverageKey", m_iClientId));
            }

            return sCovids;
        }
        
        
        public double GetCollectionAmountonCoverage(string sCovIds, string sRsvTypeCode, int iClaimId = 0)
        {
            if (!string.IsNullOrEmpty(sRsvTypeCode))
            {
                string sSQL = "SELECT SUM(POLICY_CURR_COLLECTION_TOTAL) FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE RESERVE_TYPE_CODE IN (" + sRsvTypeCode + ") AND   COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID";
                if (iClaimId > 0)
                {
                    sSQL = sSQL + " AND CLAIM_ID=" + iClaimId;
                }
                return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            }

            return 0;
        }

        public double GetTolalReserve(string sCovIds, string sRsvTypeCode, int iClaimId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            LocalCache objCache = new LocalCache(m_sConnStr, m_iClientId, configJson, ConnectionStringKeys);
            if (!string.IsNullOrEmpty(sRsvTypeCode))
            {
                string sSQL = "SELECT SUM(POLICY_CURRENCY_BALANCE_AMOUNT) FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE RESERVE_TYPE_CODE IN (" + sRsvTypeCode + ") AND  COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID AND RESERVE_TYPE_CODE NOT IN (" + objCache.GetChildCodeIds(objCache.GetTableId("RESERVE_TYPE"), objCache.GetCodeId("R", "MASTER_RESERVE")) + ")";

                if (iClaimId > 0)
                {
                    sSQL = sSQL + " AND CLAIM_ID=" + iClaimId;

                }

                return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            }
         
            return 0;
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
#pragma warning disable S107 // Methods should not have too many parameters
        public void GetPolicyCoverageLimits(string sPolicyKey, string sCoverageKey, string sCovIdsFromPolicyKey, string sCovIdsfromCoverageKey, int iCurrentCoverageId, string sCovIdsonPolicy, string sMappedPolicyLimitTypes, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
#pragma warning restore S107 // Methods should not have too many parameters
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            double dblDedCollAggOnPol = 0;
            double dblDedCollAggOnCvg = 0;
            double dblDedCollOccOnPol = 0;
            double dblDedCollOccOnCvg = 0;
            LocalCache objCache = null;
            string sRsvTypeCode = string.Empty;
            string sFPCvgIdsFromPolicyKey = string.Empty;
            string sFPCvgIdsFromCoverageKey = string.Empty;
            string sFPCvgIdsOnPolicy = string.Empty;
            int iDedTypeCode = default;

            try
            {
                objCache = new LocalCache(m_sConnStr, m_iClientId, configJson, ConnectionStringKeys);
                int iFPTypeCode = objCache.GetCodeId("FP", "DEDUCTIBLE_TYPE");

                foreach (string sCvgIdTemp in sCovIdsFromPolicyKey.Trim(',').Split(','))
                {
                    if (!string.IsNullOrEmpty(sCvgIdTemp))
                        iDedTypeCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT DED_TYPE_CODE FROM CLAIM_X_POL_DED WHERE POLCVG_ROW_ID = " + sCvgIdTemp), m_iClientId);

                    if (iDedTypeCode == iFPTypeCode)
                    {
                        if (string.IsNullOrEmpty(sFPCvgIdsFromPolicyKey))
                        {
                            sFPCvgIdsFromPolicyKey = sCvgIdTemp;
                        }
                        else
                        {
                            sFPCvgIdsFromPolicyKey = $"{sFPCvgIdsFromPolicyKey},{sCvgIdTemp}";
                        }
                    }
                }

                foreach (string sCvgIdTemp in sCovIdsfromCoverageKey.Trim(',').Split(','))
                {
                    if (!string.IsNullOrEmpty(sCvgIdTemp))
                    {
                        iDedTypeCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT DED_TYPE_CODE FROM CLAIM_X_POL_DED WHERE POLCVG_ROW_ID = " + sCvgIdTemp), m_iClientId);
                    }

                    if (iDedTypeCode == iFPTypeCode)
                    {
                        if (string.IsNullOrEmpty(sFPCvgIdsFromCoverageKey))
                        {
                            sFPCvgIdsFromCoverageKey = sCvgIdTemp;
                        }
                        else
                        {
                            sFPCvgIdsFromCoverageKey = $"{sFPCvgIdsFromCoverageKey},{sCvgIdTemp}";
                        }
                    }
                }

                foreach (string sCvgIdTemp in sCovIdsonPolicy.Trim(',').Split(','))
                {
                    if (!string.IsNullOrEmpty(sCvgIdTemp))
                    {
                        iDedTypeCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT DED_TYPE_CODE FROM CLAIM_X_POL_DED WHERE POLCVG_ROW_ID = " + sCvgIdTemp), m_iClientId);
                    }

                    if (iDedTypeCode == iFPTypeCode)
                    {
                        if (string.IsNullOrEmpty(sFPCvgIdsOnPolicy))
                        {
                            sFPCvgIdsOnPolicy = sCvgIdTemp;
                        }
                        else
                        {
                            sFPCvgIdsOnPolicy = $"{sFPCvgIdsOnPolicy},{sCvgIdTemp}";
                        }
                    }
                }

                if (!string.IsNullOrEmpty(sFPCvgIdsFromPolicyKey))
                {
                    dblDedCollAggOnPol = GetCollectiononDeductibleReserve(sFPCvgIdsFromPolicyKey, UseDedTracking, PolicyLOB);
                }

                if (!string.IsNullOrEmpty(sFPCvgIdsFromCoverageKey))
                {
                    dblDedCollAggOnCvg = GetCollectiononDeductibleReserve(sFPCvgIdsFromCoverageKey, UseDedTracking, PolicyLOB);
                }

                if (!string.IsNullOrEmpty(sFPCvgIdsOnPolicy))
                {
                    dblDedCollOccOnPol = GetCollectiononDeductibleReserve(sFPCvgIdsOnPolicy, UseDedTracking, PolicyLOB);
                }

                if (iCurrentCoverageId != default)
                {
                    iDedTypeCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT DED_TYPE_CODE FROM CLAIM_X_POL_DED WHERE POLCVG_ROW_ID = " + iCurrentCoverageId), m_iClientId);
                    if (iDedTypeCode == iFPTypeCode)
                    {
                        dblDedCollOccOnCvg = GetCollectiononDeductibleReserve(iCurrentCoverageId.ToString(), UseDedTracking, PolicyLOB);
                    }
                }

                string sSQL = "SELECT * FROM POL_COV_LIMIT WHERE LIMIT_TYPE_CODE IN (" + sMappedPolicyLimitTypes + ") AND  POLICY_KEY = '" + sPolicyKey + "' AND (COVERAGE_KEY IN ('','" + sCoverageKey + "') OR COVERAGE_KEY IS NULL )";

                using DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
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
                                sRsvTypeCode = $"{sRsvTypeCode},{Conversion.ConvertObjToStr(objrdr1.GetValue(0))}";
                            }
                        }
                    }

                    double dblAggregateAmountonPolicy = GetPaidAmountonCoverage(sCovIdsFromPolicyKey, sRsvTypeCode) - dblDedCollAggOnPol + FundsAmount;
                    double dblAggregateAmountonCoverage = GetPaidAmountonCoverage(sCovIdsfromCoverageKey, sRsvTypeCode) - dblDedCollAggOnCvg + FundsAmount;
                    double dblOccurenceAmountonPolicy = GetPaidAmountonCoverage(sCovIdsonPolicy, sRsvTypeCode) - dblDedCollOccOnPol + FundsAmount;
                    double dblOccurenceAmountonCoverage = GetPaidAmountonCoverage(iCurrentCoverageId.ToString(), sRsvTypeCode) - dblDedCollOccOnCvg + FundsAmount;
                    switch (objCache.GetRelatedShortCode(Conversion.ConvertObjToInt(objRdr.GetValue("LIMIT_TYPE_CODE"), m_iClientId)))
                    {
                        case "OCC":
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

                            break;
                        case "AGG":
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
                            break;
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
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

        public double GetCollectiononDeductibleReserve(string sCovIds, bool UseDedLimitTracking, int iLOB, int claimid = 0)
        {
            string sDedResvTypeCode = string.Empty;
            if (UseDedLimitTracking)
            {
                string sSQL = "SELECT DISTINCT DED_RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING  WHERE LOB_CODE = " + iLOB;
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
                            sDedResvTypeCode = $"{sDedResvTypeCode},{Conversion.ConvertObjToStr(objRdr.GetValue(0))}";
                        }
                    }
                }

                StringBuilder sbSql = new StringBuilder();
                sbSql.Append("SELECT SUM(F.POLICY_CURRENCY_AMOUNT) FROM FUNDS F ")
                .Append("INNER JOIN FUNDS_TRANS_SPLIT FTS ON F.TRANS_ID = FTS.TRANS_ID ")
                .Append("WHERE F.DEDUCTIBLE_CATEGORY = 0 AND F.COLLECTION_FLAG = -1 AND F.VOID_FLAG = 0 AND (F.STOP_PAY_FLAG = 0 OR F.STOP_PAY_FLAG IS NULL) ")//stop pay void IC changes
                .Append("AND FTS.RC_ROW_ID IN (SELECT RC_ROW_ID FROM RESERVE_CURRENT, COVERAGE_X_LOSS ")
                .AppendFormat("WHERE COVERAGE_X_LOSS.POLCVG_ROW_ID IN ({0}) ", sCovIds)
                .Append("AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ")
                .AppendFormat("AND RESERVE_TYPE_CODE IN ({0}) ", sDedResvTypeCode);
                if (claimid > 0)
                {
                    sbSql.AppendFormat("AND CLAIM_ID = {0} ", claimid);
                }

                sbSql.Append(')');

                return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);
            }

            else
            {
                return 0;
            }
        }

        public double GetCollectiononDeductibleReserve(string sCovIds)
        {
            try
            {
                StringBuilder sbSQL = new StringBuilder();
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
        public double GetPaidAmountonCoverage(string sCovIds, string sRsvTypeCode, int iClaimId = 0)
        {
            double dblPaidAmount = 0;
            if (!string.IsNullOrEmpty(sRsvTypeCode))
            {
                string sSQL = "SELECT SUM(POLICY_CURR_PAID_TOTAL)  FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE RESERVE_TYPE_CODE IN (" + sRsvTypeCode + ") AND    COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID";

                if (iClaimId > 0)
                {
                    sSQL = sSQL + " AND CLAIM_ID=" + iClaimId;
                }

                dblPaidAmount = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            }
            return dblPaidAmount;
        }

        public double GetPaidAmountonCoverage(string sCovIds)
        {
            try
            {
                string sSQL = "SELECT SUM(POLICY_CURR_PAID_TOTAL) FROM RESERVE_CURRENT,COVERAGE_X_LOSS  WHERE COVERAGE_X_LOSS.POLCVG_ROW_ID IN (" + sCovIds + " ) AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID= RESERVE_CURRENT.POLCVG_LOSS_ROW_ID";
                return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetPaidAmountonCoverage", m_iClientId), e);
            }
        }

        public void GetPolicyLob(int ipolicyId)
        {
            string sSQL = "SELECT POLICY_LOB_CODE FROM POLICY WHERE POLICY_ID=" + ipolicyId;
            int iPolicyLOB = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            sSQL = "SELECT LINE_OF_BUS_CODE FROM CODES WHERE CODE_ID=" + iPolicyLOB;
            int iLOB = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            this.PolicyLOB = iLOB;
        }
        
        public void CheckPolicyLimits(int iCoverageId, int iReserveTypeCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string sCovIdsFromPolicyKey = string.Empty;
            string sCovIdsfromCoverageKey = string.Empty;
            string sExternalPolicyKey = string.Empty;
            string sCoverageKey = string.Empty;
            string sMappedLimitTypes = string.Empty;
            LocalCache objCache = null;
            string sCovIdsonPolicy = string.Empty;
            try
            {
                objCache = new LocalCache(m_sConnStr, m_iClientId, configJson, ConnectionStringKeys);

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
                            sMappedLimitTypes = $"{sMappedLimitTypes},{Conversion.ConvertObjToStr(objRdr.GetValue(0))}";
                        }

                    }
                }

                if (!string.IsNullOrEmpty(sMappedLimitTypes))
                {
                    GetDataForPolicyLimit(iCoverageId, ref sCovIdsFromPolicyKey, ref sCovIdsfromCoverageKey, ref sExternalPolicyKey, ref sCoverageKey, ref sCovIdsonPolicy);
                    GetPolicyCoverageLimits(sExternalPolicyKey, sCoverageKey, sCovIdsFromPolicyKey, sCovIdsfromCoverageKey, iCoverageId, sCovIdsonPolicy, sMappedLimitTypes, configJson, ConnectionStringKeys);
                }
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                }
            }
        }

        public int GetPolicyDetails(int iCoverageId, out int iPolicyID, out string sCoverageKey)       //Ankit Start : Worked on MITS - 34297
        {
            int iResult = 0;
            iPolicyID = 0;
            sCoverageKey = string.Empty;
            try
            {
                string sSql = string.Format("SELECT POLICY_X_UNIT.POLICY_ID, POLICY_X_CVG_TYPE.COVERAGE_KEY FROM POLICY_X_CVG_TYPE , POLICY_X_UNIT WHERE POLCVG_ROW_ID = {0} AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID = POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID", iCoverageId);
                if (iCoverageId != 0)
                {
                    using DbReader objReader = DbFactory.GetDbReader(m_sConnStr, sSql);
                    if (objReader.Read())
                    {
                        iPolicyID = objReader.GetInt32(0);
                        sCoverageKey = Conversion.ConvertObjToStr(objReader.GetValue(1));       //Ankit Start : Worked on MITS - 34297
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("PolicyLimit.GetPolicyDetails", m_iClientId), p_objException);
            }

            return iResult;
        }
    }
}