namespace Claims.Shared.Business.PolicyInterface
{
    using Claims.Security;
    using Claims.Cache;
    using System;
    using System.Collections.Generic;
    using Microsoft.Extensions.Configuration;
    using System.Text;
    using Claims.Models;
    using Claims.Db;
    using Claims.Common;
    using Claims.ExceptionTypes;

    public class LossCodeMapping
    {
        private readonly string m_sConnString;
        private readonly IConfiguration localConfig;
        private readonly ConnectionStrings connectionStrings;
        private readonly UserLogin userLogin;
        private readonly int clientid;

        public enum MappingStatus
        {
            SavedSuccessfully = 0,
            DuplicateMappingExists = 1,
            ErrorOccured = 2
        };

        public LossCodeMapping(UserLogin userLogin)
        {
            this.m_sConnString = userLogin.objRiskmasterDatabase.ConnectionString;
            this.clientid = userLogin.ClientId;
            this.localConfig = userLogin.Configuration;
            this.connectionStrings = userLogin.ConnectionStrings;
            this.userLogin = userLogin;
        }
        private string GlobalString(string resourceKey) => $" {Globalization.GetString(resourceKey, this.clientid, this.userLogin.objUser.NlsCode.ToString())} ";

        /// <summary>
        /// Save mapping for particular policy system in database
        /// </summary>
        /// <param name="iPolicySystemID"></param>
        /// <param name="sPolicyLob"></param>
        /// <param name="sCvgTypeCode"></param>
        /// <param name="sLossCode"></param>
        /// <param name="bSaveType"></param>
        /// <param name="sErrorMsg"></param>
        /// <returns></returns>
        public MappingStatus SaveMapping(int iPolicySystemID, string sPolicyLob, string sCvgTypeCode, string sLossCode, bool bSaveType, ref string sErrorMsg)
        {
            int iPolicyLob;
            int iCvgTypeCode;
            int iLossCode;            
            int iTableId;

            try
            {
                using LocalCache objCache = new LocalCache(m_sConnString, clientid, localConfig, connectionStrings);

                iPolicyLob = !bSaveType ? objCache.GetCodeId(sPolicyLob, "POLICY_CLAIM_LOB") : Conversion.ConvertStrToInteger(sPolicyLob);
                iCvgTypeCode = !bSaveType ? objCache.GetCodeId(sCvgTypeCode, "COVERAGE_TYPE") : Conversion.ConvertStrToInteger(sCvgTypeCode);
                iTableId = objCache.GetRelatedShortCode(iPolicyLob) == "WL" ? objCache.GetTableId("DISABILITY_TYPE") : objCache.GetTableId("LOSS_CODES");


                if (!bSaveType)
                {
                    iLossCode = objCache.GetRelatedShortCode(iPolicyLob) == "WL" ? objCache.GetCodeId(sLossCode, "DISABILITY_TYPE") : objCache.GetCodeId(sLossCode, "LOSS_CODES");
                    if (ValidateData(iPolicyLob, iCvgTypeCode, iLossCode, ref sErrorMsg))
                    {
                        return MappingStatus.ErrorOccured;
                    }
                }
                else
                {
                    iLossCode = Conversion.ConvertStrToInteger(sLossCode);
                }

                if (CheckDuplicate(iPolicyLob, iCvgTypeCode, iLossCode, iPolicySystemID, iTableId))
                {
                    return MappingStatus.DuplicateMappingExists;
                }

                using DbWriter dbWriter = DbFactory.GetDbWriter(m_sConnString);
                dbWriter.Tables.Add("CVG_LOSS_LOB_MAPPING");
                dbWriter.Fields.Add("ROW_ID", Utilities.GetNextUID(m_sConnString, "CVG_LOSS_LOB_MAPPING", clientid));
                dbWriter.Fields.Add("POLICY_LOB", iPolicyLob);
                dbWriter.Fields.Add("CVG_TYPE_CODE", iCvgTypeCode);
                dbWriter.Fields.Add("LOSS_CODE", iLossCode);
                dbWriter.Fields.Add("POLICY_SYSTEM_ID", iPolicySystemID);
                dbWriter.Execute();

                return MappingStatus.SavedSuccessfully;
            }
            catch (Exception p_objExp)
            {
                sErrorMsg = p_objExp.InnerException != null ? p_objExp.InnerException.Message : p_objExp.Message;
                return MappingStatus.ErrorOccured;
            }
        }

