using Claims.CoreLib;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Common.Financials
{
    public class FinancialData
    {
       int m_iClientId=0;
       string m_sConnStr=string.Empty;
       //private bool m_bUseCarrierClaim = false;

        public struct ReserveKey
        {
            public bool ClaimantEid;
            
            public bool PolicyCvgRowId;
            public bool LossCode;
            public bool ReserveTypeCode;
            public bool ReserveSubTypeCode;
        }

        public bool CompareReserveKeys(ReserveKey inTestStruct)
        {
            bool bResult = true;
         
            if (this.m_FinancialKey.ClaimantEid != inTestStruct.ClaimantEid)
            {
                bResult = false;
            }
            if (this.m_FinancialKey.PolicyCvgRowId != inTestStruct.PolicyCvgRowId)
            {
                bResult = false;
            }
            if (this.m_FinancialKey.LossCode != inTestStruct.LossCode)
            {
                bResult = false;
            }
            if (this.m_FinancialKey.ReserveTypeCode != inTestStruct.ReserveTypeCode)
            {
                bResult = false;
            }
            if (this.m_FinancialKey.ReserveSubTypeCode != inTestStruct.ReserveSubTypeCode)
            {
                bResult = false;
            }

            return bResult;
        }
        private ReserveKey m_FinancialKey;
        public ReserveKey FinancialKey
        {
            get { return m_FinancialKey; }

            set
            {
                m_FinancialKey = value;
            }

        }
        private ReserveKey m_PolicySystemFinancialKey;
        public ReserveKey PolicySystemFinancialKey
        {
            get { return m_PolicySystemFinancialKey; }

            set
            {
                m_PolicySystemFinancialKey = value;
            }

        }

        public bool CompareFinancialKey(int iPolicySystemId)
        {

            bool bError = false;
            GetFinancialKeyForPolicySystem(iPolicySystemId);
            bError = CheckFinancialKeyForPolicySystem();
            return bError;
        }
   
        private bool CheckFinancialKeyForPolicySystem()
        {
            bool bResult = false;
            
            if (m_PolicySystemFinancialKey.ClaimantEid)
            {
                if (this.FinancialKey.ClaimantEid == m_PolicySystemFinancialKey.ClaimantEid)
                    bResult = true;
                else
                {

                    bResult = false;
                    return bResult;
                }
            }

            if (m_PolicySystemFinancialKey.PolicyCvgRowId)
            {
                if (this.FinancialKey.PolicyCvgRowId == m_PolicySystemFinancialKey.PolicyCvgRowId)
                    bResult = true;
                else
                {

                    bResult = false;
                    return bResult;
                }
            }

            if (m_PolicySystemFinancialKey.ReserveSubTypeCode)
            {
                if (this.FinancialKey.ReserveSubTypeCode == m_PolicySystemFinancialKey.ReserveSubTypeCode)
                    bResult = true;
                else
                {

                    bResult = false;
                    return bResult;
                }
            }
            if (m_PolicySystemFinancialKey.ReserveTypeCode)
            {
                if (this.FinancialKey.ReserveTypeCode == m_PolicySystemFinancialKey.ReserveTypeCode)
                    bResult = true;
                else
                {

                    bResult = false;
                    return bResult;
                }
            }
            if (m_PolicySystemFinancialKey.LossCode)
            {
                if (this.FinancialKey.LossCode == m_PolicySystemFinancialKey.LossCode)
                    bResult = true;
                else
                {

                    bResult = false;
                    return bResult;
                }
            }
            return bResult;
        }
   

        private bool m_FinancialKeyDefined = false;
        public bool FinancialKeyDefined
        {
            get
            {
                return m_FinancialKeyDefined;
            }
            set
            {
                m_FinancialKeyDefined = value;
            }
        }
       public FinancialData(int p_iClientId, string p_sConnStr)
       {
           m_iClientId = p_iClientId;
               m_sConnStr=p_sConnStr;
       }
       public void NofinancialKeyRequired()
       {
           m_FinancialKey = new ReserveKey();
           FinancialKeyDefined = false;


           m_FinancialKey.ClaimantEid =false;
           m_FinancialKey.PolicyCvgRowId = false;
           m_FinancialKey.LossCode = false;
           m_FinancialKey.ReserveTypeCode =false;
           m_FinancialKey.ReserveSubTypeCode = false;

       }
       public void GetFinancialKeyFromPolicyLOB(int iPolicyLOBCode,int iLOBCode)
       {
           string sSQL = string.Empty;

           try
           {
               m_FinancialKey = new ReserveKey();

               sSQL = "SELECT * FROM FINANCIAL_KEY WHERE LOB_CODE=" + iLOBCode + " AND POLICY_LOB IN (-1 ";

               if (iPolicyLOBCode > 0)
               {
                   sSQL = sSQL + "," + iPolicyLOBCode;
               }
               sSQL = sSQL + "  ) ORDER BY POLICY_LOB DESC";
               m_FinancialKey = new ReserveKey();

               using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
               {
                   while (objRdr.Read())
                   {
                       FinancialKeyDefined = true;

                       m_FinancialKey.ClaimantEid = Conversion.ConvertObjToBool(objRdr.GetValue("INC_CLAIMANT"), m_iClientId);
                       m_FinancialKey.PolicyCvgRowId = Conversion.ConvertObjToBool(objRdr.GetValue("INC_POL_COVERAGE"), m_iClientId);
                       m_FinancialKey.LossCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_LOSS_TYPE"), m_iClientId);
                       m_FinancialKey.ReserveTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVTYPE"), m_iClientId);
                       m_FinancialKey.ReserveSubTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVSUBTYPE"), m_iClientId);

                       FinancialKey = m_FinancialKey;
                       if (Conversion.ConvertObjToInt(objRdr.GetValue("POLICY_LOB"), m_iClientId) > 0)
                       {
                           break;
                       }
                   }
               }
           }
           catch (Exception e)
           {
               throw new DataModelException(Globalization.GetString("Common.GetFinancialKeyFromPolicyLob.get.Exception", m_iClientId), e);
           }
       }
       public void GetFinancialKeyFromClaimType(int iClaimTypeCode,int iLOBCode)
       {
           string sSQL = string.Empty;

           try
           {
               m_FinancialKey = new ReserveKey();

               sSQL = "SELECT * FROM FINANCIAL_KEY WHERE LOB_CODE=" + iLOBCode + " AND CLAIM_TYPE IN (-1 ";

               if (iClaimTypeCode > 0)
               {
                   sSQL = sSQL + "," + iClaimTypeCode;
               }
               sSQL = sSQL + "  ) ORDER BY CLAIM_TYPE DESC";
               m_FinancialKey = new ReserveKey();

               using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
               {
                   while (objRdr.Read())
                   {
                       FinancialKeyDefined = true;

                       m_FinancialKey.ClaimantEid = Conversion.ConvertObjToBool(objRdr.GetValue("INC_CLAIMANT"), m_iClientId);
                       m_FinancialKey.PolicyCvgRowId = Conversion.ConvertObjToBool(objRdr.GetValue("INC_POL_COVERAGE"), m_iClientId);
                       m_FinancialKey.LossCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_LOSS_TYPE"), m_iClientId);
                       m_FinancialKey.ReserveTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVTYPE"), m_iClientId);
                       m_FinancialKey.ReserveSubTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVSUBTYPE"), m_iClientId);

                       FinancialKey = m_FinancialKey;
                       if (Conversion.ConvertObjToInt(objRdr.GetValue("CLAIM_TYPE"), m_iClientId) > 0)
                       {
                           break;
                       }
                   }
               }
           }
           catch (Exception e)
           {
               throw new Riskmaster.ExceptionTypes.DataModelException(Riskmaster.Common.Globalization.GetString("Funds.GetFinancialKeyFromClaimType.get.Exception", m_iClientId), e);
           }
       }
       public void GetFinancialKeyForClaim(int iClaimId,bool bIncludePolicyLOB)
       {
           int iPolicyLOBCode=0;
           int iLOBCode=0;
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
               throw new Riskmaster.ExceptionTypes.DataModelException(Riskmaster.Common.Globalization.GetString("Funds.GetFinancialKeyFromClaimId.get.Exception", m_iClientId), e);
           }
       }
       private string getpolicysystem(int iPolicysystemid)
       {
         string   sSQLPolicyType = "SELECT C.SHORT_CODE FROM POLICY_X_WEB PSC INNER JOIN CODES C ON PSC.POLICY_SYSTEM_CODE = C.CODE_ID WHERE PSC.POLICY_SYSTEM_ID =" + iPolicysystemid ;
          string         spolicySystemTypeCode= Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnStr, sSQLPolicyType));
          return spolicySystemTypeCode;   
       }
       public void GetFinancialKeyForPolicySystem(int iPolicySystemID)
       {

           string sSQL = string.Empty;

           string sPolicySystemType = string.Empty;
           try
           {
               sPolicySystemType = getpolicysystem(iPolicySystemID);
               m_PolicySystemFinancialKey = new ReserveKey();

               switch (sPolicySystemType)
               {
                   case "POINT":
                       m_PolicySystemFinancialKey.ClaimantEid = true;
                       m_PolicySystemFinancialKey.PolicyCvgRowId = true;
                       m_PolicySystemFinancialKey.LossCode = true;
                       m_PolicySystemFinancialKey.ReserveTypeCode = true;
                       m_PolicySystemFinancialKey.ReserveSubTypeCode = false;
                       break;
				   case "CLCSA":
                   case "INTEGRAL":
                       m_PolicySystemFinancialKey.ClaimantEid = true;
                       m_PolicySystemFinancialKey.PolicyCvgRowId = true;
                       m_PolicySystemFinancialKey.LossCode = false;
                       m_PolicySystemFinancialKey.ReserveTypeCode = true;
                       m_PolicySystemFinancialKey.ReserveSubTypeCode = false;
                       break;
                   default:

                       sSQL = "SELECT * FROM FINANCIAL_KEY WHERE POLICY_SYSTEM_ID IN (-1 ";

                       if (iPolicySystemID > 0)
                       {
                           sSQL = sSQL + "," + iPolicySystemID;
                       }
                       sSQL = sSQL + "  ) ORDER BY POLICY_SYSTEM_ID DESC";


                       using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                       {
                           while (objRdr.Read())
                           {


                               m_PolicySystemFinancialKey.ClaimantEid = Conversion.ConvertObjToBool(objRdr.GetValue("INC_CLAIMANT"), m_iClientId);
                               m_PolicySystemFinancialKey.PolicyCvgRowId = Conversion.ConvertObjToBool(objRdr.GetValue("INC_POL_COVERAGE"), m_iClientId);
                               m_PolicySystemFinancialKey.LossCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_LOSS_TYPE"), m_iClientId);
                               m_PolicySystemFinancialKey.ReserveTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVTYPE"), m_iClientId);
                               m_PolicySystemFinancialKey.ReserveSubTypeCode = Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVSUBTYPE"), m_iClientId);

                               PolicySystemFinancialKey = m_PolicySystemFinancialKey;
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
               throw new Riskmaster.ExceptionTypes.DataModelException(Riskmaster.Common.Globalization.GetString("Common.GetFinancialKeyFromPolicySystem.get.Exception", m_iClientId), e);
           }

       }

       public int GetRcRowId(int iClaimId, int iClaimantEid, int iUnitId, int iReserveType, int iPolCovRowId, int iLossCode,int iReserveSubType,bool bIncludePolicyLOB)
       {
           GetFinancialKeyForClaim(iClaimId, bIncludePolicyLOB);
           int iRcRowId = 0;
           StringBuilder sbSQL = null;
           sbSQL = new StringBuilder();
           try
           {
               sbSQL.Append(" SELECT RC_ROW_ID FROM RESERVE_CURRENT");

               if (m_FinancialKey.PolicyCvgRowId || m_FinancialKey.LossCode)
               {
                   sbSQL.Append(" ,COVERAGE_X_LOSS");
               }

               sbSQL.Append("  WHERE RESERVE_CURRENT.CLAIM_ID = " + iClaimId);

               if (m_FinancialKey.ClaimantEid)
                   sbSQL.Append(" AND RESERVE_CURRENT.UNIT_ID=" + iUnitId + " AND RESERVE_CURRENT.CLAIMANT_EID=" + iClaimantEid);
               if (m_FinancialKey.ReserveTypeCode)
               {
                   sbSQL.Append(" AND RESERVE_CURRENT.RESERVE_TYPE_CODE=" + iReserveType);
               }
               if (m_FinancialKey.PolicyCvgRowId)
               {
                   sbSQL.Append(" AND COVERAGE_X_LOSS.POLCVG_ROW_ID = " + iPolCovRowId);

               }

               if (m_FinancialKey.LossCode)
                   sbSQL.Append(" AND COVERAGE_X_LOSS.LOSS_CODE = " + iLossCode);

               if (m_FinancialKey.PolicyCvgRowId || m_FinancialKey.LossCode)
               {
                   sbSQL.Append(" AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID");

               }

               if (m_FinancialKey.ReserveSubTypeCode)
               {
                   sbSQL.Append(" AND RESERVE_CATEGORY =" + iReserveSubType);
               }
               using (DbReader objReader = DbFactory.ExecuteReader(m_sConnStr, sbSQL.ToString()))
               {
                   if (objReader.Read())
                   {
                       iRcRowId = Conversion.ConvertObjToInt(objReader.GetValue(0), m_iClientId);
                   }
               }
           }
           catch (Exception e)
           {
               throw new Riskmaster.ExceptionTypes.DataModelException(Riskmaster.Common.Globalization.GetString("Common.GetRCRowId.get.Exception", m_iClientId), e);
           }
           return iRcRowId;
       }

       public double GetCollectionTotal(int RcRowId)
       {
          

           double dTotal = 0;
           StringBuilder sbSql = new StringBuilder();
          
           if (RcRowId>0)
           {
               sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS, FUNDS_TRANS_SPLIT FTS");

               sbSql.AppendFormat(" WHERE ");
               sbSql.AppendFormat("  FUNDS.TRANS_ID = FTS.TRANS_ID AND FTS.RC_ROW_ID={0}", RcRowId);
               sbSql.AppendFormat(" AND (FUNDS.TRANS_DATE <= '{0}' OR FUNDS.STATUS_CODE = 1054) AND FUNDS.VOID_FLAG = 0  AND (FUNDS.STOP_PAY_FLAG = 0 OR FUNDS.STOP_PAY_FLAG IS NULL) AND FUNDS.PAYMENT_FLAG = 0", Conversion.ToDbDateTime(Conversion.GetOverRideDate(m_iClientId, m_sConnStr).Date));//stop pay void IC changes


           
               dTotal =Conversion.ConvertObjToDouble( DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()),m_iClientId);
               if (dTotal is System.DBNull)
               {
                   return 0;
               }
               else
               {
                  
                   return CommonFunctions.RemoveExponentialVal((double)dTotal); 
               }
           }
           else
           {
               return 0;
           }
       }
        public double GetCollectionTotal(int RcRowId,DbConnection dbConnection)
        {


            double dTotal = 0;
            StringBuilder sbSql = new StringBuilder();

            if (RcRowId > 0)
            {
                sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS, FUNDS_TRANS_SPLIT FTS");

                sbSql.AppendFormat(" WHERE ");
                sbSql.AppendFormat("  FUNDS.TRANS_ID = FTS.TRANS_ID AND FTS.RC_ROW_ID={0}", RcRowId);
                sbSql.AppendFormat(" AND (FUNDS.TRANS_DATE <= '{0}' OR FUNDS.STATUS_CODE = 1054) AND FUNDS.VOID_FLAG = 0  AND (FUNDS.STOP_PAY_FLAG = 0 OR FUNDS.STOP_PAY_FLAG IS NULL) AND FUNDS.PAYMENT_FLAG = 0", Conversion.ToDbDateTime(Conversion.GetOverRideDate(m_iClientId, m_sConnStr).Date));//stop pay void IC changes



                dTotal = Conversion.ConvertObjToDouble(dbConnection.ExecuteScalar( sbSql.ToString()), m_iClientId);
                if (dTotal is System.DBNull)
                {
                    return 0;
                }
                else
                {

                    return CommonFunctions.RemoveExponentialVal((double)dTotal);
                }
            }
            else
            {
                return 0;
            }
        }
       public double GetReserveBalanceFromDb(int p_iRCRowID, CommonFunctions.CurrencyTypeSelected objCurrSelected)       
       {
           string sSQL = string.Empty;
           try
           {
               switch (objCurrSelected)
               {
                   case CurrencyTypeSelected.BaseCurrencyTypeSelected:
                       sSQL = " SELECT BALANCE_AMOUNT ";
                       break;
                   case CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                       sSQL = " SELECT CLAIM_CURRENCY_BALANCE_AMOUNT ";
                       break;
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                       sSQL = " SELECT POLICY_CURRENCY_BALANCE_AMOUNT ";
                       break;
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.None:
                   default:
                       sSQL = " SELECT BALANCE_AMOUNT ";
                       break;

               }

               sSQL += " FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
               return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
           }
           catch (DataModelException p_objEx)
           {
               throw p_objEx;
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
           }
           catch (Exception p_objEx)
           {
               throw new RMAppException(Globalization.GetString("FundManager.GetReserveBalance.Error", m_iClientId), p_objEx);
           }
          
       }

       public int GetReserveTypeFromDb(int p_iRCRowID)       
       {
          
           string sSQL = string.Empty;
        
           try
           {
             
                   sSQL = " SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT"
                       + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
             

               return Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
            
           }
           catch (DataModelException p_objEx)
           {
               throw p_objEx;
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
           }
           catch (Exception p_objEx)
           {
               throw new RMAppException(Globalization.GetString("FundManager.GetReserveTypeCode.Error", m_iClientId), p_objEx);
           }
          
       }
       public int GetReserveSubTypeFromDb(int p_iRCRowID)
       {

           string sSQL = string.Empty;

           try
           {

               sSQL = " SELECT RESERVE_CATEGORY FROM RESERVE_CURRENT"
                   + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();


               return Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);

           }
           catch (DataModelException p_objEx)
           {
               throw p_objEx;
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
           }
           catch (Exception p_objEx)
           {
               throw new RMAppException(Globalization.GetString("FundManager.GetReserveSubType.Error", m_iClientId), p_objEx);
           }

        }
        public double GetReserveBalance(int p_iRCRowID, int p_iTransID, int iLOB, int p_iReserveTypeCode, Riskmaster.Common.CommonFunctions.CurrencyTypeSelected objCurrSelected = Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.None, int p_iAutoBatchId = 0)
        {
            ColLobSettings objColLobSettings = null;
            SysSettings objSysSettings = null;
            DbReader objReader = null;
            double dblReserveBalance = 0.0;
            string sSQL = string.Empty;
            string sSQLPayment = string.Empty;
            string sSQLCollect = string.Empty;
            double dblReserveAmount = 0.0;
            double dblPayment = 0.0;
            double dblFundsAuto = 0;
           double dblCollection = 0.0;
           int iClaimStatus = 0;
           int iClaimid=0;
          
           try
           {
               objSysSettings = new SysSettings(m_sConnStr, m_iClientId);
objColLobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
               switch (objCurrSelected)
               {
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.None:
                       sSQL = " SELECT RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
                   + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                       break;
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                       sSQL = " SELECT CLAIM_CURRENCY_RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
                   + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();

                       break;
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                       sSQL = " SELECT POLICY_CURR_RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
                   + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                       break;
               }

               

               objReader = DbFactory.GetDbReader(m_sConnStr, sSQL);

               if (objReader != null)
               {
                   if (objReader.Read())
                   {
                       dblReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                       iClaimid = Common.Conversion.ConvertObjToInt(objReader.GetValue(4), m_iClientId);

                       p_iReserveTypeCode = Common.Conversion.ConvertObjToInt(objReader.GetValue("RESERVE_TYPE_CODE"), m_iClientId);
                   }
               }
               
               if (objReader != null)
                   objReader.Close();


               iClaimStatus =Conversion.ConvertObjToInt( DbFactory.ExecuteScalar(m_sConnStr, "SELECT CLAIM_STATUS_CODE FROM CLAIM WHERE CLAIM_ID=" + iClaimid),m_iClientId);

                //rupal:start, performance changes
                //switch (objCurrSelected)
                //{
                //    case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                //    case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.None:
                //        sSQL = "SELECT SUM(FTS.AMOUNT) FROM FUNDS,FUNDS_TRANS_SPLIT FTS WHERE "

                //       + " FTS.RC_ROW_Id=" + p_iRCRowID
                //       + " AND FUNDS.TRANS_ID = FTS.TRANS_ID "

                //       + " AND FUNDS.VOID_FLAG = 0";
                //        break;
                //    case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                //        sSQL = "SELECT SUM(FTS.CLAIM_CURRENCY_AMOUNT) FROM FUNDS,FUNDS_TRANS_SPLIT FTS WHERE "

                //        + " FTS.RC_ROW_Id=" + p_iRCRowID
                //        + " AND FUNDS.TRANS_ID = FTS.TRANS_ID"

                //        + " AND FUNDS.VOID_FLAG = 0";

                //        break;
                //    case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                //        sSQL = "SELECT SUM(FTS.POLICY_CURRENCY_AMOUNT) FROM FUNDS,FUNDS_TRANS_SPLIT FTS WHERE "

                //        + " FTS.RC_ROW_Id=" + p_iRCRowID
                //        + " AND FUNDS.TRANS_ID = FTS.TRANS_ID"

                //        + " AND FUNDS.VOID_FLAG = 0";
                //        break;
                //}
                //if (p_iTransID != 0)
                //    sSQL += " AND FUNDS.TRANS_ID <> " + p_iTransID.ToString();

                //sSQLPayment = sSQL + " AND FUNDS.PAYMENT_FLAG <> 0";
                //sSQLCollect = sSQL + " AND FUNDS.PAYMENT_FLAG = 0";
                sSQLPayment = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, true, p_iTransID, objCurrSelected);
                //rupal: performnace changes ends
               objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment);
               if (objReader != null)
               {
                   if (objReader.Read())
                   {
                       dblPayment = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                   }
               }
               if (objReader != null)
                   objReader.Close();

                if (objColLobSettings[iLOB].AllocateAutoChecks)
                {
                    sSQLPayment = GetQueryForFundsAutoAmount(p_iRCRowID, objCurrSelected, p_iAutoBatchId);
                    //rupal: performnace changes ends
                    objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment);
                    if (objReader != null)
                    {
                        if (objReader.Read())
                        {
                            dblFundsAuto = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        }
                    }
                    if (objReader != null)
                        objReader.Close();
                }

                sSQLCollect = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, false, p_iTransID, objCurrSelected);
                objReader = DbFactory.GetDbReader(m_sConnStr, sSQLCollect);
               if (objReader != null)
               {
                   if (objReader.Read())
                   {
                       dblCollection = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                   }
               }
               if (objReader != null)
                   objReader.Close();

               dblReserveBalance = CalReserveBalance(dblReserveAmount, dblPayment + dblFundsAuto, dblCollection, iLOB, iClaimStatus, p_iReserveTypeCode);
               
           }
           catch (DataModelException p_objEx)
           {
               throw p_objEx;
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
           }
           catch (Exception p_objEx)
           {
               throw new RMAppException(Globalization.GetString("FundManager.GetReserveBalance.Error", m_iClientId), p_objEx);
           }
           finally
           {
               if (objReader != null)
               {
                   objReader.Close();
                   objReader.Dispose();
               }
           }
           return (dblReserveBalance);
       }
    
       public double GetCurrentReserveAmount(int p_iRcRowId,Riskmaster.Common.CommonFunctions.CurrencyTypeSelected objCurrSelected)
       {
           DbReader objReader = null;

           double dblCurrentReserveAmount = 0.0;
           string sSQL = "";

           try
           {
               switch (objCurrSelected)
               {
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.None:
                       sSQL = " SELECT SUM(RESERVE_AMOUNT) FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRcRowId.ToString();
                       break;
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                       sSQL = " SELECT SUM(CLAIM_CURRENCY_RESERVE_AMOUNT) FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRcRowId.ToString();
                       break;
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                       sSQL = " SELECT SUM(POLICY_CURR_RESERVE_AMOUNT) FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRcRowId.ToString();
                       break;
               }



               objReader = DbFactory.GetDbReader(m_sConnStr, sSQL);

               if (objReader != null)
               {
                   if (objReader.Read())
                   {
                       dblCurrentReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                   }
               }
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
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

        public double GetReserveBalanceInBaseCurrency(int p_iRCRowID, int p_iTransID, int iLOB, int p_iReserveTypeCode, int p_iAutoBatchId = 0)
       {
           DbReader objReader = null;
           double dblReserveBalance = 0.0;
           string sSQL = string.Empty;
           string sSQLPayment = string.Empty;
           string sSQLCollect = string.Empty;
           double dblReserveAmount = 0.0;
           double dblPayment = 0.0;
            double dblFundsAuto = 0;
           double dblCollection = 0.0;
           int iClaimStatus = 0;
           int iClaimid = 0;
               ColLobSettings objColLobSettings = null;


           try
           {
          
                   sSQL = " SELECT RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
                    + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();

                objColLobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
               objReader = DbFactory.GetDbReader(m_sConnStr, sSQL);

               if (objReader != null)
               {
                   if (objReader.Read())
                   {
                       dblReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                       iClaimid = Common.Conversion.ConvertObjToInt(objReader.GetValue(4), m_iClientId);

                       p_iReserveTypeCode = Common.Conversion.ConvertObjToInt(objReader.GetValue("RESERVE_TYPE_CODE"), m_iClientId);
                   }
               }

               if (objReader != null)
                   objReader.Close();


               iClaimStatus = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT CLAIM_STATUS_CODE FROM CLAIM WHERE CLAIM_ID=" + iClaimid), m_iClientId);
                //rupal: performance changes starts
                //    sSQL = "SELECT SUM(FTS.AMOUNT) FROM FUNDS,FUNDS_TRANS_SPLIT FTS WHERE "

                //        + " FTS.RC_ROW_Id=" + p_iRCRowID
                //        + " AND FUNDS.TRANS_ID = FTS.TRANS_ID "

                //        + " AND FUNDS.VOID_FLAG = 0";
                //if (p_iTransID != 0)
                //    sSQL += " AND FUNDS.TRANS_ID <> " + p_iTransID.ToString();

                //sSQLPayment = sSQL + " AND FUNDS.PAYMENT_FLAG <> 0";
                //sSQLCollect = sSQL + " AND FUNDS.PAYMENT_FLAG = 0";
                sSQLPayment = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, true, p_iTransID, CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected);
                sSQLCollect = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, false, p_iTransID, CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected);
                //rupal:performance changes ends

                objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment);

               if (objReader != null)
               {
                   if (objReader.Read())
                   {
                       dblPayment = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                   }
               }
               if (objReader != null)
                   objReader.Close();

                if (objColLobSettings[iLOB].AllocateAutoChecks)
                {
                    sSQLPayment = GetQueryForFundsAutoAmount(p_iRCRowID, CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected, p_iAutoBatchId);

                    objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment);

                    if (objReader != null)
                    {
                        if (objReader.Read())
                        {
                            dblFundsAuto = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        }
                    }
                    if (objReader != null)
                        objReader.Close();
                }

                objReader = DbFactory.GetDbReader(m_sConnStr, sSQLCollect);

               if (objReader != null)
               {
                   if (objReader.Read())
                   {
                       dblCollection = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue(0)));
                   }
               }
               if (objReader != null)
                   objReader.Close();

               dblReserveBalance = CalReserveBalance(dblReserveAmount, dblPayment+ dblFundsAuto, dblCollection, iLOB, iClaimStatus, p_iReserveTypeCode);

           }
           catch (DataModelException p_objEx)
           {
               throw p_objEx;
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
           }
           catch (Exception p_objEx)
           {
               throw new RMAppException(Globalization.GetString("FundManager.GetReserveBalance.Error", m_iClientId), p_objEx);
           }
           finally
           {
               if (objReader != null)
               {
                   objReader.Close();
                   objReader.Dispose();
               }
           }
           return (dblReserveBalance);
       }


     

       public double CalReserveBalance(double p_dblReserveAmount, double p_dblPaid, double p_dblCollection, int p_iLob, int p_iStateCode, int p_iReserveTypeCode)
       {
           LocalCache objLocalCache = null;
           ColLobSettings objColLobSettings = null;

           string sShortCode = "";
           double dblPaidCollectionDiff = 0.0;
           double dblReserveBalance = 0.0;
           bool bIsRecoveryReserve = false;
           var bCollInPerRsvBal = false;
           try
           {
               objLocalCache = new LocalCache(m_sConnStr, m_iClientId);
               objColLobSettings = new ColLobSettings(m_sConnStr, m_iClientId);

               sShortCode = objLocalCache.GetShortCode(objLocalCache.GetRelatedCodeId(p_iStateCode));

               if (p_iReserveTypeCode != 0 && String.Compare(objLocalCache.GetRelatedShortCode(p_iReserveTypeCode), "R") == 0)
               {

                   bIsRecoveryReserve = true;
               }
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
                       if (objColLobSettings[p_iLob].CollInRsvBal || bCollInPerRsvBal)
                       {
                           dblPaidCollectionDiff = p_dblPaid - p_dblCollection;
                         
                           dblReserveBalance = p_dblReserveAmount - dblPaidCollectionDiff;
                       }
                       else
                       {
                           dblReserveBalance = p_dblReserveAmount - p_dblPaid;
                       }
                   }
                   else
                   {
                       dblReserveBalance = p_dblReserveAmount - p_dblPaid;
                   }

                  
               }
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
           }
           catch (Exception p_objEx)
           {
               throw new RMAppException(Globalization.GetString("FundManager.CalReserveBalance.Error", m_iClientId), p_objEx);
           }
           finally
           {
               if (objLocalCache != null)
                   objLocalCache.Dispose();
               objColLobSettings = null;
           }
           return (dblReserveBalance);
       }
        public double GetPaidTotal(DbConnection dbConnection, int RcRowId, int p_iTransID = 0, bool bIncludeAutoChecks = false, int p_iAutoBatchId = 0)
        {
            double dTotal = 0;
            StringBuilder sbSql = new StringBuilder();
            double dtemp = 0;
            if (RcRowId > 0)
            {
                sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS, FUNDS_TRANS_SPLIT FTS");
                sbSql.AppendFormat(" WHERE ");
                sbSql.AppendFormat("  FUNDS.TRANS_ID = FTS.TRANS_ID AND FTS.RC_ROW_ID= {0}", RcRowId);
                sbSql.AppendFormat(" AND (FUNDS.TRANS_DATE <= '{0}' OR FUNDS.STATUS_CODE = 1054) AND FUNDS.VOID_FLAG = 0 AND  (FUNDS.STOP_PAY_FLAG = 0 OR FUNDS.STOP_PAY_FLAG IS NULL) AND FUNDS.PAYMENT_FLAG <> 0", Conversion.ToDbDateTime(Conversion.GetOverRideDate(m_iClientId, m_sConnStr).Date));//stop pay void IC changes


                if (p_iTransID != 0)
                    sbSql.AppendFormat(" AND FUNDS.TRANS_ID <> " + p_iTransID.ToString());

                dTotal = Conversion.ConvertObjToDouble(dbConnection.ExecuteScalar(sbSql.ToString()), m_iClientId);
                if (dTotal is System.DBNull)
                {
                    dtemp = 0;
                }
                else
                {
                    dtemp = CommonFunctions.RemoveExponentialVal((double)dTotal);
                }

                if (bIncludeAutoChecks)
                {
                    sbSql = new StringBuilder(); ;
                    sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS_AUTO, FUNDS_AUTO_SPLIT FTS");
                    sbSql.AppendFormat(" WHERE ");
                    sbSql.AppendFormat("  FUNDS_AUTO.AUTO_TRANS_ID = FTS.AUTO_TRANS_ID AND FTS.RC_ROW_ID= {0}", RcRowId);
                    if (p_iAutoBatchId > 0)
                        sbSql.AppendFormat(" AND  FUNDS_AUTO.AUTO_BATCH_ID <> {0}", p_iAutoBatchId);

                    dTotal = Conversion.ConvertObjToDouble(dbConnection.ExecuteScalar( sbSql.ToString()), m_iClientId);

                    dtemp = dtemp + CommonFunctions.RemoveExponentialVal((double)dTotal);

                }

                return dtemp;

            }
            else
            {
                return 0;
            }
        }
        public double GetPaidTotal(int RcRowId, int p_iTransID=0,bool bIncludeAutoChecks=false,int p_iAutoBatchId=0)
       {
           double dTotal = 0;
           StringBuilder sbSql = new StringBuilder();
            double dtemp = 0;
           if (RcRowId>0)
           {
               sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS, FUNDS_TRANS_SPLIT FTS");
               sbSql.AppendFormat(" WHERE ");
               sbSql.AppendFormat("  FUNDS.TRANS_ID = FTS.TRANS_ID AND FTS.RC_ROW_ID= {0}", RcRowId);
               sbSql.AppendFormat(" AND (FUNDS.TRANS_DATE <= '{0}' OR FUNDS.STATUS_CODE = 1054) AND FUNDS.VOID_FLAG = 0 AND  (FUNDS.STOP_PAY_FLAG = 0 OR FUNDS.STOP_PAY_FLAG IS NULL) AND FUNDS.PAYMENT_FLAG <> 0", Conversion.ToDbDateTime(Conversion.GetOverRideDate(m_iClientId, m_sConnStr).Date));//stop pay void IC changes
        

               if (p_iTransID != 0)
                   sbSql.AppendFormat(" AND FUNDS.TRANS_ID <> " + p_iTransID.ToString() );

               dTotal =Conversion.ConvertObjToDouble( DbFactory.ExecuteScalar(m_sConnStr,sbSql.ToString()),m_iClientId) ;
               if (dTotal is System.DBNull)
               {
                    dtemp= 0;
               }
                else
                {
                    dtemp= CommonFunctions.RemoveExponentialVal((double)dTotal);
                }

                if (bIncludeAutoChecks)
                {
                    sbSql = new StringBuilder(); ;
                    sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS_AUTO, FUNDS_AUTO_SPLIT FTS");
                    sbSql.AppendFormat(" WHERE ");
                    sbSql.AppendFormat("  FUNDS_AUTO.AUTO_TRANS_ID = FTS.AUTO_TRANS_ID AND FTS.RC_ROW_ID= {0}", RcRowId);
                    if(p_iAutoBatchId>0)
                    sbSql.AppendFormat(" AND  FUNDS_AUTO.AUTO_BATCH_ID <> {0}", p_iAutoBatchId);

                    dTotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);
                   
                        dtemp = dtemp + CommonFunctions.RemoveExponentialVal((double)dTotal);
                    
                }

                return dtemp;

            }
           else
           {
               return 0;
           }
       }
        public double GetPerClaimPaidTotal(int claimID, int transID = 0, bool includeAutoChecks = false, int autoBatchId = 0)
        {
            double dTotal = 0;
            StringBuilder sbSql = new StringBuilder();
            double dtemp = 0;
            if (claimID > 0)
            {
                sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS, FUNDS_TRANS_SPLIT FTS");
                sbSql.AppendFormat(" WHERE ");
                sbSql.AppendFormat($" FUNDS.TRANS_ID = FTS.TRANS_ID AND FUNDS.CLAIM_ID= {claimID}");
                sbSql.AppendFormat($" AND (FUNDS.TRANS_DATE <= '{Conversion.ToDbDateTime(System.DateTime.Today)}' OR FUNDS.STATUS_CODE = 1054) AND FUNDS.VOID_FLAG = 0 AND  (FUNDS.STOP_PAY_FLAG = 0 OR FUNDS.STOP_PAY_FLAG IS NULL) AND FUNDS.PAYMENT_FLAG <> 0");


                if (transID != 0)
                    sbSql.AppendFormat(" AND FUNDS.TRANS_ID <> " + transID.ToString());

                dTotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);
                if (dTotal is System.DBNull)
                {
                    dtemp = 0;
                }
                else
                {
                    dtemp = CommonFunctions.RemoveExponentialVal((double)dTotal);
                }

                if (includeAutoChecks)
                {
                    sbSql = new StringBuilder(); ;
                    sbSql.Append("SELECT SUM(FTS.AMOUNT) FROM FUNDS_AUTO, FUNDS_AUTO_SPLIT FTS");
                    sbSql.AppendFormat(" WHERE ");
                    sbSql.AppendFormat($" FUNDS_AUTO.AUTO_TRANS_ID = FTS.AUTO_TRANS_ID AND FUNDS.CLAIM_ID= {claimID}");
                    if (autoBatchId > 0)
                        sbSql.AppendFormat($" AND FUNDS_AUTO.AUTO_BATCH_ID <> {autoBatchId}");

                    dTotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);

                    dtemp = dtemp + CommonFunctions.RemoveExponentialVal((double)dTotal);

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
           double dbalanceTotal = 0;
           StringBuilder sbSql = new StringBuilder();
          
           if (RcRowId > 0)
           {
               sbSql.Append("SELECT RESERVE_BALANCE FROM RESERVE_CURRENT");
               sbSql.AppendFormat(" WHERE ");
               sbSql.AppendFormat(" AND RC_ROW_ID= {0}", RcRowId);

               dbalanceTotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sbSql.ToString()), m_iClientId);
               if (dbalanceTotal is System.DBNull)
               {
                   return 0;
               }
               else
               {
                   
                   return CommonFunctions.RemoveExponentialVal((double)dbalanceTotal); 
               }
           }
           else
           {
               return 0;
           }
           
       }


       private int iGetLOBForClaim(int iClaimId)
       {
           int iLOB = 0;
           using (DbReader objReader = DbFactory.GetDbReader(m_sConnStr, "SELECT LINE_OF_BUS_CODE FROM CLAIM WHERE CLAIM_ID=" + iClaimId))
           {
               if (objReader != null)
               {
                   if (objReader.Read())
                   {
                       //Get the value of "Line Of Business"
                       iLOB = Conversion.ConvertStrToInteger(objReader.GetValue("LINE_OF_BUS_CODE").ToString());
                   }
               }
           }
           return iLOB;
       }

       private bool CheckPerRsvSettings(int p_iPerRsvFlag, int iClaimId, int ReserveTypeCode)
       {
           List<string> lstResTypeCode = null;
           string sSQL = string.Empty;
           string sConnectionString = m_sConnStr;
           try
           {
               iGetLOBForClaim(iClaimId);
               lstResTypeCode = new List<string>();
               sSQL = string.Format("SELECT RES_TYPE_CODE FROM SYS_RES_COLL_IN_RSV_INCR_BAL WHERE LINE_OF_BUS_CODE = {0}" +
                                  " AND COLL_IN_RSV_BAL = {1}", this.iGetLOBForClaim(iClaimId), p_iPerRsvFlag);
               using (DbReader objReader = DbFactory.GetDbReader(sConnectionString, sSQL))
               {
                   while (objReader.Read())
                   {
                       lstResTypeCode.Add(Convert.ToString(objReader.GetValue("RES_TYPE_CODE")));
                   }
               }

               if (!lstResTypeCode.Contains(Convert.ToString(ReserveTypeCode)))
               {
                   return false;
               }
           }
           catch (Exception exe)
           {
               throw exe;
           }
           finally
           {
               lstResTypeCode = null;
           }

           return true;
       }

       public double CalcIncurred(int RcRowId, int ClaimId, int ReserveTypeCode, int BalanceAmount, int CollectionTotal,int printtoal,int allocatetotal)
       {
           bool bCollInIncurredBal = false, bPerRsvColInRsvBal = false, bPerRsvColInIncrBal = false;
           bool bCollInResBal = false;

           bool bIsRecoveryReserve = false;

           double dReturnValue = 0;
           double dTmp = 0;
           double dTmp2 = 0;

           string sSQL = string.Empty;
           string sConnectionString = m_sConnStr;

           LocalCache objCache = null;


           objCache = new LocalCache(m_sConnStr, m_iClientId);
           sSQL = "SELECT CLAIM.LINE_OF_BUS_CODE  LOB,RES_LMT_FLAG,COLL_IN_RSV_BAL,COLL_IN_INCUR_BAL,PER_RSV_COLL_IN_RSV_BAL,PER_RSV_COLL_IN_INCR_BAL";
           sSQL = sSQL + " FROM SYS_PARMS_LOB,CLAIM WHERE CLAIM.CLAIM_ID = " + ClaimId;
           sSQL = sSQL + " AND CLAIM.LINE_OF_BUS_CODE = SYS_PARMS_LOB.LINE_OF_BUS_CODE";

           if (String.Compare(objCache.GetRelatedShortCode(ReserveTypeCode), "R") == 0)
           {

               bIsRecoveryReserve = true;
           }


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

           if (bIsRecoveryReserve)
           {
               if (BalanceAmount < 0)
               {
                   dTmp = CollectionTotal;  
               }
               else
               {
                   dTmp = BalanceAmount + CollectionTotal;
               }
               
           }
           else
           {
             
               if (bPerRsvColInRsvBal)
                   bPerRsvColInRsvBal = this.CheckPerRsvSettings(-1,ClaimId,ReserveTypeCode);
               if (bPerRsvColInIncrBal)
                   bPerRsvColInIncrBal = this.CheckPerRsvSettings(0,ClaimId,ReserveTypeCode);
               if (bCollInResBal || bPerRsvColInRsvBal)
               {
                   dTmp2 = (printtoal+ allocatetotal) - CollectionTotal;
                  
                   if (BalanceAmount < 0)
                   {
                       dTmp = dTmp2;
                   }
                   else
                   {
                       dTmp = BalanceAmount + dTmp2;
                   }
               }
               else
               {
                   if (BalanceAmount < 0)
                   {
                       dTmp = (printtoal + allocatetotal);
                   }
                   else
                   {
                       dTmp = BalanceAmount + (printtoal + allocatetotal);
                   }
               }

               if (bCollInIncurredBal || bPerRsvColInIncrBal)
               {
                   dTmp = dTmp - CollectionTotal;
               }
              
           }
           dTmp = CommonFunctions.RemoveExponentialVal(dTmp);
           dReturnValue = dTmp;
    
           return dReturnValue;
       }


       public string GetCorporateReservesOnClaim(int iClaimId, int iClaimantEid, int iUnitId)
       {
           string sReserveDetail = string.Empty;
           StringBuilder sbSQL = null;
           try
           {
               if (!m_FinancialKey.PolicyCvgRowId)
               {
                   sbSQL = new StringBuilder();
                   sbSQL.Append(" SELECT RC_ROW_ID,RESERVE_TYPE_CODE,RESERVE_CATEGORY FROM RESERVE_CURRENT");


                   sbSQL.Append("  WHERE RESERVE_CURRENT.CLAIM_ID = " + iClaimId);

                   if (m_FinancialKey.ClaimantEid)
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



                   using (DbReader objReader = DbFactory.ExecuteReader(m_sConnStr, sbSQL.ToString()))
                   {
                       while (objReader.Read())
                       {
                           if (string.IsNullOrEmpty(sReserveDetail))
                           {
                               sReserveDetail = Conversion.ConvertObjToStr(objReader.GetValue(0)) + "|" + Conversion.ConvertObjToStr(objReader.GetValue(1)) + "|" + Conversion.ConvertObjToStr(objReader.GetValue(2));
                           }
                           else
                           {
                               sReserveDetail = sReserveDetail + "," + Conversion.ConvertObjToStr(objReader.GetValue(0)) + "|" + Conversion.ConvertObjToStr(objReader.GetValue(1)) + "|" + Conversion.ConvertObjToStr(objReader.GetValue(2));
                           }
                       }
                   }
               }
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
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
       public double GetPaidTotalFromDb(int p_iRCRowID,Riskmaster.Common.CommonFunctions.CurrencyTypeSelected objSelected)
       {
           string sSQL = string.Empty;
           try
           {
               switch (objSelected)
               {
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                       sSQL = " SELECT PRINT_TOTAL+ ALLOCATED_AMOUNT ";
                       break;
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                       sSQL = " SELECT CLAIM_CURR_PRINT_TOTAL + CLAIM_CURR_ALLOCATED_TOTAL ";
                       break;
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                       sSQL = " SELECT POLICY_CURR_PRINT_TOTAL + POLICY_CURR_ALLOCATED_TOTAL ";
                       break;
                   case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.None:
                   default:
                       sSQL = " SELECT PRINT_TOTAL+ALLOCATED_AMOUNT ";
                       break;
               }
               
               sSQL += " FROM RESERVE_CURRENT WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
               return Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientId);
           }
           catch (DataModelException p_objEx)
           {
               throw p_objEx;
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
           }
           catch (Exception p_objEx)
           {
               throw new RMAppException(Globalization.GetString("FundManager.GetPaidTotalFromDB.Error", m_iClientId), p_objEx);
           }
       }

        //rupal:start, BSI Performance Changes for Funds Save

        public void GetReserveBalanceInAllCurrency(int p_iRCRowID, int p_iTransID, int iLOB, int p_iReserveTypeCode, out double dBaseCurrReserveBalance, out double dClaimCurrReserveBalance, out double dPolicyCurrReserveBalance,int p_iAutoBatchId=0)
        {
            DbReader objReader = null;
            dBaseCurrReserveBalance = 0.0; dClaimCurrReserveBalance = 0.0; dPolicyCurrReserveBalance = 0.0;
            double dBaseCurrReserveAmount = 0.0; double dClaimCurrReserveAmount = 0.0; double dPolicyCurrReserveAmount = 0.0;
            double dBaseCurrCollectionTotal = 0.0; double dClaimCurrCollectionTotal = 0.0; double dPolicyCurrCollectionTotal = 0.0;
            double dBaseCurrPaidTotal = 0.0; double dClaimCurrPaidTotal = 0.0; double dPolicyCurrPaidTotal = 0.0;
            double dBaseCurrFundsAuto = 0.0; double dClaimCurrFundsAuto = 0.0; double dPolicyCurrFundsAuto = 0.0;
            string sSQLPayment = string.Empty;
            string sSQLCollect = string.Empty;
            int iClaimStatus = 0;
            int iClaimid = 0;
            ColLobSettings clobSettings = null;
            try
            {
                string sSQL = " SELECT RESERVE_AMOUNT,CLAIM_CURRENCY_RESERVE_AMOUNT,POLICY_CURR_RESERVE_AMOUNT, RESERVE_TYPE_CODE, CLAIM_CURR_CODE,RC_ROW_ID,CLAIM_ID FROM RESERVE_CURRENT"
                 + " WHERE RC_ROW_ID = " + p_iRCRowID.ToString();
                objReader = DbFactory.GetDbReader(m_sConnStr, sSQL);
                if (objReader != null)
                {
                    if (objReader.Read())
                    {
                        dBaseCurrReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue("RESERVE_AMOUNT")));
                        dClaimCurrReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue("CLAIM_CURRENCY_RESERVE_AMOUNT")));
                        dPolicyCurrReserveAmount = Common.Conversion.ConvertStrToDouble(Common.Conversion.ConvertObjToStr(objReader.GetValue("POLICY_CURR_RESERVE_AMOUNT")));
                        iClaimid = Common.Conversion.ConvertObjToInt(objReader.GetValue("CLAIM_ID"), m_iClientId);
                        p_iReserveTypeCode = Common.Conversion.ConvertObjToInt(objReader.GetValue("RESERVE_TYPE_CODE"), m_iClientId);
                    }
                }
                if (objReader != null)
                    objReader.Close();
                iClaimStatus = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT CLAIM_STATUS_CODE FROM CLAIM WHERE CLAIM_ID=" + iClaimid), m_iClientId);

                sSQLPayment = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, true, p_iTransID, Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.All);
                objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment);
                if (objReader != null)
                {
                    if (objReader.Read())
                    {
                        dBaseCurrPaidTotal = Conversion.ConvertStrToDouble(objReader.GetValue("AMOUNT").ToString());
                        dClaimCurrPaidTotal = Conversion.ConvertStrToDouble(objReader.GetValue("CLAIM_CURRENCY_AMOUNT").ToString());
                        dPolicyCurrPaidTotal = Conversion.ConvertStrToDouble(objReader.GetValue("POLICY_CURRENCY_AMOUNT").ToString());
                    }
                    objReader.Close();
                }
                clobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
                if (clobSettings[iLOB].AllocateAutoChecks)
                {
                    sSQLPayment = GetQueryForFundsAutoAmount(p_iRCRowID, Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.All, p_iAutoBatchId);
                    objReader = DbFactory.GetDbReader(m_sConnStr, sSQLPayment);
                    if (objReader != null)
                    {
                        if (objReader.Read())
                        {
                            dBaseCurrFundsAuto = Conversion.ConvertStrToDouble(objReader.GetValue("AMOUNT").ToString());
                            dClaimCurrFundsAuto = Conversion.ConvertStrToDouble(objReader.GetValue("CLAIM_CURRENCY_AMOUNT").ToString());
                            dPolicyCurrFundsAuto = Conversion.ConvertStrToDouble(objReader.GetValue("POLICY_CURRENCY_AMOUNT").ToString());
                        }
                        objReader.Close();
                    }
                }
                sSQLCollect = GetQueryForFundsPaidAndCollectionAmount(p_iRCRowID, false, p_iTransID, Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.All);
                objReader = DbFactory.GetDbReader(m_sConnStr, sSQLCollect);
                if (objReader != null)
                {
                    if (objReader.Read())
                    {
                        dBaseCurrCollectionTotal = Conversion.ConvertStrToDouble(objReader.GetValue("AMOUNT").ToString());
                        dClaimCurrCollectionTotal = Conversion.ConvertStrToDouble(objReader.GetValue("CLAIM_CURRENCY_AMOUNT").ToString());
                        dPolicyCurrCollectionTotal = Conversion.ConvertStrToDouble(objReader.GetValue("POLICY_CURRENCY_AMOUNT").ToString());
                    }
                }
                if (objReader != null)
                    objReader.Close();
                dBaseCurrReserveBalance = CalReserveBalance(dBaseCurrReserveAmount, dBaseCurrPaidTotal + dBaseCurrFundsAuto, dBaseCurrCollectionTotal, iLOB, iClaimStatus, p_iReserveTypeCode);
                dClaimCurrReserveBalance = CalReserveBalance(dClaimCurrReserveAmount, dClaimCurrPaidTotal+ dClaimCurrFundsAuto, dClaimCurrCollectionTotal, iLOB, iClaimStatus, p_iReserveTypeCode);
                dPolicyCurrReserveBalance = CalReserveBalance(dPolicyCurrReserveAmount, dPolicyCurrPaidTotal + dPolicyCurrFundsAuto, dPolicyCurrCollectionTotal, iLOB, iClaimStatus, p_iReserveTypeCode);
            }
            catch (DataModelException p_objEx)
            {
                throw p_objEx;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetReserveBalance.Error", m_iClientId), p_objEx);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Close();
                    objReader.Dispose();
                }
            }
        }
        private string GetQueryForFundsPaidAndCollectionAmount(int p_iRCRowID, bool p_bPayment, int p_iTransId, Riskmaster.Common.CommonFunctions.CurrencyTypeSelected objCurrSelected)
        {
            StringBuilder sbSQL = new StringBuilder();
            switch (objCurrSelected)
            {
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.None:
                    sbSQL.Append("SELECT SUM(FTS.AMOUNT) AMOUNT FROM FUNDS INNER JOIN ");
                    sbSQL.Append("(SELECT TRANS_ID,SUM(AMOUNT) AMOUNT ");
                    break;
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                    sbSQL.Append("SELECT SUM(FTS.CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT FROM FUNDS INNER JOIN ");
                    sbSQL.Append("(SELECT TRANS_ID,SUM(CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT ");
                    break;
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                    sbSQL.Append("SELECT SUM(FTS.POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT FROM FUNDS INNER JOIN ");
                    sbSQL.Append("(SELECT TRANS_ID,SUM(POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT ");
                    break;
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.All:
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

        private string GetQueryForFundsAutoAmount(int p_iRCRowID,  Riskmaster.Common.CommonFunctions.CurrencyTypeSelected objCurrSelected,int p_iAutoBatchId=0)
        {
            StringBuilder sbSQL = new StringBuilder();
            switch (objCurrSelected)
            {
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected:
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.None:
                    sbSQL.Append("SELECT SUM(FTS.AMOUNT) AMOUNT FROM FUNDS_AUTO INNER JOIN ");
                    break;
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected:
                    sbSQL.Append("SELECT SUM(FTS.CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT FROM FUNDS_AUTO INNER JOIN ");
                    break;
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected:
                    sbSQL.Append("SELECT SUM(FTS.POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT FROM FUNDS_AUTO INNER JOIN ");
                    break;
                case Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.All:
                    sbSQL.Append(" SELECT SUM(FTS.AMOUNT) AMOUNT,SUM(FTS.CLAIM_CURRENCY_AMOUNT) CLAIM_CURRENCY_AMOUNT, SUM(FTS.POLICY_CURRENCY_AMOUNT) POLICY_CURRENCY_AMOUNT FROM FUNDS_AUTO INNER JOIN ");
                    break;
            }
            //common query code starts
            sbSQL.Append("  FUNDS_AUTO_SPLIT FTS ON FUNDS_AUTO.AUTO_TRANS_ID= FTS.AUTO_TRANS_ID  WHERE RC_ROW_ID = ");
            sbSQL.Append(p_iRCRowID);
            if(p_iAutoBatchId>0)
            sbSQL.Append("  AND  FUNDS_AUTO.AUTO_BATCH_ID <> " + p_iAutoBatchId);
            //common query code ends       
            return sbSQL.ToString();
        }
        //rupal:ends, BSI Performance changes for Funds Save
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
        public double CalcIncurred(int RcRowId, int ClaimId, int ReserveTypeCode, double BalanceAmount, double CollectionTotal, double printtoal, double allocatetotal)
        {
            bool bCollInIncurredBal = false, bPerRsvColInRsvBal = false, bPerRsvColInIncrBal = false;
            bool bCollInResBal = false;

            bool bIsRecoveryReserve = false;

            double dReturnValue = 0;
            double dTmp = 0;
            double dTmp2 = 0;

            string sSQL = string.Empty;
            string sConnectionString = m_sConnStr;

            LocalCache objCache = null;


            objCache = new LocalCache(m_sConnStr, m_iClientId);
            sSQL = "SELECT CLAIM.LINE_OF_BUS_CODE  LOB,RES_LMT_FLAG,COLL_IN_RSV_BAL,COLL_IN_INCUR_BAL,PER_RSV_COLL_IN_RSV_BAL,PER_RSV_COLL_IN_INCR_BAL";
            sSQL = sSQL + " FROM SYS_PARMS_LOB,CLAIM WHERE CLAIM.CLAIM_ID = " + ClaimId;
            sSQL = sSQL + " AND CLAIM.LINE_OF_BUS_CODE = SYS_PARMS_LOB.LINE_OF_BUS_CODE";

            if (String.Compare(objCache.GetRelatedShortCode(ReserveTypeCode), "R") == 0)
            {

                bIsRecoveryReserve = true;
            }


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

            if (bIsRecoveryReserve)
            {
                if (BalanceAmount < 0)
                {
                    dTmp = CollectionTotal;
                }
                else
                {
                    dTmp = BalanceAmount + CollectionTotal;
                }

            }
            else
            {

                if (bPerRsvColInRsvBal)
                    bPerRsvColInRsvBal = this.CheckPerRsvSettings(-1, ClaimId, ReserveTypeCode);
                if (bPerRsvColInIncrBal)
                    bPerRsvColInIncrBal = this.CheckPerRsvSettings(0, ClaimId, ReserveTypeCode);
                if (bCollInResBal || bPerRsvColInRsvBal)
                {
                    dTmp2 = (printtoal + allocatetotal) - CollectionTotal;

                    if (BalanceAmount < 0)
                    {
                        dTmp = dTmp2;
                    }
                    else
                    {
                        dTmp = BalanceAmount + dTmp2;
                    }
                }
                else
                {
                    if (BalanceAmount < 0)
                    {
                        dTmp = (printtoal + allocatetotal);
                    }
                    else
                    {
                        dTmp = BalanceAmount + (printtoal + allocatetotal);
                    }
                }

                if (bCollInIncurredBal || bPerRsvColInIncrBal)
                {
                    dTmp = dTmp - CollectionTotal;
                }

            }
            dTmp = CommonFunctions.RemoveExponentialVal(dTmp);
            dReturnValue = dTmp;

            return dReturnValue;
        }

        
        public bool CheckClaimIncurredLimitsForReserves(int p_iClaimId, double p_dAmount, int p_iUserId, int p_iGroupId,  int rc_rowId,bool bAddIncurredforRecovery,int p_iTrans_id)
        {
            double dMaxAmount = 0.0;
            StringBuilder sbSQL = null;
            bool bReturnValue = false;
            double incurredAmount = 0.0;
            double dblbalnce = 0.0; //pmadan2  for RMA-54894 
            LocalCache localCache = null;
            int irsvType = 0;
            int iLOB = 0;
            double inewrsvamt = 0;
            double dblpaidtotal = 0;
            double dblClaimincurredamt = 0;
            double blcollectiontotal = 0;
            try
            {
                sbSQL = new StringBuilder();
                if (p_iClaimId > 0)
                {
                    iLOB = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT LINE_OF_BUS_CODE  FROM CLAIM WHERE CLAIM_Id=" + p_iClaimId), m_iClientId);
                }

                if (rc_rowId > 0)
                {
                    irsvType = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT WHERE RC_ROW_ID=" + rc_rowId), m_iClientId);
                    dblbalnce = GetReserveBalance(rc_rowId, p_iTrans_id, iLOB, irsvType, Riskmaster.Common.CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected);
                }
                if (dblbalnce >= p_dAmount)
                {
                    bReturnValue = false;
                }
                else
                {
                    localCache = new LocalCache(m_sConnStr, m_iClientId);
                    if (rc_rowId > 0)
                    {
                        inewrsvamt = 0;
                        dblpaidtotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, GetQueryForFundsPaidAndCollectionAmount(rc_rowId, true, p_iTrans_id, CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected)), m_iClientId);
                        blcollectiontotal = Conversion.ConvertObjToDouble(DbFactory.ExecuteScalar(m_sConnStr, GetQueryForFundsPaidAndCollectionAmount(rc_rowId, false, p_iTrans_id, CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected)), m_iClientId);

                        dblbalnce = dblbalnce - p_dAmount;
                        dblClaimincurredamt = CalcIncurred(rc_rowId, p_iClaimId, irsvType, dblbalnce, blcollectiontotal, dblpaidtotal + p_dAmount, 0);
                    }
                    else
                    {
                        inewrsvamt = p_dAmount;
                    }

                    incurredAmount = CommonFunctions.CalculateClaimIncurredLimits(p_iClaimId, inewrsvamt, Convert.ToString(localCache.GetChildCodeIds(localCache.GetTableId("RESERVE_TYPE"), localCache.GetCodeId("R", "MASTER_RESERVE"))), bAddIncurredforRecovery, m_sConnStr, m_iClientId, rc_rowId, irsvType.ToString()) + dblClaimincurredamt;

                    sbSQL.Remove(0, sbSQL.Length);
                    sbSQL.Append("SELECT MAX(MAX_AMOUNT)  MAX_AMT FROM CLAIM_INCURRED_LIMITS,CLAIM ");
                    sbSQL.Append(" WHERE (USER_ID = " + p_iUserId);
                    if (p_iGroupId != 0)
                        sbSQL.Append(" OR GROUP_ID = " + p_iGroupId);
                    sbSQL.Append(" ) AND CLAIM.CLAIM_ID = " + p_iClaimId);
                    sbSQL.Append(" AND CLAIM.LINE_OF_BUS_CODE = CLAIM_INCURRED_LIMITS.LINE_OF_BUS_CODE");
                    sbSQL.AppendFormat(" AND (CLAIM_INCURRED_LIMITS.CLAIM_TYPE_CODE = 0 OR CLAIM_INCURRED_LIMITS.CLAIM_TYPE_CODE = {0})", Common.CommonFunctions.GetClaimType(m_sConnStr, p_iClaimId));
                    using (DbReader objReader = DbFactory.ExecuteReader(m_sConnStr, sbSQL.ToString()))
                    {
                        if (objReader.Read())
                        {
                            if (objReader.GetValue("MAX_AMT") is DBNull)
                                bReturnValue = false;
                            else
                            {
                                dMaxAmount = Conversion.ConvertStrToDouble(objReader.GetValue("MAX_AMT").ToString());
                                if (incurredAmount > dMaxAmount)
                                    bReturnValue = true;
                            }
                        }
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("FundsForm.CheckClaimIncurredLimits.Error", m_iClientId), p_objException);
            }
            finally
            {
                sbSQL = null;
                if (localCache != null)
                    localCache.Dispose();
               
            }
            return bReturnValue;
        }
    }
}
