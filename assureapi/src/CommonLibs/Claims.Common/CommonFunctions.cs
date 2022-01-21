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
        public static NavigationLinks GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize, IHttpContextAccessor urlHelper, long total, IConfiguration configuration, string format = "", List<HrefLink> hrefs = null)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, urlHelper, total, configuration, format);
            NavigationLinks navigationLinks = new NavigationLinks
            {
                First = new First() { Href = linkBuilder.FirstPage },
                Last = new Last() { Href = linkBuilder.LastPage },
                Next = new Next() { Href = linkBuilder.NextPage },
                Prev = new Prev() { Href = linkBuilder.PreviousPage },
                Self = new Self() { Href = linkBuilder.Self },
                Item = hrefs,
            };
            return navigationLinks;
        }
    }
}