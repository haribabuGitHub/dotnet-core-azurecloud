using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Data;
using Claims.Db;
using Claims.Cache;
using System.Text;
using Microsoft.Extensions.Configuration;
using Claims.ExceptionTypes;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Http;
using Ganss.XSS;
using Claims.Models;
using System.Xml;
using System.Collections;

namespace Claims.Common
{
    public static class CommonFunctions
    {
        private static CacheTable m_Cache = null;

        public enum StorageType
        {
            Temporary = 1,
            Permanent = 2
        }

        public enum FileType
        {
            None = 0,
            Import = 1,
            Attachment = 2

        }
        public enum ColorCodeNotesDiary : int
        {
            Notes = 1,
            Diary = 2
        }

        public static int InsertFileIntoDB(string sFileName, string sFilePath, string sConnectionString, int p_iClientId, StorageType objStorageType = StorageType.Temporary)
        {
            string p_sModuleName = string.Empty;
            FileType p_curFileType = FileType.None;
            int p_iRelatedId = 0;
            int iRowId = 0;
            ITempFileInterface objFile;
            Dictionary<string, string> parms;
            try
            {
                objFile = TempFileStorageFactory.CreateInstance(StorageTypeEnumeration.TempStorageType.Database);
                if (objFile != null)
                {
                    parms = new Dictionary<string, string>
                    {
                        { "filename", sFileName },
                        { "ConnString", sConnectionString },
                    };
                    if (objStorageType == StorageType.Permanent) //mbahl3
                    {
                        parms.Add("StorageType", "Permanent");

                    }
                    parms.Add("ModuleName", p_sModuleName);
                    parms.Add("DocumentType", p_curFileType.ToString());
                    parms.Add("RelatedId", p_iRelatedId.ToString());
                    FileStream stream = new FileStream(sFilePath, FileMode.Open, FileAccess.Read);
                    FileStorageOutPut fileStorageOutPut = objFile.Add(parms, stream);
                    iRowId = fileStorageOutPut.RowId;
                }

            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.InsertTempFileIntoDB", p_iClientId), p_objEx);
            }
            return iRowId;
        }
        public static string GetPIIncludedRoles(string p_connString, string sPiParentTableName, bool bOnlyOtherRolesNeeded, bool isAddNew, bool bIncludeOrgHierarchy = false)
        {

            string sbSql = string.Empty;
            StringBuilder sList = new StringBuilder();
            sbSql = " SELECT G.SYSTEM_TABLE_NAME PARENT_COMPONENT, GT.TABLE_ID EXCLUDED_ID " +
                               " FROM CODE_X_CODE CXC " +
                               " INNER JOIN GLOSSARY G ON G.TABLE_ID = CXC.CODE1 " +
                               " INNER JOIN GLOSSARY GT ON GT.TABLE_ID = CXC.CODE2 " +
                               " INNER JOIN CODES C ON C.CODE_ID = CXC.REL_TYPE_CODE ";
            if (!isAddNew)
            {
                sbSql = sbSql + " WHERE C.SHORT_CODE = 'RCCRT' ";
            }
            else
            {

                sbSql = sbSql + " WHERE C.SHORT_CODE = 'RCCRTN' ";
            }
            Dictionary<string, string> parms = new Dictionary<string, string>
                        {
                            { "SPiParentTableName", sPiParentTableName.ToUpper() },
                        };

            if (bOnlyOtherRolesNeeded)
                sbSql = string.Concat(sbSql, " AND GT.SYSTEM_TABLE_NAME NOT IN ('EMPLOYEES', 'DRIVERS', 'MEDICAL_STAFF', 'PHYSICIANS', 'PATIENTS', 'WITNESS') ");



            sbSql = string.Concat(sbSql, " AND CXC.DELETED_FLAG = 0 " +
                            " AND UPPER(G.SYSTEM_TABLE_NAME) = ~SPiParentTableName~" +
                            " ORDER BY G.SYSTEM_TABLE_NAME ");


            using (DbReader objReader = DbFactory.ExecuteReader(p_connString, sbSql.ToString(), parms))
            {
                while (objReader.Read())
                {
                    if (sList.ToString() == "")
                        sList.Append(objReader.GetValue("EXCLUDED_ID"));
                    else
                    {
                        sList.Append(",");
                        sList.Append(objReader.GetValue("EXCLUDED_ID"));
                    }
                }

                return sList.ToString();
            }
        }

        public static string HTMLCustomEncode(string inputString)
        {
            string encodedString = System.Web.HttpUtility.HtmlEncode(inputString);
            while (encodedString.Contains("&amp;"))
                encodedString = encodedString.Replace("&amp;", "&");

            return encodedString;
        }

        /// <summary>
        /// Function Returns the File Path by Combining the Client Name
        /// </summary>
        /// <param name="p_iClientId">Client Id</param>
        /// <param name="sClientName">Client Name</param>
        /// <returns></returns>
   		public static string GetFormatFilePath(int p_iClientId, string sClientName, string p_sKey, IConfiguration appConfigKeys)
        {
            try
            {
                RMConfigurator objRMConfig = new RMConfigurator(appConfigKeys);
                if (!string.IsNullOrEmpty(sClientName))
                {
                    return RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, p_sKey) + @"\" + sClientName + @"\";
                }
                else
                {
                    return RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, p_sKey) + @"\";
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetEOBDetailedInformation.Error", p_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Gets the value of specified Key from config file
        /// </summary>
        /// <param name="p_sTagName">Tag Name whose value to be fetched</param>
        /// <returns>Value from config file</returns>
   		public static string GetValueFromConfigFile(string p_sTagName, string p_sConnectionString, int p_iClientId, string p_sSectionName, IConfiguration appConfigKeys)
        {
            try
            {
                return RMConfigurationManager.GetNameValueSectionSettings(p_sSectionName, p_sConnectionString, p_iClientId, appConfigKeys)[p_sTagName];
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.GetEOBDetailedInformation.Error", p_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Function for retreive file data from database.
        /// </summary>
        /// <param name="sFileName"></param>
        /// <param name="sConnectionString"></param>
        /// <returns></returns>
        public static MemoryStream RetreiveTempFileFromDB(IConfiguration configKeys, string sFileName, string sConnectionString, int p_iClientId,
            StorageType objStorageType = StorageType.Temporary, string p_sFilter = "") //mbahl3 
        {
            MemoryStream objMemoryStream = null;
            bool bCloudDeployed = false;
            string sCloudTempLocation = string.Empty;
            StorageTypeEnumeration.TempStorageType enumStoageType;

            GetCloudSetting(ref bCloudDeployed, ref sCloudTempLocation, configKeys);//RMA-57212

            try
            {
                if (bCloudDeployed)
                {
                    enumStoageType = (StorageTypeEnumeration.TempStorageType)Enum.Parse(typeof(StorageTypeEnumeration.TempStorageType), sCloudTempLocation);
                    ITempFileInterface objFile = TempFileStorageFactory.CreateInstance(enumStoageType);
                    if (objFile != null)
                    {
                        Dictionary<string, string> parms = new Dictionary<string, string>();

                        // npadhy RMACLOUD-2418 - ISO Compatible with Cloud
                        // If the Filter is not coming then use the FileName as Filter
                        // Otherwise use the filter being passed
                        if (p_sFilter == string.Empty)
                            parms.Add("sqlFilter", string.Format("FILENAME= '{0}'", sFileName));
                        else
                            parms.Add("sqlFilter", p_sFilter);
                        parms.Add("ConnString", sConnectionString);

                        if (objStorageType == StorageType.Permanent) //mbahl3
                        {
                            parms.Add("StorageType", "Permanent");

                        }

                        byte[] bFileContent = objFile.Get(parms);
                        if (bFileContent != null) // Add by ksingh50 for avoid error if file does not available.
                            objMemoryStream = new MemoryStream(bFileContent);
                    }
                }
                return objMemoryStream;

            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.RetreiveTempFileFromDB", p_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Overloaded function for passing byte[]
        /// </summary>
        /// <param name="sFileName"></param>
        /// <param name="sConnectionString"></param>
        /// <param name="p_iClientId"></param>
        /// <param name="objStorageType"></param>
        /// <param name="p_sModuleName"></param>
        /// <param name="p_curFileType"></param>
        /// <param name="p_iRelatedId"></param>
        /// <param name="file"></param>
        public static void InsertTempFileIntoDB(Dictionary<string, object> parameters,
           StorageType objStorageType = StorageType.Permanent, string p_sModuleName = "", FileType p_curFileType = FileType.None, int p_iRelatedId = 0, byte[] file = null)
        {
            IConfiguration configKeys = parameters["configuration"] as IConfiguration;
            string sFileName = parameters["filename"] as string;
            string sConnectionString = parameters["connectionstring"] as string;
            int p_iClientId = (int)parameters["clientid"];
            bool bCloudDeployed = false;
            string sCloudTempLocation = string.Empty;
            StorageTypeEnumeration.TempStorageType enumStoageType;

            GetCloudSetting(ref bCloudDeployed, ref sCloudTempLocation, configKeys);//RMA-57212

            try
            {
                if (bCloudDeployed)
                {
                    enumStoageType = (StorageTypeEnumeration.TempStorageType)Enum.Parse(typeof(StorageTypeEnumeration.TempStorageType), sCloudTempLocation);
                    ITempFileInterface objFile = TempFileStorageFactory.CreateInstance(enumStoageType);
                    if (objFile != null)
                    {
                        Dictionary<string, string> parms = new Dictionary<string, string>
                        {
                            { "filename", sFileName },
                            { "ConnString", sConnectionString }
                        };
                        if (objStorageType == StorageType.Permanent)
                        {
                            parms.Add("StorageType", "Permanent");

                        }
                        parms.Add("ModuleName", p_sModuleName);
                        parms.Add("DocumentType", p_curFileType.ToString());
                        parms.Add("RelatedId", p_iRelatedId.ToString());

                        objFile.Add(parms, file);
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.InsertTempFileIntoDB", p_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Function for getting Cloud setting for web.config
        /// </summary>
        /// <param name="bCloudDeployed"></param>
        /// <param name="sCloudTempLocation"></param>
        public static void GetCloudSetting(ref bool bCloudDeployed, ref string sCloudTempLocation, IConfiguration configKeys)//RMA-57212
        {
            bCloudDeployed = configKeys.GetValue<bool>("CloudDeployed");
            sCloudTempLocation = configKeys.GetValue<string>("CloudTempLocation");
        }

        public class CacheTable
        {
            private readonly int m_iClientId = 0;

            readonly CacheCommonFunctions objCacheCommonFunctions;

            public CacheTable(int p_iClientId, IConfiguration configJson)
            {
                m_iClientId = p_iClientId;
                objCacheCommonFunctions = new CacheCommonFunctions(configJson);
            }
            public object this[string sKey]
            {
                get { return objCacheCommonFunctions.RetreiveValueFromCache<object>(String.Format("$$|MC|$$_{0}", sKey), m_iClientId); }
                set { objCacheCommonFunctions.UpdateValue2Cache<object>(String.Format("$$|MC|$$_{0}", sKey), m_iClientId, value); }
            }
            public bool ContainsKey(object sKey)
            {
                return objCacheCommonFunctions.CheckIfKeyExists(String.Format("$$|MC|$$_{0}", sKey), m_iClientId);
            }
            public void Add(object sKey, object objValue)
            {
                try { objCacheCommonFunctions.AddValue2Cache<object>(String.Format("$$|MC|$$_{0}", sKey), m_iClientId, objValue); }
                // Don't throw exception in case of failure.
                catch
                {
                    // Don't throw exception in case of failure.
                }
            }
            public void Remove(object sKey)
            {
                try
                {
                    objCacheCommonFunctions.RemoveValueFromCache($"$$|MC|$$_{sKey}", m_iClientId);
                }
                // Don't throw exception in case of failure.
                catch
                {
                    // Don't throw exception in case of failure.
                }
            }
        }

        public enum CurrencyTypeSelected
        {
            None = 1,
            BaseCurrencyTypeSelected = 2,
            ClaimCurrencyTypeSelected = 3,
            PolicyCurrencyTypeSelected = 4,
            All = 5
        }

        public enum NavFormType
        {
            None = 1,
            Reserve = 2,
            Claim = 3,
            Funds = 4,
            Auto = 5,
            PolicyCurrencyCode = 6
        }

        /// <summary>
        /// Func For Remove Exponential Value
        /// </summary>
        /// <param name="length">Amount</param>
        /// <returns>Non Exponential Amt</returns>
        public static double RemoveExponentialVal(double amount)
        {
            if (Math.Abs(amount) < 0.000001)
                amount = 0d;

            return amount;
        }

        /// <summary>
        // This function verifies whether assembly name (passed as argument) was called or not, after ProcessRequest() funtion of RiskmasterService assembly
        // For example, When argument passed is "Scripting", then function verifies whether Custom Script is calling assembly or not.
        /// <summary>
        public static bool CheckCallingStack(string Key)
        {
            StackTrace stackTrace = new StackTrace();
            StackFrame[] frames = stackTrace.GetFrames();
            string sServiceAssembly = "RiskmasterService";

            var script = frames.FirstOrDefault(s => s.GetMethod().DeclaringType.Assembly.ToString().Contains(Key) || s.GetMethod().DeclaringType.Assembly.ToString().Contains(sServiceAssembly));
            return script.GetMethod().DeclaringType.Assembly.ToString().Contains(Key);
        }


        public static string ConvertCurrencyByShortCodeFormat(int iCurrencyCode, double dAmt, string p_sConnString, int p_iClientId)
        {
            string sRet = string.Empty;
            string sCurrDesc = string.Empty;
            string sCurrShortCode = string.Empty;


            if (iCurrencyCode > 0)
            {
                DataSet dsCurr = DbFactory.GetDataSet(p_sConnString, "SELECT CODE_DESC,SHORT_CODE FROM CODES_TEXT WHERE CODE_ID=" + iCurrencyCode.ToString(), p_iClientId);
                if (dsCurr != null && dsCurr.Tables[0].Rows.Count != 0)
                {
                    sCurrDesc = dsCurr.Tables[0].Rows[0][0].ToString();
                    sCurrShortCode = dsCurr.Tables[0].Rows[0][1].ToString();
                }

                if (!string.IsNullOrEmpty(sCurrDesc.ToString()))
                {
                    string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCurrDesc.ToString().Split('|')[1]);
                    sRet = string.Format("{0:c} ", dAmt);
                    NumberFormatInfo format = new CultureInfo(System.Threading.Thread.CurrentThread.CurrentCulture.Name).NumberFormat;
                    sCurrShortCode = sCurrShortCode.Replace(format.CurrencySymbol, "");
                    sCurrShortCode += " ";
                    sRet = sRet.Replace(format.CurrencySymbol, sCurrShortCode);
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCulture);
                }
            }
            return sRet;
        }

        public static string ConvertByCurrencyCode(int iCurrCode, double p_dAmt, string p_sConnString, int p_iClientId, IConfiguration configJson)
        {
            string sRet = string.Format("{0:c}", p_dAmt);
            string sKey = string.Format("CUL_{0}", iCurrCode);
            if (m_Cache is null)
            {
                m_Cache = new CacheTable(p_iClientId, configJson);
            }

            object sCulture;
            if (m_Cache.ContainsKey(sKey))
            {
                sCulture = m_Cache[sKey];
            }
            else
            {
                sCulture = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iCurrCode);
                m_Cache.Add(sKey, sCulture);
            }
            // akaushik5 Changed for MITS 35846 Ends

            string sCurrCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
            if (!string.IsNullOrEmpty(Convert.ToString(sCulture)))
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(Convert.ToString(sCulture).Split('|')[1]);
                sRet = string.Format("{0:c}", p_dAmt);
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCurrCulture);
            }
            return sRet;
        }

        /// <summary>
        /// Created By: Deb Jena
        /// </summary>
        /// <param name="iGlobalId">Any Global Unique ID</param>
        /// <param name="dAmt">Amount to be converted to other currency</param>
        /// <param name="eNavType">Navigation Type</param>
        /// <param name="p_sConnString">Main DB Connection</param>
        /// <returns></returns>
        public static string ConvertCurrency(int iGlobalId, double dAmt, NavFormType eNavType, string p_sConnString, int p_iClientId, IConfiguration configJson)
        {
            string sRet = string.Format("{0:c}", dAmt);
            switch (eNavType)
            {
                case NavFormType.None:
                    sRet = ConvertCurrencyForNone(dAmt, p_sConnString, sRet);
                    break;
                case NavFormType.Reserve:
                    sRet = ConvertCurrencyForReserve(iGlobalId, dAmt, p_sConnString, sRet);
                    break;
                case NavFormType.PolicyCurrencyCode:  //Payal RMA:17184 Starts
                    sRet = ConvertCurrencyForPolicyCurrencyCode(iGlobalId, dAmt, p_sConnString, sRet);
                    break;
                case NavFormType.Auto:
                    sRet = ConvertCurrencyForAuto(iGlobalId, dAmt, p_sConnString, sRet);
                    break;
                case NavFormType.Claim:
                    sRet = ConvertCurrencyForClaim(iGlobalId, dAmt, p_sConnString, sRet);
                    break;
                case NavFormType.Funds:
                    sRet = ConvertCurrencyForFunds(iGlobalId, dAmt, p_sConnString, p_iClientId, configJson, sRet);
                    break;
            }
            return sRet;
        }

        private static string ConvertCurrencyForFunds(int iGlobalId, double dAmt, string p_sConnString, int p_iClientId, IConfiguration configJson, string sRet)
        {
            string sKey = string.Format("CLAIMCURRCODE_{0}", iGlobalId);
            object iFClaimCurrCode;
            m_Cache ??= new CacheTable(p_iClientId, configJson);

            if (m_Cache.ContainsKey(sKey))
            {
                iFClaimCurrCode = m_Cache[sKey];
            }
            else
            {
                iFClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT PMT_CURRENCY_CODE FROM FUNDS WHERE TRANS_ID=" + iGlobalId);
                m_Cache.Add(sKey, iFClaimCurrCode);
            }
            if (Convert.ToInt32(iFClaimCurrCode) > 0)
            {
                sKey = string.Format("CODEDESC_{0}", iFClaimCurrCode);
                object sClaimCurr;
                if (m_Cache.ContainsKey(sKey))
                {
                    sClaimCurr = m_Cache[sKey];
                }
                else
                {
                    sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iFClaimCurrCode.ToString());
                    m_Cache.Add(sKey, sClaimCurr);
                }
                string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                    sRet = string.Format("{0:c}", dAmt);
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCulture);
                }
            }

            return sRet;
        }

        private static string ConvertCurrencyForClaim(int iGlobalId, double dAmt, string p_sConnString, string sRet)
        {
            object iCClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT CLAIM_CURR_CODE FROM CLAIM WHERE CLAIM_ID=" + iGlobalId);
            if (Convert.ToInt32(iCClaimCurrCode) > 0)
            {
                object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iCClaimCurrCode.ToString());
                string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                    sRet = string.Format("{0:c}", dAmt);
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCulture);
                }
            }