        /// <summary>
        /// Checks if duplicate mapping exists for imported codes
        /// </summary>
        /// <param name="iPolicyLob"></param>
        /// <param name="iCvgTypeCode"></param>
        /// <param name="iLossCode"></param>
        /// <param name="iPolicySystemID"></param>
        /// <param name="iTableId"></param>
        /// <returns></returns>
        private bool CheckDuplicate(int iPolicyLob, int iCvgTypeCode, int iLossCode, int iPolicySystemID, int iTableId)
        {
            StringBuilder sbSQL;
            Dictionary<string, string> dictParams;
            int iRecordCounts;
            PolicySystemInterface objPolSystemInterface;
            int iPolSysCodeId;
            objPolSystemInterface = new PolicySystemInterface(m_sConnString, clientid, localConfig, connectionStrings);
            using LocalCache objCache = new LocalCache(m_sConnString, clientid, localConfig, connectionStrings);
            iPolSysCodeId = objPolSystemInterface.GetPSMappedCodeIDFromRMXCodeId(iLossCode, objCache.GetTableName(iTableId), "Policy Code mapping doesnot exists", iPolicySystemID.ToString());
            if (iPolSysCodeId == 0 || iPolSysCodeId == iLossCode)
            {
                throw new RMAppException($"Policy Code mapping for  code:-  {objCache.GetShortCode(iLossCode)}  doesnot exists");//change exception message
            }

            sbSQL = new StringBuilder();
            dictParams = new Dictionary<string, string>();
            sbSQL.Append(" SELECT COUNT(ROW_ID) FROM CVG_LOSS_LOB_MAPPING WHERE LOSS_CODE IN ( ");
            sbSQL.Append(" SELECT RMX_CODE_ID FROM POLICY_CODE_MAPPING WHERE PS_CODE_ID IN(  ");
            sbSQL.Append(" SELECT PS_CODE_ID FROM POLICY_CODE_MAPPING  ");
            sbSQL.AppendFormat(" WHERE RMX_CODE_ID={0} ", "~RMXCODEID~");
            sbSQL.AppendFormat(" AND POLICY_SYSTEM_ID={0} ", "~POLSYSID1~");
            sbSQL.AppendFormat(" AND RMX_TABLE_ID={0} ", "~TABLEID~");
            sbSQL.Append(" )) ");
            sbSQL.AppendFormat(" AND POLICY_LOB={0} ", "~POLLOB~");
            sbSQL.AppendFormat(" AND CVG_TYPE_CODE={0} ", "~CVGCODE~");
            sbSQL.AppendFormat(" AND POLICY_SYSTEM_ID={0} ", "~POLSYSID2~");
            dictParams.Add("RMXCODEID", iLossCode.ToString());
            dictParams.Add("POLSYSID1", iPolicySystemID.ToString());
            dictParams.Add("TABLEID", iTableId.ToString());
            dictParams.Add("POLLOB", iPolicyLob.ToString());
            dictParams.Add("CVGCODE", iCvgTypeCode.ToString());
            dictParams.Add("POLSYSID2", iPolicySystemID.ToString());
            iRecordCounts = Conversion.CastToType<int>(DbFactory.ExecuteScalar(m_sConnString, sbSQL.ToString(), dictParams).ToString(), out _);

            return iRecordCounts > 0;
        }

        private bool ValidateData(int iPolicyLob, int iCvgTypeCode, int iLossCode, ref string sErrorMsg)
        {
            if (iPolicyLob == 0)
            {
                sErrorMsg = this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.NotFoundPolicyLob");
                return true;
            }

            if (iCvgTypeCode == 0)
            {
                sErrorMsg = this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.NotFoundCoverageType");
                return true;
            }

            if (iLossCode == 0)
            {
                sErrorMsg = this.GlobalString("Claims.Scheduler.LossCodesImportReplicate.NotFoundLossCode");
                return true;
            }

            return false;

        }
    }
}
