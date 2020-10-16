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

        public enum StorageType : int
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

        //public struct MultiClientConnection
        //{
        //    public string TMConnectionString;
        //    public string SecConnectionString;
        //    public string SessionConnectionString;
        //    public string ViewConnectionString;
        //    public string ReportConnectionString;
        //    public string LoggingConnectionString;
        //}

        ///// <summary>
        ///// Function for MultiTenantConnection.
        ///// //Add & change by kuladeep for Cloud
        ///// </summary>
        //public static Dictionary<int, MultiClientConnection> MultiTenantConnection(int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        //{
        //    DbConnection objConn = null;
        //    string sSQL = string.Empty;
        //    string sConnectionTenantSecurity = string.Empty;
        //    Dictionary<string, string> dictConnString = new Dictionary<string, string>();
        //    Dictionary<int, MultiClientConnection> dictMultiTenant = new Dictionary<int, MultiClientConnection>();
        //    MultiClientConnection ClientConnection;
        //    int iClientId = 0;
        //    try
        //    {
        //        //Fetch all ClientId and connection for run all Utility Clientwise.
        //        if (p_iClientId != 0)
        //            sSQL = "SELECT Client_id,RMXSecurity,TaskManagerDataSource,SessionDataSource,ViewDataSource,ReportServer_ConnectionString, LoggingDataSource FROM Client_Detail where Client_id=" + p_iClientId + "";
        //        else
        //            sSQL = "SELECT Client_id,RMXSecurity,TaskManagerDataSource,SessionDataSource,ViewDataSource,ReportServer_ConnectionString, LoggingDataSource FROM Client_Detail";

        //        sConnectionTenantSecurity = RMConfigurationManager.GetConnectionString("rmATenantSecurity", iClientId, configJson, ConnectionStringKeys);
        //        objConn = DbFactory.GetDbConnection(sConnectionTenantSecurity);
        //        objConn.Open();
        //        using (DbReader objReader = objConn.ExecuteReader(sSQL))
        //        {
        //            while (objReader.Read())
        //            {
        //                //ClientConnection = new MultiClientConnection();
        //                ClientConnection.TMConnectionString = objReader.GetString("TaskManagerDataSource");
        //                ClientConnection.SecConnectionString = objReader.GetString("RMXSecurity");
        //                ClientConnection.SessionConnectionString = objReader.GetString("SessionDataSource");
        //                ClientConnection.ViewConnectionString = objReader.GetString("ViewDataSource");
        //                ClientConnection.ReportConnectionString = objReader.GetString("ReportServer_ConnectionString");
        //                ClientConnection.LoggingConnectionString = objReader.GetString("LoggingDataSource");
        //                iClientId = objReader.GetInt32("Client_id");
        //                dictMultiTenant.Add(iClientId, ClientConnection);
        //            }
        //        }
        //    }
        //    catch (Exception p_objEx)
        //    {
        //        throw new RMAppException(Globalization.GetString("CommonFunctions.MultiTenantConnection", iClientId), p_objEx);
        //    }
        //    finally
        //    {
        //        if (objConn != null)
        //        {
        //            if (objConn.State == System.Data.ConnectionState.Open)
        //            {
        //                objConn.Close();
        //            }
        //            objConn.Dispose();
        //        }
        //    }
        //    return dictMultiTenant;
        //}

        public static int InsertFileIntoDB(string sFileName, string sFilePath, string sConnectionString, int p_iClientId, StorageType objStorageType = StorageType.Temporary)
        {
            ITempFileInterface objFile = null;
            Dictionary<string, string> parms = null;
            FileStream stream = null;

            string p_sModuleName = string.Empty;
            FileType p_curFileType = FileType.None;
            int p_iRelatedId = 0;
            FileStorageOutPut fileStorageOutPut = null;
            int iRowId = 0;
            try
            {
                objFile = TempFileStorageFactory.CreateInstance(StorageTypeEnumeration.TempStorageType.Database);
                if (objFile != null)
                {
                    parms = new Dictionary<string, string>();
                    parms.Add("filename", sFileName);
                    parms.Add("ConnString", sConnectionString);
                    if (objStorageType == StorageType.Permanent) //mbahl3
                    {
                        parms.Add("StorageType", "Permanent");

                    }
                    parms.Add("ModuleName", p_sModuleName);
                    parms.Add("DocumentType", p_curFileType.ToString());
                    parms.Add("RelatedId", p_iRelatedId.ToString());
                    stream = new FileStream(sFilePath, FileMode.Open, FileAccess.Read);
                    fileStorageOutPut = objFile.Add(parms, stream);
                    iRowId = fileStorageOutPut.RowId;
                }

            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CommonFunctions.InsertTempFileIntoDB", p_iClientId), p_objEx);
            }
            finally
            {
                objFile = null;
                parms = null;
                objFile = null;
            }
            return iRowId;
        }

        public static string HTMLCustomEncode(string inputString)
        {
            string encodedString = string.Empty;
            encodedString = System.Web.HttpUtility.HtmlEncode(inputString);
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
            catch (RMAppException p_objEx)
            {
                Log.Write(p_objEx.ToString());
                throw new RMAppException(Globalization.GetString("FundManager.GetEOBDetailedInformation.Error", p_iClientId));
            }
            catch (Exception p_objEx)
            {
                Log.Write(p_objEx.ToString());
                throw new Exception(Globalization.GetString("FundManager.GetEOBDetailedInformation.Error", p_iClientId), p_objEx);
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
            catch (RMAppException p_objEx)
            {
                Log.Write(p_objEx.ToString());
                throw new RMAppException(Globalization.GetString("FundManager.GetEOBDetailedInformation.Error", p_iClientId));
            }
            catch (Exception p_objEx)
            {
                Log.Write(p_objEx.ToString());
                throw new Exception(Globalization.GetString("FundManager.GetEOBDetailedInformation.Error", p_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Function for retreive file data from database.
        /// </summary>
        /// <param name="sFileName"></param>
        /// <param name="sFilePath"></param>
        /// <param name="sConnectionString"></param>
        /// <returns></returns>
        public static MemoryStream RetreiveTempFileFromDB(IConfiguration configKeys, string sFileName, string sFilePath, string sConnectionString, int p_iClientId,
            StorageType objStorageType = StorageType.Temporary, string p_sFilter = "") //mbahl3 
        {
            ITempFileInterface objFile = null;
            Dictionary<string, string> parms = null;
            byte[] bFileContent = null;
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
                    objFile = TempFileStorageFactory.CreateInstance(enumStoageType);
                    if (objFile != null)
                    {
                        parms = new Dictionary<string, string>();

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

                        bFileContent = objFile.Get(parms);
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
            finally
            {
                objFile = null;
                parms = null;
                objFile = null;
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
        public static void InsertTempFileIntoDB(IConfiguration configKeys, string sFileName, string sConnectionString, int p_iClientId,
           StorageType objStorageType = StorageType.Permanent, string p_sModuleName = "", FileType p_curFileType = FileType.None, int p_iRelatedId = 0, byte[] file = null)
        {
            ITempFileInterface objFile = null;
            Dictionary<string, string> parms = null;

            bool bCloudDeployed = false;
            string sCloudTempLocation = string.Empty;
            StorageTypeEnumeration.TempStorageType enumStoageType;

            GetCloudSetting(ref bCloudDeployed, ref sCloudTempLocation, configKeys);//RMA-57212

            try
            {
                if (bCloudDeployed)
                {
                    enumStoageType = (StorageTypeEnumeration.TempStorageType)Enum.Parse(typeof(StorageTypeEnumeration.TempStorageType), sCloudTempLocation);
                    objFile = TempFileStorageFactory.CreateInstance(enumStoageType);
                    if (objFile != null)
                    {
                        parms = new Dictionary<string, string>();
                        parms.Add("filename", sFileName);
                        parms.Add("ConnString", sConnectionString);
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
            finally
            {
                objFile = null;
                parms = null;
                objFile = null;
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
            private int m_iClientId = 0;

            CacheCommonFunctions objCacheCommonFunctions;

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
                catch { };
            }
            public void Remove(object sKey)
            {
                try { objCacheCommonFunctions.RemoveValueFromCache(String.Format("$$|MC|$$_{0}", sKey), m_iClientId); }
                catch { };
            }
        }

        public enum CurrencyTypeSelected : int
        {
            None = 1,
            BaseCurrencyTypeSelected = 2,
            ClaimCurrencyTypeSelected = 3,
            PolicyCurrencyTypeSelected = 4,
            All = 5
        }

        public enum NavFormType : int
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
                    sCurrShortCode = sCurrShortCode + " ";
                    sRet = sRet.Replace(format.CurrencySymbol, sCurrShortCode);
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCulture);
                }
            }
            return sRet;
        }

        public static string ConvertByCurrencyCode(int iCurrCode, double p_dAmt, string p_sConnString, int p_iClientId, IConfiguration configJson)
        {
            string sRet = string.Format("{0:c}", p_dAmt);
            // akaushik5 Changed for MITS 35846 Starts
            //object sCulture = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iCurrCode);
            string sKey = string.Format("CUL_{0}", iCurrCode);
            object sCulture = null;
            if (object.ReferenceEquals(m_Cache, null))
            {
                m_Cache = new CacheTable(p_iClientId, configJson);
            }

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
            //NavFormType NavType = (NavFormType)Enum.Parse(typeof(NavFormType),sNavType);
            switch (eNavType)
            {
                case NavFormType.None:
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
                    break;
                case NavFormType.Reserve:
                    //object iRClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT CLAIM_CURR_CODE FROM  RESERVE_CURRENT WHERE CLAIM_CURR_CODE <> 0 AND CLAIM_ID=" + iGlobalId);
                    //Here as per the requirement we will make code changes to optimize it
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
                    break;
                case NavFormType.PolicyCurrencyCode:  //Payal RMA:17184 Starts
                    object iPolicyCurrCode = null;
                    try
                    {

                        iPolicyCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT CURRENCY_CODE FROM POLICY WHERE POLICY_ID IN (SELECT PRIMARY_POLICY_ID FROM CLAIM WHERE CLAIM_ID= " + iGlobalId + ")");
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
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        if (iPolicyCurrCode != null)
                            iPolicyCurrCode = null;
                    }
                    break;
                case NavFormType.Auto:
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
                    break;
                case NavFormType.Claim:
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
                    break;
                case NavFormType.Funds:
                    // akaushik5 Added for MITS 35846 Starts
                    //object iFClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT PMT_CURRENCY_CODE FROM FUNDS WHERE TRANS_ID=" + iGlobalId);
                    string sKey = string.Format("CLAIMCURRCODE_{0}", iGlobalId);
                    object iFClaimCurrCode;
                    //if (object.ReferenceEquals(m_Cache, null))
                    //{
                    //    m_Cache = new CacheTable();
                    //}
                    m_Cache = m_Cache ?? new CacheTable(p_iClientId, configJson);

                    if (m_Cache.ContainsKey(sKey))
                    {
                        iFClaimCurrCode = m_Cache[sKey];
                    }
                    else
                    {
                        iFClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT PMT_CURRENCY_CODE FROM FUNDS WHERE TRANS_ID=" + iGlobalId);
                        m_Cache.Add(sKey, iFClaimCurrCode);
                    }
                    // akaushik5 Added for MITS 35846 Ends
                    if (Convert.ToInt32(iFClaimCurrCode) > 0)
                    {
                        // akaushik5 Changed for MITS 35846 Starts
                        //object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iFClaimCurrCode.ToString());
                        object sClaimCurr = null;
                        sKey = string.Format("CODEDESC_{0}", iFClaimCurrCode);
                        if (m_Cache.ContainsKey(sKey))
                        {
                            sClaimCurr = m_Cache[sKey];
                        }
                        else
                        {
                            sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iFClaimCurrCode.ToString());
                            m_Cache.Add(sKey, sClaimCurr);
                        }
                        // akaushik5 Changed for MITS 35846 Ends
                        string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                        if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                        {
                            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                            sRet = string.Format("{0:c}", dAmt);
                            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sCulture);
                        }
                    }
                    break;
            }
            return sRet;
        }

        public static bool CheckFinancialKeySetupForCarrier(string sConnectionString, string sFormName)
        {
            int iLOBCode = 0;
            bool bCarrier = false;
            bool bOut = false;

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
                if (iLOBCode != 0 && objCount != null && objCount != System.DBNull.Value && Conversion.CastToType<Int32>(objCount.ToString(), out bOut) > 0)
                {

                    {
                        bCarrier = true;
                    }
                }
            }
            return bCarrier;
        }

        public static string GetCulture(int iGlobalId, NavFormType eNavType, string p_sConnString)
        {
            // string sRet = string.Format("{0:c}", dAmt);
            //NavFormType NavType = (NavFormType)Enum.Parse(typeof(NavFormType),sNavType);
            string sCulture = string.Empty;
            switch (eNavType)
            {
                case NavFormType.None:
                    object iBaseCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT STR_PARM_VALUE  FROM PARMS_NAME_VALUE WHERE PARM_NAME='BASE_CURRENCY_CODE'");
                    if (Convert.ToInt32(iBaseCurrCode) > 0)
                    {
                        object sBaseCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iBaseCurrCode.ToString());
                        //string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                        if (!string.IsNullOrEmpty(sBaseCurr.ToString()))
                        {
                            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sBaseCurr.ToString().Split('|')[1]);
                            sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                            //sRet = string.Format("{0:c}", dAmt);

                        }
                    }
                    break;
                case NavFormType.Reserve:
                    object iRClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT CLAIM_CURR_CODE FROM  RESERVE_CURRENT WHERE CLAIM_CURR_CODE <> 0 AND CLAIM_ID=" + iGlobalId);
                    if (Convert.ToInt32(iRClaimCurrCode) > 0)
                    {
                        object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iRClaimCurrCode.ToString());
                        //string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                        if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                        {
                            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                            //sRet = string.Format("{0:c}", dAmt);
                            sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                        }
                    }
                    break;
                case NavFormType.PolicyCurrencyCode:  //Payal RMA:17184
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
                    break;
                case NavFormType.Auto:
                    object iAClaimCurrCode = DbFactory.ExecuteScalar(p_sConnString, "SELECT PMT_CURRENCY_CODE FROM FUNDS_AUTO WHERE AUTO_TRANS_ID=" + iGlobalId);
                    if (Convert.ToInt32(iAClaimCurrCode) > 0)
                    {
                        object sClaimCurr = DbFactory.ExecuteScalar(p_sConnString, "SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iAClaimCurrCode.ToString());
                        //string sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                        if (!string.IsNullOrEmpty(sClaimCurr.ToString()))
                        {
                            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(sClaimCurr.ToString().Split('|')[1]);
                            sCulture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                        }
                    }
                    break;
                case NavFormType.Claim:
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
                    break;
                case NavFormType.Funds:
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
                    break;
            }
            return sCulture;
        }

        public static double ExchangeRateSrc2Dest(int iSourceCurrCode, int iDestCurrCode, string p_sConnString, int p_iClientId, IConfiguration configJson)
        {
            string sKey = String.Format("{0}_{1}_{2}", iSourceCurrCode, iDestCurrCode, p_sConnString);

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

                    return GetExchangeRate(iSourceCurrCode, iDestCurrCode, p_sConnString, sKey, p_iClientId); 
                }
                else
                {
                    return 1;
                }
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
            int iBaseLangCode = Conversion.ConvertStrToInteger(configJson.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
            StringBuilder sReturn = new StringBuilder();
            string sBaseLangCode = configJson.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0];
            string sOrderByCmd = string.Empty;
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
                sOrderByCmd = p_sSQL.Substring(iIndex);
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
                        sOrderBy = sOrderBy + sQuery.Replace(sOrderByQuery, " CODE" + i) + ",";
                        i++;
                    }
                }
                p_sSQLNew = p_sSQL;
            }
            int iGpByIndex = p_sSQL.IndexOf("GROUP BY");
            if (iGpByIndex > 0)
            {
                sGroupCmd = p_sSQLNew.Substring(iGpByIndex);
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
                //sReturn.Append(sOrderByCmd);
                string sComma = sOrderBy.Substring(sOrderBy.Length - 1, 1);
                if (!string.IsNullOrEmpty(sComma))
                {
                    sOrderBy = sOrderBy.Substring(0, sOrderBy.Length - 1);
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
            string sPolicySystemTypeIndicatorText;
            switch (PolicySystemTypeInd)
            {
                case Constants.POLICY_SYSTEM_TYPE.POINT:
                    sPolicySystemTypeIndicatorText = "POINT";
                    break;
                case Constants.POLICY_SYSTEM_TYPE.INTEGRAL:
                    sPolicySystemTypeIndicatorText = "INTEGRAL";
                    break;
                case Constants.POLICY_SYSTEM_TYPE.STAGING:
                    sPolicySystemTypeIndicatorText = "STAGING";
                    break;
                case Constants.POLICY_SYSTEM_TYPE.CLCSA:
                    sPolicySystemTypeIndicatorText = "CLCSA";
                    break;
                case Constants.POLICY_SYSTEM_TYPE.RMA:
                    sPolicySystemTypeIndicatorText = "RMA INTERNAL";
                    break;
                default:
                    sPolicySystemTypeIndicatorText = string.Empty;
                    break;
            }
            return sPolicySystemTypeIndicatorText;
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
            string[] ArrDataSeparator = { "|^|" };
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
                string[] sArr = sReturnMsg.Split(sLangSeparator, StringSplitOptions.None);
                if (sArr.Length > 1)
                {
                    sKeyId = sArr[0].Replace("|^|", "");
                    sReturnMsg = sArr[sArr.Length - 1].Replace("|^|", "");
                }

            }
            catch (Exception)
            {

            }
            return (!string.IsNullOrEmpty(sKeyId) ? sReturnMsg : p_sKeyValue);
        }

        private static int IsUseMultiCurrency(string p_sConnString, int p_iClientId, IConfiguration configJson)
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
            return GetMultiCurrencyValue(p_sConnString, sKey, p_iClientId, configJson);
        }

        private static int GetMultiCurrencyValue(string p_sConnString, string sKey, int p_iClientId, IConfiguration configJson)
        {
            int iReturnValue = 0;
            bool bOut = false;
            if (m_Cache == null)
            {
                m_Cache = new CacheTable(p_iClientId, configJson);
            }
            object oUseMultiCurr = DbFactory.ExecuteScalar(p_sConnString, string.Format("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_MULTI_CURRENCY'"));
            if (oUseMultiCurr != null)
            {
                m_Cache.Add(sKey, oUseMultiCurr);
                iReturnValue = Conversion.CastToType<int>(Conversion.ConvertObjToStr(oUseMultiCurr), out bOut);
            }
            return iReturnValue;
        }

        private static double GetExchangeRate(int iSourceCurrCode, int iDestCurrCode, string p_sConnString, string sKey, int p_iClientId)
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
            string DecodedString = string.Empty;

            DecodedString = System.Web.HttpUtility.HtmlDecode(inputString);

            return DecodedString;
        }


        public static string GetSubForLoggedInUser(string m_sSecConnectString, string iUserId, int iClientId, long dataSourceId)
        {
            string loginNames = string.Empty;
            StringBuilder query = null;
            DbConnection objDbConn = null;
            try
            {
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
                sqlParameters.Add("userId", iUserId);
                sqlParameters.Add("dsnId", dataSourceId);
                using (objDbConn = DbFactory.GetDbConnection(m_sSecConnectString))
                {
                    query = new StringBuilder();
                    List<string> lstLoginName = new List<string>();
                    objDbConn.Open();
                    if (objDbConn.DatabaseType != eDatabaseType.DBMS_IS_ORACLE)
                    {
                        query.Append("WITH SUBORDINATELEVEL(LOGIN_NAME,USER_ID, MANAGER_ID, LEVEL)");
                        query.Append(" AS ( ");
                        query.Append(" SELECT USER_DETAILS_TABLE.LOGIN_NAME,USER_TABLE.USER_ID, USER_TABLE.MANAGER_ID, 1 FROM USER_TABLE ");
                        query.Append(" INNER JOIN USER_DETAILS_TABLE ON USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID ");
                        query.AppendFormat(" WHERE USER_DETAILS_TABLE.USER_ID = ~userId~ AND USER_DETAILS_TABLE.DSNID = ~dsnId~ ");
                        query.Append(" UNION ALL");
                        query.Append(" SELECT USER_DETAILS_TABLE.LOGIN_NAME,U.USER_ID, U.MANAGER_ID, S.LEVEL+1 FROM USER_TABLE AS U ");
                        query.Append("INNER JOIN USER_DETAILS_TABLE ON U.USER_ID = USER_DETAILS_TABLE.USER_ID ");
                        query.Append(" JOIN SUBORDINATELEVEL AS S");
                        query.AppendFormat(" ON U.MANAGER_ID = S.USER_ID AND USER_DETAILS_TABLE.DSNID = ~dsnId~ )");
                        query.Append(" SELECT DISTINCT LOGIN_NAME,USER_ID, LEVEL - 1  FROM SUBORDINATELEVEL ");
                    }
                    else
                    {
                        query.Append("SELECT DISTINCT USER_DETAILS_TABLE.LOGIN_NAME,USER_TABLE.USER_ID, LEVEL -1");
                        query.Append(" FROM USER_TABLE INNER JOIN USER_DETAILS_TABLE ON USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID ");
                        query.AppendFormat(" START WITH USER_TABLE.USER_ID = ~userId~ AND USER_DETAILS_TABLE.DSNID = ~dsnId~ ");
                        query.AppendFormat(" CONNECT BY PRIOR USER_TABLE.USER_ID = USER_TABLE.MANAGER_ID AND USER_DETAILS_TABLE.DSNID = ~dsnId~ ");

                    }
                    using (DbReader objReader = objDbConn.ExecuteReader(query.ToString(), sqlParameters))
                    {
                        while (objReader.Read())
                        {
                            lstLoginName.Add(Conversion.ConvertObjToStr(objReader["LOGIN_NAME"]));

                        }
                        loginNames = string.Join(',', lstLoginName);
                    }
                }
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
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
            return request.Query.Keys.Cast<string>().ToDictionary(k => k, v => includeHtmlFragment ? request.Query[v].ToString() :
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
            int pageId = default(int);
            try
            {
                if (!string.IsNullOrEmpty(pageName))
                {
                    string sSql = string.Format("SELECT PAGE_ID FROM PAGE_INFO WHERE PAGE_NAME='{0}'", pageName);
                    pageId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(connString, sSql), clientId);
                }
            }
            catch
            {
                throw;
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
            if(isHttpsScheme)
                return route;
            return !string.IsNullOrEmpty(route) ? string.Format("{0}{1}", GetServerRequestScheme(configuration, isHttpsScheme), route.Replace("http", string.Empty)) : string.Empty;
        }
        public static NavigationLinks GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize, IHttpContextAccessor urlHelper, long total, IConfiguration configuration, string format = "")
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, urlHelper, total, configuration, format);
            NavigationLinks navigationLinks = new NavigationLinks();
            navigationLinks.First = new First() { Href = linkBuilder.FirstPage };
            navigationLinks.Last = new Last() { Href = linkBuilder.LastPage };
            navigationLinks.Next = new Next() { Href = linkBuilder.NextPage };
            navigationLinks.Prev = new Prev() { Href = linkBuilder.PreviousPage };
            navigationLinks.Self = new Self() { Href = linkBuilder.Self };
            return navigationLinks;
        }
    }
}