            return sRet;
        }

        private static string ConvertCurrencyForAuto(int iGlobalId, double dAmt, string p_sConnString, string sRet)
        {
            object iAClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT PMT_CURRENCY_CODE FROM FUNDS_AUTO WHERE AUTO_TRANS_ID=" + iGlobalId);
            if (Convert.ToInt32(iAClaimCurrCode) > 0)
            {
                object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iAClaimCurrCode.ToString());
                string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                    sRet = string.Format("{0:c}", dAmt);
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCulture);
                }
            }

            return sRet;
        }

        private static string ConvertCurrencyForPolicyCurrencyCode(int iGlobalId, double dAmt, string p_sConnString, string sRet)
        {
            object iPolicyCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT CURRENCY_CODE FROM POLICY WHERE POLICY_ID IN (SELECT PRIMARY_POLICY_ID FROM CLAIM WHERE CLAIM_ID= " + iGlobalId + ")");
            if (Convert.ToInt32(iPolicyCurrCode) > 0)
            {
                object sPolicyCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iPolicyCurrCode.ToString());
                string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                if (!string.IsNullOrEmpty(sPolicyCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sPolicyCurr.ToString().Split('|')[1]);
                    sRet = string.Format("{0:c}", dAmt);
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCulture);
                }
            }

            return sRet;
        }

        private static string ConvertCurrencyForReserve(int iGlobalId, double dAmt, string p_sConnString, string sRet)
        {
            object iRClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT CLAIM_CURR_CODE FROM CLAIM WHERE CLAIM_ID=" + iGlobalId);
            if (Convert.ToInt32(iRClaimCurrCode) > 0)
            {
                object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iRClaimCurrCode.ToString());
                string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                    sRet = string.Format("{0:c}", dAmt);
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCulture);
                }
            }

            return sRet;
        }

        private static string ConvertCurrencyForNone(double dAmt, string p_sConnString, string sRet)
        {
            object iBaseCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT STR_PARM_VALUE  FROM PARMS_NAME_VALUE WHERE PARM_NAME='BASE_CURRENCY_CODE'");
            if (Convert.ToInt32(iBaseCurrCode) > 0)
            {
                object sBaseCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iBaseCurrCode.ToString());
                string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                if (!string.IsNullOrEmpty(sBaseCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sBaseCurr.ToString().Split('|')[1]);
                    sRet = string.Format("{0:c}", dAmt);
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCulture);
                }
            }

            return sRet;
        }

        public static bool CheckFinancialKeySetupForCarrier(string sConnectionString, string sFormName)
        {
            int iLOBCode = 0;
            bool bCarrier = false;
            if (sFormName.Equals("claimgc.xml") || sFormName.Equals("claimpc.xml") || sFormName.Equals("claimva.xml") || sFormName.Equals("claimwc.xml") || sFormName.Equals("claimhc.xml") || sFormName.Equals("claimdi.xml"))
            {
                switch (sFormName)
                {
                    case "claimgc.xml":
                        iLOBCode = 241;
                        break;
                    case "claimpc.xml":
                        iLOBCode = 845;
                        break;
                    case "claimva.xml":
                        iLOBCode = 242;
                        break;
                    case "claimwc.xml":
                        iLOBCode = 243;
                        break;
                    case "claimhc.xml":
                        iLOBCode = 847;
                        break;
                    case "claimdi.xml":
                        iLOBCode = 844;
                        break;
                }
                object objCount = DbFactory.ExecuteScalar(sConnectionString, string.Format("SELECT 1 FROM FINANCIAL_KEY WHERE LOB_CODE = {0} and INC_POL_COVERAGE != 0", iLOBCode));
                if (iLOBCode != 0 && objCount != null && objCount != System.DBNull.Value && Conversion.CastToType<Int32>(objCount.ToString(), out _) > 0)
                {
                    bCarrier = true;
                }
            }
            return bCarrier;
        }

        public static string GetCulture(int iGlobalId, NavFormType eNavType, string p_sConnString)
        {
            string sCulture = string.Empty;
            switch (eNavType)
            {
                case NavFormType.None:
                    sCulture = GetCultureForNone(p_sConnString, sCulture);
                    break;
                case NavFormType.Reserve:
                    sCulture = GetCultureForReserve(iGlobalId, p_sConnString, sCulture);
                    break;
                case NavFormType.PolicyCurrencyCode:  //Payal RMA:17184
                    sCulture = GetCultureForPolicyCurrencyCode(iGlobalId, p_sConnString, sCulture);
                    break;
                case NavFormType.Auto:
                    sCulture = GetCultureForAuto(iGlobalId, p_sConnString, sCulture);
                    break;
                case NavFormType.Claim:
                    sCulture = GetCultureForClaim(iGlobalId, p_sConnString, sCulture);
                    break;
                case NavFormType.Funds:
                    sCulture = GetCultureForFunds(iGlobalId, p_sConnString, sCulture);
                    break;
            }
            return sCulture;
        }

        private static string GetCultureForFunds(int iGlobalId, string p_sConnString, string sCulture)
        {
            object iFClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT PMT_CURRENCY_CODE FROM FUNDS WHERE TRANS_ID=" + iGlobalId);
            if (Convert.ToInt32(iFClaimCurrCode) > 0)
            {
                object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iFClaimCurrCode.ToString());

                if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                    sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                }
            }

            return sCulture;
        }

        private static string GetCultureForClaim(int iGlobalId, string p_sConnString, string sCulture)
        {
            object iCClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT CLAIM_CURR_CODE FROM CLAIM WHERE CLAIM_ID=" + iGlobalId);
            if (Convert.ToInt32(iCClaimCurrCode) > 0)
            {
                object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iCClaimCurrCode.ToString());

                if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                    sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                }
            }

            return sCulture;
        }

        private static string GetCultureForAuto(int iGlobalId, string p_sConnString, string sCulture)
        {
            object iAClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT PMT_CURRENCY_CODE FROM FUNDS_AUTO WHERE AUTO_TRANS_ID=" + iGlobalId);
            if (Convert.ToInt32(iAClaimCurrCode) > 0)
            {
                object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iAClaimCurrCode.ToString());
                if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                    sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                }
            }

            return sCulture;
        }

        private static string GetCultureForPolicyCurrencyCode(int iGlobalId, string p_sConnString, string sCulture)
        {
            object iPolicyCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT POLICY_CURR_CODE FROM  RESERVE_CURRENT WHERE POLICY_CURR_CODE <> 0 AND CLAIM_ID=" + iGlobalId);
            if (Convert.ToInt32(iPolicyCurrCode) > 0)
            {
                object sPolicyCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iPolicyCurrCode.ToString());
                if (!string.IsNullOrEmpty(sPolicyCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sPolicyCurr.ToString().Split('|')[1]);
                    sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                }
            }

            return sCulture;
        }

        private static string GetCultureForReserve(int iGlobalId, string p_sConnString, string sCulture)
        {
            object iRClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT CLAIM_CURR_CODE FROM  RESERVE_CURRENT WHERE CLAIM_CURR_CODE <> 0 AND CLAIM_ID=" + iGlobalId);
            if (Convert.ToInt32(iRClaimCurrCode) > 0)
            {
                object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iRClaimCurrCode.ToString());
                if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                    sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                }
            }

            return sCulture;
        }

        private static string GetCultureForNone(string p_sConnString, string sCulture)
        {
            object iBaseCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT STR_PARM_VALUE  FROM PARMS_NAME_VALUE WHERE PARM_NAME='BASE_CURRENCY_CODE'");
            if (Convert.ToInt32(iBaseCurrCode) > 0)
            {
                object sBaseCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iBaseCurrCode.ToString());
                if (!string.IsNullOrEmpty(sBaseCurr.ToString()))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sBaseCurr.ToString().Split('|')[1]);
                    sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;

                }
            }

            return sCulture;
        }

        public static double ExchangeRateSrc2Dest(int iSourceCurrCode, int iDestCurrCode, string p_sConnString, int p_iClientId, IConfiguration configJson)
        {
            try
            {
                if (IsUseMultiCurrency(p_sConnString, p_iClientId, configJson) != 0)
                {
                    if (iSourceCurrCode == 0)
                        iSourceCurrCode = GetBaseCurrencyCode(p_sConnString);
                    if (iDestCurrCode == 0)
                        iDestCurrCode = GetBaseCurrencyCode(p_sConnString);

                    if (iSourceCurrCode == iDestCurrCode)
                    {
                        return 1;
                    }

                    return GetExchangeRate(iSourceCurrCode, iDestCurrCode, p_sConnString, p_iClientId);
                }
                else
                {
                    return 1;
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.ExchangeRateError", p_iClientId), e);
            }
        }

        public static int GetBaseCurrencyCode(string sConnString)
        {
            object oBaseCurrCode = DbFactory.ExecuteScalar(sConnString, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='BASE_CURRENCY_CODE'");
            return int.Parse(Conversion.ConvertObjToStr(oBaseCurrCode));
        }

        /// <summary>
        /// Prepares the query for fetching the codes based on the language code of the user who has logged in.
        /// </summary>
        /// Created by Amandeep Kaur 24/12/2012
        /// <returns>XmlDocument</returns>
        public static StringBuilder PrepareMultilingualQuery(string p_sSQL, string p_sTableName, int p_iLangCode, IConfiguration configJson)
        {
            StringBuilder sReturn = new StringBuilder();
            string sBaseLangCode = configJson.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0];
            int iIndex = p_sSQL.IndexOf("ORDER BY");
            string p_sSQLNew = string.Empty;
            string sGroupCmd = string.Empty;
            string[] arrOrderByQueries = null;
            string sOrderBy = string.Empty;
            string sOrderByQuery = string.Empty;
            int iOrderIndex = -1;
            p_sSQLNew = p_sSQL;
            if (iIndex > 0)
            {
                string sOrderByCmd = p_sSQL[iIndex..];
                p_sSQL = p_sSQL.Replace(sOrderByCmd, "");

                if (!string.IsNullOrEmpty(sOrderByCmd))
                {
                    arrOrderByQueries = sOrderByCmd.Split(',');
                    int i = 1;
                    foreach (string sQuery in arrOrderByQueries)
                    {
                        sOrderByQuery = sQuery.Replace("ORDER BY", "");
                        sOrderByQuery = sOrderByQuery.Trim();
                        iOrderIndex = p_sSQL.IndexOf(sOrderByQuery, 0);
                        sOrderByQuery = p_sSQL.Substring(iOrderIndex, sOrderByQuery.Length);
                        p_sSQL = p_sSQL.Remove(iOrderIndex, sOrderByQuery.Length);
                        p_sSQL = p_sSQL.Insert(iOrderIndex, sOrderByQuery + " CODE" + i);
                        sOrderBy = $"{sOrderBy}{sQuery.Replace(sOrderByQuery, " CODE" + i)},";
                        i++;
                    }
                }
                p_sSQLNew = p_sSQL;
            }
            int iGpByIndex = p_sSQL.IndexOf("GROUP BY");
            if (iGpByIndex > 0)
            {
                sGroupCmd = p_sSQLNew[iGpByIndex..];
                p_sSQLNew = p_sSQLNew.Replace(sGroupCmd, "");
            }
            if (!p_sTableName.Contains(','))
            {
                sReturn.Append(p_sSQL.Replace("1033", p_iLangCode.ToString()) + " UNION " + p_sSQLNew.Replace("1033", sBaseLangCode) + @" AND CODES.CODE_ID NOT IN (SELECT CODES.CODE_ID FROM CODES INNER JOIN CODES_TEXT
                                          ON CODES.CODE_ID = CODES_TEXT.CODE_ID WHERE CODES.TABLE_ID = (SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '" + p_sTableName + "') AND CODES_TEXT.LANGUAGE_CODE = " + p_iLangCode.ToString() + ")");
            }
            else
            {
                sReturn.Append(p_sSQL.Replace("1033", p_iLangCode.ToString()) + " UNION " + p_sSQLNew.Replace("1033", sBaseLangCode) + @" AND CODES.CODE_ID NOT IN (SELECT CODES.CODE_ID FROM CODES INNER JOIN CODES_TEXT
                                          ON CODES.CODE_ID = CODES_TEXT.CODE_ID WHERE CODES.TABLE_ID IN (SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME IN ( " + p_sTableName + " ) ) AND CODES_TEXT.LANGUAGE_CODE = " + p_iLangCode.ToString() + ")");
            }
            if (iGpByIndex > 0)
            {
                sReturn.Append(sGroupCmd);
            }
            if (iIndex > 0)
            {
                string sComma = sOrderBy.Substring(sOrderBy.Length - 1, 1);
                if (!string.IsNullOrEmpty(sComma))
                {
                    sOrderBy = sOrderBy[0..^1];
                }
                sReturn.Append(sOrderBy);
            }

            return sReturn;
        }

        /// <summary>
        ///  Log message if debug mode is enabled.
        /// </summary>
        /// <param name="message">Message to be write on console</param>
        /// <param name="inSameLine">If true current and next message will be print in same line.</param>
        /// <param name="objConsoleColor"></param>
        /// <param name="bIsDebugMode"></param>
        public static void DebugModeLog(string message, bool inSameLine = false, ConsoleColor objConsoleColor = ConsoleColor.White, bool bIsDebugMode = false)
        {
            if (bIsDebugMode)
            {
                Console.ForegroundColor = objConsoleColor;
                if (!inSameLine)
                {
                    Console.WriteLine(message);
                }
                else
                {
                    Console.Write(message);
                }
                Console.ForegroundColor = ConsoleColor.White;
            }
        }

        public static string GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE PolicySystemTypeInd)
        {
            return PolicySystemTypeInd switch
            {
                Constants.POLICY_SYSTEM_TYPE.POINT => "POINT",
                Constants.POLICY_SYSTEM_TYPE.INTEGRAL => "INTEGRAL",
                Constants.POLICY_SYSTEM_TYPE.STAGING => "STAGING",
                Constants.POLICY_SYSTEM_TYPE.CLCSA => "CLCSA",
                Constants.POLICY_SYSTEM_TYPE.RMA => "RMA INTERNAL",
                _ => string.Empty,
            };
        }

        /// <summary>
        /// Update the error message according to the language code
        /// </summary>
        /// <param name="p_sKeyValue"></param>
        /// <param name="p_sLangCode"></param>
        /// <returns></returns>
        public static string FilterBusinessMessage(string p_sKeyValue, string p_sLangCode, IConfiguration configJson)
        {
            string[] sDataSeparator = { "~*~" };
            string[] ArrErrMsg = p_sKeyValue.Split(sDataSeparator, StringSplitOptions.None);
            string sReturnMsg = string.Empty;
            string sKeyId = string.Empty;
            try
            {
                if (!p_sKeyValue.Contains("|^|"))
                {
                    return p_sKeyValue;
                }
                string sLangCode = p_sLangCode;
                foreach (string s in ArrErrMsg)
                {
                    if (s.Contains(sLangCode))
                    {
                        sReturnMsg = s;
                        break;
                    }
                }
                if (string.IsNullOrEmpty(sReturnMsg))
                {
                    sLangCode = configJson.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0].ToString();
                    foreach (string s in ArrErrMsg)
                    {
                        if (s.Contains(sLangCode))
                        {
                            sReturnMsg = s;
                            break;
                        }
                    }
                }
                string[] sLangSeparator = { sLangCode };
                string[] sArr = sReturnMsg?.Split(sLangSeparator, StringSplitOptions.None);
                if (sArr?.Length > 1)
                {
                    sKeyId = sArr[0].Replace("|^|", "");
                    sReturnMsg = sArr[^1].Replace("|^|", "");
                }

            }
            catch (Exception)
            {
                // Don't throw exception in case of failure. 
            }
            return (!string.IsNullOrEmpty(sKeyId) ? sReturnMsg : p_sKeyValue);
        }

        /// <summary>
        /// Update the error message according to the base language code 
        /// </summary>
        /// <param name="p_sKeyValue"></param>
        /// <returns></returns>
        public static string FilterBusinessMessage(string p_sKeyValue, IConfiguration configJson)
        {
            try
            {
                string sBaseLangCode = configJson.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0].ToString();
                return FilterBusinessMessage(p_sKeyValue, sBaseLangCode, configJson);
            }
            catch
            {
                return p_sKeyValue;
            }
        }

        private static int IsUseMultiCurrency(string p_sConnString, int p_iClientId, IConfiguration configJson)
        {
            string sKey = String.Format("{0}_{1}", "UseMultiCurrency", p_sConnString);
            if (m_Cache != null && m_Cache.ContainsKey(sKey))
            {
                return Conversion.CastToType<int>(Conversion.ConvertObjToStr(m_Cache[sKey]), out _);
            }

            return GetMultiCurrencyValue(p_sConnString, sKey, p_iClientId, configJson);
        }

        private static int GetMultiCurrencyValue(string p_sConnString, string sKey, int p_iClientId, IConfiguration configJson)
        {
            int iReturnValue = 0;
            if (m_Cache == null)
            {
                m_Cache = new CacheTable(p_iClientId, configJson);
            }
            object oUseMultiCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_MULTI_CURRENCY'");
            if (oUseMultiCurr != null)
            {
                m_Cache.Add(sKey, oUseMultiCurr);
                iReturnValue = Conversion.CastToType<int>(Conversion.ConvertObjToStr(oUseMultiCurr), out _);
            }
            return iReturnValue;
        }

        private static double GetExchangeRate(int iSourceCurrCode, int iDestCurrCode, string p_sConnString, int p_iClientId)
        {

            object oExhRate = DbFactory.ExecuteScalar(p_sConnString, string.Format("SELECT EXCHANGE_RATE FROM CURRENCY_RATE WHERE SOURCE_CURRENCY_CODE={0} AND DESTINATION_CURRENCY_CODE={1}", iSourceCurrCode, iDestCurrCode));
            if (oExhRate == null || Convert.ToDouble(oExhRate) == 0)
            {
                object oSrcCurr = DbFactory.ExecuteScalar(p_sConnString, string.Format("SELECT SHORT_CODE FROM CODES_TEXT WHERE CODE_ID={0}", iSourceCurrCode));
                object oDestCurr = DbFactory.ExecuteScalar(p_sConnString, string.Format("SELECT SHORT_CODE FROM CODES_TEXT WHERE CODE_ID={0}", iDestCurrCode));
                throw new RMAppException(string.Format(Globalization.GetString("CommonFunctions.ExchangeRateError", p_iClientId), Conversion.ConvertObjToStr(oSrcCurr), Conversion.ConvertObjToStr(oDestCurr)));
            }
            else
            {
                return Conversion.ConvertObjToDouble(oExhRate, p_iClientId);
            }
        }

        public static string HTMLCustomDecode(string inputString)
        {
            string DecodedString = System.Web.HttpUtility.HtmlDecode(inputString);
            return DecodedString;
        }

        /// <summary>
        /// Create Element and set inner text.
        /// </summary>
        /// <param name="p_objParentNode">Parent node</param>
        /// <param name="p_sNodeName">Node Name</param>
        /// <param name="p_sText">Text</param>
        /// <param name="p_iPolicyId">Attribute name</param>
        public static void CreateAndSetElement(XmlElement p_objParentNode, string p_sNodeName, string p_sText, int p_iEntityTableId, int p_iClientId)
        {
            try
            {
                XmlElement objChildNode = null;
                CreateAndSetElement(p_objParentNode, p_sNodeName, p_sText, ref objChildNode, p_iClientId);
                objChildNode.SetAttribute("value", p_iEntityTableId.ToString());
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TODO", p_iClientId), p_objEx);
            }
        }
        /// <summary>
        /// Create Element and set inner text.
        /// </summary>
        /// <param name="p_objParentNode">Parent node</param>
        /// <param name="p_sNodeName">Node Name</param>
        /// <param name="p_sText">Text</param>
        /// <param name="p_objChildNode">Child Node</param>
        public static void CreateAndSetElement(XmlElement p_objParentNode, string p_sNodeName, string p_sText, ref XmlElement p_objChildNode, int p_iClientId)
        {
            try
            {
                CreateElement(p_objParentNode, p_sNodeName, ref p_objChildNode, p_iClientId);
                p_objChildNode.InnerText = p_sText;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TODO", p_iClientId), p_objEx);
            }
        }

        //hgupta30 RMA-54983 end
        /// <summary>
        /// Create Element
        /// </summary>
        /// <param name="p_objParentNode">Parent Node</param>
        /// <param name="p_sNodeName">Child Node Name</param>
        /// <param name="p_objChildNode">Child Node</param>
        public static void CreateElement(XmlElement p_objParentNode, string p_sNodeName, ref XmlElement p_objChildNode, int p_iClientId)
        {
            try
            {
                p_objChildNode = p_objParentNode.OwnerDocument.CreateElement(p_sNodeName);
                p_objParentNode.AppendChild(p_objChildNode);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TODO", p_iClientId), p_objEx);
            }
        }

        ///  //mbahl3 jira RMA-8486
        /// <summary>
        /// Scripting assembly overload for CreateClaimActivityLog
        /// </summary>     
        public static void CreateClaimActivityLog(string p_connString, string p_userName, string p_ClaimId, int p_ActType, string p_LogText)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                CreateClaimActivityLog(p_connString, p_userName, p_ClaimId, p_ActType, p_LogText, 0);
            }
            else
                throw new Exception("CreateClaimActivityLog" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486        
        /// <summary>
        /// Create the database entry for the claim activity log.
        /// </summary>
        /// <param name="p_connString">database connection string</param>
        /// <param name="p_userName">user id</param>
        /// <param name="p_ClaimId">claim id</param>
        /// <param name="p_ActType">activity type</param>
        /// <param name="p_LogText">Log text</param>
        public static void CreateClaimActivityLog(string p_connString, string p_userName, string p_ClaimId, int p_ActType, string p_LogText, int p_iClientId)
        {
            string sSql = string.Empty;
            DbConnection objConn = null;
            DbCommand objCommand = null;
            bool bInSuccess = false;
            try
            {

                string[] arrClaimIds = p_ClaimId.Split(',');
                for (int i = 0; i < arrClaimIds.Length; i++)
                {
                    objConn = DbFactory.GetDbConnection(p_connString);
                    objConn.Open();
                    objCommand = objConn.CreateCommand();
                    // TODO: Check Override Date.
                    sSql = string.Concat("INSERT INTO CLAIM_ACTIVITY_LOG(CLAIM_ID, ACTIVITY_TYPE_CODE, ADDED_BY_USER, DTTM_RCD_ADDED, LOG_TEXT) VALUES("
                                        , Conversion.CastToType<int>(arrClaimIds[i].ToString(), out bInSuccess), ",", p_ActType, ",'", p_userName, "',", Conversion.ToDbDateTime(Conversion.GetOverRideDate(p_iClientId, null, null)), ",'", p_LogText.Replace("'", "''"), "')");
                    objCommand.Parameters.Clear();
                    objCommand.CommandText = sSql;
                    objCommand.ExecuteNonQuery();
                }

            }
            catch (RMAppException p_objExp)
            {
                throw p_objExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CreateClaimActivityLog", p_iClientId),
                    p_objExp);
            }
            finally
            {
                if (objConn != null)
                {
                    if (objConn.State == System.Data.ConnectionState.Open)
                    {
                        objConn.Close();
                    }
                    objConn.Dispose();
                }
            }
        }

        public static void CreateLogForFASInterface(string p_connString, int iRowId, int p_iClaimId, int p_iClientId)
        {
            string sSql = string.Empty;
            DbConnection objConn = null;
            int iNextUniqueId = 0;

            try
            {
                objConn = DbFactory.GetDbConnection(p_connString);
                objConn.Open();
                if (iRowId == 0)
                {
                    iNextUniqueId = Utilities.GetNextUID(p_connString, "RMA_FAS_CLAIM_EXP", p_iClientId);
                    sSql = "INSERT INTO RMA_FAS_CLAIM_EXP (ROW_ID,CLAIM_ID,FAS_CLAIM_FLAG, DTTM_RCD_LAST_UPD) VALUES" + " (" + iNextUniqueId + "," + p_iClaimId + "," + 0 + "," + System.DateTime.Now.ToString("yyyyMMddHHmmss") + ")";
                }
                else
                {
                    sSql = "UPDATE RMA_FAS_CLAIM_EXP SET CLAIM_ID = " + p_iClaimId + " ,FAS_CLAIM_FLAG = " + 0 + " ,DTTM_RCD_LAST_UPD=" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + " WHERE ROW_ID=" + iRowId;
                }
                objConn.ExecuteNonQuery(sSql);
            }
            catch (RMAppException p_objExp)
            {
                throw p_objExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CreateLogForFASInterface", p_iClientId), p_objExp);
            }
            finally
            {
                if (objConn != null)
                {
                    if (objConn.State == System.Data.ConnectionState.Open)
                    {
                        objConn.Close();
                    }
                    objConn.Dispose();
                }
            }
        }

        public static string GetSubForLoggedInUser(string m_sSecConnectString, string iUserId, int iClientId, long dataSourceId)
        {
            string loginNames = string.Empty;
            try
            {
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>
                {
                    { "userId", iUserId },
                    { "dsnId", dataSourceId },
                };
                DbConnection objDbConn;
                using (objDbConn = DbFactory.GetDbConnection(m_sSecConnectString))
                {
                    StringBuilder query = new StringBuilder();
                    List<string> lstLoginName = new List<string>();
                    objDbConn.Open();
                    if (objDbConn.DatabaseType != eDatabaseType.DBMS_IS_ORACLE)
                    {
                        query.Append("WITH SUBORDINATELEVEL(LOGIN_NAME,USER_ID, MANAGER_ID, LEVEL)");
                        query.Append(" AS ( ");
                        query.Append(" SELECT USER_DETAILS_TABLE.LOGIN_NAME,USER_TABLE.USER_ID, USER_TABLE.MANAGER_ID, 1 FROM USER_TABLE ");
                        query.Append(" INNER JOIN USER_DETAILS_TABLE ON USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID ");
                        query.Append(" WHERE USER_DETAILS_TABLE.USER_ID = ~userId~ AND USER_DETAILS_TABLE.DSNID = ~dsnId~ ");
                        query.Append(" UNION ALL");
                        query.Append(" SELECT USER_DETAILS_TABLE.LOGIN_NAME,U.USER_ID, U.MANAGER_ID, S.LEVEL+1 FROM USER_TABLE AS U ");
                        query.Append("INNER JOIN USER_DETAILS_TABLE ON U.USER_ID = USER_DETAILS_TABLE.USER_ID ");
                        query.Append(" JOIN SUBORDINATELEVEL AS S");
                        query.Append(" ON U.MANAGER_ID = S.USER_ID AND USER_DETAILS_TABLE.DSNID = ~dsnId~ )");
                        query.Append(" SELECT DISTINCT LOGIN_NAME,USER_ID, LEVEL - 1  FROM SUBORDINATELEVEL ");
                    }
                    else
                    {
                        query.Append("SELECT DISTINCT USER_DETAILS_TABLE.LOGIN_NAME,USER_TABLE.USER_ID, LEVEL -1");
                        query.Append(" FROM USER_TABLE INNER JOIN USER_DETAILS_TABLE ON USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID ");
                        query.Append(" START WITH USER_TABLE.USER_ID = ~userId~ AND USER_DETAILS_TABLE.DSNID = ~dsnId~ ");
                        query.Append(" CONNECT BY PRIOR USER_TABLE.USER_ID = USER_TABLE.MANAGER_ID AND USER_DETAILS_TABLE.DSNID = ~dsnId~ ");

                    }
                    using DbReader objReader = objDbConn.ExecuteReader(query.ToString(), sqlParameters);
                    while (objReader.Read())
                    {
                        lstLoginName.Add(Conversion.ConvertObjToStr(objReader["LOGIN_NAME"]));

                    }
                    loginNames = string.Join(',', lstLoginName);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.GetSubForLoggedInUser.Error", iClientId), p_objException);
            }
            return loginNames;
        }

        /// <summary>
        /// Gets the query strings.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="includeHtmlFragment">if set to <c>true</c> [include HTML fragment].</param>
        /// <returns></returns>
        public static Dictionary<string, string> GetQueryStrings(HttpRequest request, bool includeHtmlFragment = false)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            return request.Query.Keys.ToDictionary(k => k, v => includeHtmlFragment ? request.Query[v].ToString() :
                objHtmlSanitizer.Sanitize(request.Query[v].ToString()), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Get Query String.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="key">key.</param>
        /// <returns>string.</returns>
        public static string GetQueryString(HttpRequest request, string key)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            var queryStrings = request.Query;
            if (queryStrings == null)
            {
                return string.Empty;
            }

            var match = queryStrings.FirstOrDefault(kv => string.Compare(kv.Key, key, true) == 0);
            if (string.IsNullOrEmpty(match.Value))
            {
                return string.Empty;
            }

            return objHtmlSanitizer.Sanitize(match.Value);
        }

        /// <summary>
        /// Gets the page identifier.
        /// </summary>
        /// <param name="connString">The connection string.</param>
        /// <param name="pageName">Name of the page.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns></returns>
        public static int GetPageId(string connString, string pageName, int clientId)
        {
            int pageId = default;
            if (!string.IsNullOrEmpty(pageName))
            {
                string sSql = string.Format("SELECT PAGE_ID FROM PAGE_INFO WHERE PAGE_NAME='{0}'", pageName);
                pageId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(connString, sSql), clientId);
            }
            return pageId;
        }

        public static string PagingFromQueryString(Dictionary<string, string> requestParams, int pageNo)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var obj in requestParams)
            {

                if (obj.Key != "start")
                {
                    sb.Append(obj.Key + "=" + obj.Value + "&");
                }
                else
                {
                    sb.Append(obj.Key + "=" + pageNo + "&");
                }
            }

            return "?" + sb.ToString().TrimEnd('&');
        }

        /// <summary>
        /// Gets the server request scheme.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns></returns>
        public static string GetServerRequestScheme(IConfiguration configuration, bool isHttpsScheme)
        {
            try
            {
                if (isHttpsScheme)
                {
                    return "https";
                }
                else
                {
                    return configuration.GetValue<bool>("UseSslOnLoadBalancer") ? "https" : "http";
                }
            }
            catch
            {
                return "http";
            }
        }

        /// <summary>
        /// Formats the href.
        /// </summary>
        /// <param name="route">The route.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns></returns>
        public static string FormatHref(string route, IConfiguration configuration, bool isHttpsScheme)
        {
            if (isHttpsScheme)
                return route;
            return !string.IsNullOrEmpty(route) ? string.Format("{0}{1}", GetServerRequestScheme(configuration, isHttpsScheme), route.Replace("http", string.Empty)) : string.Empty;
        }
        public static NavigationLinks GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize, IHttpContextAccessor urlHelper, long total, IConfiguration configuration, string format = "")
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, urlHelper, total, configuration, format);
            NavigationLinks navigationLinks = new NavigationLinks
            {
                First = new First() { Href = linkBuilder.FirstPage },
                Last = new Last() { Href = linkBuilder.LastPage },
                Next = new Next() { Href = linkBuilder.NextPage },
                Prev = new Prev() { Href = linkBuilder.PreviousPage },
                Self = new Self() { Href = linkBuilder.Self },
            };
            return navigationLinks;
        }

        public static bool PropertyExists(dynamic obj, string name)
        {
            if (obj == null) return false;
            if (obj.GetType() == typeof(IDictionary<String, object>))
            {
                return obj.ContainsKey(name);
            }
            if (obj.GetType() == typeof(System.Dynamic.ExpandoObject))
            {
                return ((IDictionary<String, object>)obj).ContainsKey(name);
            }
            return obj.GetType().GetProperty(name) != null;
        }

        public static bool AutoCalcDescAdj(string sConnStr, int iCountryID, int clientid)
        {
            bool usegst = false;
            double gstrate = 0;
            bool autocaladjdesc = false;
            try
            {
                CommonFunctions.GetGSTSettings(sConnStr, iCountryID, clientid, ref usegst, ref gstrate, ref autocaladjdesc);
            }
            catch (Exception)
            {
                return usegst;
            }
            return usegst;
        }

        public static bool bClaimActLogSetup(string p_connString, int p_iTableId, int p_iOperationId, ref string p_sLogText, ref int p_iActType)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                return bClaimActLogSetup(p_connString, p_iTableId, p_iOperationId, ref p_sLogText, ref p_iActType, 0);
            }
            else
            {
                throw new Exception("bClaimActLogSetup" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            }
        }

        /// <summary>
        /// Verify the claim activity log setup for current table and operation.
        /// </summary>
        /// <param name="p_connString">database connection string</param>
        /// <param name="p_iTableId">Table id of the physical table</param>
        /// <param name="p_iOperationId">Operation performed on table</param>
        /// <param name="p_sLogText">Log text saved in utilities by user</param>
        /// <param name="p_iActType">Activity type mentioned in utilities by user</param>
        /// <returns>True/False based upon setup defined in utilities</returns>
        public static bool bClaimActLogSetup(string p_connString, int p_iTableId, int p_iOperationId, ref string p_sLogText, ref int p_iActType, int p_iClientId)
        {
            string sSql = string.Empty;
            DbConnection objConn = null;
            DbCommand objCommand = null;
            DbReader objReader = null;
            bool bInSucess = false;
            bool bLogActivity = false;
            try
            {
                objConn = DbFactory.GetDbConnection(p_connString);
                objConn.Open();
                objCommand = objConn.CreateCommand();
                sSql = string.Concat("SELECT LOG_TEXT, ACTIVITY_TYPE_CODE FROM CLAIM_ACT_LOG_DEF WHERE TABLE_ID = ", p_iTableId, "AND OPERATION_CODE =", p_iOperationId);
                objReader = DbFactory.GetDbReader(p_connString, sSql);
                if (objReader.Read())
                {
                    p_sLogText = objReader.GetValue("LOG_TEXT").ToString();
                    p_iActType = Conversion.CastToType<int>(objReader.GetValue("ACTIVITY_TYPE_CODE").ToString(), out bInSucess);
                    bLogActivity = true;
                }
                objReader.Close();

                return bLogActivity;
            }
            catch (RMAppException p_objExp)
            {
                throw p_objExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.bClaimActLogSetup", p_iClientId),
                    p_objExp);
            }
            finally
            {
                if (objConn != null)
                {
                    if (objConn.State == System.Data.ConnectionState.Open)
                    {
                        objConn.Close();
                    }
                    objConn.Dispose();
                }
            }
        }

        public static void GetGSTSettings(string sConnStr, int iCountryID, int clientid, ref bool usegst, ref double gstrate, ref bool autoCalcDescAdj)
        {
            try
            {
                if (iCountryID <= 0)
                {
                    iCountryID = -1;
                }
                using (DbReader objrdr = DbFactory.ExecuteReader(sConnStr, "SELECT * FROM GST_SETTING WHERE COUNTRY_ID=" + iCountryID))
                {
                    if (objrdr.Read())
                    {
                        usegst = Conversion.ConvertObjToBool(objrdr.GetValue("USE_GST"), clientid);
                        gstrate = Conversion.ConvertObjToDouble(objrdr.GetValue("GST_RATE"), clientid);
                        autoCalcDescAdj = Conversion.ConvertObjToBool(objrdr.GetValue("AUTO_DESC_ADJ"), clientid);
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        public static int CheckAddressDuplication(string sSearchString, string sConnectionString, int iClientId)
        {
            StringBuilder sbSql = new StringBuilder();
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            if (!string.IsNullOrEmpty(sSearchString))
            {
                sqlParameters.Add("sSearchString", sSearchString);
                sbSql.Append("SELECT ADDRESS_ID FROM ADDRESS WHERE SEARCH_STRING = ~sSearchString~ AND DELETED_FLAG <> -1 ORDER BY ADDRESS_ID DESC");
            }
            else
            {
                sbSql.Append("SELECT ADDRESS_ID FROM ADDRESS WHERE SEARCH_STRING IS NULL AND DELETED_FLAG <> -1 ORDER BY ADDRESS_ID DESC");
            }
            object oAddressID = DbFactory.ExecuteScalar(sConnectionString, sbSql.ToString(), sqlParameters);
            int iAddressID = Conversion.CastToType<int>(Conversion.ConvertObjToStr(oAddressID), out _);
            return iAddressID;
        }

        public static int CheckAddressDuplication(string sSearchString, string sConnectionString, int iClientId, DbConnection objDBConn)
        {
            StringBuilder sbSql = new StringBuilder();
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            if (objDBConn.State != System.Data.ConnectionState.Open)
            {
                objDBConn.Open();
            }

            if (!string.IsNullOrEmpty(sSearchString))
            {
                sqlParameters.Add("sSearchString", sSearchString);
                sbSql.Append("SELECT ADDRESS_ID FROM ADDRESS WHERE SEARCH_STRING = ~sSearchString~ AND DELETED_FLAG <> -1 ORDER BY ADDRESS_ID DESC");
            }
            else
            {
                sbSql.Append("SELECT ADDRESS_ID FROM ADDRESS WHERE SEARCH_STRING IS NULL AND DELETED_FLAG <> -1 ORDER BY ADDRESS_ID DESC");
            }

            using DbReader objDbReader = objDBConn.ExecuteReader(sbSql.ToString(), sqlParameters);
            return objDbReader.Read() ? Conversion.ConvertObjToInt(objDbReader.GetValue("ADDRESS_ID"), iClientId) : 0;
        }

        //JIRA RMA-16539 ajohari2
        /// Scripting assembly overload for CheckClaimIncurredLimits
        /// </summary>     
        public static bool CheckClaimIncurredLimits(int p_iClaimId, double p_dAmount, int p_holdreservecode, string recoverycode, int p_iUserId, int p_iGroupId, int p_iLOB, bool b_AddRecoveryReservetoTotalIncurredAmount, string p_sConnString, int RcRowID, string iCurrentReserveTypeCode)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                return CheckClaimIncurredLimits(p_iClaimId, p_dAmount, p_holdreservecode, recoverycode, p_iUserId, p_iGroupId, p_iLOB, b_AddRecoveryReservetoTotalIncurredAmount, p_sConnString, 0, RcRowID, iCurrentReserveTypeCode);
            }
            else
                throw new Exception("CheckClaimIncurredLimits" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //npadhy  jira RMA-6416

        //Jira 6385- Incurred Limit Start
        public static bool CheckClaimIncurredLimits(int p_iClaimId, double p_dAmount, int p_holdreservecode, string recoverycode, int p_iUserId, int p_iGroupId, int p_iLOB, bool b_AddRecoveryReservetoTotalIncurredAmount, string p_sConnString, int p_iClientId, int RcRowID, string iCurrentReserveTypeCode)
        {
            //double
            double dMaxAmount = 0.0;

            //String Objects
            StringBuilder sbSQL = null;

            //Database objects
            DbReader objReader = null;
            DbConnection objConn = null;


            bool bReturnValue = true;

            string sConnectionString = p_sConnString;
            bool bUseSupAppReserves = false;
            double incurredAmount = 0.0;
            //double incurredAmount4Recoveryreserve = 0.0;
            int iLOBMgr = 0;


            double dLobMaxAmount = 0.0;


            try
            {
                //JIRA RMA-16539 ajohari2 - As newly added recovery reserve should not go on hold.(RMA-27160)
                if (!string.IsNullOrEmpty(recoverycode) && !string.IsNullOrEmpty(iCurrentReserveTypeCode) && string.Format(",{0},", recoverycode).Contains(string.Format(",{0},", iCurrentReserveTypeCode)))
                {
                    bReturnValue = false;
                }//JIRA RMA-16539 ajohari2 END
                else
                {
                    sbSQL = new StringBuilder();
                    objConn = DbFactory.GetDbConnection(sConnectionString);
                    objConn.Open();
                    incurredAmount = CalculateClaimIncurredLimits(p_iClaimId, p_dAmount, recoverycode, b_AddRecoveryReservetoTotalIncurredAmount, p_sConnString, p_iClientId, RcRowID, iCurrentReserveTypeCode);

                    sbSQL.Remove(0, sbSQL.Length);

                    sbSQL.Append("SELECT MAX(MAX_AMOUNT)  MAX_AMT FROM CLAIM_INCURRED_LIMITS,CLAIM ");
                    sbSQL.Append(" WHERE (USER_ID = " + p_iUserId);

                    if (p_iGroupId != 0)
                        sbSQL.Append(" OR GROUP_ID = " + p_iGroupId);

                    sbSQL.Append(" ) AND CLAIM.CLAIM_ID = " + p_iClaimId);
                    sbSQL.Append(" AND CLAIM.LINE_OF_BUS_CODE = CLAIM_INCURRED_LIMITS.LINE_OF_BUS_CODE");


                    sbSQL.AppendFormat(" AND (CLAIM_INCURRED_LIMITS.CLAIM_TYPE_CODE = 0 OR CLAIM_INCURRED_LIMITS.CLAIM_TYPE_CODE = {0})", CommonFunctions.GetClaimType(sConnectionString, p_iClaimId));



                    objReader = objConn.ExecuteReader(sbSQL.ToString());

                    if (objReader.Read())
                    {
                        if (objReader.GetValue("MAX_AMT") is DBNull)
                            bReturnValue = false;

                        if (bReturnValue)
                        {
                            dMaxAmount = Conversion.ConvertStrToDouble(objReader.GetValue("MAX_AMT").ToString());

                            //sbSQL.Remove(0, sbSQL.Length);

                            //sbSQL.Append("select SUM(INCURRED_AMOUNT) MAX_INCURRED_AMOUNT from RESERVE_CURRENT where RC_ROW_ID != " + RcRowID + " AND  CLAIM_ID = " + p_iClaimId);
                            ////avipinsrivas start : Worked for JIRA - 15666
                            ////if (p_holdreservecode > 0) //Syadav55 Jira 22807 Starts- If condtiton is commented to make Incurred amount available for calculation even if the status of reserve is on hold.
                            ////    sbSQL.Append(" and RES_STATUS_CODE not in (" + p_holdreservecode + ") ");                        

                            //if (!b_AddRecoveryReservetoTotalIncurredAmount && !string.IsNullOrEmpty(recoverycode))
                            //    sbSQL.Append(" and RESERVE_TYPE_CODE not in (" + recoverycode + ") ");
                            ////avipinsrivas end
                            //objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString());

                            //if (objReader != null)
                            //{
                            //    using (objReader)
                            //    {
                            //        if (objReader.Read())
                            //        {
                            //            if (objReader.GetValue("MAX_INCURRED_AMOUNT") is DBNull)
                            //                incurredAmount = 0.0;
                            //            else
                            //                incurredAmount = Convert.ToDouble(objReader.GetValue("MAX_INCURRED_AMOUNT"));
                            //        }
                            //    }
                            //}

                            //sbSQL.Remove(0, sbSQL.Length);
                            //if (b_AddRecoveryReservetoTotalIncurredAmount && !string.IsNullOrEmpty(recoverycode))
                            //{
                            //    sbSQL.Append("select SUM(INCURRED_AMOUNT) MAX_INCURRED_AMOUNT from RESERVE_CURRENT where RC_ROW_ID != " + RcRowID + " AND  CLAIM_ID = " + p_iClaimId);
                            //    //avipinsrivas start : Worked for JIRA - 15666
                            //    //Jira 16539
                            //    //if (p_holdreservecode > 0) //Syadav55 Jira 22807 Starts- If condtiton is commented to make Incurred amount available for calculation even if the status of reserve is on hold.
                            //    //    sbSQL.Append(" and RES_STATUS_CODE not in (" + p_holdreservecode + ") ");
                            //    //if (!b_AddRecoveryReservetoTotalIncurredAmount && !string.IsNullOrEmpty(recoverycode))
                            //    sbSQL.Append(" and RESERVE_TYPE_CODE in (" + recoverycode + ") ");
                            //    //avipinsrivas end
                            //    objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString());

                            //    if (objReader != null)
                            //    {
                            //        using (objReader)
                            //        {
                            //            if (objReader.Read())
                            //            {
                            //                if (objReader.GetValue("MAX_INCURRED_AMOUNT") is DBNull)
                            //                    incurredAmount4Recoveryreserve = 0.0;
                            //                else
                            //                    incurredAmount4Recoveryreserve = Convert.ToDouble(objReader.GetValue("MAX_INCURRED_AMOUNT"));
                            //            }
                            //        }
                            //    }

                            //}

                            //sbSQL.Remove(0, sbSQL.Length);
                            //if (!string.IsNullOrEmpty(recoverycode) && !string.IsNullOrEmpty(iCurrentReserveTypeCode) && string.Format(",{0},", recoverycode).Contains(string.Format(",{0},", iCurrentReserveTypeCode)))
                            //    incurredAmount = incurredAmount - incurredAmount4Recoveryreserve;
                            //else
                            //    incurredAmount = incurredAmount - incurredAmount4Recoveryreserve + p_dAmount;

                            if (incurredAmount > dMaxAmount)
                                bReturnValue = true;
                            else
                                bReturnValue = false;
                        }
                        objReader.Close();
                    }



                    if (bReturnValue == false)
                    {
                        sbSQL.Remove(0, sbSQL.Length);
                        sbSQL.Append("SELECT USE_SUP_APP_RESERVES FROM CHECK_OPTIONS");
                        objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString());
                        using (objReader)
                        {
                            if (objReader.Read())
                            {
                                bUseSupAppReserves = objReader.GetBoolean("USE_SUP_APP_RESERVES");
                            }
                            objReader.Close();
                        }

                        if (bUseSupAppReserves)
                        {

                            sbSQL.Remove(0, sbSQL.Length);
                            sbSQL.Append("SELECT USER_ID,CLAIM_INCURRED_MAX FROM LOB_SUP_APPROVAL WHERE LOB_CODE =" + p_iLOB);

                            using (objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString()))
                            {
                                if (objReader.Read())
                                {
                                    iLOBMgr = Convert.ToInt32(objReader.GetValue("USER_ID").ToString());

                                    if (!(objReader.GetValue("CLAIM_INCURRED_MAX") is DBNull))
                                        dLobMaxAmount = Convert.ToDouble(objReader.GetValue("CLAIM_INCURRED_MAX").ToString());

                                }
                                objReader.Close();
                            }

                            if (p_iUserId == iLOBMgr)
                            {

                                dMaxAmount = dLobMaxAmount;
                                //if (p_dAmount > dMaxAmount)
                                if (incurredAmount > dMaxAmount)
                                    bReturnValue = true;
                                else
                                    bReturnValue = false;
                            }
                        }

                        sbSQL.Remove(0, sbSQL.Length);
                        sbSQL.Append("SELECT USER_ID,CLAIM_INCURRED_MAX FROM LOB_SUP_APPROVAL WHERE LOB_CODE = -1");
                        int iTopLevel = 0;
                        using (objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString()))
                        {
                            if (objReader.Read())
                            {
                                iTopLevel = Convert.ToInt32(objReader.GetValue("USER_ID").ToString());
                            }
                            objReader.Close();
                        }

                        if (!bReturnValue && dMaxAmount == 0 && p_iUserId != iTopLevel)
                        {
                            sbSQL.Remove(0, sbSQL.Length);
                            sbSQL.Append("SELECT CLM_INC_LMT_USR_FLAG FROM SYS_PARMS_LOB where LINE_OF_BUS_CODE =" + p_iLOB);

                            using (objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString()))
                            {
                                if (objReader.Read())
                                {
                                    bReturnValue = Conversion.ConvertLongToBool(Conversion.ConvertStrToLong(objReader.GetValue("CLM_INC_LMT_USR_FLAG").ToString()), p_iClientId);
                                }
                                objReader.Close();
                            }
                        }

                    }
                    objConn.Close();
                }

            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CheckClaimIncurredLimits.Error", p_iClientId), p_objException);
            }
            finally
            {
                sbSQL = null;
                if (objReader != null)
                    objReader.Dispose();

                if (objConn != null)
                    objConn.Dispose();
            }

            return bReturnValue;
        }

        /// <summary>
        /// Added for R8 enhancement of Supervisory approval to get claimtype.
        /// </summary>
        /// <author>Amitosh</author>
        /// <param name="p_connString">Connection string to RMX DB</param>
        /// <param name="claim_id">Claim ID</param>
        /// <returns></returns>
        public static int GetClaimType(string p_connString, int p_iClaimId)
        {
            DbReader objReader = null;
            DbConnection objConn = null;

            string sSQL = string.Empty;
            int iClaimTypeCode = 0;
            try
            {
                objConn = DbFactory.GetDbConnection(p_connString);
                sSQL = " SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + p_iClaimId;
                objConn.Open();
                objReader = objConn.ExecuteReader(sSQL.ToString());
                if (objReader.Read())
                {
                    iClaimTypeCode = Convert.ToInt32(objReader.GetValue("CLAIM_TYPE_CODE").ToString());

                }
            }

            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }

            finally
            {
                objReader.Close();
                objConn.Close();
            }
            return (iClaimTypeCode);
        }

        ///  npadhy implement the optional Client Id logic for Incurred Limits as well
        /// <summary>
        //JIRA RMA-16539 ajohari2
        public static double CalculateClaimIncurredLimits(int p_iClaimId, double p_dAmount, string recoverycode, bool b_AddRecoveryReservetoTotalIncurredAmount, string p_sConnString, int p_iClientId, int RcRowID, string iCurrentReserveTypeCode)
        {

            StringBuilder sbSQL = null;
            DbReader objReader = null;
            DbConnection objConn = null;
            string sConnectionString = p_sConnString;
            double incurredAmount = 0.0;
            double incurredAmount4Recoveryreserve = 0.0;
            try
            {

                sbSQL = new StringBuilder();
                objConn = DbFactory.GetDbConnection(sConnectionString);
                objConn.Open();
                sbSQL.Remove(0, sbSQL.Length);
                sbSQL.Append("select SUM(INCURRED_AMOUNT) MAX_INCURRED_AMOUNT from RESERVE_CURRENT where RC_ROW_ID != " + RcRowID + " AND  CLAIM_ID = " + p_iClaimId);

                if (!string.IsNullOrEmpty(recoverycode))
                    sbSQL.Append(" and RESERVE_TYPE_CODE not in (" + recoverycode + ") ");

                objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString());

                if (objReader != null)
                {
                    using (objReader)
                    {
                        if (objReader.Read())
                        {
                            if (objReader.GetValue("MAX_INCURRED_AMOUNT") is DBNull)
                                incurredAmount = 0.0;
                            else
                                incurredAmount = Convert.ToDouble(objReader.GetValue("MAX_INCURRED_AMOUNT"));
                        }
                    }
                }

                sbSQL.Remove(0, sbSQL.Length);
                if (b_AddRecoveryReservetoTotalIncurredAmount && !string.IsNullOrEmpty(recoverycode))
                {
                    sbSQL.Append("select SUM(INCURRED_AMOUNT) MAX_INCURRED_AMOUNT from RESERVE_CURRENT where RC_ROW_ID != " + RcRowID + " AND  CLAIM_ID = " + p_iClaimId);
                    sbSQL.Append(" and RESERVE_TYPE_CODE in (" + recoverycode + ") ");

                    objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString());

                    if (objReader != null)
                    {
                        using (objReader)
                        {
                            if (objReader.Read())
                            {
                                if (objReader.GetValue("MAX_INCURRED_AMOUNT") is DBNull)
                                    incurredAmount4Recoveryreserve = 0.0;
                                else
                                    incurredAmount4Recoveryreserve = Convert.ToDouble(objReader.GetValue("MAX_INCURRED_AMOUNT"));
                            }
                        }
                    }

                }

                sbSQL.Remove(0, sbSQL.Length);
                if (!string.IsNullOrEmpty(recoverycode) && !string.IsNullOrEmpty(iCurrentReserveTypeCode) && string.Format(",{0},", recoverycode).Contains(string.Format(",{0},", iCurrentReserveTypeCode)))
                    incurredAmount = incurredAmount - incurredAmount4Recoveryreserve;
                else
                    incurredAmount = incurredAmount - incurredAmount4Recoveryreserve + p_dAmount;
                objReader.Close();
                //

                objConn.Close();

            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CheckClaimIncurredLimits.Error", p_iClientId), p_objException);
            }
            finally
            {
                sbSQL = null;
                if (objReader != null)
                    objReader.Dispose();

                if (objConn != null)
                    objConn.Dispose();
            }

            return incurredAmount;
        }

        public static bool CheckCodeXCodeValidation(string p_connString, int iRoleTableId, int iClaimID, int iEntityID, bool bUseEntityRole, string sIncludedRole, string sEntityName, int p_iClientId, string sFromPage)
        {
            if (int.Equals(iRoleTableId, 0) || int.Equals(iClaimID, 0) || int.Equals(iEntityID, 0))
                return false;

            bool bSuccess = true;
            StringBuilder sbSql = null;
            string sExcludedTableID = string.Empty;
            string sExcludedTableName = string.Empty;

            sbSql = new StringBuilder();

            sbSql.Append(" SELECT G.SYSTEM_TABLE_NAME, G.TABLE_ID ");
            sbSql.Append(" FROM CODE_X_CODE CXC ");
            sbSql.Append(" INNER JOIN GLOSSARY G ON G.TABLE_ID = CXC.CODE2 ");
            sbSql.Append(" INNER JOIN CODES CO ON CO.CODE_ID = CXC.REL_TYPE_CODE ");
            sbSql.Append(" WHERE CXC.CODE1 = ").Append(iRoleTableId);
            sbSql.Append(" AND CO.SHORT_CODE = 'RECRT' ");
            sbSql.Append(" AND CXC.DELETED_FLAG = 0 ");
            sbSql.Append(" UNION ");
            sbSql.Append(" SELECT G.SYSTEM_TABLE_NAME, G.TABLE_ID ");
            sbSql.Append(" FROM CODE_X_CODE CXC ");
            sbSql.Append(" INNER JOIN GLOSSARY G ON G.TABLE_ID = CXC.CODE1 ");
            sbSql.Append(" INNER JOIN CODES CO ON CO.CODE_ID = CXC.REL_TYPE_CODE ");
            sbSql.Append(" WHERE CXC.CODE2 = ").Append(iRoleTableId);
            sbSql.Append(" AND CO.SHORT_CODE = 'RECRT' ");
            sbSql.Append(" AND CXC.DELETED_FLAG = 0 ");

            using (DbReader objDbReader = DbFactory.GetDbReader(p_connString, sbSql.ToString()))
            {
                while (objDbReader.Read())
                {
                    if (string.IsNullOrEmpty(sExcludedTableID))
                    {
                        sExcludedTableID = objDbReader.GetInt("TABLE_ID").ToString();
                        sExcludedTableName = objDbReader.GetString("SYSTEM_TABLE_NAME");
                    }
                    else
                    {
                        sExcludedTableID = string.Concat(sExcludedTableID, ",", objDbReader.GetInt("TABLE_ID").ToString());
                        sExcludedTableName = string.Concat(sExcludedTableName, ",", objDbReader.GetString("SYSTEM_TABLE_NAME"));
                    }
                }
            }

            sbSql.Clear();

            if (!string.IsNullOrEmpty(sExcludedTableName))
            {
                sbSql.Append(" SELECT G.SYSTEM_TABLE_NAME ");
                sbSql.Append(" FROM PERSON_INVOLVED PI ");
                if (!bUseEntityRole)
                    sbSql.Append(" INNER JOIN ENTITY E ON E.ENTITY_ID = PI.PI_EID ");
                sbSql.Append(" INNER JOIN GLOSSARY G ON G.TABLE_ID = PI.ROLE_TABLE_ID ");
                sbSql.Append(" WHERE PI.PARENT_ROW_ID = ").Append(iClaimID);
                sbSql.Append(" AND UPPER(PI.PARENT_TABLE_NAME) = '").Append(string.Concat(Globalization.PIParentComponent.CLAIM.ToString().ToUpper(), "'"));
                sbSql.Append(" AND PI.PI_EID = ").Append(iEntityID);
                if (bUseEntityRole)
                    sbSql.Append(" AND PI.ROLE_TABLE_ID IN (").Append(string.Concat(sExcludedTableID, ")"));
                else
                    sbSql.Append(" AND E.ENTITY_TABLE_ID IN (").Append(string.Concat(sExcludedTableID, ")"));

                if (!string.Equals(sFromPage, "C") && sExcludedTableName.Contains(Globalization.IndividualGlossaryTableNames.CLAIMANTS.ToString()))
                {
                    if (!string.IsNullOrEmpty(sbSql.ToString()))
                        sbSql.Append(" UNION ");
                    sbSql.Append(string.Concat(" SELECT '" + Globalization.IndividualGlossaryTableNames.CLAIMANTS.ToString() + "' SYSTEM_TABLE_NAME FROM CLAIMANT "));
                    sbSql.Append(" WHERE CLAIM_ID = ").Append(iClaimID);
                    sbSql.Append(" AND CLAIMANT_EID = ").Append(iEntityID);
                }
                if (!string.Equals(sFromPage, "A") && sExcludedTableName.Contains(Globalization.IndividualGlossaryTableNames.ADJUSTERS.ToString()))
                {
                    if (!string.IsNullOrEmpty(sbSql.ToString()))
                        sbSql.Append(" UNION ");
                    sbSql.Append(" SELECT '" + Globalization.IndividualGlossaryTableNames.ADJUSTERS.ToString() + "' SYSTEM_TABLE_NAME FROM CLAIM_ADJUSTER ");
                    sbSql.Append(" WHERE CLAIM_ID = ").Append(iClaimID);
                    sbSql.Append(" AND ADJUSTER_EID = ").Append(iEntityID);
                }

                using (DbReader objReader = DbFactory.GetDbReader(p_connString, sbSql.ToString()))
                {
                    if (objReader.Read())
                    {
                        bSuccess = false;
                        throw new RMAppException(string.Format(Globalization.GetString("CodeXCode.Save.Error", p_iClientId), sIncludedRole, sEntityName, objReader.GetString("SYSTEM_TABLE_NAME")));
                    }
                }
            }

            return bSuccess;
        }

        ///  //mbahl3 jira RMA-8486
        /// <summary>
        /// Scripting assembly overload for CheckReserveLimits
        /// </summary>     
        public static bool CheckReserveLimits(int p_iClaimId, int p_iReserveTypeCode, double p_dAmount, int p_iUserId, int p_iGroupId, int p_iLOB, string p_sConnString)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                return CheckReserveLimits(p_iClaimId, p_iReserveTypeCode, p_dAmount, p_iUserId, p_iGroupId, p_iLOB, p_sConnString, 0);
            }
            else
                throw new Exception("CheckReserveLimits" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486

        /// <summary>
        /// Mgaba2: R8: SuperVisory Approval:Shifted Code from ReserveCurrent.cs 
        /// </summary>
        /// <param name="p_iClaimId"></param>
        /// <param name="p_iReserveTypeCode"></param>
        /// <param name="p_dAmount"></param>
        /// <param name="p_iUserId"></param>
        /// <param name="p_iGroupId"></param>
        /// <param name="p_iLOB"></param>
        /// <param name="p_sConnString"></param>
        /// <returns></returns>
        public static bool CheckReserveLimits(int p_iClaimId, int p_iReserveTypeCode, double p_dAmount, int p_iUserId, int p_iGroupId, int p_iLOB, string p_sConnString, int p_iClientId)
        {
            double dMaxAmount = 0.0;
            StringBuilder sbSQL = null;
            DbReader objReader = null;
            DbConnection objConn = null;
            bool bReturnValue = true;
            string sConnectionString = p_sConnString;
            bool bUseSupAppReserves = false;
            int iLOBMgr = 0;
            double dLobMaxAmount = 0.0;
            StringBuilder sList = null;
            string sbrSql = string.Empty;
            sList = new StringBuilder();


            try
            {
                int tableIdRec = 0;
                string SQL = String.Format(@"SELECT TABLE_ID FROM GLOSSARY WHERE Upper(SYSTEM_TABLE_NAME) ='{0}'", "RESERVE_TYPE");
                tableIdRec = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(p_sConnString, SQL), p_iClientId);
                int codeIdRec = 0;
                Dictionary<string, string> dictParams = new Dictionary<string, string>();
                dictParams.Add("tableName", "MASTER_RESERVE");
                dictParams.Add("shortCode", "R");
                string CodeIdSQL = "SELECT CODE_ID FROM CODES,GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME=~tableName~ AND GLOSSARY.TABLE_ID=CODES.TABLE_ID AND UPPER(CODES.SHORT_CODE)=~shortCode~";

                codeIdRec = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(p_sConnString, CodeIdSQL, dictParams), p_iClientId);

                sbrSql = string.Format("SELECT CODE_ID FROM CODES WHERE TABLE_ID = {0} AND RELATED_CODE_ID= {1}  AND DELETED_FLAG=0", tableIdRec, codeIdRec);
                using (DbReader objReaderRec = DbFactory.ExecuteReader(p_sConnString, sbrSql.ToString()))
                {
                    while (objReaderRec.Read())
                    {
                        if (sList.ToString() == "")
                            sList.Append(objReaderRec.GetValue("CODE_ID"));
                        else
                        {
                            sList.Append(",");
                            sList.Append(objReaderRec.GetValue("CODE_ID"));
                        }
                    }

                }

                string recoverycode = Convert.ToString(sList);

                if (!string.IsNullOrEmpty(recoverycode) && !string.IsNullOrEmpty(p_iReserveTypeCode.ToString()) && string.Format(",{0},", recoverycode).Contains(string.Format(",{0},", p_iReserveTypeCode.ToString())))
                {
                    bReturnValue = false;
                }
                else
                {
                    sbSQL = new StringBuilder();
                    objConn = DbFactory.GetDbConnection(sConnectionString);
                    objConn.Open();

                    sbSQL.Remove(0, sbSQL.Length);

                    sbSQL.Append("SELECT MAX(MAX_AMOUNT)  MAX_AMT FROM RESERVE_LIMITS,CLAIM ");
                    sbSQL.Append(" WHERE (USER_ID = " + p_iUserId);

                    if (p_iGroupId != 0)
                        sbSQL.Append(" OR GROUP_ID = " + p_iGroupId);

                    sbSQL.Append(" ) AND CLAIM.CLAIM_ID = " + p_iClaimId);
                    sbSQL.Append(" AND CLAIM.LINE_OF_BUS_CODE = RESERVE_LIMITS.LINE_OF_BUS_CODE");
                    sbSQL.Append(" AND (RESERVE_TYPE_CODE=0 OR RESERVE_TYPE_CODE = " + p_iReserveTypeCode + ")");
                    sbSQL.AppendFormat(" AND (RESERVE_LIMITS.CLAIM_TYPE_CODE = 0 OR RESERVE_LIMITS.CLAIM_TYPE_CODE = {0})", Common.CommonFunctions.GetClaimType(sConnectionString, p_iClaimId));


                    objReader = objConn.ExecuteReader(sbSQL.ToString());

                    if (objReader.Read())
                    {
                        if (objReader.GetValue("MAX_AMT") is DBNull)
                            bReturnValue = false;

                        if (bReturnValue)
                        {
                            dMaxAmount = Conversion.ConvertStrToDouble(objReader.GetValue("MAX_AMT").ToString());
                            if (p_dAmount > dMaxAmount)
                                bReturnValue = true;
                            else
                                bReturnValue = false;
                        }
                        objReader.Close();
                    }

                    if (bReturnValue == false)
                    {
                        sbSQL.Remove(0, sbSQL.Length);
                        sbSQL.Append("SELECT USE_SUP_APP_RESERVES FROM CHECK_OPTIONS");
                        objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString());
                        using (objReader)
                        {
                            if (objReader.Read())
                            {
                                bUseSupAppReserves = objReader.GetBoolean("USE_SUP_APP_RESERVES");
                            }
                        }

                        if (bUseSupAppReserves)
                        {

                            sbSQL.Remove(0, sbSQL.Length);
                            sbSQL.Append("SELECT USER_ID,RESERVE_MAX FROM LOB_SUP_APPROVAL WHERE LOB_CODE =" + p_iLOB);

                            using (objReader = objConn.ExecuteReader(sbSQL.ToString()))
                            {
                                if (objReader.Read())
                                {
                                    iLOBMgr = Convert.ToInt32(objReader.GetValue("USER_ID").ToString());
                                    dLobMaxAmount = Conversion.ConvertStrToDouble(objReader.GetValue("RESERVE_MAX").ToString());//sharishkumar Jira 15768
                                }
                            }

                            if (p_iUserId == iLOBMgr)
                            {
                                // akaushik5 Added for MITS 30874 Starts
                                dMaxAmount = dLobMaxAmount;
                                // akaushik5 Added for MITS 30874 Ends
                                if (p_dAmount > dMaxAmount)
                                    bReturnValue = true;
                                else
                                    bReturnValue = false;
                            }
                        }

                        //Asharma326 MITS 30874 For Reserver Limits Starts
                        sbSQL.Remove(0, sbSQL.Length);
                        sbSQL.Append("SELECT USER_ID,RESERVE_MAX FROM LOB_SUP_APPROVAL WHERE LOB_CODE = -1");
                        int iTopLevel = 0;
                        using (objReader = objConn.ExecuteReader(sbSQL.ToString()))
                        {
                            if (objReader.Read())
                            {
                                iTopLevel = Convert.ToInt32(objReader.GetValue("USER_ID").ToString());
                            }
                        }

                        if (!bReturnValue && dMaxAmount == 0 && p_iUserId != iTopLevel)
                        {
                            sbSQL.Remove(0, sbSQL.Length);
                            sbSQL.Append("SELECT RES_LMT_USR_FLAG FROM SYS_PARMS_LOB where LINE_OF_BUS_CODE =" + p_iLOB);

                            using (objReader = objConn.ExecuteReader(sbSQL.ToString()))
                            {
                                if (objReader.Read())
                                {
                                    bReturnValue = Conversion.ConvertLongToBool(Conversion.ConvertStrToLong(objReader.GetValue("RES_LMT_USR_FLAG").ToString()), p_iClientId);
                                }
                            }
                        }
                        //Asharma326 MITS 30874 For Reserver Limits Ends
                    }
                    objConn.Close();
                }

            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CheckReserveLimits.Error", p_iClientId), p_objException);
            }
            finally
            {
                sbSQL = null;
                if (objReader != null)
                    objReader.Dispose();

                if (objConn != null)
                    objConn.Dispose();
            }//End finally

            return bReturnValue;
        }

        public static int GetColorCode(int iUserId, int iGroupId, string sConnstring, ColorCodeNotesDiary eColorCodeNoteDiary)
        {
            DbReader objDbReader = null;
            int COLORCODE = 0;
            string SQLColorcode = string.Empty;
            string sColorcodeType = string.Empty;
            if (eColorCodeNoteDiary.Equals(ColorCodeNotesDiary.Diary))
            {
                sColorcodeType = "DIARY_FLAG = 1";
            }
            else if (eColorCodeNoteDiary.Equals(ColorCodeNotesDiary.Notes))
            {
                sColorcodeType = "NOTES_FLAG = 1";
            }

            SQLColorcode = "SELECT COLOR_CODE,SECURITY_USER,SECURITY_GROUPS FROM NOTES_DIARY_COLOR WHERE DELETED_FLAG <> -1 AND " + sColorcodeType + " AND (SECURITY_USER=" + iUserId + " OR SECURITY_GROUPS = " + iGroupId + ")";
            objDbReader = DbFactory.GetDbReader(sConnstring, SQLColorcode);
            int iColorCode = 0;
            int ismsUSerID = 0;
            while (objDbReader.Read())
            {
                iColorCode = objDbReader.GetInt32("COLOR_CODE");
                ismsUSerID = objDbReader.GetInt32("SECURITY_USER");
                if (ismsUSerID > 0)
                {
                    COLORCODE = iColorCode;
                    break;
                }
                else
                {
                    COLORCODE = iColorCode;
                }
            }
            return COLORCODE;
        }

        /// <summary>
        /// Converts amount from source currency to target currency by applying exchange rate
        /// </summary>
        /// <param name="d_Amount"></param>
        /// <param name="iSourceCurrCode"></param>
        /// <param name="iDestCurrCode"></param>
        /// <param name="p_sConnString"></param>
        /// <param name="p_iClientId"></param>
        /// <returns>converted amount in target currency</returns>
        public static double ConvertAmountSrc2Dest(double d_Amount, int iSourceCurrCode, int iDestCurrCode, string p_sConnString, int p_iClientId)
        {
            string sKey = String.Format("{0}_{1}_{2}", iSourceCurrCode, iDestCurrCode, p_sConnString);
            double exchangeRate = 1;
            try
            {
                if (IsUseMultiCurrency(p_sConnString, p_iClientId) != 0)
                {
                    if (iSourceCurrCode == 0)
                        iSourceCurrCode = GetBaseCurrencyCode(p_sConnString);
                    if (iDestCurrCode == 0)
                        iDestCurrCode = GetBaseCurrencyCode(p_sConnString);

                    if (iSourceCurrCode != iDestCurrCode)
                    {
                        exchangeRate = GetExchangeRate(iSourceCurrCode, iDestCurrCode, p_sConnString, p_iClientId); ;
                    }
                }

                return exchangeRate * d_Amount;
            }
            catch (RMAppException p_objExp)
            {
                throw p_objExp;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.ExchangeRateError", p_iClientId), e);
            }
        }

        private static int IsUseMultiCurrency(string p_sConnString, int p_iClientId)
        {
            string sKey = String.Format("{0}_{1}", "UseMultiCurrency", p_sConnString);
            bool bOut = false;
            if (m_Cache != null)
            {
                if (m_Cache.ContainsKey(sKey))
                {
                    return Conversion.CastToType<int>(Conversion.ConvertObjToStr(m_Cache[sKey]), out bOut);
                }
            }
            return GetMultiCurrencyValue(p_sConnString, sKey, p_iClientId, null);
        }

        ///  //mbahl3 jira RMA-8486
        /// <summary>
        /// Scripting assembly overload for GetManagerID
        /// </summary>     
        public static int GetManagerID(int p_iUserId, int p_DataSourceId)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetManagerID(p_iUserId, p_DataSourceId, 0);
            }
            else
                throw new Exception("GetManagerID" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486

        /// Mgaba2: R8: SuperVisory Approval: Shifted this code from Reserve Worksheet to here
        /// as it is common to ReserveCurrent also
        /// Get the Manager Id
        /// </summary>
        /// <param name="iRMId">User Id</param>
        /// <returns>Manager Id</returns>
        public static int GetManagerID(int p_iUserId, int p_DataSourceId, int p_iClientId)
        {
            int iManagerID = 0;
            try
            {
                StringBuilder sbSQL = new StringBuilder();
                sbSQL.Append("SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.MANAGER_ID ");
                sbSQL.Append(" FROM USER_DETAILS_TABLE,USER_TABLE");
                sbSQL.Append(" WHERE USER_DETAILS_TABLE.DSNID = " + p_DataSourceId);
                sbSQL.Append(" AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID");
                sbSQL.Append(" AND USER_TABLE.USER_ID = " + p_iUserId);

                // TODO:Need to check this how to pass connection string.
                string sConnectionString = "Need to check how to pass";
                using (DbReader objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString()))
                {
                    if (objReader.Read())
                    {
                        iManagerID = Convert.ToInt32(objReader.GetValue("MANAGER_ID"));
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.GetManagerID.Error", p_iClientId), p_objException);
            }

            return iManagerID;
        }

        public static void CreateLogForPolicyInterface(string p_connString, int iActivityRowId, string p_userName, int p_iClaimId, int p_iForeignTableId, int p_iForeignTableKey, int iCheckBatchId, int iPolicySystemId, int iActivityType, int iAccountId, double iReserveAmount, int iReserveStatus, double iChangeAmount, int iCheckStatus, int iVoidFlag, int iIsCollection, bool bSetUploadToZero, int p_iClientId, int iMoveHistKey, int iMoveHistTableId, string sUploadData, int iReserveHistID) //aaggarwal29 : MITS 35586 changes //Add ReserveHistoryID  parameter JIRA -23318
        {
            string sSql = string.Empty;
            DbConnection objConn = null;
            int iNextUniqueId = 0;

            try
            {
                if (GetPolicySystemTypeText(p_connString, iPolicySystemId) == CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.STAGING)) //RMA-10039
                {
                    bSetUploadToZero = true;
                }
                objConn = DbFactory.GetDbConnection(p_connString);
                objConn.Open();
                if (iActivityRowId == 0)
                {
                    iNextUniqueId = Utilities.GetNextUID(p_connString, "ACTIVITY_TRACK", p_iClientId);
                    if (bSetUploadToZero)
                    {
                        sSql = "INSERT INTO ACTIVITY_TRACK (ACTIVITY_ROW_ID,CLAIM_ID,FOREIGN_TABLE_ID,FOREIGN_TABLE_KEY,UPLOAD_FLAG,DTTM_RCD_ADDED,ADDED_BY_USER,CHECK_BATCH_ID,POLICY_SYSTEM_ID,ACTIVITY_TYPE,ACCOUNT_ID,RESERVE_AMOUNT,RESERVE_STATUS,CHANGE_AMOUNT,CHECK_STATUS,VOID_FLAG,IS_COLLECTION,MOVE_HIST_TABLE_ID,MOVE_HIST_TABLE_KEY,ADDITIONAL_UPL_DATA, DTTM_RCD_LAST_UPD, UPDATED_BY_USER,RESERVE_HIST_ID) VALUES" + " (" + iNextUniqueId + "," + p_iClaimId + "," + p_iForeignTableId + "," + p_iForeignTableKey + ",0,'" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + p_userName + "'," + iCheckBatchId + "," + iPolicySystemId + "," + iActivityType + "," + iAccountId + "," + iReserveAmount + " , " + iReserveStatus + "," + iChangeAmount + "," + iCheckStatus + "," + iVoidFlag + "," + iIsCollection + "," + iMoveHistTableId + "," + iMoveHistKey + ",'" + sUploadData + "','" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + p_userName + "'," + iReserveHistID + ")";//23318

                    }

                    else
                    {
                        //JIRA 23441 - end 
                        sSql = "INSERT INTO ACTIVITY_TRACK (ACTIVITY_ROW_ID,CLAIM_ID,FOREIGN_TABLE_ID,FOREIGN_TABLE_KEY,UPLOAD_FLAG,DTTM_RCD_ADDED,ADDED_BY_USER,CHECK_BATCH_ID,POLICY_SYSTEM_ID,ACTIVITY_TYPE,ACCOUNT_ID,RESERVE_AMOUNT,RESERVE_STATUS,CHANGE_AMOUNT,CHECK_STATUS,VOID_FLAG,IS_COLLECTION,MOVE_HIST_TABLE_ID,MOVE_HIST_TABLE_KEY,ADDITIONAL_UPL_DATA, DTTM_RCD_LAST_UPD, UPDATED_BY_USER,RESERVE_HIST_ID) VALUES" + " (" + iNextUniqueId + "," + p_iClaimId + "," + p_iForeignTableId + "," + p_iForeignTableKey + ",-1,'" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + p_userName + "'," + iCheckBatchId + "," + iPolicySystemId + "," + iActivityType + "," + iAccountId + "," + iReserveAmount + " , " + iReserveStatus + "," + iChangeAmount + "," + iCheckStatus + "," + iVoidFlag + "," + iIsCollection + "," + iMoveHistTableId + "," + iMoveHistKey + ",'" + sUploadData + "','" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + p_userName + "'," + iReserveHistID + ")";//23318

                    } //JIRA 23441  
                }
                else
                {
                    //aaggarwal29 : MITS 35586 start
                    if (bSetUploadToZero)
                    {
                        // sSql = "UPDATE ACTIVITY_TRACK SET CLAIM_ID = " + p_iClaimId + " ,FOREIGN_TABLE_ID = " + p_iForeignTableId + " ,FOREIGN_TABLE_KEY=" + p_iForeignTableKey + ",UPLOAD_FLAG=0,CHECK_BATCH_ID=" + iCheckBatchId + " ,POLICY_SYSTEM_ID=" + iPolicySystemId + " ,ACTIVITY_TYPE=" + iActivityType + " ,ACCOUNT_ID=" + iAccountId + ",RESERVE_AMOUNT=" + iReserveAmount + ",RESERVE_STATUS=" + iReserveStatus + ",CHANGE_AMOUNT=" + iChangeAmount + ",CHECK_STATUS=" + iCheckStatus + ",VOID_FLAG=" + iVoidFlag + ",MOVE_HIST_TABLE_ID=" + iMoveHistTableId + ",MOVE_HIST_TABLE_KEY=" + iMoveHistKey + ",ADDITIONAL_UPL_DATA='" + sUploadData + "',DTTM_RCD_LAST_UPD ='" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',UPDATED_BY_USER ='" + p_userName + "'  WHERE ACTIVITY_ROW_ID = " + iActivityRowId;//RMA-23318
                        sSql = "UPDATE ACTIVITY_TRACK SET CLAIM_ID = " + p_iClaimId + " ,FOREIGN_TABLE_ID = " + p_iForeignTableId + " ,FOREIGN_TABLE_KEY=" + p_iForeignTableKey + ",UPLOAD_FLAG=0,CHECK_BATCH_ID=" + iCheckBatchId + " ,POLICY_SYSTEM_ID=" + iPolicySystemId + " ,ACTIVITY_TYPE=" + iActivityType + " ,ACCOUNT_ID=" + iAccountId + ",RESERVE_AMOUNT=" + iReserveAmount + ",RESERVE_STATUS=" + iReserveStatus + ",CHANGE_AMOUNT=" + iChangeAmount + ",CHECK_STATUS=" + iCheckStatus + ",VOID_FLAG=" + iVoidFlag + ",MOVE_HIST_TABLE_ID=" + iMoveHistTableId + ",MOVE_HIST_TABLE_KEY=" + iMoveHistKey + ",ADDITIONAL_UPL_DATA='" + sUploadData + "',DTTM_RCD_LAST_UPD ='" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',UPDATED_BY_USER ='" + p_userName + "'" + ", RESERVE_HIST_ID = " + iReserveHistID + "  WHERE ACTIVITY_ROW_ID = " + iActivityRowId;//RMA-23318
                    }
                    else
                    {
                        // sSql = "UPDATE ACTIVITY_TRACK SET CLAIM_ID = " + p_iClaimId + " ,FOREIGN_TABLE_ID = " + p_iForeignTableId + " ,FOREIGN_TABLE_KEY=" + p_iForeignTableKey + ",UPLOAD_FLAG=-1,CHECK_BATCH_ID=" + iCheckBatchId + " ,POLICY_SYSTEM_ID=" + iPolicySystemId + " ,ACTIVITY_TYPE=" + iActivityType + " ,ACCOUNT_ID=" + iAccountId + ",RESERVE_AMOUNT=" + iReserveAmount + ",RESERVE_STATUS=" + iReserveStatus + ",CHANGE_AMOUNT=" + iChangeAmount + ",CHECK_STATUS=" + iCheckStatus + ",VOID_FLAG=" + iVoidFlag + ",MOVE_HIST_TABLE_ID=" + iMoveHistTableId + ",MOVE_HIST_TABLE_KEY=" + iMoveHistKey + ",ADDITIONAL_UPL_DATA='" + sUploadData + "',DTTM_RCD_LAST_UPD ='" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',UPDATED_BY_USER ='" + p_userName + "'  WHERE ACTIVITY_ROW_ID = " + iActivityRowId;//RMA-23318
                        sSql = "UPDATE ACTIVITY_TRACK SET CLAIM_ID = " + p_iClaimId + " ,FOREIGN_TABLE_ID = " + p_iForeignTableId + " ,FOREIGN_TABLE_KEY=" + p_iForeignTableKey + ",UPLOAD_FLAG=-1,CHECK_BATCH_ID=" + iCheckBatchId + " ,POLICY_SYSTEM_ID=" + iPolicySystemId + " ,ACTIVITY_TYPE=" + iActivityType + " ,ACCOUNT_ID=" + iAccountId + ",RESERVE_AMOUNT=" + iReserveAmount + ",RESERVE_STATUS=" + iReserveStatus + ",CHANGE_AMOUNT=" + iChangeAmount + ",CHECK_STATUS=" + iCheckStatus + ",VOID_FLAG=" + iVoidFlag + ",MOVE_HIST_TABLE_ID=" + iMoveHistTableId + ",MOVE_HIST_TABLE_KEY=" + iMoveHistKey + ",ADDITIONAL_UPL_DATA='" + sUploadData + "',DTTM_RCD_LAST_UPD ='" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',UPDATED_BY_USER ='" + p_userName + "'" + ", RESERVE_HIST_ID = " + iReserveHistID + " WHERE ACTIVITY_ROW_ID = " + iActivityRowId;//RMA-23318
                    }
                }

                //aaggarwal29 : MITS 35586 end

                objConn.ExecuteNonQuery(sSql);
                //Payal RMA:13298 Starts
                ////Payal RMA:7484 Starts
                //if (GetPolicySystemTypeText(iPolicySystemId, p_connString) == GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.POINT))//Payal
                //{
                //    if (iCheckStatus == 479)
                //        SetUploadFlagToZeroForNP(objConn, iCheckStatus, iNextUniqueId, p_iForeignTableId, p_iForeignTableKey, iPolicySystemId, iVoidFlag, p_iClaimId);
                //}
                ////Payal RMA:7484 Ends
                //Payal RMA:13298 Ends


            }
            catch (RMAppException p_objExp)
            {
                throw p_objExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CreateLogForPolicyInterface", p_iClientId),
                    p_objExp);
            }
            finally
            {
                if (objConn != null)
                {
                    if (objConn.State == System.Data.ConnectionState.Open)
                    {
                        objConn.Close();
                    }
                    objConn.Dispose();
                }
            }
        }

        public static void CreateLogForPolicyInterface(DbConnection objConn, DbTransaction objTrans, int iActivityRowId, string p_userName, int p_iClaimId, int p_iForeignTableId, int p_iForeignTableKey, int iCheckBatchId, int iPolicySystemId, int iActivityType, int iAccountId, double iReserveAmount, int iReserveStatus, double iChangeAmount, int iCheckStatus, int iVoidFlag, int iIsCollection, bool bSetUploadToZero, int p_iClientId, int iMoveHistKey, int iMoveHistTableId, string sUploadData, int iRsvHistId) //aaggarwal29 : MITS 35586 changes//RMA-23318 - add iRsvHistId parameter
        {

            int iNextUniqueId = 0;
            DbWriter objWriter = null;

            try
            {

                //JIRA 23441 - start     
                if (GetPolicySystemTypeText(objConn.ConnectionString, iPolicySystemId) == CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.STAGING)) //RMA-10039
                {
                    bSetUploadToZero = true;
                }
                objWriter = DbFactory.GetDbWriter(objConn);
                objWriter.Tables.Add("ACTIVITY_TRACK");
                objWriter.Fields.Add("CLAIM_ID", p_iClaimId);
                objWriter.Fields.Add("FOREIGN_TABLE_ID  ", p_iForeignTableId);
                objWriter.Fields.Add("FOREIGN_TABLE_KEY  ", p_iForeignTableKey);
                objWriter.Fields.Add("CHECK_BATCH_ID  ", iCheckBatchId);
                objWriter.Fields.Add("POLICY_SYSTEM_ID  ", iPolicySystemId);
                objWriter.Fields.Add("ACTIVITY_TYPE  ", iActivityType);
                objWriter.Fields.Add("ACCOUNT_ID  ", iAccountId);
                objWriter.Fields.Add("RESERVE_AMOUNT  ", iReserveAmount);
                objWriter.Fields.Add("RESERVE_STATUS  ", iReserveStatus);
                objWriter.Fields.Add("CHANGE_AMOUNT  ", iChangeAmount);
                objWriter.Fields.Add("CHECK_STATUS  ", iCheckStatus);
                objWriter.Fields.Add("VOID_FLAG  ", iVoidFlag);
                objWriter.Fields.Add("IS_COLLECTION  ", iIsCollection);
                objWriter.Fields.Add("MOVE_HIST_TABLE_ID  ", iMoveHistTableId);
                objWriter.Fields.Add("MOVE_HIST_TABLE_KEY  ", iMoveHistKey);

                if (!string.IsNullOrEmpty(sUploadData))
                {
                    objWriter.Fields.Add("ADDITIONAL_UPL_DATA", sUploadData);
                }
                if (iActivityRowId == 0)
                {
                    //JIRA 23441 - start     
                    if (bSetUploadToZero)
                    {
                        objWriter.Fields.Add("UPLOAD_FLAG  ", 0);
                    }
                    else
                    {
                        //JIRA 23441 - end     
                        objWriter.Fields.Add("UPLOAD_FLAG  ", -1);
                    } //JIRA 23441   
                    objWriter.Fields.Add("DTTM_RCD_ADDED  ", System.DateTime.Now.ToString("yyyyMMddHHmmss"));
                    objWriter.Fields.Add("ADDED_BY_USER  ", p_userName);
                    objWriter.Fields.Add("DTTM_RCD_LAST_UPD  ", System.DateTime.Now.ToString("yyyyMMddHHmmss"));
                    objWriter.Fields.Add("UPDATED_BY_USER  ", p_userName);
                    iNextUniqueId = Utilities.GetNextUID(objConn, "ACTIVITY_TRACK", objTrans, p_iClientId);
                    objWriter.Fields.Add("ACTIVITY_ROW_ID", iNextUniqueId);
                }
                else
                {
                    if (bSetUploadToZero)
                    {
                        objWriter.Fields.Add("UPLOAD_FLAG  ", 0);
                    }
                    else
                    {
                        objWriter.Fields.Add("UPLOAD_FLAG  ", -1);
                    }
                    objWriter.Fields.Add("DTTM_RCD_LAST_UPD  ", System.DateTime.Now.ToString("yyyyMMddHHmmss"));
                    objWriter.Fields.Add("UPDATED_BY_USER  ", p_userName);
                    objWriter.Where.Add("ACTIVITY_ROW_ID=" + iActivityRowId);
                }
                objWriter.Fields.Add("RESERVE_HIST_ID", iRsvHistId);//RMA-23318
                objWriter.Execute(objTrans);



            }
            catch (RMAppException p_objExp)
            {
                throw p_objExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CreateLogForPolicyInterface", p_iClientId),
                    p_objExp);
            }
            finally
            {
                objWriter = null;
            }
        }

        public static string GetPolicySystemTypeText(string p_connString, int iPolicySystemId)
        {
            string sReturnValue = string.Empty;
            StringBuilder strSql = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            DbConnection objDbConn = null;

            try
            {
                objDbConn = DbFactory.GetDbConnection(p_connString);

                objDbConn.Open();

                strSql.AppendFormat("SELECT SHORT_CODE FROM CODES" +
                    " INNER JOIN POLICY_X_WEB ON POLICY_X_WEB.POLICY_SYSTEM_CODE = CODES.CODE_ID" +
                    " WHERE POLICY_X_WEB.POLICY_SYSTEM_ID = {0}", "~iPolicySystemId~");

                dictParams.Add("iPolicySystemId", iPolicySystemId);


                using (DbReader objRdr = DbFactory.ExecuteReader(objDbConn.ConnectionString, strSql.ToString(), dictParams))
                {
                    if (objRdr.Read())
                        sReturnValue = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                }


            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                if (objDbConn != null)
                {
                    if (objDbConn.State == System.Data.ConnectionState.Open)
                    {
                        objDbConn.Close();
                    }
                    objDbConn.Dispose();
                }
            }

            return sReturnValue;
        }

        public static void CreateWPADiary(string s_connString, string s_entryName, string s_entryNotes, int i_priority, int i_statusOpen, string s_assignedUser, string s_assigningUser, string s_assignedGroup, int i_isAttached, string s_attachTable, int i_attachRecordID, string s_regarding, string s_completeTime, string s_completeDate, string s_pipeSepValues)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                CreateWPADiary(s_connString, s_entryName, s_entryNotes, i_priority, i_statusOpen, s_assignedUser, s_assigningUser, s_assignedGroup, i_isAttached, s_attachTable, i_attachRecordID, s_regarding, s_completeTime, s_completeDate, s_pipeSepValues, 0);
            }
            else
                throw new Exception("CreateWPADiary" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486

        /// <summary>
        /// Diray Creation
        /// </summary>
        /// <param name="s_connString">s_connString</param>
        /// <param name="s_entryName">s_entryName</param>
        /// <param name="s_entryNotes">s_entryNotes</param>
        /// <param name="i_priority">1,2,3</param>
        /// <param name="i_statusOpen">-1,0,1</param>
        /// <param name="s_assignedUser">s_assignedUser</param>
        /// <param name="s_assigningUser">s_assigningUser</param>
        /// <param name="s_assignedGroup">s_assignedGroup</param>
        /// <param name="i_isAttached">-1,0,1</param>
        /// <param name="s_attachTable">s_attachTable</param>
        /// <param name="i_attachRecordID">i_attachRecordID</param>
        /// <param name="s_regarding">s_regarding</param>
        /// <param name="s_completeTime">s_completeTime</param>
        /// <param name="s_completeDate">s_completeDate</param>
        /// <param name="s_pipeSepValues">AUTO_CONFIRM|ATT_FORM_CODE|ATT_SEC_REC_ID|DIARY_VOID|DIARY_DELETED|NOTIFY_FLAG|ROUTE_FLAG|ESTIMATE_TIME|AUTO_ID</param>
        public static void CreateWPADiary(string s_connString, string s_entryName, string s_entryNotes, int i_priority, int i_statusOpen, string s_assignedUser, string s_assigningUser, string s_assignedGroup, int i_isAttached, string s_attachTable, int i_attachRecordID, string s_regarding, string s_completeTime, string s_completeDate, string s_pipeSepValues, int p_iClientId)
        {
            string[] arrPipeSepValues = null;
            DbWriter objWriter = null;
            int iAutoConfirm = 0;
            int iAttFormCode = 0;
            int iAttSecRecId = 0;
            int iDiaryVoid = 0;
            int iDiaryDeleted = 0;
            int iNotifyFlag = 0;
            int iRouteFlag = 0;
            int iEstimateTime = 0;
            int iAutoId = 0;
            try
            {
                arrPipeSepValues = s_pipeSepValues.Split('|');
                if (arrPipeSepValues != null && arrPipeSepValues.Length > 0)
                {
                    iAutoConfirm = Convert.ToInt32(arrPipeSepValues[0]);
                    if (arrPipeSepValues.Length > 1)
                        iAttFormCode = Convert.ToInt32(arrPipeSepValues[1]);
                    if (arrPipeSepValues.Length > 2)
                        iAttSecRecId = Convert.ToInt32(arrPipeSepValues[2]);
                    if (arrPipeSepValues.Length > 3)
                        iDiaryVoid = Convert.ToInt32(arrPipeSepValues[3]);
                    if (arrPipeSepValues.Length > 4)
                        iDiaryDeleted = Convert.ToInt32(arrPipeSepValues[4]);
                    if (arrPipeSepValues.Length > 5)
                        iNotifyFlag = Convert.ToInt32(arrPipeSepValues[5]);
                    if (arrPipeSepValues.Length > 6)
                        iRouteFlag = Convert.ToInt32(arrPipeSepValues[6]);
                    if (arrPipeSepValues.Length > 7)
                        iEstimateTime = Convert.ToInt32(arrPipeSepValues[7]);
                    if (arrPipeSepValues.Length > 8)
                        iAutoId = Convert.ToInt32(arrPipeSepValues[8]);
                }

                objWriter = DbFactory.GetDbWriter(s_connString);

                objWriter.Tables.Add("WPA_DIARY_ENTRY");

                objWriter.Fields.Add("ENTRY_ID", Utilities.GetNextUID(s_connString, "WPA_DIARY_ENTRY", p_iClientId));

                objWriter.Fields.Add("ENTRY_NAME", s_entryName);
                objWriter.Fields.Add("ENTRY_NOTES", s_entryNotes);
                // TODO: Need to fix Configuration and ConnectionStrings.
                objWriter.Fields.Add("CREATE_DATE", Conversion.ToDbDateTime(Conversion.GetOverRideDate(p_iClientId, null, null)));
                objWriter.Fields.Add("PRIORITY", i_priority);
                objWriter.Fields.Add("STATUS_OPEN", i_statusOpen);
                objWriter.Fields.Add("AUTO_CONFIRM", iAutoConfirm);

                objWriter.Fields.Add("ASSIGNED_USER", s_assignedUser);
                objWriter.Fields.Add("ASSIGNING_USER", s_assigningUser);
                objWriter.Fields.Add("ASSIGNED_GROUP", s_assignedGroup);
                objWriter.Fields.Add("IS_ATTACHED", i_isAttached);

                objWriter.Fields.Add("ATTACH_TABLE", s_attachTable);
                objWriter.Fields.Add("ATT_FORM_CODE", iAttFormCode);
                objWriter.Fields.Add("ATTACH_RECORDID", i_attachRecordID);
                objWriter.Fields.Add("REGARDING", s_regarding);
                objWriter.Fields.Add("ATT_SEC_REC_ID", iAttSecRecId);
                objWriter.Fields.Add("COMPLETE_TIME", s_completeTime);
                objWriter.Fields.Add("COMPLETE_DATE", s_completeDate);
                objWriter.Fields.Add("DIARY_VOID", iDiaryVoid);
                objWriter.Fields.Add("DIARY_DELETED", iDiaryDeleted);
                objWriter.Fields.Add("NOTIFY_FLAG", iNotifyFlag);
                objWriter.Fields.Add("ROUTE_FLAG", iRouteFlag);
                objWriter.Fields.Add("ESTIMATE_TIME", iEstimateTime);
                objWriter.Fields.Add("AUTO_ID", iAutoId);

                objWriter.Execute();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CreateWPADiary.Error", p_iClientId), p_objException);
            }
            finally
            {
                objWriter = null;
            }
        }

        ///  //mbahl3 jira RMA-8486
        /// <summary>
        /// Scripting assembly overload for GetAdjusterEID
        /// </summary>     
        public static int GetAdjusterEID(int iClaimId, string p_ConnString)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetAdjusterEID(iClaimId, p_ConnString, 0);
            }
            else
                throw new Exception("GetAdjusterEID" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }

        //mbahl3 jira RMA-8486
        /// <summary>
        /// Mgaba2: R8: SuperVisory Approval: Shifted this code from Reserve Worksheet to here as it is common to ReserveCurrent also
        /// Get the RM User Id corresponding to Current Adjuster
        /// </summary>
        /// <param name="iClaimId">Claim Id</param>
        /// <param name="p_ConnString">Connection String</param>
        /// <returns></returns>
        public static int GetAdjusterEID(int iClaimId, string p_ConnString, int p_iClientId)
        {
            string sSQL = string.Empty;
            int iCurrentAdjusterID = 0;
            int iRMUserID = 0;
            DbReader objReader = null;

            try
            {
                sSQL = "SELECT ADJUSTER_EID FROM CLAIM_ADJUSTER WHERE CLAIM_ID = " + iClaimId + " AND CURRENT_ADJ_FLAG <> 0";
                objReader = DbFactory.GetDbReader(p_ConnString, sSQL);
                using (objReader)
                {
                    while (objReader.Read())
                    {
                        iCurrentAdjusterID = Convert.ToInt32(objReader.GetValue("ADJUSTER_EID"));
                    }
                }

                if (iCurrentAdjusterID > 0)
                {
                    sSQL = "SELECT RM_USER_ID FROM ENTITY WHERE ENTITY_ID = " + iCurrentAdjusterID;
                    objReader = DbFactory.GetDbReader(p_ConnString, sSQL);
                    using (objReader)
                    {
                        while (objReader.Read())
                        {
                            iRMUserID = Conversion.ConvertObjToInt(objReader.GetValue("RM_USER_ID").ToString(), p_iClientId);//sbhatnagar21 for RMA 22842
                        }
                    }
                }
                iCurrentAdjusterID = iRMUserID;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.GetAdjusterEID.Error", p_iClientId), p_objException);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Dispose();
                    objReader = null;
                }
            }
            return (iCurrentAdjusterID);
        }

        //mbahl3 jira RMA-8486
        /// <summary>
        /// Scripting assembly overload for GetAdjusterUserID
        /// </summary>     
        public static int GetAdjusterUserID(string p_connString, int p_adjusterEID)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetAdjusterUserID(p_connString, p_adjusterEID, 0);
            }
            else
                throw new Exception("GetAdjusterUserID" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is ato Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486
        /// <summary>
        /// Return User ID of Adjuster.
        /// </summary>
        /// <param name="p_connString"></param>
        /// <param name="p_adjusterEID"></param>
        public static int GetAdjusterUserID(string p_connString, int p_adjusterEID, int p_iClientId)
        {
            string sSQL = string.Empty;
            int iRMUserID = 0;
            try
            {
                if (p_adjusterEID > 0)
                {
                    sSQL = "SELECT RM_USER_ID FROM ENTITY WHERE ENTITY_ID = " + p_adjusterEID;
                    iRMUserID = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(p_connString, sSQL), p_iClientId);
                }

                return iRMUserID;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CreateAdjusterSystemDiary.Error", p_iClientId), p_objException);
            }
        }

        /// <summary>
        /// Find next adjuster manager for Reserve approval.
        /// </summary>
        /// <param name="iManagerId"></param>
        /// <param name="iUserId"></param>
        /// <param name="p_iAdjId"></param>
        /// <param name="iClaimId"></param>
        /// <param name="iDataSourceId"></param>
        /// <param name="p_ConnString"></param>
        /// <returns></returns>
        public static int GetApprovalAdjusterID(int iManagerId, int iUserId, int p_iAdjId, int iClaimId, int iDataSourceId, string p_ConnString, int p_iClientId)
        {
            string sSQL = string.Empty;
            StringBuilder sbSQL = new StringBuilder();
            DbReader objReaderLOB = null;
            int iThisManagerID = 0;
            int iApproverID = 0;
            try
            {
                iApproverID = iManagerId;
                iThisManagerID = iManagerId;
                // If there is no manager assigned   
                if (iThisManagerID > 0)
                {
                    iApproverID = iThisManagerID;
                    iThisManagerID = GetManagerID(iThisManagerID, iDataSourceId, p_iClientId);

                    // If there is no manager assigned
                    if (iThisManagerID == 0)
                    {
                        iThisManagerID = p_iAdjId;
                    }
                    else if (iUserId == iThisManagerID)
                    {
                        iThisManagerID = GetManagerID(iUserId, iDataSourceId, p_iClientId);
                    }
                    else
                    {
                        iThisManagerID = GetApprovalAdjusterID(iThisManagerID, iUserId, p_iAdjId, iClaimId, iDataSourceId, p_ConnString, p_iClientId);  //vgupta79 RMA-32895 fixed.
                    }
                    iApproverID = iThisManagerID;
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.GetApprovalAdjusterID.Error", p_iClientId), p_objException);
            }
            finally
            {
                if (objReaderLOB != null)
                {
                    objReaderLOB.Dispose();
                    objReaderLOB = null;
                }
            }
            return iApproverID;
        }

        public static void GetBesConfFlag(int iDSNId, string sSecDsn, ref int iBES, ref int iConfRec)
        {
            bool m_blnSuccess = false;
            string sSQL = string.Empty;
            sSQL = "SELECT ORGSEC_FLAG, CONF_FLAG FROM DATA_SOURCE_TABLE WHERE DSNID = " + iDSNId;
            using (DbReader objDbReader = DbFactory.GetDbReader(sSecDsn, sSQL))
            {
                if (objDbReader != null)
                {
                    if (objDbReader.Read())
                    {

                        iBES = Conversion.CastToType<int>(objDbReader.GetValue("ORGSEC_FLAG").ToString(), out m_blnSuccess);
                        iConfRec = Conversion.CastToType<int>(objDbReader.GetValue("CONF_FLAG").ToString(), out m_blnSuccess); //pmittal5
                    }
                }
            }
        }

        public static int GetChildIDFromParent(int p_ChildTableID, int p_ParentCodeID, string sConnectionString, int p_iClientId)
        {
            int iChildCodeID = 0;
            StringBuilder sbSQL = null;

            try
            {
                sbSQL = new StringBuilder();
                sbSQL.AppendFormat(String.Format("SELECT CODE_ID FROM CODES WHERE TABLE_ID = {0} AND RELATED_CODE_ID= {1}  AND DELETED_FLAG=0 ORDER BY SHORT_CODE", p_ChildTableID, p_ParentCodeID));
                using (DbReader objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        if (objReader.GetValue("CODE_ID") != DBNull.Value)
                        {
                            iChildCodeID = objReader.GetInt32("CODE_ID");
                            break;
                        }
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.GetChildIDFromParent.Error", p_iClientId), p_objException);
            }
            return iChildCodeID;
        }

        public static void GetDedReserveMappingValues(string m_sDSN, int reservetype, ref int iDedReserveType, ref int iDedTransactionType, ref int iReserveSubType, int p_iLOB, int p_iClientId)
        {
            DbReader objDbReader = null;
            String sSql = null;
            ArrayList alRecoveryDetails = null;
            bool bRetrieveFromDb = false;
            string sKey = String.Format("{0}_{1}_DED", m_sDSN, reservetype);

            if (m_Cache != null)
            {
                if (m_Cache.ContainsKey(sKey))
                {
                    alRecoveryDetails = (ArrayList)m_Cache[sKey];
                }
                else
                {
                    bRetrieveFromDb = true;
                }
            }
            else
            {
                bRetrieveFromDb = true;
            }
            if (bRetrieveFromDb)
            {
                //sSql = string.Format("Select 1 ISRecoveryReserve from CODES C inner join codes parent on C.RELATED_CODE_ID = parent.CODE_ID WHERE C.CODE_ID = {0} and parent.SHORT_CODE = 'R'", reservetype);
                //objDbReader = DbFactory.GetDbReader(m_sDSN, sSql);
                //using (objDbReader)
                //{
                //    if (objDbReader.Read())
                //    {
                //        bisRecoveryReserve = true;
                //    }
                //}

                //if (!bisRecoveryReserve)
                //{
                sSql = string.Format("SELECT DED_RESERVE_TYPE_CODE,DED_TRANS_TYPE_CODE, RESERVE_SUB_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE RESERVE_TYPE_CODE= {0} AND LOB_CODE = {1}", reservetype, p_iLOB);

                objDbReader = DbFactory.GetDbReader(m_sDSN, sSql);
                using (objDbReader)
                {
                    if (objDbReader.Read())
                    {
                        iDedReserveType = Conversion.ConvertObjToInt(objDbReader.GetValue("DED_RESERVE_TYPE_CODE"), p_iClientId);
                        iDedTransactionType = Conversion.ConvertObjToInt(objDbReader.GetValue("DED_TRANS_TYPE_CODE"), p_iClientId);
                        iReserveSubType = Conversion.ConvertObjToInt(objDbReader.GetValue("RESERVE_SUB_TYPE_CODE"), p_iClientId);
                    }
                }
                alRecoveryDetails = new ArrayList();
                alRecoveryDetails.Add(iDedReserveType);
                alRecoveryDetails.Add(iDedTransactionType);
                alRecoveryDetails.Add(iReserveSubType);

                // TODO: Check for IConfiguration.  
                if (m_Cache == null)
                    m_Cache = new CacheTable(p_iClientId, null);
                m_Cache.Add(sKey, alRecoveryDetails);
            }
            iDedReserveType = Conversion.ConvertObjToInt(alRecoveryDetails[0], p_iClientId);
            iDedTransactionType = Conversion.ConvertObjToInt(alRecoveryDetails[1], p_iClientId);
            iReserveSubType = Conversion.ConvertObjToInt(alRecoveryDetails[2], p_iClientId);
        }

        public static string GetDedReserveValues(string p_sDSN, int p_iClientId, int p_iLobCode = 0)
        {
            DbReader objDbReader = null;
            String sSql = null;
            List<String> columnData = new List<String>();
            string sDedReserveValues = string.Empty;
            bool bRetrieveFromDb = false;
            string sKey = String.Format("{0}_{1}_DEDR", p_sDSN, p_iLobCode);

            if (m_Cache == null || (m_Cache != null && !m_Cache.ContainsKey(sKey)))
            {
                bRetrieveFromDb = true;
            }
            if (bRetrieveFromDb)
            {
                if (p_iLobCode > 0)
                    sSql = string.Format("SELECT DED_RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE LOB_CODE = {0}", p_iLobCode);
                else
                    sSql = "SELECT DED_RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING";
                objDbReader = DbFactory.GetDbReader(p_sDSN, sSql);
                using (objDbReader)
                {
                    while (objDbReader.Read())
                    {
                        columnData.Add(Convert.ToString(objDbReader.GetInt32(0)));

                    }
                }
                sDedReserveValues = string.Join(",", columnData);
                // TODO: Need to set IConfiguration.
                if (m_Cache == null)
                    m_Cache = new CacheTable(p_iClientId, null);
                m_Cache.Add(sKey, sDedReserveValues);
            }
            sDedReserveValues = Conversion.ConvertObjToStr(m_Cache[sKey]);
            return sDedReserveValues;
        }

        public static int GetDeductibleTypeCode(string sConnectionString, int iPolCvgId, int iClaimId, int iClientId)
        {
            StringBuilder sbSQL = null;
            int iDedTypeCode = 0;
            try
            {
                sbSQL = new StringBuilder();
                sbSQL.AppendFormat(String.Format("SELECT CPD.DED_TYPE_CODE FROM CLAIM_X_POL_DED CPD INNER JOIN CLAIM C ON CPD.CLAIM_ID = C.CLAIM_ID WHERE CPD.POLCVG_ROW_ID = {0} AND CPD.CLAIM_ID = {1}", iPolCvgId, iClaimId));
                using (DbReader objReader = DbFactory.GetDbReader(sConnectionString, sbSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        if (objReader.GetValue("DED_TYPE_CODE") != DBNull.Value)
                        {
                            iDedTypeCode = objReader.GetInt32("DED_TYPE_CODE");
                        }
                    }
                }
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.GetDeductibleTypeCode.Error", iClientId), p_objException);
            }
            finally
            {
                sbSQL = null;
            }
            return iDedTypeCode;
        }

        public static int GetGroupID(int iManagerId, string p_sConnString)
        {
            // 12/17/2010 - mcapps2 MITS 22943
            //mcapps2 - The manager may not and most likely will not be in the same group as the last user, we need to get the correct group id
            int iThisGroupID = 0;
            string sSQL = string.Empty;
            DbReader objReader = null;

            try
            {
                sSQL = "SELECT GROUP_ID FROM USER_MEMBERSHIP WHERE USER_ID = " + iManagerId;
                objReader = DbFactory.GetDbReader(p_sConnString, sSQL);
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        iThisGroupID = Convert.ToInt32(objReader.GetValue("GROUP_ID"));
                    }
                }
                objReader.Close();
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException("An Error Occured Getting The Group ID For The Manager", p_objException);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Dispose();
                    objReader = null;
                }
            }
            return iThisGroupID;
        }

        public static int GetLobOrTopLevelManagerID(int iLOBCode, bool bNotifyImmediateSup, string p_sConnString, int p_iUserId, double p_dAmount, int p_iClaimId, string p_sRecoverycode, bool b_AddRecoveryReservetoTotalIncurredAmount, int RcRowID, string iCurrentReserveTypeCode)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetLobOrTopLevelManagerID(iLOBCode, bNotifyImmediateSup, p_sConnString, p_iUserId, p_dAmount, 0, p_iClaimId, p_sRecoverycode, b_AddRecoveryReservetoTotalIncurredAmount, RcRowID, iCurrentReserveTypeCode);
            }
            else
                throw new Exception("GetLobOrTopLevelManagerID" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486
        /// <summary>
        /// 
        /// </summary>
        /// <param name="iLOBCode"></param>
        /// <param name="bNotifyImmediateSup"></param>
        /// <param name="p_sConnString"></param>
        /// <param name="p_iUserId"></param>
        /// <param name="p_dAmount"></param>
        /// <returns></returns>
        public static int GetLobOrTopLevelManagerID(int iLOBCode, bool bNotifyImmediateSup, string p_sConnString, int p_iUserId, double p_dAmount, int p_iClientId, int p_iClaimId, string p_sRecoverycode, bool b_AddRecoveryReservetoTotalIncurredAmount, int RcRowID, string iCurrentReserveTypeCode)
        {
            //JIRA RMA-16539 ajohari2

            string sSQL = string.Empty;
            long lReserveMaxAmount = 0;
            long lIncurredMaxAmount = 0;
            int iApproverID = 0;
            double dClaimIncurredAmount = 0.0;
            //int iApproverIDNew = 0;
            bool bClaimIncurredLimit = false;
            bool bClaimReserveLimit = false;
            StringBuilder sbSQL = null;

            bool bResLimit = false;
            bool bClaimIncLimit = false;
            bool bUseHoldReserves = false;
            bool bUseHoldIncurredLimits = false;

            try
            {
                sbSQL = new StringBuilder();
                sbSQL.Append(" SELECT  CLM_INC_LMT_FLAG, RES_LMT_FLAG");
                sbSQL.Append(" FROM SYS_PARMS_LOB,CLAIM WHERE CLAIM.CLAIM_ID = " + p_iClaimId);
                sbSQL.Append(" AND CLAIM.LINE_OF_BUS_CODE = SYS_PARMS_LOB.LINE_OF_BUS_CODE ");

                using (DbReader objReader = DbFactory.GetDbReader(p_sConnString, sbSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        bResLimit = Conversion.ConvertLongToBool
                            (Conversion.ConvertStrToLong
                            (objReader.GetValue("RES_LMT_FLAG").ToString()), p_iClientId);


                        bClaimIncLimit = Conversion.ConvertLongToBool
                            (Conversion.ConvertStrToLong
                            (objReader.GetValue("CLM_INC_LMT_FLAG").ToString()), p_iClientId);

                    }
                }
                sbSQL.Remove(0, sbSQL.Length);

                sbSQL = new StringBuilder(@"SELECT USE_HOLD_RESERVES,USE_HOLD_INCURRED_LIMITS FROM CHECK_OPTIONS");


                using (DbReader objReader = DbFactory.GetDbReader(p_sConnString, sbSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        bUseHoldReserves = Conversion.ConvertLongToBool
                            (Conversion.ConvertStrToLong
                            (objReader.GetValue("USE_HOLD_RESERVES").ToString()), p_iClientId);


                        bUseHoldIncurredLimits = Conversion.ConvertLongToBool
                            (Conversion.ConvertStrToLong
                            (objReader.GetValue("USE_HOLD_INCURRED_LIMITS").ToString()), p_iClientId);

                    }
                }
                sbSQL.Remove(0, sbSQL.Length);

                sSQL = "SELECT USER_ID,RESERVE_MAX,CLAIM_INCURRED_MAX FROM LOB_SUP_APPROVAL WHERE LOB_CODE = " + iLOBCode;

                using (DbReader objReader = DbFactory.GetDbReader(p_sConnString, sSQL))
                {
                    while (objReader.Read())
                    {
                        iApproverID = Convert.ToInt32(objReader.GetValue("USER_ID"));
                        lReserveMaxAmount = Convert.ToInt64(objReader.GetValue("RESERVE_MAX"));
                        if (!string.IsNullOrEmpty(objReader.GetValue("CLAIM_INCURRED_MAX").ToString()))
                        {
                            lIncurredMaxAmount = Convert.ToInt64(objReader.GetValue("CLAIM_INCURRED_MAX"));//RMA-36775
                        }

                        if (bResLimit && bUseHoldReserves)
                        {
                            if (p_dAmount <= lReserveMaxAmount)
                            {
                                bClaimReserveLimit = false;
                            }
                            else
                            {
                                bClaimReserveLimit = true;
                            }
                        }

                        if (bClaimIncLimit && bUseHoldIncurredLimits)
                        {
                            dClaimIncurredAmount = CalculateClaimIncurredLimits(p_iClaimId, p_dAmount, p_sRecoverycode, b_AddRecoveryReservetoTotalIncurredAmount, p_sConnString, p_iClientId, RcRowID, iCurrentReserveTypeCode);

                            if (dClaimIncurredAmount <= lIncurredMaxAmount)//JIRA RMA-16539 ajohari2
                            {
                                bClaimIncurredLimit = false;
                            }
                            else
                            {
                                bClaimIncurredLimit = true;
                            }
                        }


                        if (bNotifyImmediateSup && iApproverID != 0 && p_iUserId != iApproverID)
                        {
                            return iApproverID;
                        }
                        else if (!bClaimReserveLimit && !bClaimIncurredLimit)
                        {
                            if (iApproverID != 0 && p_iUserId != iApproverID)
                            {
                                return iApproverID;
                            }
                            else
                            {
                                iApproverID = 0;
                            }
                        }
                        else
                        {
                            iApproverID = 0;
                        }

                        if (iApproverID > 0)
                            return iApproverID;
                    }
                }

                //Get Top level user
                using (DbReader objReader = DbFactory.GetDbReader(p_sConnString, "SELECT * FROM LOB_SUP_APPROVAL WHERE LOB_CODE = -1"))
                {
                    if (objReader.Read())
                    {
                        iApproverID = Convert.ToInt32(objReader.GetValue("USER_ID"));
                    }
                }

            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.GetLobOrTopLevelManagerID.Error", p_iClientId), p_objException);
            }
            finally
            {

            }
            return iApproverID;
        }

        ///  npadhy Overload to be called from scripts
        /// <summary>
        /// Scripting assembly overload for GetLobOrTopLevelManagerIDForClaimInc
        /// </summary>     
        public static int GetLobOrTopLevelManagerIDForClaimInc(int iLOBCode, bool bNotifyImmediateSup, string p_sConnString, int p_iUserId, double p_dAmount, int p_iClaimId, string p_sRecoverycode, bool b_AddRecoveryReservetoTotalIncurredAmount, int RcRowID, string iCurrentReserveTypeCode)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetLobOrTopLevelManagerIDForClaimInc(iLOBCode, bNotifyImmediateSup, p_sConnString, p_iUserId, p_dAmount, 0, p_iClaimId, p_sRecoverycode, b_AddRecoveryReservetoTotalIncurredAmount, RcRowID, iCurrentReserveTypeCode);
            }
            else
                throw new Exception("GetLobOrTopLevelManagerIDForClaimInc" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }

        //Jira 6385//JIRA RMA-16539 ajohari2
        public static int GetLobOrTopLevelManagerIDForClaimInc(int iLOBCode, bool bNotifyImmediateSup, string p_sConnString, int p_iUserId, double p_dAmount, int p_iClientId, int p_iClaimId, string p_sRecoverycode, bool b_AddRecoveryReservetoTotalIncurredAmount, int RcRowID, string iCurrentReserveTypeCode)
        {
            string sSQL = string.Empty;
            long lMaxAmount = 0;
            int iApproverID = 0;
            double dClaimIncurredAmount = 0.0;
            bool bClaimIncurredLimit = false;

            try
            {
                //JIRA RMA-16539 ajohari2
                dClaimIncurredAmount = CalculateClaimIncurredLimits(p_iClaimId, p_dAmount, p_sRecoverycode, b_AddRecoveryReservetoTotalIncurredAmount, p_sConnString, p_iClientId, RcRowID, iCurrentReserveTypeCode);


                sSQL = "SELECT USER_ID,CLAIM_INCURRED_MAX FROM LOB_SUP_APPROVAL WHERE LOB_CODE = " + iLOBCode;

                using (DbReader objReader = DbFactory.GetDbReader(p_sConnString, sSQL))
                {
                    while (objReader.Read())
                    {
                        iApproverID = Convert.ToInt32(objReader.GetValue("USER_ID"));
                        lMaxAmount = Convert.ToInt64(objReader.GetValue("CLAIM_INCURRED_MAX"));


                        //if (dClaimIncurredAmount < lMaxAmount)//JIRA RMA-16539 ajohari2
                        //{
                        //    //MGaba2:MITS 19099:Reserve Worksheet doesnot reach LOB level Supervisor if amount doesnt lies in his limit
                        //    //if Immediate supervisor setting is checked and LOB manager is not the current user,return LOB manager
                        //    //otherwise top level manager
                        //    if (bNotifyImmediateSup && iApproverID != 0 && p_iUserId != iApproverID)
                        //    {
                        //        return iApproverID;
                        //    }
                        //    else if (iApproverID != 0 && p_iUserId != iApproverID)
                        //    {
                        //        return iApproverID;
                        //    }
                        //    else
                        //    {
                        //        iApproverID = 0;
                        //    }
                        //}
                        //}

                        if (dClaimIncurredAmount <= lMaxAmount)
                        {
                            bClaimIncurredLimit = false;
                        }
                        else
                        {
                            bClaimIncurredLimit = true;
                        }

                        if (bNotifyImmediateSup && iApproverID != 0 && p_iUserId != iApproverID)
                        {
                            return iApproverID;
                        }
                        else if (!bClaimIncurredLimit)
                        {
                            if (iApproverID != 0 && p_iUserId != iApproverID)
                            {
                                return iApproverID;
                            }
                            else
                            {
                                iApproverID = 0;
                            }
                        }
                        else
                        {
                            iApproverID = 0;
                        }

                        if (iApproverID > 0)
                            return iApproverID;
                    }
                }

                //Get Top level user
                using (DbReader objReader = DbFactory.GetDbReader(p_sConnString, "SELECT * FROM LOB_SUP_APPROVAL WHERE LOB_CODE = -1"))
                {
                    if (objReader.Read())
                    {
                        iApproverID = Convert.ToInt32(objReader.GetValue("USER_ID"));
                    }
                }

            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.GetLobOrTopLevelManagerID.Error", p_iClientId), p_objException);
            }
            finally
            {

            }
            return iApproverID;
        }
        public static int GetPaymentReserveFromDedReserve(string m_sDSN, int p_iDedReserveType, int p_iLOB, int p_iClientId)
        {
            String sSql = null;
            bool bRetrieveFromDb = false;
            int iPaymentReserve = 0;
            string sKey = String.Format("{0}_{1}_PMT", m_sDSN, p_iDedReserveType);

            if (m_Cache == null || (m_Cache != null && !m_Cache.ContainsKey(sKey)))
            {
                bRetrieveFromDb = true;
            }
            if (bRetrieveFromDb)
            {
                sSql = string.Format("SELECT RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE DED_RESERVE_TYPE_CODE = {0} AND LOB_CODE = {1}", p_iDedReserveType, p_iLOB);

                iPaymentReserve = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sDSN, sSql), p_iClientId);
                // need to populate IConfiguration
                if (m_Cache == null)
                    m_Cache = new CacheTable(p_iClientId, null);
                m_Cache.Add(sKey, iPaymentReserve);
            }
            iPaymentReserve = Conversion.ConvertObjToInt(m_Cache[sKey], p_iClientId);
            return iPaymentReserve;
        }

        public static int GetPolCovSeq(int iClaimId, int iClaimantEid, int iCoverageLossId, string sConnectionString)
        {
            StringBuilder sbSQL = null;
            DataView dv = null;
            DataSet objDataSet = null;
            DataTable dtDataTable = null;
            int iMax = 0;
            int iPolicyCvgSeqNo = 0;
            try
            {
                sbSQL = new StringBuilder();
                sbSQL.Append("SELECT RC.RC_ROW_ID,RC.POLCVG_LOSS_ROW_ID,RC.CLAIMANT_EID,PT.COVERAGE_TYPE_CODE, RC.POLICY_CVG_SEQNO as PolicyCvgSeqNo FROM");
                sbSQL.Append(" RESERVE_CURRENT RC, COVERAGE_X_LOSS CL,POLICY_X_CVG_TYPE PT WHERE RC.CLAIM_ID = " + iClaimId + " and RC.CLAIMANT_EID = " + iClaimantEid + "");
                sbSQL.Append(" AND CL.CVG_LOSS_ROW_ID = RC.POLCVG_LOSS_ROW_ID AND CL.POLCVG_ROW_ID = PT.POLCVG_ROW_ID  ORDER BY RC.POLICY_CVG_SEQNO DESC");
                objDataSet = DbFactory.GetDataSet(sConnectionString, sbSQL.ToString(), 0);
                if (objDataSet != null && objDataSet.Tables[0] != null && objDataSet.Tables[0].Rows.Count > 0)
                {
                    dv = new DataView();
                    dv = objDataSet.Tables[0].DefaultView;
                    dv.RowFilter = "POLCVG_LOSS_ROW_ID =" + iCoverageLossId;
                    dtDataTable = dv.ToTable();
                    if (dv != null && dv.Count > 0)
                    {
                        iPolicyCvgSeqNo = Conversion.ConvertStrToInteger(Conversion.ConvertObjToStr(dtDataTable.Rows[0]["PolicyCvgSeqNo"]));
                    }
                    else
                    {
                        dv.RowFilter = string.Empty;
                        dtDataTable = dv.ToTable();
                        iMax = Conversion.ConvertStrToInteger(Conversion.ConvertObjToStr(dtDataTable.Rows[0]["PolicyCvgSeqNo"]));
                        iPolicyCvgSeqNo = iMax + 1;
                    }


                }
                else
                {
                    iPolicyCvgSeqNo = 1;
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                objDataSet = null;
                dv = null;
                dtDataTable = null;
                sbSQL = null;
            }
            return iPolicyCvgSeqNo;
        }

        public static int GetPolicyCurrencyCode(int iClaimId, string sConnString, int p_iClientId)
        {
            object oPolicyCurrCode = null;
            int iPolicyCurrCode = 0;
            oPolicyCurrCode = DbFactory.ExecuteScalar(sConnString, "SELECT CURRENCY_CODE FROM POLICY WHERE POLICY_ID IN (SELECT PRIMARY_POLICY_ID FROM CLAIM WHERE CLAIM_ID= " + iClaimId + ")");
            iPolicyCurrCode = oPolicyCurrCode == null ? 0 : int.Parse(Conversion.ConvertObjToStr(oPolicyCurrCode));
            return iPolicyCurrCode;
        }

        public static bool GetReserveBalanceSettings(int iPolCvgRowId, string sConnectStr, int iClientId)
        {
            bool bReturn = false;
            int iPolicySystemId = 0;
            try
            {
                iPolicySystemId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(sConnectStr, " SELECT POLICY.POLICY_SYSTEM_ID FROM POLICY_X_CVG_TYPE INNER JOIN POLICY_X_UNIT ON  POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID INNER JOIN POLICY ON POLICY.POLICY_ID= POLICY_X_UNIT.POLICY_ID WHERE POLICY_X_CVG_TYPE.POLCVG_ROW_ID= " + iPolCvgRowId), iClientId);

                if (iPolicySystemId > 0)
                {
                    bReturn = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(sConnectStr, " SELECT SET_RES_BAL_TO_ZERO FROM POLICY_X_WEB  WHERE POLICY_SYSTEM_ID= " + iPolicySystemId), iClientId);

                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return bReturn;
        }

        public static int GetReserveLockedPayment(int iRcRowId, DbConnection dbConnection)
        {
            try
            {

                using (DbReader objrdr = dbConnection.ExecuteReader("SELECT TRANS_ID,IS_LOCKED FROM RSV_SUP_APPROVAL_HIST WHERE RC_ROW_ID=" + iRcRowId + "  ORDER BY RSV_HIST_ROW_ID DESC"))
                {
                    if (objrdr.Read())
                    {
                        if (objrdr.GetBoolean("IS_LOCKED"))
                        {
                            return objrdr.GetInt("TRANS_ID");
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return 0;
        }

        public static string GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR UnitTypeInd)
        {
            string sUnitType;
            switch (UnitTypeInd)
            {
                case Constants.UNIT_TYPE_INDICATOR.VEHICLE:
                    sUnitType = "V";
                    break;
                case Constants.UNIT_TYPE_INDICATOR.PROPERTY:
                    sUnitType = "P";
                    break;
                case Constants.UNIT_TYPE_INDICATOR.SITE:
                    sUnitType = "S";
                    break;
                case Constants.UNIT_TYPE_INDICATOR.STAT:
                    sUnitType = "SU";
                    break;
                case Constants.UNIT_TYPE_INDICATOR.INSURED:
                    sUnitType = "I";
                    break;
                default:
                    sUnitType = string.Empty;
                    break;
            }
            return sUnitType;
        }

        public static void GetUserDetails(string p_sLogInName, string p_sSecConStr, int p_iDSNId, ref string p_sEmail, ref string p_sUserName)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                GetUserDetails(p_sLogInName, p_sSecConStr, p_iDSNId, ref p_sEmail, ref p_sUserName, 0);
            }
            else
                throw new Exception("GetUserDetails" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486


        /// get the emails address and user name of a user
        /// </summary>
        /// <param name="p_sLogInName">log in name of the user</param>
        /// <param name="p_sSecConStr">security database connection string</param>
        /// <param name="p_iDSNId">DSN id</param>
        /// <param name="p_sEmail">email id to be returned</param>
        /// <param name="p_sUserName">user name to be returned</param>
        public static void GetUserDetails(string p_sLogInName, string p_sSecConStr, int p_iDSNId, ref string p_sEmail,
            ref string p_sUserName, int p_iClientId)
        {
            string sSQL = string.Empty;
            DataSet objDS = null;

            try
            {
                sSQL = "SELECT LAST_NAME, FIRST_NAME, EMAIL_ADDR FROM USER_TABLE, USER_DETAILS_TABLE WHERE "
                    + " USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID AND USER_DETAILS_TABLE.LOGIN_NAME = '"
                    + p_sLogInName
                    + "' AND DSNID = " + p_iDSNId;
                objDS = DbFactory.GetDataSet(p_sSecConStr, sSQL, p_iClientId);
                //Vaibhav for Safeway on 03/30/2009: Added condition for checking the dataset contains any row or not
                if (objDS.Tables[0].Rows.Count > 0)
                {
                    p_sEmail = Conversion.ConvertObjToStr(objDS.Tables[0].Rows[0]["EMAIL_ADDR"]);
                    p_sUserName = Conversion.ConvertObjToStr(objDS.Tables[0].Rows[0]["FIRST_NAME"]) + " " +
                        Conversion.ConvertObjToStr(objDS.Tables[0].Rows[0]["LAST_NAME"]);
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.GettingUserDetail.Error", p_iClientId), p_objException);
            }
            finally
            {
                if (objDS != null)
                    objDS.Dispose();
            }
        }

        public static double GSTRate(string sConnStr, int iCountryID, int clientid)
        {
            bool usegst = false;
            bool autocaladjdesc = false;
            double gstrate = 0;

            try
            {
                CommonFunctions.GetGSTSettings(sConnStr, iCountryID, clientid, ref usegst, ref gstrate, ref autocaladjdesc);
            }
            catch (Exception)
            {
                return gstrate;
            }
            return gstrate;
        }

        public static bool IsReserveLocked(int ircrowid, DbConnection objconn, int iclientid)
        {
            try
            {
                return Conversion.ConvertObjToBool(objconn.ExecuteScalar(string.Format("SELECT IS_LOCKED FROM RESERVE_CURRENT WHERE RC_ROW_ID = '{0}' ", ircrowid)), iclientid);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_iRSVHistRowId"></param>
        /// <param name="p_sReason"></param>
        /// <param name="p_iSubmittedTo"></param>
        /// <param name="p_iSubmittedBy"></param>
        /// <param name="p_ResStatusCode"></param>
        /// <param name="p_sConnString"></param>
        //mbahl3 Reserve Approval Enhancement Mits 32471//JIRA RMA-13983 (RMA-18339) ajohari2
        public static int SaveToSupHistTable(int p_iRSVHistRowId, int p_iSubmittedTo, int p_iSubmittedBy, int p_iResStatusCode, string p_sConnString, int p_iRcRowId, int p_iOrigStatusCode, double p_dOrigStatusAmount, string p_sEnteredByUser, string p_sDttmRcdAdded, string p_sDateEntered, string p_sApprovedBy, double p_dReserveAmount, string p_sApproveRejectReason, StringBuilder sbText, int p_ClaimId, int p_iActType, int p_iClientId, bool p_bUseClaimActivityLog, bool bNotHold, double p_dOrigStatusClaimCurrAmount, double p_dOrigStatusPolicyCurrAmount, double p_dClaimToBaseCurrRate, double p_dClaimToPolicyCurrRate, int islocked = 0, int iTransId = 0)//mbahl3 Reserve Approval Enhancement Mits 32471 
        {
            string sSql = string.Empty;
            DbConnection objConn = null;
            DbWriter dbWriter = null;
            int iRSVHistId = 0;
            try
            {
                iRSVHistId = Utilities.GetNextUID(p_sConnString, "RSV_SUP_APPROVAL_HIST", p_iClientId);
                dbWriter = DbFactory.GetDbWriter(p_sConnString);
                dbWriter.Tables.Add("RSV_SUP_APPROVAL_HIST");
                dbWriter.Fields.Add("RSV_HIST_ROW_ID", iRSVHistId);
                dbWriter.Fields.Add("RSV_ROW_ID", p_iRSVHistRowId);
                dbWriter.Fields.Add("RES_STATUS_CODE", p_iResStatusCode);
                dbWriter.Fields.Add("SUBMITTED_TO", p_iSubmittedTo);
                dbWriter.Fields.Add("SUBMITTED_BY", p_iSubmittedBy);
                // TODO: Fix IConfiguration and ConnectionStrings
                dbWriter.Fields.Add("DTTM_SUBMISSION", Conversion.ToDbDateTime(Conversion.GetOverRideDate(p_iClientId, null, null)));
                dbWriter.Fields.Add("RC_ROW_ID", p_iRcRowId);
                dbWriter.Fields.Add("DTTM_RCD_ADDED", p_sDttmRcdAdded);
                dbWriter.Fields.Add("DATE_ENTERED", p_sDateEntered);
                dbWriter.Fields.Add("ORIGINAL_RES_STATUS_CODE", p_iOrigStatusCode);
                dbWriter.Fields.Add("ORIGINAL_RESERVE_AMOUNT", p_dOrigStatusAmount);
                dbWriter.Fields.Add("ADDED_BY_USER", p_sEnteredByUser);
                dbWriter.Fields.Add("APPROVER_ID", p_iSubmittedTo);

                if (!string.IsNullOrEmpty(p_sApprovedBy))
                {
                    dbWriter.Fields.Add("APPROVED_BY", p_sApprovedBy);
                }
                dbWriter.Fields.Add("NEW_RESERVE_AMOUNT", p_dReserveAmount);
                dbWriter.Fields.Add("APPROVE_REJECT_REASON", p_sApproveRejectReason);//JIRA RMA-13983 (RMA-18339) ajohari2
                //RMA-22390 smishra54
                dbWriter.Fields.Add("ORIG_CLAIM_CURR_RESERVE_AMT", p_dOrigStatusClaimCurrAmount);
                dbWriter.Fields.Add("ORIG_POLICY_CURR_RESERVE_AMT", p_dOrigStatusPolicyCurrAmount);
                dbWriter.Fields.Add("CLAIM_TO_BASE_CUR_RATE", p_dClaimToBaseCurrRate);
                dbWriter.Fields.Add("CLAIM_TO_POLICY_CUR_RATE", p_dClaimToPolicyCurrRate);
                dbWriter.Fields.Add("IS_LOCKED", islocked);
                dbWriter.Fields.Add("TRANS_ID", iTransId);
                //RMA-22390 end
                dbWriter.Execute();

                //RMA-64157 ,ksheethal start
                objConn = DbFactory.GetDbConnection(p_sConnString);
                objConn.Open();
                sSql = "UPDATE RESERVE_CURRENT SET UPDATED_BY_USER ='" + p_sEnteredByUser + "' WHERE RC_ROW_ID =" + p_iRcRowId + " AND CLAIM_ID = " + p_ClaimId;
                objConn.ExecuteNonQuery(sSql);
                //RMA-64157 end

                //RMA-36183 ,vgupta203 start
                ////RMA-17183
                //if (p_bUseClaimActivityLog && bNotHold)
                //{

                //     sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ReasonCode", p_iClientId)) + ": ");
                //        sbText.Append(p_sApproveRejectReason);

                //        //RMA-17183


                //        CreateClaimActivityLog(p_sConnString, p_sEnteredByUser, p_ClaimId.ToString(), p_iActType, sbText.ToString(), p_iClientId);

                //}
                //RMA-36183,vgupta203 end
            }
            catch (Exception p_objException)
            {
                iRSVHistId = 0;
                throw new RMAppException(Globalization.GetString("CommonFunctions.SaveToSupHistTable.Error", p_iClientId), p_objException);
            }
            finally
            {

                dbWriter = null;
            }
            return iRSVHistId;
        }
        public static int SaveToSupHistTable(int p_iRSVHistRowId, int p_iSubmittedTo, int p_iSubmittedBy, int p_iResStatusCode, DbConnection dbConnection, int p_iRcRowId, int p_iOrigStatusCode, double p_dOrigStatusAmount, string p_sEnteredByUser, string p_sDttmRcdAdded, string p_sDateEntered, string p_sApprovedBy, double p_dReserveAmount, string p_sApproveRejectReason, StringBuilder sbText, int p_ClaimId, int p_iActType, int p_iClientId, bool p_bUseClaimActivityLog, bool bNotHold, double p_dOrigStatusClaimCurrAmount, double p_dOrigStatusPolicyCurrAmount, double p_dClaimToBaseCurrRate, double p_dClaimToPolicyCurrRate, int islocked = 0, int iTransId = 0)//mbahl3 Reserve Approval Enhancement Mits 32471 
        {
            string sSql = string.Empty;
            //Riskmaster.Db.DbConnection objConn = null;
            DbWriter dbWriter = null;
            int iRSVHistId = 0;
            try
            {
                // StringBuilder sbTempSQL = new StringBuilder();

                //if (p_iSubmittedTo > 0)
                //{

                iRSVHistId = Utilities.GetNextUID(dbConnection.ConnectionString, "RSV_SUP_APPROVAL_HIST", p_iClientId);

                //sbTempSQL.Append("INSERT INTO RSV_SUP_APPROVAL_HIST(RSV_HIST_ROW_ID,RSV_ROW_ID,RES_STATUS_CODE,");
                //sbTempSQL.Append("SUBMITTED_TO,SUBMITTED_BY,DTTM_SUBMISSION) VALUES(");
                //sbTempSQL.AppendFormat("{0},{1},{2},", iRSVHistId, p_iRSVHistRowId, p_ResStatusCode);
                //sbTempSQL.AppendFormat("{0},{1},'{2}'", p_iSubmittedTo, p_iSubmittedBy, Conversion.ToDbDateTime(System.DateTime.Now));
                //sbTempSQL.Append(")");
                // DbFactory.ExecuteNonQuery(p_sConnString, sbTempSQL.ToString());
                dbWriter = DbFactory.GetDbWriter(dbConnection);

                dbWriter.Tables.Add("RSV_SUP_APPROVAL_HIST");

                dbWriter.Fields.Add("RSV_HIST_ROW_ID", iRSVHistId);
                dbWriter.Fields.Add("RSV_ROW_ID", p_iRSVHistRowId);
                dbWriter.Fields.Add("RES_STATUS_CODE", p_iResStatusCode);
                dbWriter.Fields.Add("SUBMITTED_TO", p_iSubmittedTo);
                dbWriter.Fields.Add("SUBMITTED_BY", p_iSubmittedBy);
                // TODO: Fix IConfiguration and connectionStrings
                dbWriter.Fields.Add("DTTM_SUBMISSION", Conversion.ToDbDateTime(Conversion.GetOverRideDate(p_iClientId, null,null)));
                dbWriter.Fields.Add("RC_ROW_ID", p_iRcRowId);
                dbWriter.Fields.Add("DTTM_RCD_ADDED", p_sDttmRcdAdded);
                dbWriter.Fields.Add("DATE_ENTERED", p_sDateEntered);
                dbWriter.Fields.Add("ORIGINAL_RES_STATUS_CODE", p_iOrigStatusCode);
                dbWriter.Fields.Add("ORIGINAL_RESERVE_AMOUNT", p_dOrigStatusAmount);
                dbWriter.Fields.Add("ADDED_BY_USER", p_sEnteredByUser);
                dbWriter.Fields.Add("APPROVER_ID", p_iSubmittedTo);

                if (!string.IsNullOrEmpty(p_sApprovedBy))
                {
                    dbWriter.Fields.Add("APPROVED_BY", p_sApprovedBy);
                }
                dbWriter.Fields.Add("NEW_RESERVE_AMOUNT", p_dReserveAmount);
                dbWriter.Fields.Add("APPROVE_REJECT_REASON", p_sApproveRejectReason);//JIRA RMA-13983 (RMA-18339) ajohari2
                dbWriter.Fields.Add("ORIG_CLAIM_CURR_RESERVE_AMT", p_dOrigStatusClaimCurrAmount);
                dbWriter.Fields.Add("ORIG_POLICY_CURR_RESERVE_AMT", p_dOrigStatusPolicyCurrAmount);
                dbWriter.Fields.Add("CLAIM_TO_BASE_CUR_RATE", p_dClaimToBaseCurrRate);
                dbWriter.Fields.Add("CLAIM_TO_POLICY_CUR_RATE", p_dClaimToPolicyCurrRate);
                dbWriter.Fields.Add("IS_LOCKED", islocked);
                dbWriter.Fields.Add("TRANS_ID", iTransId);
                dbWriter.Execute();

                sSql = "UPDATE RESERVE_CURRENT SET UPDATED_BY_USER ='" + p_sEnteredByUser + "' WHERE RC_ROW_ID =" + p_iRcRowId + " AND CLAIM_ID = " + p_ClaimId;
                dbConnection.ExecuteNonQuery(sSql);
            }
            catch (Exception p_objException)
            {
                iRSVHistId = 0;
                throw new RMAppException(Globalization.GetString("CommonFunctions.SaveToSupHistTable.Error", p_iClientId), p_objException);
            }
            finally
            {

                dbWriter = null;
            }
            return iRSVHistId;
        }

        ///  //mbahl3 jira RMA-8486
        /// <summary>
        /// Scripting assembly overload for SendEmail
        /// </summary>     
        public static void SendEmail(string p_sTo, string p_sFrom, string p_sSubject, string p_sBody, ConnectionStrings connectionStrings)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {
                SendEmail(p_sTo, p_sFrom, p_sSubject, p_sBody, 0, connectionStrings);
            }
            else
                throw new Exception("SendEmail" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486


        /// <summary>
        /// This function sends an email given the various parameters
        /// </summary>
        /// <param name="p_sTo">User to whom the email needs to be sent</param>
        /// <param name="p_sFrom">Sending user</param>
        /// <param name="p_sSubject">subject of the mail</param>
        /// <param name="p_sBody">Body of the email</param>
        public static void SendEmail(string p_sTo, string p_sFrom, string p_sSubject, string p_sBody, int p_iClientId, ConnectionStrings connectionStrings, bool bIsBodyHtml = false)
        {
            Mailer objMailer = null;
            try
            {
                objMailer = new Mailer(p_iClientId, connectionStrings);
                objMailer.To = p_sTo;
                objMailer.From = p_sFrom;
                objMailer.Subject = p_sSubject;
                objMailer.Body = p_sBody;
                objMailer.IsBodyHtml = bIsBodyHtml;
                objMailer.SendMail();
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.EmailSending.Error", p_iClientId), p_objException);
            }
            finally
            {
                if (objMailer != null)
                    objMailer = null;
            }
        }

        /// <summary>
        /// Modify CLAIM_ADJ_ASSIGNMENT Table
        /// </summary>
        /// <param name="p_connString"></param>
        /// <param name="p_adjusterEID"></param>
        /// <param name="p_claimID"></param>
        /// <param name="p_assignmentLvlCodeID"></param>
        /// <param name="p_attachTable"></param>
        /// <param name="p_attachRecordID"></param>
        public static void UpdateAdjAssignment(string p_connString, int p_adjusterEID, int p_claimID, int p_assignmentLvlCodeID, string p_attachTable, int p_attachRecordID, int p_iClientId)
        {
            string sSql = string.Empty;
            StringBuilder sbSQL = null;
            DbConnection objConn = null;
            DbCommand objCommand = null;
            int iNextUniqueId = 0;
            int iAdjAssignRowID = 0;
            int iAdjRowID = 0;
            bool bDuplicateAdjAssignRowID = false;


            try
            {
                //End Fetching Claim Adjuster Row ID*************************************************************
                if (!int.Equals(p_adjusterEID, 0) && !int.Equals(p_claimID, 0))
                {
                    sSql = String.Format(@"SELECT ADJ_ROW_ID FROM CLAIM_ADJUSTER WHERE ADJUSTER_EID = {0} AND CLAIM_ID = {1}", p_adjusterEID, p_claimID);
                    iAdjRowID = Convert.ToInt32(DbFactory.ExecuteScalar(p_connString, sSql));
                }
                //Fetching Claim Adjuster Row ID*****************************************************************


                //Fetching Claim Adjuster Assignment ID**********************************************************
                //sSql = "SELECT CL_ADJ_ASSIGN_ROW_ID FROM CLAIM_ADJ_ASSIGNMENT "
                //        + " WHERE ASSIGNMENT_LEVEL_CODE_ID = " + p_assignmentLvlCodeID
                //        + " AND ATTACH_TABLE = '" + p_attachTable + "'"
                //        + " AND ATTACH_RECORDID = " + p_attachRecordID;

                sbSQL = new StringBuilder();
                sbSQL.Append("SELECT CL_ADJ_ASSIGN_ROW_ID FROM CLAIM_ADJ_ASSIGNMENT ");
                sbSQL.Append("WHERE ASSIGNMENT_LEVEL_CODE_ID = " + p_assignmentLvlCodeID);
                sbSQL.Append(" AND ATTACH_TABLE = '" + p_attachTable + "'");
                sbSQL.Append(" AND ATTACH_RECORDID = " + p_attachRecordID);
                if (!int.Equals(p_claimID, 0) && !int.Equals(iAdjRowID, 0))
                    sbSQL.Append(" AND ADJ_ROW_ID = " + iAdjRowID);

                using (DbReader objReader = DbFactory.ExecuteReader(p_connString, sbSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        iAdjAssignRowID = Convert.ToInt32(objReader.GetValue("CL_ADJ_ASSIGN_ROW_ID"));

                        if (!int.Equals(iAdjAssignRowID, 0))
                        {
                            bDuplicateAdjAssignRowID = true;
                            if (p_attachTable != "CLAIM")
                            {
                                RemoveDuplicateAdjAssign(p_connString, iAdjAssignRowID);
                                bDuplicateAdjAssignRowID = false;
                            }
                        }
                    }
                }
                //iAdjAssignRowID = Convert.ToInt32(DbFactory.ExecuteScalar(p_connString, sSql));
                //End Fetching Claim Adjuster Assignment ID******************************************************


                //Initializing Connection and Command Objects****************************************************
                objConn = DbFactory.GetDbConnection(p_connString);
                objConn.Open();
                objCommand = objConn.CreateCommand();
                //End Initialization*****************************************************************************


                //Deleting existing record***********************************************************************
                //if (!int.Equals(iAdjAssignRowID, 0) && (p_attachTable != "CLAIM"))
                //{
                //    sSql = "DELETE FROM CLAIM_ADJ_ASSIGNMENT WHERE CL_ADJ_ASSIGN_ROW_ID = " + iAdjAssignRowID;
                //    objCommand.Parameters.Clear();
                //    objCommand.CommandText = sSql;
                //    objCommand.ExecuteNonQuery();
                //}
                //End Deletion***********************************************************************************


                //Inserting New Record***************************************************************************
                if ((!int.Equals(iAdjRowID, 0)) && !bDuplicateAdjAssignRowID)
                {
                    iNextUniqueId = Utilities.GetNextUID(p_connString, "CLAIM_ADJ_ASSIGNMENT", p_iClientId);
                    sSql = "INSERT INTO CLAIM_ADJ_ASSIGNMENT (CL_ADJ_ASSIGN_ROW_ID, ADJ_ROW_ID, ASSIGNMENT_LEVEL_CODE_ID, ATTACH_TABLE, ATTACH_RECORDID) "
                        + " VALUES" + " (" + iNextUniqueId + "," + iAdjRowID + "," + p_assignmentLvlCodeID + ",'" + p_attachTable + "'," + p_attachRecordID + ")";

                    objCommand.Parameters.Clear();
                    objCommand.CommandText = sSql;
                    objCommand.ExecuteNonQuery();
                }
                //End Insertion**********************************************************************************
            }
            catch (RMAppException p_objExp)
            {
                throw p_objExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.CreateLogForPolicyInterface", p_iClientId), p_objExp);
            }
            finally
            {
                if (objConn != null)
                {
                    if (objConn.State == System.Data.ConnectionState.Open)
                    {
                        objConn.Close();
                    }
                    objConn.Dispose();
                }
            }
        }
        public static void RemoveDuplicateAdjAssign(string strConnString, int p_iAdjAssignRowID)
        {
            DbFactory.ExecuteNonQuery(strConnString, String.Format("DELETE FROM CLAIM_ADJ_ASSIGNMENT WHERE CL_ADJ_ASSIGN_ROW_ID ='{0}'", p_iAdjAssignRowID));
        }

        public static bool UseGST(string sConnStr, int iCountryID, int clientid)
        {
            bool usegst = false;
            double gstrate = 0;
            bool autocaladjdesc = false;
            CommonFunctions.GetGSTSettings(sConnStr, iCountryID, clientid, ref usegst, ref gstrate, ref autocaladjdesc);
            return usegst;
        }

        public static string GetPolicySystemTypeText(int iPolicySystemId, string p_connString)
        {
            string sReturnValue = string.Empty;
            StringBuilder strSql = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            strSql.AppendFormat("SELECT SHORT_CODE FROM CODES" +
                " INNER JOIN POLICY_X_WEB ON POLICY_X_WEB.POLICY_SYSTEM_CODE = CODES.CODE_ID" +
                " WHERE POLICY_X_WEB.POLICY_SYSTEM_ID = {0}", "~iPolicySystemId~");

            dictParams.Add("iPolicySystemId", iPolicySystemId);

            try
            {
                using (DbReader objRdr = DbFactory.ExecuteReader(p_connString, strSql.ToString(), dictParams))
                {
                    if (objRdr.Read())
                        sReturnValue = Conversion.ConvertObjToStr(objRdr.GetValue(0));
                }


            }
            catch (Exception e)
            {
                throw e;
            }

            return sReturnValue;
        }
    }
}