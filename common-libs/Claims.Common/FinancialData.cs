using Claims.Cache;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Settings;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Common.Financials
{
    public class FinancialData
    {
        readonly int m_iClientId = 0;
        readonly string m_sConnStr;

        public class ReserveKey
        {
            public bool ClaimantEid { get; set; }
            public bool PolicyCvgRowId { get; set; }
            public bool LossCode { get; set; }
            public bool ReserveTypeCode { get; set; }
            public bool ReserveSubTypeCode { get; set; }
        }

        public bool CompareReserveKeys(ReserveKey inTestStruct)
        {
            bool bResult = true;

            if (this.FinancialKey.ClaimantEid != inTestStruct.ClaimantEid)
            {
                bResult = false;
            }
            if (this.FinancialKey.PolicyCvgRowId != inTestStruct.PolicyCvgRowId)
            {
                bResult = false;
            }
            if (this.FinancialKey.LossCode != inTestStruct.LossCode)
            {
                bResult = false;
            }
            if (this.FinancialKey.ReserveTypeCode != inTestStruct.ReserveTypeCode)
            {
                bResult = false;
            }
            if (this.FinancialKey.ReserveSubTypeCode != inTestStruct.ReserveSubTypeCode)
            {
                bResult = false;
            }

            return bResult;
        }
        public ReserveKey FinancialKey { get; set; }

        public ReserveKey PolicySystemFinancialKey { get; set; }
        public bool CompareFinancialKey(int iPolicySystemId)
        {
            GetFinancialKeyForPolicySystem(iPolicySystemId);
            bool bError = CheckFinancialKeyForPolicySystem();
            return bError;
        }

        private bool CheckFinancialKeyForPolicySystem()
        {
            return PolicySystemFinancialKey.ClaimantEid
                && this.FinancialKey.ClaimantEid == PolicySystemFinancialKey.ClaimantEid
                && PolicySystemFinancialKey.PolicyCvgRowId
                && this.FinancialKey.PolicyCvgRowId == PolicySystemFinancialKey.PolicyCvgRowId
                && PolicySystemFinancialKey.ReserveSubTypeCode
                && this.FinancialKey.ReserveSubTypeCode == PolicySystemFinancialKey.ReserveSubTypeCode
                && PolicySystemFinancialKey.ReserveTypeCode
                && this.FinancialKey.ReserveTypeCode == PolicySystemFinancialKey.ReserveTypeCode
                && PolicySystemFinancialKey.LossCode
                && this.FinancialKey.LossCode == PolicySystemFinancialKey.LossCode;
        }


        public bool FinancialKeyDefined { get; set; }
        public FinancialData(int p_iClientId, string p_sConnStr)
        {
            m_iClientId = p_iClientId;
            m_sConnStr = p_sConnStr;
        }
        public void NofinancialKeyRequired()
        {
            FinancialKey = new ReserveKey();
            FinancialKeyDefined = false;


            FinancialKey.ClaimantEid = false;
            FinancialKey.PolicyCvgRowId = false;
            FinancialKey.LossCode = false;
            FinancialKey.ReserveTypeCode = false;
            FinancialKey.ReserveSubTypeCode = false;

        }
        public void GetFinancialKeyFromPolicyLOB(int iPolicyLOBCode, int iLOBCode)
        {
            try
            {
                FinancialKey = new ReserveKey();

                string sSQL = "SELECT * FROM FINANCIAL_KEY WHERE LOB_CODE=" + iLOBCode + " AND POLICY_LOB IN (-1 ";
                if (iPolicyLOBCode > 0)
                {
                    sSQL = sSQL + "," + iPolicyLOBCode;
                }
                sSQL += "  ) ORDER BY POLICY_LOB DESC";
                FinancialKey = new ReserveKey();

                using DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                while (objRdr.Read())
                {
                    FinancialKeyDefined = true;

                    FinancialKey.ClaimantEid = Conversion.ConvertObjToBool(objRdr.GetValue("INC_CLAIMANT"), m_iClientId);
                    FinancialKey.PolicyCvgRowId = Conversion.ConvertObjToBool(objRdr.GetValue("INC_POL_COVERAGE"), m_iClientId);
                    FinancialKey.LossCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_LOSS_TYPE"), m_iClientId);
                    FinancialKey.ReserveTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVTYPE"), m_iClientId);
                    FinancialKey.ReserveSubTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVSUBTYPE"), m_iClientId);

                    if (Conversion.ConvertObjToInt(objRdr.GetValue("POLICY_LOB"), m_iClientId) > 0)
                    {
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                throw new Claims.ExceptionTypes.DataModelException(Claims.Common.Globalization.GetString("Common.GetFinancialKeyFromPolicyLob.get.Exception", m_iClientId), e);
            }
        }
        public void GetFinancialKeyFromClaimType(int iClaimTypeCode, int iLOBCode)
        {
            try
            {
                FinancialKey = new ReserveKey();

                string sSQL = "SELECT * FROM FINANCIAL_KEY WHERE LOB_CODE=" + iLOBCode + " AND CLAIM_TYPE IN (-1 ";
                if (iClaimTypeCode > 0)
                {
                    sSQL = sSQL + "," + iClaimTypeCode;
                }
                sSQL += "  ) ORDER BY CLAIM_TYPE DESC";
                FinancialKey = new ReserveKey();

                using DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                while (objRdr.Read())
                {
                    FinancialKeyDefined = true;

                    FinancialKey.ClaimantEid = Conversion.ConvertObjToBool(objRdr.GetValue("INC_CLAIMANT"), m_iClientId);
                    FinancialKey.PolicyCvgRowId = Conversion.ConvertObjToBool(objRdr.GetValue("INC_POL_COVERAGE"), m_iClientId);
                    FinancialKey.LossCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_LOSS_TYPE"), m_iClientId);
                    FinancialKey.ReserveTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVTYPE"), m_iClientId);
                    FinancialKey.ReserveSubTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVSUBTYPE"), m_iClientId);

                    if (Conversion.ConvertObjToInt(objRdr.GetValue("CLAIM_TYPE"), m_iClientId) > 0)
                    {
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                throw new Claims.ExceptionTypes.DataModelException(Claims.Common.Globalization.GetString("Funds.GetFinancialKeyFromClaimType.get.Exception", m_iClientId), e);
            }
        }
        public void GetFinancialKeyForClaim(int iClaimId, bool bIncludePolicyLOB)
        {
            int iPolicyLOBCode = 0;
            int iLOBCode = 0;
            int iClaimType = 0;
            Dictionary<string, string> sqlParameter = new Dictionary<string, string>();

            try
            {
                if (iClaimId > 0)
                {
                    sqlParameter.Add("claimId", iClaimId.ToString());
                    using (DbReader objRdr = DbFactory.ExecuteReader(m_sConnStr, "SELECT POLICY_LOB_CODE,LINE_OF_BUS_CODE,CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID=~claimId~", sqlParameter))
                    {
                        if (objRdr.Read())
                        {
                            iPolicyLOBCode = Conversion.ConvertObjToInt(objRdr.GetValue(0), m_iClientId);
                            iLOBCode = Conversion.ConvertObjToInt(objRdr.GetValue(1), m_iClientId);
                            iClaimType = Conversion.ConvertObjToInt(objRdr.GetValue(2), m_iClientId);
                        }
                    }

                    if (!bIncludePolicyLOB)
                    {
                        GetFinancialKeyFromClaimType(iClaimType, iLOBCode);
                    }
                    else
                    {
                        GetFinancialKeyFromPolicyLOB(iPolicyLOBCode, iLOBCode);
                    }

                }
            }
            catch (Exception e)
            {
                throw new Claims.ExceptionTypes.DataModelException(Claims.Common.Globalization.GetString("Funds.GetFinancialKeyFromClaimId.get.Exception", m_iClientId), e);
            }
        }
        private string GetPolicySystem(int iPolicysystemid)
        {
            string sSQLPolicyType = "SELECT C.SHORT_CODE FROM POLICY_X_WEB PSC INNER JOIN CODES C ON PSC.POLICY_SYSTEM_CODE = C.CODE_ID WHERE PSC.POLICY_SYSTEM_ID =" + iPolicysystemid;
            string spolicySystemTypeCode = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnStr, sSQLPolicyType));
            return spolicySystemTypeCode;
        }
        public void GetFinancialKeyForPolicySystem(int iPolicySystemID)
        {
            try
            {
                string sPolicySystemType = GetPolicySystem(iPolicySystemID);
                PolicySystemFinancialKey = new ReserveKey();

                switch (sPolicySystemType)
                {
                    case "POINT":
                        PolicySystemFinancialKey.ClaimantEid = true;
                        PolicySystemFinancialKey.PolicyCvgRowId = true;
                        PolicySystemFinancialKey.LossCode = true;
                        PolicySystemFinancialKey.ReserveTypeCode = true;
                        PolicySystemFinancialKey.ReserveSubTypeCode = false;
                        break;
                    case "CLCSA":
                    case "INTEGRAL":
                        PolicySystemFinancialKey.ClaimantEid = true;
                        PolicySystemFinancialKey.PolicyCvgRowId = true;
                        PolicySystemFinancialKey.LossCode = false;
                        PolicySystemFinancialKey.ReserveTypeCode = true;
                        PolicySystemFinancialKey.ReserveSubTypeCode = false;
                        break;
                    default:

                        string sSQL = "SELECT * FROM FINANCIAL_KEY WHERE POLICY_SYSTEM_ID IN (-1 ";
                        if (iPolicySystemID > 0)
                        {
                            sSQL = sSQL + "," + iPolicySystemID;
                        }
                        sSQL += "  ) ORDER BY POLICY_SYSTEM_ID DESC";


                        using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                        {
                            while (objRdr.Read())
                            {


                                PolicySystemFinancialKey.ClaimantEid = Conversion.ConvertObjToBool(objRdr.GetValue("INC_CLAIMANT"), m_iClientId);
                                PolicySystemFinancialKey.PolicyCvgRowId = Conversion.ConvertObjToBool(objRdr.GetValue("INC_POL_COVERAGE"), m_iClientId);
                                PolicySystemFinancialKey.LossCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_LOSS_TYPE"), m_iClientId);
                                PolicySystemFinancialKey.ReserveTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVTYPE"), m_iClientId);
                                PolicySystemFinancialKey.ReserveSubTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVSUBTYPE"), m_iClientId);

                                if (Conversion.ConvertObjToInt(objRdr.GetValue("POLICY_SYSTEM_ID"), m_iClientId) > 0)
                                {
                                    break;
                                }
                            }
                        }

                        break;
                }
            }
            catch (Exception e)
            {
                throw new Claims.ExceptionTypes.DataModelException(Claims.Common.Globalization.GetString("Common.GetFinancialKeyFromPolicySystem.get.Exception", m_iClientId), e);
            }
        }

        public int GetRcRowId(Dictionary<string, int> parameters, bool bIncludePolicyLOB)
        {
            int iClaimId = parameters["claimid"];
            int iClaimantEid = parameters["claimanteid"];
            int iUnitId = parameters["unitid"];
            int iReserveType = parameters["reservetype"];
            int iPolCovRowId = parameters["polcovrowid"];
            int iLossCode = parameters["losscode"];
            int iReserveSubType = parameters["reservesubtype"];
            GetFinancialKeyForClaim(iClaimId, bIncludePolicyLOB);
            int iRcRowId = 0;
            StringBuilder sbSQL = new StringBuilder();
            try
            {
                sbSQL.Append(" SELECT RC_ROW_ID FROM RESERVE_CURRENT");

                if (FinancialKey.PolicyCvgRowId || FinancialKey.LossCode)
                {
                    sbSQL.Append(" ,COVERAGE_X_LOSS");
                }

                sbSQL.Append("  WHERE RESERVE_CURRENT.CLAIM_ID = " + iClaimId);

                if (FinancialKey.ClaimantEid)
                {
                    sbSQL.Append(" AND RESERVE_CURRENT.UNIT_ID=" + iUnitId + " AND RESERVE_CURRENT.CLAIMANT_EID=" + iClaimantEid);
                }

                if (FinancialKey.ReserveTypeCode)
                {
                    sbSQL.Append(" AND RESERVE_CURRENT.RESERVE_TYPE_CODE=" + iReserveType);
                }

                if (FinancialKey.PolicyCvgRowId)
                {
                    sbSQL.Append(" AND COVERAGE_X_LOSS.POLCVG_ROW_ID = " + iPolCovRowId);
                }

                if (FinancialKey.LossCode)
                {
                    sbSQL.Append(" AND COVERAGE_X_LOSS.LOSS_CODE = " + iLossCode);
                }

                if (FinancialKey.PolicyCvgRowId || FinancialKey.LossCode)
                {
                    sbSQL.Append(" AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID");
                }

                if (FinancialKey.ReserveSubTypeCode)
                {
                    sbSQL.Append(" AND RESERVE_CATEGORY =" + iReserveSubType);
                }

                using DbReader objReader = DbFactory.ExecuteReader(m_sConnStr, sbSQL.ToString());
                if (objReader.Read())
                {
                    iRcRowId = Conversion.ConvertObjToInt(objReader.GetValue(0), m_iClientId);
                }
            }
            catch (Exception e)
            {
                throw new DataModelException(Claims.Common.Globalization.GetString("Common.GetRCRowId.get.Exception", m_iClientId), e);
            }

            return iRcRowId;
        }

        public double GetCollectionTotal(int RcRowId)
        {
            StringBuilder sbSql = new StringBuilder();

            if (RcRowId > 0)
            {
                sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS, FUNDS_TRANS_SPLIT FTS");

                sbSql.Append(" WHERE ");
                sbSql.AppendFormat("  FUNDS.TRANS_ID = FTS.TRANS_ID AND FTS.RC_ROW_ID={0}", RcRowId);
                sbSql.AppendFormat(" AND (FUNDS.TRANS_DATE <= '{0}' OR FUNDS.STATUS_CODE = 1054) AND FUNDS.VOID_FLAG = 0  AND (FUNDS.STOP_PAY_FLAG = 0 OR FUNDS.STOP_PAY_FLAG IS NULL) AND FUNDS.PAYMENT_FLAG = 0", Conversion.ToDbDateTime(System.DateTime.Today));//stop pay void IC changes



                double dTotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);
                return CommonFunctions.RemoveExponentialVal(dTotal);
            }
            else
            {
                return 0;
            }
        }
        public double GetReserveBalanceFromDb(int p_iRCRowID, Claims.Common.CommonFunctions.CurrencyTypeSelected objCurrSelected)
        {
            try
            {
                string sSQL = objCurrSelected switch
                {
                    CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected => " SELECT BALANCE_AMOUNT ",
                    CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected => " SELECT CLAIM_CURRENCY_BALANCE_AMOUNT ",
                    CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected => " SELECT POLICY_CURRENCY_BALANCE_AMOUNT ",
                    _ => " SELECT BALANCE_AMOUNT ",
                };
                sSQL += " FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetReserveBalance.Error", m_iClientId), p_objEx);
            }

        }

        public int GetReserveTypeFromDb(int p_iRCRowID)
        {
            try
            {

                string sSQL = " SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT"
        + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                return Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);

            }
            catch (DataModelException )
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetReserveTypeCode.Error", m_iClientId), p_objEx);
            }

        }
        public int GetReserveSubTypeFromDb(int p_iRCRowID)
        {
            try
            {

                string sSQL = " SELECT RESERVE_CATEGORY FROM RESERVE_CURRENT"
        + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                return Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);

            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetReserveSubType.Error", m_iClientId), p_objEx);
            }

        }
        public double GetReserveBalance(IConfiguration configJson, ConnectionStrings ConnectionStringKeys, Dictionary<string, int> parameters, Claims.Common.CommonFunctions.CurrencyTypeSelected objCurrSelected = Claims.Common.CommonFunctions.CurrencyTypeSelected.None, int p_iAutoBatchId = 0)
        {
            int p_iRCRowID = parameters["rcrowid"];
            int p_iTransID = parameters["transid"];
            int iLOB = parameters["lob"];
            int p_iReserveTypeCode = parameters["reservetypecode"]; 
            string sSQL = string.Empty;
            double dblReserveAmount = 0.0;
            double dblPayment = 0.0;
            double dblFundsAuto = 0;
            double dblCollection = 0.0;
            double dblReserveBalance;
            try
            {
                ColLobSettings objColLobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
                switch (objCurrSelected)
                {
                    case CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                    case CommonFunctions.CurrencyTypeSelected.None:
                        sSQL = " SELECT RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
                    + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                        break;
                    case CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                        sSQL = " SELECT CLAIM_CURRENCY_RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
                    + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();

                        break;
                    case CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                        sSQL = " SELECT POLICY_CURR_RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
                    + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                        break;
                }

                DbReader objReader;
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    if (objReader != null && objReader.Read())
                    {
                        dblReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        p_iReserveTypeCode = Common.Conversion.ConvertObjToInt(objReader.GetValue("RESERVE_TYPE_CODE"), m_iClientId);
                    }
                }

                string sSQLPayment = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, true, p_iTransID, objCurrSelected);
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment))
                {
                    if (objReader != null && objReader.Read())
                    {
                        dblPayment = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                    }
                }

                if (objColLobSettings[iLOB].AllocateAutoChecks)
                {
                    sSQLPayment = GetQueryForFundsAutoAmount(p_iRCRowID, objCurrSelected, p_iAutoBatchId);
                    using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment))
                    {
                        if (objReader != null && objReader.Read())
                        {
                            dblFundsAuto = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        }
                    }
                }

                string sSQLCollect = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, false, p_iTransID, objCurrSelected);
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQLCollect))
                {
                    if (objReader != null && objReader.Read())
                    {
                        dblCollection = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                    }
                }

                dblReserveBalance = CalReserveBalance(dblReserveAmount, dblPayment + dblFundsAuto, dblCollection, iLOB, p_iReserveTypeCode, configJson, ConnectionStringKeys);

            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetReserveBalance.Error", m_iClientId), p_objEx);
            }

            return (dblReserveBalance);
        }

        public double GetCurrentReserveAmount(int p_iRcRowId, Claims.Common.CommonFunctions.CurrencyTypeSelected objCurrSelected)
        {
            DbReader objReader = null;

            double dblCurrentReserveAmount = 0.0;
            string sSQL = "";

            try
            {
                switch (objCurrSelected)
                {
                    case Claims.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                    case Claims.Common.CommonFunctions.CurrencyTypeSelected.None:
                        sSQL = " SELECT SUM(RESERVE_AMOUNT) FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRcRowId.ToString();
                        break;
                    case Claims.Common.CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                        sSQL = " SELECT SUM(CLAIM_CURRENCY_RESERVE_AMOUNT) FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRcRowId.ToString();
                        break;
                    case Claims.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                        sSQL = " SELECT SUM(POLICY_CURR_RESERVE_AMOUNT) FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRcRowId.ToString();
                        break;
                }



                objReader = DbFactory.GetDbReader(m_sConnStr, sSQL);

                if (objReader != null && objReader.Read())
                {
                    dblCurrentReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetCurrentReserveAmount.Error", m_iClientId), p_objEx);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Close();
                    objReader.Dispose();
                }
            }
            return (dblCurrentReserveAmount);
        }

        public double GetReserveBalanceInBaseCurrency(IConfiguration configJson, ConnectionStrings ConnectionStringKeys, int p_iRCRowID, int p_iTransID, int iLOB, int p_iReserveTypeCode, int p_iAutoBatchId = 0)
        {
            double dblReserveAmount = 0.0;
            double dblPayment = 0.0;
            double dblFundsAuto = 0;
            double dblCollection = 0.0;
            double dblReserveBalance;
            try
            {

                string sSQL = " SELECT RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
     + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();

                ColLobSettings objColLobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
                DbReader objReader;
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    if (objReader != null && objReader.Read())
                    {
                        dblReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        p_iReserveTypeCode = Common.Conversion.ConvertObjToInt(objReader.GetValue("RESERVE_TYPE_CODE"), m_iClientId);
                    }
                }

                string sSQLPayment = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, true, p_iTransID, CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected);
                string sSQLCollect = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, false, p_iTransID, CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected);
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment))
                {
                    if (objReader != null && objReader.Read())
                    {
                        dblPayment = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                    }
                }

                if (objColLobSettings[iLOB].AllocateAutoChecks)
                {
                    sSQLPayment = GetQueryForFundsAutoAmount(p_iRCRowID, CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected, p_iAutoBatchId);
                    using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment))
                    {
                        if (objReader != null && objReader.Read())
                        {
                            dblFundsAuto = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        }
                    }
                }

                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQLCollect))
                {
                    if (objReader != null && objReader.Read())
                    {
                        dblCollection = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                    }
                }

                dblReserveBalance = CalReserveBalance(dblReserveAmount, dblPayment + dblFundsAuto, dblCollection, iLOB, p_iReserveTypeCode, configJson, ConnectionStringKeys);

            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetReserveBalance.Error", m_iClientId), p_objEx);
            }

            return dblReserveBalance;
        }




        public double CalReserveBalance(double p_dblReserveAmount, double p_dblPaid, double p_dblCollection, int p_iLob, int p_iReserveTypeCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            LocalCache objLocalCache = null;
            double dblReserveBalance = 0.0;
            var bCollInPerRsvBal = false;
            try
            {
                objLocalCache = new LocalCache(m_sConnStr, m_iClientId, configJson, ConnectionStringKeys);
                ColLobSettings objColLobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
                bool bIsRecoveryReserve = p_iReserveTypeCode != 0 && String.Compare(objLocalCache.GetRelatedShortCode(p_iReserveTypeCode), "R") == 0;
                if (objColLobSettings[p_iLob].PerRsvCollInRsvBal && !bIsRecoveryReserve)
                {
                    bCollInPerRsvBal = this.CheckPerRsvSettings(-1, p_iReserveTypeCode, p_iLob);
                }

                if (bIsRecoveryReserve)
                {
                    dblReserveBalance = p_dblReserveAmount - p_dblCollection;  //Paid Total would always be 0 for recovery reserves
                }
                else
                {
                    if (p_iLob != 0)
                    {
                        dblReserveBalance = objColLobSettings[p_iLob].CollInRsvBal || bCollInPerRsvBal
                        ? p_dblReserveAmount - (p_dblPaid - p_dblCollection)
                        : p_dblReserveAmount - p_dblPaid;
                    }
                    else
                    {
                        dblReserveBalance = p_dblReserveAmount - p_dblPaid;
                    }


                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.CalReserveBalance.Error", m_iClientId), p_objEx);
            }
            finally
            {
                if (objLocalCache != null)
                    objLocalCache.Dispose();
            }

            return dblReserveBalance;
        }
        public double GetPaidTotal(int RcRowId, int p_iTransID = 0, bool bIncludeAutoChecks = false, int p_iAutoBatchId = 0)
        {
            StringBuilder sbSql = new StringBuilder();
            if (RcRowId > 0)
            {
                sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS, FUNDS_TRANS_SPLIT FTS");
                sbSql.Append(" WHERE ");
                sbSql.AppendFormat("  FUNDS.TRANS_ID = FTS.TRANS_ID AND FTS.RC_ROW_ID= {0}", RcRowId);
                sbSql.AppendFormat(" AND (FUNDS.TRANS_DATE <= '{0}' OR FUNDS.STATUS_CODE = 1054) AND FUNDS.VOID_FLAG = 0 AND  (FUNDS.STOP_PAY_FLAG = 0 OR FUNDS.STOP_PAY_FLAG IS NULL) AND FUNDS.PAYMENT_FLAG <> 0", Conversion.ToDbDateTime(System.DateTime.Today));//stop pay void IC changes


                if (p_iTransID != 0)
                    sbSql.AppendFormat(" AND FUNDS.TRANS_ID <> " + p_iTransID.ToString());

                double dTotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);
                double dtemp = CommonFunctions.RemoveExponentialVal(dTotal);

                if (bIncludeAutoChecks)
                {
                    sbSql = new StringBuilder(); 
                    sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS_AUTO, FUNDS_AUTO_SPLIT FTS");
                    sbSql.Append(" WHERE ");
                    sbSql.AppendFormat("  FUNDS_AUTO.AUTO_TRANS_ID = FTS.AUTO_TRANS_ID AND FTS.RC_ROW_ID= {0}", RcRowId);
                    if (p_iAutoBatchId > 0)
                        sbSql.AppendFormat(" AND  FUNDS_AUTO.AUTO_BATCH_ID <> {0}", p_iAutoBatchId);

                    dTotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);

                    dtemp += CommonFunctions.RemoveExponentialVal(dTotal);

                }

                return dtemp;

            }
            else
            {
                return 0;
            }
        }

        public double GetBalanceAmount(int RcRowId)
        {
            StringBuilder sbSql = new StringBuilder();
            if (RcRowId > 0)
            {
                sbSql.Append("SELECT RESERVE_BALANCE FROM RESERVE_CURRENT");
                sbSql.Append(" WHERE ");
                sbSql.AppendFormat(" AND RC_ROW_ID= {0}", RcRowId);
                double dbalanceTotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);
                return CommonFunctions.RemoveExponentialVal(dbalanceTotal);
            }
            else
            {
                return 0;
            }
        }

        private int GetLOBForClaim(int iClaimId)
        {
            int iLOB = 0;
            using (DbReader objReader = DbFactory.GetDbReader(m_sConnStr, "SELECT LINE_OF_BUS_CODE FROM CLAIM WHERE CLAIM_ID=" + iClaimId))
            {
                if (objReader != null && objReader.Read())
                {
                    // Get the value of "Line Of Business"
                    iLOB = Conversion.ConvertStrToInteger(objReader.GetValue("LINE_OF_BUS_CODE").ToString());
                }
            }
            return iLOB;
        }

        private bool CheckPerRsvSettings(int p_iPerRsvFlag, int iClaimId, int ReserveTypeCode)
        {
            string sConnectionString = m_sConnStr;
            GetLOBForClaim(iClaimId);
            List<string> lstResTypeCode = new List<string>();
            string sSQL = string.Format("SELECT RES_TYPE_CODE FROM SYS_RES_COLL_IN_RSV_INCR_BAL WHERE LINE_OF_BUS_CODE = {0}" +
                   " AND COLL_IN_RSV_BAL = {1}", GetLOBForClaim(iClaimId), p_iPerRsvFlag);
            using (DbReader objReader = DbFactory.GetDbReader(sConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    lstResTypeCode.Add(Convert.ToString(objReader.GetValue("RES_TYPE_CODE")));
                }
            }

            return lstResTypeCode.Contains(Convert.ToString(ReserveTypeCode));
        }

        public double CalcIncurred(Dictionary<string, int> parameters, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            int ClaimId = parameters["claimid"];
            int ReserveTypeCode = parameters["reservetypecode"];
            int BalanceAmount = parameters["balanceamount"];
            int CollectionTotal = parameters["collectiontotal"];
            int printTotal = parameters["printtotal"];
            int allocateTotal = parameters["allocatetotal"];
            bool bCollInIncurredBal = false, bPerRsvColInRsvBal = false, bPerRsvColInIncrBal = false;
            bool bCollInResBal = false;
            string sConnectionString = m_sConnStr;
            LocalCache objCache = new LocalCache(m_sConnStr, m_iClientId, configJson, ConnectionStringKeys);
            string sSQL = "SELECT CLAIM.LINE_OF_BUS_CODE  LOB,RES_LMT_FLAG,COLL_IN_RSV_BAL,COLL_IN_INCUR_BAL,PER_RSV_COLL_IN_RSV_BAL,PER_RSV_COLL_IN_INCR_BAL";
            sSQL = sSQL + " FROM SYS_PARMS_LOB,CLAIM WHERE CLAIM.CLAIM_ID = " + ClaimId;
            sSQL += " AND CLAIM.LINE_OF_BUS_CODE = SYS_PARMS_LOB.LINE_OF_BUS_CODE";
            bool bIsRecoveryReserve = string.Compare(objCache.GetRelatedShortCode(ReserveTypeCode), "R") == 0;


            using (DbReader objReader = DbFactory.GetDbReader(sConnectionString, sSQL))
            {
                if (objReader.Read())
                {
                    bCollInIncurredBal = Conversion.ConvertLongToBool(Conversion.ConvertStrToLong(objReader.GetValue("COLL_IN_INCUR_BAL").ToString()), m_iClientId);
                    bCollInResBal = Conversion.ConvertLongToBool(Conversion.ConvertStrToLong(objReader.GetValue("COLL_IN_RSV_BAL").ToString()), m_iClientId);
                    bPerRsvColInRsvBal = Convert.ToBoolean(objReader.GetInt16("PER_RSV_COLL_IN_RSV_BAL"));
                    bPerRsvColInIncrBal = Convert.ToBoolean(objReader.GetInt16("PER_RSV_COLL_IN_INCR_BAL"));
                }
            }

            double dTmp;
            if (bIsRecoveryReserve)
            {
                dTmp = BalanceAmount < 0 ? CollectionTotal : BalanceAmount + CollectionTotal;
            }
            else
            {
                bPerRsvColInRsvBal = bPerRsvColInRsvBal && this.CheckPerRsvSettings(-1, ClaimId, ReserveTypeCode);
                bPerRsvColInIncrBal = bPerRsvColInIncrBal && this.CheckPerRsvSettings(0, ClaimId, ReserveTypeCode);
                dTmp = this.CalculateIncurred(BalanceAmount, CollectionTotal, printTotal, allocateTotal, bPerRsvColInRsvBal, bCollInResBal);

                if (bCollInIncurredBal || bPerRsvColInIncrBal)
                {
                    dTmp -= CollectionTotal;
                }

            }
            dTmp = CommonFunctions.RemoveExponentialVal(dTmp);
            double dReturnValue = dTmp;

            return dReturnValue;
        }

        private double CalculateIncurred(int BalanceAmount, int CollectionTotal, int printTotal, int allocateTotal, bool bPerRsvColInRsvBal, bool bCollInResBal)
        {
            double dTmp;
            if (bCollInResBal || bPerRsvColInRsvBal)
            {
                double dTmp2 = (printTotal + allocateTotal) - CollectionTotal;
                dTmp = BalanceAmount < 0 ? dTmp2 : BalanceAmount + dTmp2;
            }
            else
            {
                dTmp = BalanceAmount < 0 ? (printTotal + allocateTotal) : BalanceAmount + (printTotal + allocateTotal);
            }

            return dTmp;
        }

        public string GetCorporateReservesOnClaim(int iClaimId, int iClaimantEid, int iUnitId)
        {
            string sReserveDetail = string.Empty;
            try
            {
                if (!FinancialKey.PolicyCvgRowId)
                {
                    StringBuilder sbSQL = new StringBuilder();
                    sbSQL.Append(" SELECT RC_ROW_ID,RESERVE_TYPE_CODE,RESERVE_CATEGORY FROM RESERVE_CURRENT");


                    sbSQL.Append("  WHERE RESERVE_CURRENT.CLAIM_ID = " + iClaimId);

                    if (FinancialKey.ClaimantEid)
                    {

                        if (iClaimantEid > 0)
                        {
                            sbSQL.Append(" AND RESERVE_CURRENT.CLAIMANT_EID=" + iClaimantEid);
                        }
                        else if (iUnitId > 0)
                        {
                            sbSQL.Append(" AND RESERVE_CURRENT.UNIT_ID=" + iUnitId);
                        }

                    }



                    using DbReader objReader = DbFactory.ExecuteReader(m_sConnStr, sbSQL.ToString());
                    while (objReader.Read())
                    {
                        if (string.IsNullOrEmpty(sReserveDetail))
                        {
                            sReserveDetail = Conversion.ConvertObjToStr(objReader.GetValue(0)) + "|" + Conversion.ConvertObjToStr(objReader.GetValue(1)) + "|" + Conversion.ConvertObjToStr(objReader.GetValue(2));
                        }
                        else
                        {
                            sReserveDetail = $"{sReserveDetail},{Conversion.ConvertObjToStr(objReader.GetValue(0))}|{Conversion.ConvertObjToStr(objReader.GetValue(1))}|{Conversion.ConvertObjToStr(objReader.GetValue(2))}";
                        }
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("Common.GetCorporateReservesOnClaim.Error", m_iClientId), p_objEx);
            }
            return sReserveDetail;
        }

        /// <summary>
        /// RMA-22115
        /// </summary>
        /// <param name="RcRowId"></param>
        /// <returns></returns>
        public double GetPaidTotalFromDb(int p_iRCRowID, Claims.Common.CommonFunctions.CurrencyTypeSelected objSelected)
        {
            try
            {
                string sSQL = objSelected switch
                {
                    CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected => " SELECT PRINT_TOTAL+ ALLOCATED_AMOUNT ",
                    CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected => " SELECT CLAIM_CURR_PRINT_TOTAL + CLAIM_CURR_ALLOCATED_TOTAL ",
                    CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected => " SELECT POLICY_CURR_PRINT_TOTAL + POLICY_CURR_ALLOCATED_TOTAL ",
                    _ => " SELECT PRINT_TOTAL+ALLOCATED_AMOUNT ",
                };
                sSQL += " FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetPaidTotalFromDB.Error", m_iClientId), p_objEx);
            }
        }

        //rupal:start, BSI Performance Changes for Funds Save

        public void GetReserveBalanceInAllCurrency(IConfiguration configJson, ConnectionStrings ConnectionStringKeys, Dictionary<string, int> parameters, out double dBaseCurrReserveBalance, out double dClaimCurrReserveBalance, out double dPolicyCurrReserveBalance, int p_iAutoBatchId = 0)
        {
            int p_iRCRowID = parameters["rcrowid"];
            int p_iTransID = parameters["transid"];
            int iLOB = parameters["lob"];
            int p_iReserveTypeCode = parameters["reservetypecode"];
            dBaseCurrReserveBalance = 0.0; 
            dClaimCurrReserveBalance = 0.0; 
            dPolicyCurrReserveBalance = 0.0;
            double dBaseCurrReserveAmount = 0.0; 
            double dClaimCurrReserveAmount = 0.0; 
            double dPolicyCurrReserveAmount = 0.0;
            double dBaseCurrCollectionTotal = 0.0; 
            double dClaimCurrCollectionTotal = 0.0; 
            double dPolicyCurrCollectionTotal = 0.0;
            double dBaseCurrPaidTotal = 0.0; 
            double dClaimCurrPaidTotal = 0.0; 
            double dPolicyCurrPaidTotal = 0.0;
            double dBaseCurrFundsAuto = 0.0; 
            double dClaimCurrFundsAuto = 0.0; 
            double dPolicyCurrFundsAuto = 0.0;
            try
            {
                string sSQL = " SELECT RESERVE_AMOUNT,CLAIM_CURRENCY_RESERVE_AMOUNT,POLICY_CURR_RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
                 + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                DbReader objReader;
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    if (objReader != null && objReader.Read())
                    {
                        dBaseCurrReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue("RESERVE_AMOUNT")));
                        dClaimCurrReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue("CLAIM_CURRENCY_RESERVE_AMOUNT")));
                        dPolicyCurrReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue("POLICY_CURR_RESERVE_AMOUNT")));
                        p_iReserveTypeCode = Common.Conversion.ConvertObjToInt(objReader.GetValue("RESERVE_TYPE_CODE"), m_iClientId);
                    }
                }
                string sSQLPayment = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, true, p_iTransID, Claims.Common.CommonFunctions.CurrencyTypeSelected.All);
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment))
                {
                    if (objReader != null && objReader.Read())
                    {
                        dBaseCurrPaidTotal = Conversion.ConvertStrToDouble(objReader.GetValue("AMOUNT").ToString());
                        dClaimCurrPaidTotal = Conversion.ConvertStrToDouble(objReader.GetValue("CLAIM_CURRENCY_AMOUNT").ToString());
                        dPolicyCurrPaidTotal = Conversion.ConvertStrToDouble(objReader.GetValue("POLICY_CURRENCY_AMOUNT").ToString());
                    }
                }
                ColLobSettings clobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
                if (clobSettings[iLOB].AllocateAutoChecks)
                {
                    sSQLPayment = GetQueryForFundsAutoAmount(p_iRCRowID, Claims.Common.CommonFunctions.CurrencyTypeSelected.All, p_iAutoBatchId);
                    using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment))
                    {
                        if (objReader != null && objReader.Read())
                        {
                            dBaseCurrFundsAuto = Conversion.ConvertStrToDouble(objReader.GetValue("AMOUNT").ToString());
                            dClaimCurrFundsAuto = Conversion.ConvertStrToDouble(objReader.GetValue("CLAIM_CURRENCY_AMOUNT").ToString());
                            dPolicyCurrFundsAuto = Conversion.ConvertStrToDouble(objReader.GetValue("POLICY_CURRENCY_AMOUNT").ToString());
                        }
                    }
                }

                string sSQLCollect = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, false, p_iTransID, Claims.Common.CommonFunctions.CurrencyTypeSelected.All);
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQLCollect))
                {
                    if (objReader != null && objReader.Read())
                    {
                        dBaseCurrCollectionTotal = Conversion.ConvertStrToDouble(objReader.GetValue("AMOUNT").ToString());
                        dClaimCurrCollectionTotal = Conversion.ConvertStrToDouble(objReader.GetValue("CLAIM_CURRENCY_AMOUNT").ToString());
                        dPolicyCurrCollectionTotal = Conversion.ConvertStrToDouble(objReader.GetValue("POLICY_CURRENCY_AMOUNT").ToString());
                    }
                }
                dBaseCurrReserveBalance = CalReserveBalance(dBaseCurrReserveAmount, dBaseCurrPaidTotal + dBaseCurrFundsAuto, dBaseCurrCollectionTotal, iLOB, p_iReserveTypeCode, configJson, ConnectionStringKeys);
                dClaimCurrReserveBalance = CalReserveBalance(dClaimCurrReserveAmount, dClaimCurrPaidTotal + dClaimCurrFundsAuto, dClaimCurrCollectionTotal, iLOB, p_iReserveTypeCode, configJson, ConnectionStringKeys);
                dPolicyCurrReserveBalance = CalReserveBalance(dPolicyCurrReserveAmount, dPolicyCurrPaidTotal + dPolicyCurrFundsAuto, dPolicyCurrCollectionTotal, iLOB, p_iReserveTypeCode, configJson, ConnectionStringKeys);
            }
            catch (DataModelException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetReserveBalance.Error", m_iClientId), p_objEx);
            }
        }

        private string GetQueryForFundsPaidAndCollectionAmount(int p_iRCRowID, bool p_bPayment, int p_iTransId, Claims.Common.CommonFunctions.CurrencyTypeSelected objCurrSelected)
        {
            StringBuilder sbSQL = new StringBuilder();
            switch (objCurrSelected)
            {
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.None:
                    sbSQL.Append("SELECT SUM(FTS.AMOUNT) AMOUNT FROM FUNDS INNER JOIN ");
                    sbSQL.Append("(SELECT TRANS_ID,SUM(AMOUNT) AMOUNT ");
                    break;
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                    sbSQL.Append("SELECT SUM(FTS.CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT FROM FUNDS INNER JOIN ");
                    sbSQL.Append("(SELECT TRANS_ID,SUM(CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT ");
                    break;
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                    sbSQL.Append("SELECT SUM(FTS.POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT FROM FUNDS INNER JOIN ");
                    sbSQL.Append("(SELECT TRANS_ID,SUM(POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT ");
                    break;
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.All:
                    sbSQL.Append(" SELECT SUM(FTS.AMOUNT) AMOUNT,SUM(FTS.CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT, SUM(FTS.POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT FROM FUNDS INNER JOIN ");
                    sbSQL.Append(" (SELECT TRANS_ID,SUM(AMOUNT) AMOUNT,SUM(CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT,SUM(POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT ");
                    break;
            }
            //common query code starts
            sbSQL.Append(" FROM FUNDS_TRANS_SPLIT WHERE RC_ROW_ID = ");
            sbSQL.Append(p_iRCRowID);
            sbSQL.Append(" GROUP BY TRANS_ID) FTS ON FUNDS.TRANS_ID=FTS.TRANS_ID ");
            // sbSQL.Append(" WHERE FUNDS.VOID_FLAG = 0 ");// and  FUNDS.TRANS_DATE <= '" + Conversion.ToDbDate(System.DateTime.Today) + "' "); //not includinf trans date fileter here as it was not used earlier as well
            sbSQL.Append(" WHERE FUNDS.VOID_FLAG = 0  AND STOP_PAY_FLAG = 0 ");//stop pay void IC changes
            if (p_bPayment)
                sbSQL.Append(" AND FUNDS.PAYMENT_FLAG <> 0 ");
            else
                sbSQL.Append(" AND FUNDS.PAYMENT_FLAG = 0 ");
            if (p_iTransId != 0)
                sbSQL.Append(" AND FUNDS.TRANS_ID <> " + p_iTransId.ToString());
            //common query code ends       
            return sbSQL.ToString();
        }

        private string GetQueryForFundsAutoAmount(int p_iRCRowID, Claims.Common.CommonFunctions.CurrencyTypeSelected objCurrSelected, int p_iAutoBatchId = 0)
        {
            StringBuilder sbSQL = new StringBuilder();
            switch (objCurrSelected)
            {
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.None:
                    sbSQL.Append("SELECT SUM(FTS.AMOUNT) AMOUNT FROM FUNDS_AUTO INNER JOIN ");
                    break;
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                    sbSQL.Append("SELECT SUM(FTS.CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT FROM FUNDS_AUTO INNER JOIN ");
                    break;
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                    sbSQL.Append("SELECT SUM(FTS.POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT FROM FUNDS_AUTO INNER JOIN ");
                    break;
                case Claims.Common.CommonFunctions.CurrencyTypeSelected.All:
                    sbSQL.Append(" SELECT SUM(FTS.AMOUNT) AMOUNT,SUM(FTS.CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT, SUM(FTS.POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT FROM FUNDS_AUTO INNER JOIN ");
                    break;
            }
            //common query code starts
            sbSQL.Append("  FUNDS_AUTO_SPLIT FTS ON FUNDS_AUTO.AUTO_TRANS_ID= FTS.AUTO_TRANS_ID  WHERE RC_ROW_ID = ");
            sbSQL.Append(p_iRCRowID);
            if (p_iAutoBatchId > 0)
                sbSQL.Append("  AND  FUNDS_AUTO.AUTO_BATCH_ID <> " + p_iAutoBatchId);
            //common query code ends       
            return sbSQL.ToString();
        }

        public bool ClaimIncLimitsforFNF()
        {
            bool bUseHoldIncurredLimits = false;
            try
            {
                bUseHoldIncurredLimits = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(m_sConnStr, "SELECT USE_HOLD_INCURRED_LIMITS FROM CHECK_OPTIONS"), Convert.ToInt32(m_iClientId));
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ReserveCurrent.SuperVisoryApprovalIncLimits.Error", m_iClientId), p_objEx);
            }
            return bUseHoldIncurredLimits;
        }
    }
}
