using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Model;
using Claims.Models;
using Claims.ResourceAPI.Helpers;
using Claims.Security;
using Claims.UtilitiesAPI.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Dynamic;
using System.Text;

namespace Claims.UtilitiesAPI.Helpers
{
    public class LobParameterHelper
    {
        internal List<DeductibleReserveMapping> GetDedResMappingDetails(int lobCode, UserLogin objUserLogin, LocalCache objCache)
        {
            List<DeductibleReserveMapping> lstDeductibleReserveMapping = new List<DeductibleReserveMapping>();
            DeductibleReserveMapping objDeductibleReserveMapping;
            string shortCode = string.Empty;
            string description = string.Empty;
            DbReader objReader = null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                string sSQL = "SELECT ROW_ID,RESERVE_TYPE_CODE,DED_RESERVE_TYPE_CODE, RESERVE_SUB_TYPE_CODE, DED_TRANS_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE LOB_CODE= ~LOBCODE~";
                dictParams.Add("LOBCODE", lobCode);
                using (objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
                {
                    string sKey = string.Empty;
                    while (objReader.Read())
                    {
                        objDeductibleReserveMapping = new DeductibleReserveMapping();
                        objDeductibleReserveMapping.MappingRowId = objReader.GetInt16("ROW_ID");
                        objDeductibleReserveMapping.ReserveTypeId = objReader.GetInt16("RESERVE_TYPE_CODE");
                        objCache.GetCodeInfo(objReader.GetInt16("RESERVE_TYPE_CODE"), ref shortCode, ref description);
                        objDeductibleReserveMapping.ReserveType = shortCode + " " + description;
                        objDeductibleReserveMapping.DeductibleReserveTypeId = objReader.GetInt16("DED_RESERVE_TYPE_CODE");
                        objCache.GetCodeInfo(objReader.GetInt16("DED_RESERVE_TYPE_CODE"), ref shortCode, ref description);
                        objDeductibleReserveMapping.DeductibleReserveType = shortCode + " " + description;
                        objDeductibleReserveMapping.ReserveSubTypeId = objReader.GetInt16("RESERVE_SUB_TYPE_CODE");
                        objCache.GetCodeInfo(objReader.GetInt16("RESERVE_SUB_TYPE_CODE"), ref shortCode, ref description);
                        objDeductibleReserveMapping.ReserveSubType = shortCode + " " + description;
                        objDeductibleReserveMapping.TransactionTypeId = objReader.GetInt16("DED_TRANS_TYPE_CODE");
                        objCache.GetCodeInfo(objReader.GetInt16("DED_TRANS_TYPE_CODE"), ref shortCode, ref description);
                        objDeductibleReserveMapping.TransactionType = shortCode + " " + description;
                        lstDeductibleReserveMapping.Add(objDeductibleReserveMapping);
                    }
                }
                return lstDeductibleReserveMapping;

            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Get.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        public bool SaveDedReserveMapping(int lobCode, DeductibleReserveMapping objDeductibleReserveMapping, UserLogin objUserLogin)
        {
            bool bIsAvailable = false;
            DbReader objReader = null;
            List<String> columnData = new List<String>();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                StringBuilder SQL = new StringBuilder();
                SQL.Append("SELECT DISTINCT RESERVE_TYPE_CODE FROM RESERVE_CURRENT INNER JOIN CLAIM ON RESERVE_CURRENT.CLAIM_ID = CLAIM.CLAIM_ID");
                SQL.Append(" INNER JOIN CODES ON RESERVE_CURRENT.RESERVE_TYPE_CODE=CODES.CODE_ID INNER JOIN CODES PARENT ON CODES.RELATED_CODE_ID= PARENT.CODE_ID");
                SQL.Append(" LEFT OUTER  JOIN FUNDS_TRANS_SPLIT FTS ON FTS.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID");
                SQL.Append(" LEFT OUTER  JOIN FUNDS ON FUNDS.TRANS_ID=FTS.TRANS_ID AND (FUNDS.VOID_FLAG != 0 OR FUNDS.STOP_PAY_FLAG != 0 )");
                SQL.Append(" WHERE PARENT.SHORT_CODE = 'R' AND CLAIM.LINE_OF_BUS_CODE = ~LOBCODE~ AND RESERVE_TYPE_CODE NOT IN (SELECT DED_RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE DED_RESERVE_TYPE_CODE = ~DedResCODE~ AND LOB_CODE = ~LOBCODE~) AND RESERVE_TYPE_CODE = ~DedResCODE~");
                dictParams.Add("LOBCODE", lobCode);
                dictParams.Add("DedResCODE", objDeductibleReserveMapping.DeductibleReserveType);
                using (objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, SQL.ToString(), dictParams))
                {
                    if (objReader.Read())
                    {
                        columnData.Add(objReader.GetString("RESERVE_TYPE_CODE"));
                    }
                }

                if (columnData.Contains(objDeductibleReserveMapping.DeductibleReserveType)) //Checking if Deductible reserve type is already used in making collection.
                {
                    throw new RMAppException(Globalization.GetString("RMUtilities.RecoveryReserveTypeAlreadyMapped.Error", objUserLogin.ClientId));
                }
                else
                {
                    //Checking if Deductible reserve type already mapped, if yes throw error to select other option
                    string sSQL = "SELECT COUNT(DED_RESERVE_TYPE_CODE) FROM DED_RESERVE_MAPPING WHERE LOB_CODE = ~LOBCODE~ AND DED_RESERVE_TYPE_CODE= ~DedResCODE~";
                    bIsAvailable = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams), objUserLogin.ClientId) > 0 ? true : false;

                    if (bIsAvailable)
                    {
                        throw new RMAppException(Globalization.GetString("RMUtilities.DeductibleReserveAlreadyMapped.Error", objUserLogin.ClientId));
                    }
                    else
                    {
                        dictParams.Clear();
                        sSQL = "INSERT INTO DED_RESERVE_MAPPING(ROW_ID,RESERVE_TYPE_CODE,DED_RESERVE_TYPE_CODE, RESERVE_SUB_TYPE_CODE, DED_TRANS_TYPE_CODE,LOB_CODE) VALUES( ~RowId~ , ~ReserveType~, ~DedReserveType~ , ~ReserveSubType~ , ~DedTransType~ , ~LobCode~)";
                        dictParams.Add("RowId", Utilities.GetNextUID(objUserLogin.objRiskmasterDatabase.ConnectionString, "DED_RESERVE_MAPPING", objUserLogin.ClientId));
                        dictParams.Add("ReserveType", objDeductibleReserveMapping.ReserveTypeId);
                        dictParams.Add("DedReserveType", objDeductibleReserveMapping.DeductibleReserveTypeId);
                        dictParams.Add("ReserveSubType", objDeductibleReserveMapping.ReserveSubTypeId);
                        dictParams.Add("DedTransType", objDeductibleReserveMapping.TransactionTypeId);
                        dictParams.Add("LobCode", lobCode);
                    }

                    DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);
                }
                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("RMUtilities.SaveDedReserveMapping.Error", objUserLogin.ClientId), p_objExp);
            }
        }

        public bool DeleteDedReserveMapping(int lobCode, int mappingRowId, UserLogin objUserLogin)
        {
            DbReader objReader = null;
            List<String> columnData = new List<String>();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                StringBuilder SQL = new StringBuilder();
                SQL.Append(" SELECT DISTINCT RESERVE_TYPE_CODE FROM RESERVE_CURRENT");
                SQL.Append(" LEFT OUTER  JOIN FUNDS_TRANS_SPLIT FTS ON FTS.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID");
                SQL.Append(" LEFT OUTER  JOIN FUNDS ON FUNDS.TRANS_ID=FTS.TRANS_ID AND (FUNDS.VOID_FLAG != 0 OR  FUNDS.STOP_PAY_FLAG != 0)");
                SQL.Append(" WHERE RESERVE_TYPE_CODE IN (SELECT RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE ROW_ID = ~RowID~ AND LOB_CODE = ~LOBCODE~ )");
                dictParams.Add("LOBCODE", lobCode);
                dictParams.Add("RowID", mappingRowId);
                using (objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, SQL.ToString(), dictParams))
                {
                    if (objReader.Read())
                    {
                        columnData.Add(Convert.ToString(objReader.GetInt32(0)));
                    }
                }

                if (columnData.Count > 0)
                {
                    throw new RMAppException(Globalization.GetString("RMUtilities.DeletionOfRecoveryReserveTypeAlreadyMapped.Error", objUserLogin.ClientId));
                }

                string sSQL = "DELETE FROM DED_RESERVE_MAPPING  WHERE LOB_CODE= ~LOBCODE~ AND ROW_ID IN(~RowID~)";
                DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);

                dictParams.Remove("RowID");
                string sSQLLob = "UPDATE SYS_PARMS_LOB SET ALLOW_TO_APPLY_DED = 0  WHERE LINE_OF_BUS_CODE= ~LOBCODE~";
                DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQLLob, dictParams);

                return true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Delete.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        internal void LoadLobParameter(LOBParameter objLobParameter, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
            using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys))
            {
                objLobParameter.ReserveTypeCodeList = objUtilitiesHelper.setCodeListInfo(objLobParameter.ReserveTypeCodeIds, objCache);
                objLobParameter.MedicalReserveTypeCodeList = objUtilitiesHelper.setCodeListInfo(objLobParameter.MedicalReserveTypeCodeIds, objCache);
                objLobParameter.RSWCLaimTypeCodeList = objUtilitiesHelper.setCodeListInfo(objLobParameter.RSWCLaimTypeCodeListIds, objCache);
                objLobParameter.RSWCLaimStatusCodeList = objUtilitiesHelper.setCodeListInfo(objLobParameter.RSWCLaimStatusCodeListIds, objCache);
                objLobParameter.AutoCloseTransTypeCodeList = objUtilitiesHelper.setCodeListInfo(objLobParameter.AutoCloseTransTypeCodeListIds, objCache);
                objLobParameter.AutoAdjustTransTypeCodeList = objUtilitiesHelper.setCodeListInfo(objLobParameter.AutoAdjustTransTypeCodeListIds, objCache);
                objLobParameter.RsvCollRsvTypeCodeList = objUtilitiesHelper.setCodeListInfo(objLobParameter.RsvCollRsvTypeCodeListIds, objCache);
                objLobParameter.PerReserveTypesBalance = objUtilitiesHelper.setCodeListInfo(objLobParameter.PerReserveTypesBalanceIds, objCache);
                objLobParameter.PerReserveTypesIncurred = objUtilitiesHelper.setCodeListInfo(objLobParameter.PerReserveTypesIncurredIds, objCache);
                objLobParameter.DeductibleReservesTypeList = objUtilitiesHelper.setCodeListInfo(objLobParameter.DeductibleReservesTypeIds, objCache);
            }

            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            Dictionary<string, string> resoureItem = new Dictionary<string, string>();
            dynamic objItem;
            int index = 1;
            int pageId = 575;

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "autoAdjustReserve", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "autoAdjustReserve_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "autoAdjustReserve_option2":
                        objItem.value = 1;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
            objLobParameter.AutoAdjustReserveOptionsList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            resoureItem.Clear();

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "includeYear", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "includeYear_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "includeYear_option2":
                        objItem.value = 1;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
            objLobParameter.ClaimOrEventYearList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            resoureItem.Clear();

            objLobParameter.DuplicateClaimCriteriaList = GetDuplicateClaimCriteriaList(objLobParameter.DuplicateClaimCriteria, objLobParameter.DuplicateNoOfDays, objUserLogin, configKeys, connectionStringKeys);
            objLobParameter.PolicyDuplicateCriteriaList = GetPolicyDuplicateCriteriaList(objLobParameter.PolicyDuplicateCriteria, objLobParameter.PolClaimDupNoOfDays, objUserLogin, configKeys, connectionStringKeys);

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "printerList", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "printerList_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            try
            {
                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    if (printer == objLobParameter.PrinterName)
                        objLobParameter.PrinterId = index;
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    objItem.value = index;
                    objItem.label = printer;
                    index++;
                    lstItem.Add(objItem);
                }
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                //Log PrinterList Load Error
            }
            objLobParameter.PrinterList = lstItem;
            objLobParameter.PaperBinList = LoadPaperBin(objLobParameter.PrinterName);

            using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys))
                objLobParameter.DeductibleReserveMappingList = GetDedResMappingDetails(objLobParameter.LineOfBusiness, objUserLogin, objCache);
        }

        internal List<IDictionary<string, object>> LoadPaperBin(string printerName)
        {
            List<IDictionary<string, object>> lstPaperBin = new List<IDictionary<string, object>>();
            dynamic objItem;
            PrintDocument oPrintDocument = new PrintDocument();

            if (!string.IsNullOrEmpty(printerName))
            {
                oPrintDocument.PrinterSettings.PrinterName = printerName;
                foreach (PaperSource oPaperSource in oPrintDocument.PrinterSettings.PaperSources)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    objItem.value = oPaperSource.RawKind;
                    objItem.label = oPaperSource.SourceName;
                    lstPaperBin.Add(objItem);
                }
            }
            return lstPaperBin;
        }
        
        internal void PreSaveLobParameter(LOBParameter objLobParameter)
        {
            objLobParameter.ReserveTypeCodeIds = string.Empty;
            foreach (Codes code in objLobParameter.ReserveTypeCodeList)
            {
                objLobParameter.ReserveTypeCodeIds += code.Id + " ";
            }

            objLobParameter.MedicalReserveTypeCodeIds = string.Empty;
            foreach (Codes code in objLobParameter.MedicalReserveTypeCodeList)
            {
                objLobParameter.MedicalReserveTypeCodeIds += code.Id + " ";
            }

            objLobParameter.RSWCLaimTypeCodeListIds = string.Empty;
            foreach (Codes code in objLobParameter.RSWCLaimTypeCodeList)
            {
                objLobParameter.RSWCLaimTypeCodeListIds += code.Id + " ";
            }

            objLobParameter.RSWCLaimStatusCodeListIds = string.Empty;
            foreach (Codes code in objLobParameter.RSWCLaimStatusCodeList)
            {
                objLobParameter.RSWCLaimStatusCodeListIds += code.Id + " ";
            }

            objLobParameter.AutoCloseTransTypeCodeListIds = string.Empty;
            foreach (Codes code in objLobParameter.AutoCloseTransTypeCodeList)
            {
                objLobParameter.AutoCloseTransTypeCodeListIds += code.Id + " ";
            }

            objLobParameter.AutoAdjustTransTypeCodeListIds = string.Empty;
            foreach (Codes code in objLobParameter.AutoAdjustTransTypeCodeList)
            {
                objLobParameter.AutoAdjustTransTypeCodeListIds += code.Id + " ";
            }

            objLobParameter.RsvCollRsvTypeCodeListIds = string.Empty;
            foreach (Codes code in objLobParameter.RsvCollRsvTypeCodeList)
            {
                objLobParameter.RsvCollRsvTypeCodeListIds += code.Id + " ";
            }

            objLobParameter.PerReserveTypesBalanceIds = string.Empty;
            foreach (Codes code in objLobParameter.PerReserveTypesBalance)
            {
                objLobParameter.PerReserveTypesBalanceIds += code.Id + " ";
            }

            objLobParameter.PerReserveTypesIncurredIds = string.Empty;
            foreach (Codes code in objLobParameter.PerReserveTypesIncurred)
            {
                objLobParameter.PerReserveTypesIncurredIds += code.Id + " ";
            }

            //objLobParameter.DeductibleReservesTypeIds = string.Empty; ///Only GET no Save
            //foreach (Codes code in objLobParameter.DeductibleReservesTypeList)
            //{
            //    objLobParameter.DeductibleReservesTypeIds += code.Id + " ";
            //}
        }

		internal List<IDictionary<string, object>> SaveDuplicateClaimCriteria(int lobCode, int dupCriteriaSelected, int dupNoOfDays, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                dictParams.Add("LobCode", lobCode);
                dictParams.Add("DupNoOfDays", dupNoOfDays);
                dictParams.Add("dupCriteria", dupCriteriaSelected);
                string sql = "UPDATE SYS_PARMS_LOB SET DUP_NUM_DAYS= ~DupNoOfDays~ ,DUP_PAY_CRITERIA= ~dupCriteria~ WHERE LINE_OF_BUS_CODE= ~LobCode~";
                DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams);
                return GetDuplicateClaimCriteriaList(dupCriteriaSelected, dupNoOfDays, objUserLogin, configKeys, connectionStringKeys);
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveDupNoOfDays.Error", objUserLogin.ClientId), p_objEx);
            }
        }

		internal List<IDictionary<string, object>> SaveDuplicatePolicyCriteria(int lobCode, int polDupCriteriaSelected, int polDupNoOfDays, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                dictParams.Add("LobCode", lobCode);
                dictParams.Add("PolicyDupNoOfDays", polDupNoOfDays);
                dictParams.Add("PolDupCriteria", polDupCriteriaSelected);
                string sql = "UPDATE SYS_PARMS_LOB SET POL_DUP_NUM_DAYS = ~PolicyDupNoOfDays~ ,POL_DUP_CLM_CRITERIA= ~PolDupCriteria~ WHERE LINE_OF_BUS_CODE= ~LobCode~";
                DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams);
                return GetPolicyDuplicateCriteriaList(polDupCriteriaSelected, polDupNoOfDays, objUserLogin, configKeys, connectionStringKeys);
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveDupNoOfDays.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        private List<IDictionary<string, object>> GetDuplicateClaimCriteriaList(int selectedDupCriteria, int dupNoOfDays, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            Dictionary<string, string> resoureItem = new Dictionary<string, string>();
            dynamic objItem;
            int pageId = 575;

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "dupClaimCriteria", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "dupClaimCriteria_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupClaimCriteria_option2":
                        objItem.value = 1;
                        if (objItem.value == selectedDupCriteria)
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        else
                            objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupClaimCriteria_option3":
                        objItem.value = 2;
                        if (objItem.value == selectedDupCriteria)
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        else
                            objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupClaimCriteria_option4":
                        objItem.value = 3;
                        if (objItem.value == selectedDupCriteria)
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        else
                            objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupClaimCriteria_option5":
                        objItem.value = 4;
                        if (objItem.value == selectedDupCriteria)
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        else
                            objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
            return lstItem;
        }

        private List<IDictionary<string, object>> GetPolicyDuplicateCriteriaList(int selectedDupCriteria, int dupNoOfDays, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            Dictionary<string, string> resoureItem = new Dictionary<string, string>();
            dynamic objItem;
            int pageId = 575;

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "polClaimDuplicateCriteria", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "polClaimDuplicateCriteria_option1":
                        objItem.value = 0;
                        if (objItem.value == selectedDupCriteria)
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        else
                            objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
            return lstItem;
        }
    }
}
