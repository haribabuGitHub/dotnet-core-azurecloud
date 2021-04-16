using System;
using System.Data;
using System.Collections;
using Claims.Db;
using Claims.Common;
using Claims.ExceptionTypes;
using System.Text;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Claims.Models;
using Claims.Security.Encryption;

namespace Claims.Settings
{
    /// <summary>
    /// SYS_PARMS settings.
    /// </summary>
    public class SysSettings
    {
        /// <summary>The connection string used by the database layer for connection with the database.</summary>
        private string m_sConnectString;

        /// <summary>
        /// ClientID for mulit-tenancy, cloud
        /// </summary>
        private int m_iClientId = 0;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private static IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        private DataTable m_DataTable = null;

        private static Hashtable m_Settings = new Hashtable();

        private static Hashtable m_DBForSettings = new Hashtable();

        protected static System.Collections.Generic.List<KeyValuePair<int, int>> m_objAuthList = new System.Collections.Generic.List<KeyValuePair<int, int>>();

        public List<KeyValuePair<int, int>> AuthUserList
        {
            get
            {
                return m_objAuthList;
            }
        }

        protected static string m_sUnAuthUserMsg = string.Empty;

        public string UnAuthUserMsg
        {
            get
            {
                return m_sUnAuthUserMsg;
            }
        }
        
        private const string INT = "INT";
        private const string BOOL = "BOOL";
        private const string CHAR = "CHAR";
        private const string STRING = "STRING";
        private const string FLOAT = "FLOAT";

        private bool blnSuccess = false;
        private bool m_bExecSummaryInOfflineMode = false;
        private int m_iExecSummaryNotesThreshold = 0;
        private int m_iExecSummarySplitThreshold = 0;
        private int m_iEnhancedNotesThreshold = 0;
        private static object lockObject = new object();

        /// <summary>
        /// </summary>
        /// <param name="p_sConnectString">Connection string</param>
        public SysSettings(string p_sConnectString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnectString = p_sConnectString;
            m_iClientId = p_iClientId;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;

            lock (lockObject)
            {
                if (!m_DBForSettings.ContainsKey(p_sConnectString))
                {
                    LoadSettings();
                    LoadSystemSettings();
                }
            }
        }

        /// <summary>       
        ///Load Maintenance mode setting, called from Login screen and Maintenance Mode screen.
        /// </summary>
        /// <param name="p_sConnectString">Connection String</param>
        /// <param name="b_UseMaintMode">boolean value to use maintenance screen</param>
        public SysSettings(string p_sConnectString, int p_iClientId, bool b_UseMaintMode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : this(p_sConnectString, p_iClientId, configJson, ConnectionStringKeys)
        {
            if (b_UseMaintMode)
            {
                CheckMaintenanceMode();
            }
        }
        
        ///<summary>
        ///Loads the Settings from the SYS_SETTINGS to the hashtable
        /// </summary>
        /// <returns>True if the loading of settings from Sys_settings is 
        /// successful otherwise returns false and throws exception</returns>
        internal bool LoadSystemSettings(string paramName = "")

        {
            SystemSettings oSysSettings;
            bool blnSuccess = false;
            DbReader rdr = null;
            string key = string.Empty;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.Append("SELECT * FROM PARMS_NAME_VALUE WHERE PARM_DATA_TYPE IS NOT NULL");
                if (!string.IsNullOrEmpty(paramName))
                {
                    sql.AppendFormat(" AND PARM_NAME = '{0}'", paramName);
                }

                rdr = DbFactory.GetDbReader(m_sConnectString, sql.ToString());
                m_DataTable = rdr.GetSchemaTable();
                DataRow[] rows = null;

                if (rdr != null)
                {
                    while (rdr.Read())
                    {

                        key = string.Format("{0}_{1}", rdr.GetString("PARM_NAME"), this.m_sConnectString);
                        if (!SysSettings.m_Settings.ContainsKey(key))
                        {
                            oSysSettings = new SystemSettings();
                            rows = m_DataTable.Select("ColumnName='ROW_ID'");
                            if (rows.GetLength(0) == 1)
                                oSysSettings.RowId = rdr.GetInt32("ROW_ID");

                            rows = m_DataTable.Select("ColumnName='PARM_NAME'");
                            if (rows.GetLength(0) == 1)
                                oSysSettings.ParamKey = rdr.GetString("PARM_NAME");

                            rows = m_DataTable.Select("ColumnName='STR_PARM_VALUE'");
                            if (rows.GetLength(0) == 1)
                            {
                                if (oSysSettings.ParamKey.Equals("DOC_ATT_EML_BDY_FMT"))
                                    oSysSettings.ParamValue = rdr.GetString("STR_PARM_VALUE_LARGE_TEXT");
                                else
                                    oSysSettings.ParamValue = rdr.GetString("STR_PARM_VALUE");
                            }                           

                            rows = m_DataTable.Select("ColumnName='PARM_DATA_TYPE'");
                            if (rows.GetLength(0) == 1)
                                oSysSettings.ParamDataType = rdr.GetString("PARM_DATA_TYPE");

                            if (!string.IsNullOrEmpty(oSysSettings.ParamDataType))
                            {
                                switch (oSysSettings.ParamDataType.ToUpper())
                                {
                                    case INT:
                                        Conversion.CastToType<Int32>(oSysSettings.ParamValue, out blnSuccess);
                                        if (!blnSuccess)
                                            throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                                        break;
                                    case BOOL:
                                        Conversion.CastToType<Boolean>(oSysSettings.ParamValue, out blnSuccess);
                                        if (!blnSuccess)
                                            throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                                        break;
                                    case CHAR:
                                        Conversion.CastToType<Boolean>(oSysSettings.ParamValue, out blnSuccess);
                                        if (!blnSuccess)
                                            throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                                        break;
                                    case FLOAT:
                                        Conversion.CastToType<float>(oSysSettings.ParamValue, out blnSuccess);
                                        if (!blnSuccess)
                                            throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                                        break;

                                    case STRING:
                                        try
                                        {
                                            Convert.ToString(oSysSettings.ParamValue);
                                        }
                                        catch (Exception ee)
                                        {
                                            throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                                        }
                                        break;

                                    default:
                                        throw new RMAppException(Globalization.GetString("SysSettings.InvalidDataType", m_iClientId));
                                }
                            }

                            oSysSettings.DataChanged = false;


                            m_Settings.Add(key, oSysSettings);
                        }

                    }
                }
                rdr.Close();
            }
            catch (Exception e)
            {
                m_DBForSettings.Clear();
                m_Settings.Clear();
                throw new DataModelException(Globalization.GetString("SysSettings.LoadSystemSettings.DataError", m_iClientId), e);
            }
            return true;
        }

        /// <summary>       
        ///Check and compare the maintenance mode setting from DB and SysSetting.
        /// </summary>
        /// <returns></returns>
        internal bool CheckMaintenanceMode()
        {
            bool bSuccess = false;
            DbReader rdr = null;

            try
            {
                rdr = DbFactory.GetDbReader(m_sConnectString, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_DATA_TYPE IS NOT NULL AND PARM_NAME = 'MAINTENANCE_MODE'");
                m_DataTable = rdr.GetSchemaTable();
                DataRow[] rows = null;

                if (rdr != null)
                {
                    while (rdr.Read())
                    {
                        rows = m_DataTable.Select("ColumnName='STR_PARM_VALUE'");
                        if (!(this.RetrieveSystemSettings("MAINTENANCE_MODE").Equals(rdr.GetString("STR_PARM_VALUE"))))
                        {
                            this.ResetSettings();
                        }
                        else
                        {
                            this.LoadMaintAuthUserList();
                            this.LoadUnauthUserMsg();
                        }
                    }

                }
                rdr.Close();
            }
            catch (Exception e)
            {
                m_DBForSettings.Clear();
                m_Settings.Clear();
                m_objAuthList.Clear();
                throw new DataModelException(Globalization.GetString("SysSettings.CheckMaintenanceMode.DBError", m_iClientId), e);
            }
            return bSuccess;
        }

        /// <summary>        
        ///Loads the User / Group list from the MAINTENANCE_AUTH_USER to the hashtable
        /// </summary>
        /// <returns>True if the loading of settings from MAINTENANCE_AUTH_USER is 
        /// successful otherwise returns false and throws exception</returns>
        internal bool LoadMaintAuthUserList()
        {
            DbReader rdr = null;
            try
            {
                m_objAuthList.Clear();
                rdr = DbFactory.GetDbReader(m_sConnectString, "SELECT * FROM MAINTENANCE_AUTH_USER");
                m_DataTable = rdr.GetSchemaTable();
                DataRow[] rows = null;

                if (rdr != null)
                {
                    while (rdr.Read())
                    {
                        rows = m_DataTable.Select("ColumnName='USER_ID'");
                        m_objAuthList.Add(new KeyValuePair<int, int>(rdr.GetInt("USER_ID"), rdr.GetInt("GROUP_ID")));
                    }

                }
                rdr.Close();
            }
            catch (Exception e)
            {
                m_DBForSettings.Clear();
                m_Settings.Clear();
                m_objAuthList.Clear();
                throw new DataModelException(Globalization.GetString("SysSettings.LoadMaintAuthUserList.DataError", m_iClientId), e);
            }
            return true;
        }
        /// <summary>       
        ///Loads the Unuathorized user message from the table
        /// </summary>
        /// <returns>True if the loading of settings from MAINTENANCE_UNAUTH_MSG is 
        /// successful otherwise returns false and throws exception</returns>
        internal bool LoadUnauthUserMsg()
        {
            bool blnSucces = false;
            DbReader rdr = null;

            try
            {
                rdr = DbFactory.GetDbReader(m_sConnectString, "SELECT CUSTOM_MESSAGE FROM MAINTENANCE_UNAUTH_MSG ");
                m_DataTable = rdr.GetSchemaTable();
                DataRow[] rows = null;

                if (rdr != null)
                {
                    while (rdr.Read())
                    {
                        rows = m_DataTable.Select("ColumnName='CUSTOM_MESSAGE'");
                        if (rows.GetLength(0) == 1)
                        {
                            m_sUnAuthUserMsg = rdr.GetString("CUSTOM_MESSAGE");
                        }
                    }
                    blnSucces = true;
                }
                rdr.Close();
            }
            catch (Exception e)
            {
                blnSucces = false;
                m_DBForSettings.Clear();
                m_Settings.Clear();
                throw new DataModelException(Globalization.GetString("SysSettings.LoadUnauthUserMsg.DataError", m_iClientId), e);
            }
            return blnSucces;
        }

        /// <summary>
        /// Clear all the setting so as user can reload again.
        /// </summary>
        /// <returns></returns>
        public bool ResetSettings()
        {
            bool blnSuccess = false;
            try
            {
                m_DBForSettings.Clear();
                m_Settings.Clear();
                m_objAuthList.Clear();
                m_sUnAuthUserMsg = string.Empty;

                LoadSettings();
                LoadSystemSettings();

                LoadMaintAuthUserList();
                LoadUnauthUserMsg();

                blnSuccess = true;
            }
            catch (Exception e)
            {
                blnSuccess = false;
                throw new DataModelException(Globalization.GetString("SysSettings.ResetSettings.DataError", m_iClientId), e);

            }
            return blnSuccess;
        }

        ///<summary>
        /// Saves System Parameter settings
        /// </summary>
        /// <returns>boolean indicating whether or not the settings were saved successfully</returns>
        public bool SaveSettings()
        {

            if (!m_bDataChanged)
                return true;
            bool blnDataSaved = false;
            DbReader objReader = null;
            try
            {

                objReader = DbFactory.ExecuteReader(m_sConnectString, "SELECT * FROM SYS_PARMS WHERE ROW_ID=" + this.RowId.ToString());

                using (DbWriter writer = DbFactory.GetDbWriter(objReader, objReader.Read()))
                {
                    objReader.Dispose();
                    objReader = null;
                    SetValue(writer, "ENH_NOTE_TIME_LIMIT", this.EnhNoteTimeLimit);
                    SetValue(writer, "ENH_NOTE_EDT_RIGHTS", this.EnhNoteEdtRight);
                    SetValue(writer, "CLIENT_NAME", this.ClientName);
                    SetValue(writer, "OC_FAC_ADDR1", this.OCFacAddr1);
                    SetValue(writer, "OC_FAC_ADDR2", this.OCFacAddr2);
                    SetValue(writer, "OC_FAC_ADDR3", this.OCFacAddr3);
                    SetValue(writer, "OC_FAC_ADDR4", this.OCFacAddr4);
                    SetValue(writer, "OC_FAC_CONTACT", this.OCFacContact);
                    SetValue(writer, "OC_FAC_HCFA_NO", this.OCFacHCFANo);
                    SetValue(writer, "OC_FAC_NAME", this.OCFacName);
                    SetValue(writer, "OC_FAC_PHONE", this.OCFacPhone);
                    SetValue(writer, "WORK_MON", Convert.ToInt16(this.WorkMon));
                    SetValue(writer, "WORK_TUE", Convert.ToInt16(this.WorkTue));
                    SetValue(writer, "WORK_WED", Convert.ToInt16(this.WorkWed));
                    SetValue(writer, "WORK_THU", Convert.ToInt16(this.WorkThu));
                    SetValue(writer, "WORK_FRI", Convert.ToInt16(this.WorkFri));
                    SetValue(writer, "WORK_SAT", Convert.ToInt16(this.WorkSat));
                    SetValue(writer, "WORK_SUN", Convert.ToInt16(this.WorkSun));
                    SetValue(writer, "DATE_STAMP_FLAG", Convert.ToInt16(this.DateStampFlag));
                    SetValue(writer, "FREEZE_TEXT_FLAG", Convert.ToInt16(this.FreezeTextFlag));
                    SetValue(writer, "SHIFT_1_NAME", this.Shift1Name);
                    SetValue(writer, "SHIFT_2_NAME", this.Shift2Name);
                    SetValue(writer, "SHIFT_3_NAME", this.Shift3Name);
                    SetValue(writer, "SHIFT_1_START", this.Shift1Start);
                    SetValue(writer, "SHIFT_2_START", this.Shift2Start);
                    SetValue(writer, "SHIFT_3_START", this.Shift3Start);
                    SetValue(writer, "SHIFT_1_END", this.Shift1End);
                    SetValue(writer, "SHIFT_2_END", this.Shift2End);
                    SetValue(writer, "SHIFT_3_END", this.Shift3End);
                    SetValue(writer, "ESSP", this.ESSP);
                    SetValue(writer, "CLIENT_STATUS_CODE", this.ClientStatusCode);
                    SetValue(writer, "DATE_INSTALLED", this.DateInstalled);
                    SetValue(writer, "ADDR1", this.Addr1);
                    SetValue(writer, "ADDR2", this.Addr2);
                    SetValue(writer, "CITY", this.City);
                    SetValue(writer, "STATE", this.State);
                    SetValue(writer, "ZIP_CODE", this.ZipCode);
                    SetValue(writer, "PHONE_NUMBER", this.PhoneNumber);
                    SetValue(writer, "FAX_NUMBER", this.FaxNumber);
                    SetValue(writer, "PRIMARY_CONTACT", this.PrimaryContact);
                    SetValue(writer, "PRIMARY_TITLE", this.PrimaryTitle);
                    SetValue(writer, "SECONDARY_CONTACT", this.SecondaryContact);
                    SetValue(writer, "SECONDARY_TITLE", this.SecondaryTitle);
                    SetValue(writer, "DATA_ENTRY_CONTACT", this.DataEntryContact);
                    SetValue(writer, "DATA_ENTRY_TITLE", this.DataEntryTitle);
                    SetValue(writer, "REPORTING_CONTACT", this.ReportingContact);
                    SetValue(writer, "REPORTING_TITLE", this.ReportingTitle);
                    SetValue(writer, "DEPT_MGR_CONTACT", this.DeptMgrContact);
                    SetValue(writer, "DEPT_MGR_TITLE", this.DeptMgrTitle);
                    SetValue(writer, "ACCOUNTING_CONTACT", this.AccountingContact);
                    SetValue(writer, "ACCOUNTING_TITLE", this.AccountingTitle);
                    SetValue(writer, "DTG_PRODUCT", this.DTGProduct);
                    SetValue(writer, "DTG_VERSION", this.DTGVersion);
                    SetValue(writer, "HARDWARE", this.Hardware);
                    SetValue(writer, "PRINTER", this.Printer);
                    SetValue(writer, "DISTRIBUTION_MEDIA", this.DistributionMedia);
                    SetValue(writer, "MODEM_PHONE", this.ModemPhone);
                    SetValue(writer, "DTG_SUPPORT_PHONE", this.DTGSupportPhone);
                    SetValue(writer, "EV_PREFIX", this.EvPrefix);
                    SetValue(writer, "EV_INC_YEAR_FLAG", Convert.ToInt16(this.EvIncYearFlag));
                    SetValue(writer, "RELEASE_NUMBER", this.DBReleaseNumber);
                    SetValue(writer, "ACC_LINK_FLAG", Convert.ToInt16(this.FundsAccountLink));
                    SetValue(writer, "USE_SUB_ACCOUNT", Convert.ToInt16(this.UseFundsSubAcc));
                    SetValue(writer, "EV_TYPE_ACC_FLAG", Convert.ToInt16(this.EVTypeAccFlag));
                    SetValue(writer, "SM_LIMIT_DIRECT", Convert.ToInt16(this.SMLimitDirect));
                    SetValue(writer, "EXCL_HOLIDAYS", Convert.ToInt16(this.ExclHolidays));
                    SetValue(writer, "USE_DEFAULT_CARRIER", Convert.ToInt16(this.UseDefaultCarrier));
                    SetValue(writer, "ATTACH_DIARY_VIS", Convert.ToInt16(this.AttachDiaryVis));
                    SetValue(writer, "USE_DEF_CARRIER", this.UseDefCarrier);
                    SetValue(writer, "USETANDE", Convert.ToInt16(this.UseTAndE));
                    SetValue(writer, "RATE_LEVEL", this.RateLevel);
                    SetValue(writer, "TANDEACCT_ID", this.TandeAcctId);
                    SetValue(writer, "FROI_PREPARER", Convert.ToInt16(this.FroiPreparer));
                    SetValue(writer, "FREEZE_DATE_FLAG", this.FreezeDateFlag);
                    SetValue(writer, "DATE_ADJUSTER_FLAG", this.DateAdjusterFlag);
                    SetValue(writer, "ENH_PRINT_ORDER1", this.EnhPrintOrder1);
                    SetValue(writer, "ENH_PRINT_ORDER2", this.EnhPrintOrder2);
                    SetValue(writer, "ENH_PRINT_ORDER3", this.EnhPrintOrder3);
                    SetValue(writer, "FRZ_EXISTING_NOTES", this.FreezeExistingNotes);
                    SetValue(writer, "NOTE_TYPE", this.NoteType);
                    SetValue(writer, "FROI_BAT_HIGH_LVL", this.FroiBatHighLvl);
                    SetValue(writer, "FROI_BAT_LOW_LVL", this.FroiBatLowLvl);
                    SetValue(writer, "FROI_BAT_CLD_CLM", this.FroiBatCldClm);
                    SetValue(writer, "AUTO_NUM_WC_EMP", Convert.ToInt16(this.AutoNumWCEmp));
                    SetValue(writer, "WC_EMP_PREFIX", this.WCEmpPrefix);
                    SetValue(writer, "EDIT_WC_EMP_NUM", Convert.ToInt16(this.EditWCEmpNum));
                    SetValue(writer, "AUTO_NUM_VIN", Convert.ToInt16(this.AutoNumVin));
                    SetValue(writer, "AUTO_SELECT_POLICY", Convert.ToInt16(this.AutoSelectPolicy));
                    SetValue(writer, "PREV_RES_BACKDATING", Convert.ToInt16(this.PrevResBackdating));
                    SetValue(writer, "PREV_RES_MODIFYZERO", Convert.ToInt16(this.PrevResModifyzero));
                    SetValue(writer, "DIARY_ORG_LEVEL", this.DiaryOrgLevel);
                    SetValue(writer, "ALLOW_GLOBAL_PEEK", this.AllowGlobalPeek);
                    SetValue(writer, "RES_SHOW_ORPHANS", this.ResShowOrphans);
                    SetValue(writer, "NO_SUB_DEP_CHECK", this.NoSubDepCheck);
                    SetValue(writer, "USE_ACROSOFT_INTERFACE", this.UseAcrosoftInterface);
                    SetValue(writer, "USE_FL_WC_MAX_FLAG", this.UseFLMaxRate);
                    SetValue(writer, "MULTIPLE_INSURER", this.MultipleInsurer);
                    SetValue(writer, "MULTIPLE_REINSURER", this.MultipleReInsurer);
                    SetValue(writer, "CLM_LTR_FLAG", this.ClaimLetterFlag);
                    SetValue(writer, "AUTO_FROIACORD_FLAG", this.AutoFROIACORDFlag);
                    SetValue(writer, "HOSP_PHYS_ANY_ENT", this.PhysicianSearchFlag);
                    SetValue(writer, "POLICY_DROP_DOWN", this.PolicyDropDown);
                    SetValue(writer, "DELETE_ALL_CLAIM_DIARIES", this.DeleteAllClaimDiaries);
                    SetValue(writer, "REVIEWED_DIARIES_DEN", this.UseDiariesDen);
                    SetValue(writer, "SHOW_JURISDICTION", this.ShowJurisdiction);
                    SetValue(writer, "MAINTENANCE_MODE", this.MaintainanceMode);
                    SetValue(writer, "ENH_NOTE_CLMNT", this.AllowNotesAtClaimant);
                    SetValue(writer, "PRINT_OSHA_DESC", Convert.ToInt16(this.PrintOSHADesc));
                    SetValue(writer, "HIERARCHY_LEVEL", this.HierarchyLevel);
                    SetValue(writer, "PRINT_CLAIMS_ADMIN", this.PrintClaimsAdmin);
                    SetValue(writer, "BLANK_FIELD_FLAG", this.BlankFieldFlag);
                    SetValue(writer, "FIN_HIST_EVAL", this.FinHostEval);
                    SetValue(writer, "STATE_EVAL", this.StateEval);
                    SetValue(writer, "WC_PRINTER_SETUP", this.WCPrinterSetup);
                    SetValue(writer, "X_AXIS", Convert.ToDouble(this.XAxis));
                    SetValue(writer, "Y_AXIS", Convert.ToDouble(this.YAxis));
                    SetValue(writer, "SECURITY_FLAG", this.SecurityFlag);
                    SetValue(writer, "DEFAULT_TIME_FLAG", this.DefaultTimeFlag);
                    SetValue(writer, "DEFAULT_DEPT_FLAG", this.DefaultDeptFlag);
                    SetValue(writer, "FILTER_OTH_PEOPLE", this.FilterOthPeople);
                    SetValue(writer, "FREEZE_EVENT_DESC", this.FreezeEventDesc);
                    SetValue(writer, "FREEZE_LOC_DESC", this.FreezeLocDesc);
                    SetValue(writer, "USE_MAST_BANK_ACCT", Convert.ToInt16(this.UseMastBankAcct));
                    SetValue(writer, "USE_RES_FILTER", Convert.ToInt16(this.UseResFilter));
                    SetValue(writer, "ASSIGN_SUB_ACCOUNT", Convert.ToInt16(this.AssignCheckStockToSubAcc));
                    SetValue(writer, "FBBAL_DT_OPT", this.FundsAcountBalanceDateCriteria);
                    SetValue(writer, "P2_LOGIN", this.P2Login);
                    SetValue(writer, "P2_PASS", this.P2Pass);
                    SetValue(writer, "P2_URL", this.P2Url);
                    SetValue(writer, "CONSUMERURL", this.StratawareConsumerUrl);
                    SetValue(writer, "SERVICEURL", this.StratwareServiceUrl);
                    SetValue(writer, "DATE_EVENT_DESC", this.DateEventDesc);
                    SetValue(writer, "ORDER_BANK_ACC", this.OrderBankAcc);
                    SetValue(writer, "SUPP_FLD_SEC_FLAG", this.SuppFldSecFlag);
                    SetValue(writer, "ENH_HIERARCHY_LIST", this.EnhHierarchyList);
                    SetValue(writer, "EV_CAPTION_LEVEL", this.EvCaptionLevel);
                    SetValue(writer, "USE_ENH_POL_FLAG", this.UseEnhPolFlag);
                    SetValue(writer, "USE_BILLING_FLAG", this.UseBillingFlag);
                    SetValue(writer, "ORACLE_CASE_INS", this.OracleCaseIns);
                    SetValue(writer, "USE_BILL_REV_FEE", this.UseBillReview);
                    SetValue(writer, "ORG_BILL_REV_FEE", this.OrgBillLevel);
                    SetValue(writer, "ORG_BILL_REV_FEE_EID", this.OrgBillLevelEntityId);
                    SetValue(writer, "CREATE_WL_RES_RCDS", this.AutoCrtWrkLossRest);
                    SetValue(writer, "USE_LEGACY_COMMENTS", this.UseLegacyComments);
                    SetValue(writer, "ENB_CUSTOM_HIERARHCY", this.EnableCustomHierarchy);
                    SetValue(writer, "CLAIM_LINK_LEVEL", this.ClaimLinkLevel);
                    writer.Execute();
                }

                RMConfigurationSettings.SetSMTPServer(this.SMTPServer, string.Empty, this.SenderAlternateDomain, this.SenderReplytoDomain, m_iClientId, connectionStrings);
                blnDataSaved = true;
                this.DataChanged = false;
            }
            catch (Exception e)
            {
                throw new DataException(Globalization.GetString("SysSettings.SaveSettings.DataError", m_iClientId), e);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Dispose();
                }
            }
            return blnDataSaved;

        }

        private void SetValue(DbWriter writer, string fldName, object value)
        {
            if (HasField(writer, fldName))
            {
                writer.Fields[fldName].Value = value;
            }
        }

        private static bool HasField(DbWriter writer, string fieldName)
        {
            Boolean bResult = false;
            if (writer.Fields.Count > 0)
            {
                for (int idx = 0; idx < writer.Fields.Count; idx++)
                {
                    DbField fld = writer.Fields[idx];
                    bResult = (fld.Name == fieldName);
                    if (bResult)
                        break;
                }
            }
            return bResult;
        }

        /// <summary>
        ///Saves the Settings from the hashtable to SYS_SETTINGS
        /// </summary>
        /// <returns>boolean indicating whether or not the settings were saved successfully</returns>
        public bool SaveSystemSettings()
        {
            bool blnDataSaved = false;

            foreach (string sKey in m_Settings.Keys)
            {
                blnDataSaved = SaveSystemSetting(sKey);
            }
            m_DBForSettings.Clear();
            m_Settings.Clear();

            using (LocalCache objCache = new LocalCache(m_sConnectString, m_iClientId, localConfig, connectionStrings))
            {
                objCache.RemoveAnyKeyFromCache("SCRIPTEDITOR");
                objCache.RemoveAnyKeyFromCache("CASEMGMT");
            }
            return blnDataSaved;
        }

        private bool SaveSystemSetting(string p_sKey)
        {
            DbWriter writer = null;
            bool blnSuccess = false;
            SystemSettings oSysSettings;
            bool blnDataSaved = false;
            oSysSettings = (SystemSettings)m_Settings[p_sKey];

            if (oSysSettings.DataChanged)
            {
                try
                {
                    writer = DbFactory.GetDbWriter(this.m_sConnectString);
                    writer.Tables.Add("PARMS_NAME_VALUE");
                    writer.Where.Add(String.Format("ROW_ID={0}", oSysSettings.RowId));
                    switch (oSysSettings.ParamDataType.ToUpper())
                    {
                        case INT:
                            if (string.IsNullOrEmpty(oSysSettings.ParamValue))
                            {
                                oSysSettings.ParamValue = "0";
                            }
                            Conversion.CastToType<Int32>(oSysSettings.ParamValue, out blnSuccess);
                            if (!blnSuccess)
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                            break;
                        case BOOL:
                            Conversion.CastToType<Boolean>(oSysSettings.ParamValue, out blnSuccess);
                            if (!blnSuccess)
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                            break;
                        case CHAR:
                            Conversion.CastToType<Boolean>(oSysSettings.ParamValue, out blnSuccess);
                            if (!blnSuccess)
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                            break;
                        case FLOAT:
                            Conversion.CastToType<float>(oSysSettings.ParamValue, out blnSuccess);
                            if (!blnSuccess)
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                            break;

                        case STRING:
                            try
                            {
                                Convert.ToString(oSysSettings.ParamValue);
                            }
                            catch (Exception ee)
                            {
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                            }
                            break;

                        default:
                            throw new RMAppException(Globalization.GetString("SysSettings.InvalidDataType", m_iClientId));
                    }

                    if (oSysSettings.ParamKey.Equals("DOC_ATT_EML_BDY_FMT"))
                    {
                        writer.Fields.Add("STR_PARM_VALUE_LARGE_TEXT", oSysSettings.ParamValue);
                    }
                    else
                    {
                        writer.Fields.Add("STR_PARM_VALUE", oSysSettings.ParamValue);
                    }

                    writer.Execute();

                    oSysSettings.DataChanged = false;


                    using (LocalCache objCache = new LocalCache(m_sConnectString, m_iClientId, localConfig, connectionStrings))
                    {
                        objCache.UpdateCacheforSystemSettings(p_sKey, oSysSettings.ParamValue);
                        blnDataSaved = true;

                        if (blnDataSaved == true)
                        {
                            int iTableID = objCache.GetTableId("RESERVE_STATUS");

                            string sSQL = "SELECT CODES_TEXT.CODE_ID FROM CODES, CODES_TEXT WHERE CODES.CODE_ID=CODES_TEXT.CODE_ID and CODES.TABLE_ID = " + iTableID + " AND CODES_TEXT.SHORT_CODE = 'F'";
                            using (DbReader objReader = DbFactory.ExecuteReader(this.m_sConnectString, sSQL))
                            {
                                if (objReader != null)
                                {
                                    if (!objReader.Read())
                                    {

                                        int iCodeID = Utilities.GetNextUID(m_sConnectString, "CODES", m_iClientId);
                                        sSQL = String.Format("INSERT INTO CODES(LINE_OF_BUS_CODE,CODE_ID,TABLE_ID,SHORT_CODE,RELATED_CODE_ID,DELETED_FLAG)" +
                                            " VALUES(0,{0},{1},'F',0,0)", iCodeID, iTableID);
                                        DbFactory.ExecuteNonQuery(m_sConnectString, sSQL);

                                        sSQL = string.Format("INSERT INTO CODES_TEXT(CODE_ID,LANGUAGE_CODE,SHORT_CODE,CODE_DESC)" +
                                            " VALUES({0},1033,'F','First and Final')", iCodeID);
                                        DbFactory.ExecuteNonQuery(m_sConnectString, sSQL);
                                    }
                                }
                            }
                        }

                        if (blnDataSaved == true && oSysSettings.ParamKey == "RMX_AML_ENABLE" && oSysSettings.ParamValue == "-1")
                        {
                            DbConnection objconn = null;
                            using (objconn = DbFactory.GetDbConnection(m_sConnectString))
                            {
                                try
                                {
                                    objconn.Open();
                                    using (DbCommand oDbCommand = objconn.CreateCommand())
                                    {
                                        oDbCommand.CommandText = "USP_CREATE_DATA_SUBPRO_CODES";
                                        oDbCommand.Connection = objconn;
                                        oDbCommand.CommandType = CommandType.StoredProcedure;
                                        oDbCommand.ExecuteNonQuery();
                                    }
                                }

                                catch (Exception e)
                                {
                                    throw new RMAppException(Globalization.GetString("SystemParameter.Save.SaveErr", m_iClientId), e);
                                }
                            }
                        }
                        
                        if (blnDataSaved == true && oSysSettings.ParamKey == "RMX_VP_ENABLE" && oSysSettings.ParamValue == "-1")
                        {
                            DbConnection objconn = null;
                            using (objconn = DbFactory.GetDbConnection(m_sConnectString))
                            {
                                try
                                {
                                    objconn.Open();
                                    using (DbCommand oDbCommand = objconn.CreateCommand())
                                    {
                                        oDbCommand.CommandText = "USP_CREATE_DATA_VIEWPOST";
                                        oDbCommand.Connection = objconn;
                                        oDbCommand.CommandType = CommandType.StoredProcedure;
                                        oDbCommand.ExecuteNonQuery();
                                    }
                                }

                                catch (Exception e)
                                {
                                    throw new RMAppException(Globalization.GetString("SystemParameter.Save.SaveErr", m_iClientId), e);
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
                    throw new RMAppException(Globalization.GetString("SystemParameter.Save.SaveErr", m_iClientId), p_objEx);
                }
                finally
                {
                    writer = null;
                    oSysSettings = null;
                }

            }
            return blnDataSaved;
        }

        /// <summary>
        /// Validate user when maintainance mode is on
        /// </summary>
        /// <param name="p_UserID">User ID </param>
        /// <param name="p_GroupId">Group ID </param>
        /// <returns></returns>
        public bool ValidateAccessOnMaintMode(int p_UserID, int p_GroupId)
        {

            bool isValidUser = false;

            try
            {
                foreach (KeyValuePair<int, int> pair in m_objAuthList)
                {
                    if (pair.Key != 0 && pair.Key == p_UserID)
                    {
                        isValidUser = true;
                        break;
                    }
                    if (pair.Value != 0 && pair.Value == p_GroupId)
                    {
                        isValidUser = true;
                        break;
                    }
                    if (pair.Key == 0 && pair.Value == p_UserID)
                    {
                        isValidUser = true;
                        break;
                    }
                }


                return isValidUser;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SysSettings.ValidateAccessOnMaintMode.ValidateError", m_iClientId), p_objEx);
            }
            finally
            {

            }


        }
        
        ///<summary>
        ///Saves the Settings from the hashtable to SYS_SETTINGS
        /// </summary>
        /// <returns>boolean indicating whether or not the settings were saved successfully</returns>
        public bool SaveSystemSettings(string p_sParamKey)
        {
            bool blnDataSaved = false;

            blnDataSaved = SaveSystemSetting(p_sParamKey + "_" + m_sConnectString);
            return blnDataSaved;
        }

        /// <summary>
        /// Retrieves the Setting value from the hashtable corresponding to a Key
        /// </summary>
        /// <param name="sParam_Key">The Key for which the Value is to be returned</param>
        /// <returns>The Returned value</returns>
        public string RetrieveSystemSettings(string sParam_Key)
        {

            if (!m_Settings.ContainsKey(sParam_Key + "_" + m_sConnectString))
            {
                this.LoadSystemSettings(sParam_Key);
            }


            if (m_Settings.ContainsKey(sParam_Key + "_" + m_sConnectString))
                return (((SystemSettings)m_Settings[sParam_Key + "_" + m_sConnectString]).ParamValue);
            else
                throw new Exception(Globalization.GetString("SysSettings.RetrieveSystemSettings", m_iClientId));
        }

        /// <summary>
        /// Assign the Setting value into the hashtable corresponding to a Key
        /// </summary>
        /// <param name="sParam_key">The Key for which value needs to be assigned</param>
        /// <param name="sParam_Value">The Value to be assigned</param>
        public void AssignSystemSettings(string sParam_key, string sParam_Value)
        {
            SystemSettings oSysSettings;
            bool blnSuccess = false;
            sParam_key = sParam_key + "_" + m_sConnectString;
            if (m_Settings.ContainsKey(sParam_key))
            {
                oSysSettings = (SystemSettings)m_Settings[sParam_key];

                // We do not want to override the values, if there is no change in the value of the Utility Setting
                if (oSysSettings.ParamValue != sParam_Value)
                {
                    switch (oSysSettings.ParamDataType.ToUpper())
                    {
                        case INT:
                            Conversion.CastToType<Int32>(oSysSettings.ParamValue, out blnSuccess);
                            if (!blnSuccess)
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                            break;
                        case BOOL:
                            Conversion.CastToType<Boolean>(oSysSettings.ParamValue, out blnSuccess);
                            if (!blnSuccess)
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                            break;
                        case CHAR:
                            Conversion.CastToType<Boolean>(oSysSettings.ParamValue, out blnSuccess);
                            if (!blnSuccess)
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                            break;
                        case FLOAT:
                            Conversion.CastToType<float>(oSysSettings.ParamValue, out blnSuccess);
                            if (!blnSuccess)
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                            break;

                        case STRING:
                            try
                            {
                                Convert.ToString(oSysSettings.ParamValue);
                            }
                            catch (Exception ee)
                            {
                                throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                            }
                            break;

                        default:
                            throw new RMAppException(Globalization.GetString("SysSettings.InvalidDataType", m_iClientId));
                    }

                    oSysSettings.ParamValue = sParam_Value;
                    oSysSettings.DataChanged = true;
                }
            }
            else
                throw new Exception(Globalization.GetString("SysSettings.AssignSystemSettings", m_iClientId));
        }

        /// <summary>
        /// Assign the Setting value into the hashtable corresponding to a Key and save that value 
        /// to the Database
        /// </summary>
        /// <param name="sParam_key">The Key for which value needs to be assigned</param>
        /// <param name="bParam_Value">The Value to be assigned</param>
        /// <param name="bSave">If the parameter is true then all the values are saved. If it is false then only this Setting will be saved</param>
        public void AssignSystemSettings(string sParam_key, string sParam_Value, bool bSave)
        {
            AssignSystemSettings(sParam_key, sParam_Value);

            if (bSave)
                SaveSystemSettings();
            else
                SaveSystemSettings(sParam_key);
        }


        /// <summary>
        /// Loads all of the available System Parameters
        /// </summary>
        /// <returns>boolean indicating whether or not the System Parameters were loaded successfully</returns>
        internal bool LoadSettings()
        {
            bool blnDataLoaded = false;
            Hashtable htProp = GetPropertyHT();

            using (DbReader rdr = DbFactory.ExecuteReader(m_sConnectString, "SELECT * FROM SYS_PARMS"))
            {
                m_DataTable = rdr.GetSchemaTable();
                DataRow[] rows = null;

                while (rdr.Read())
                {
                    htProp["EnhNoteTimeLimit"] = rdr.GetDecimal("ENH_NOTE_TIME_LIMIT");

                    htProp["EnhNoteEdtRight"] = rdr.GetInt16("ENH_NOTE_EDT_RIGHTS");

                    htProp["ClientName"] = rdr.GetString("CLIENT_NAME");

                    htProp["OCFacAddr1"] = rdr.GetString("OC_FAC_ADDR1");

                    htProp["OCFacAddr2"] = rdr.GetString("OC_FAC_ADDR2");

                    htProp["OCFacAddr3"] = rdr.GetString("OC_FAC_ADDR3");

                    htProp["OCFacAddr4"] = rdr.GetString("OC_FAC_ADDR4");

                    htProp["OCFacContact"] = rdr.GetString("OC_FAC_CONTACT");

                    htProp["OCFacHCFANo"] = rdr.GetString("OC_FAC_HCFA_NO");

                    htProp["OCFacName"] = rdr.GetString("OC_FAC_NAME");

                    htProp["OCFacPhone"] = rdr.GetString("OC_FAC_PHONE");

                    htProp["WorkMon"] = Convert.ToBoolean(rdr.GetInt16("WORK_MON"));

                    htProp["WorkTue"] = Convert.ToBoolean(rdr.GetInt16("WORK_TUE"));

                    htProp["WorkWed"] = Convert.ToBoolean(rdr.GetInt16("WORK_WED"));

                    htProp["WorkThu"] = Convert.ToBoolean(rdr.GetInt16("WORK_THU"));

                    htProp["WorkFri"] = Convert.ToBoolean(rdr.GetInt16("WORK_FRI"));

                    htProp["WorkSat"] = Convert.ToBoolean(rdr.GetInt16("WORK_SAT"));

                    htProp["WorkSun"] = Convert.ToBoolean(rdr.GetInt16("WORK_SUN"));

                    htProp["DateStampFlag"] = Convert.ToBoolean(rdr.GetInt16("DATE_STAMP_FLAG"));

                    htProp["FreezeTextFlag"] = Convert.ToBoolean(rdr.GetInt16("FREEZE_TEXT_FLAG"));

                    htProp["Shift1Name"] = rdr.GetString("SHIFT_1_NAME");

                    htProp["Shift2Name"] = rdr.GetString("SHIFT_2_NAME");

                    htProp["Shift3Name"] = rdr.GetString("SHIFT_3_NAME");

                    htProp["Shift1Start"] = rdr.GetString("SHIFT_1_START");

                    htProp["Shift2Start"] = rdr.GetString("SHIFT_2_START");

                    htProp["Shift3Start"] = rdr.GetString("SHIFT_3_START");

                    htProp["Shift1End"] = rdr.GetString("SHIFT_1_END");

                    htProp["Shift2End"] = rdr.GetString("SHIFT_2_END");

                    htProp["Shift3End"] = rdr.GetString("SHIFT_3_END");

                    htProp["ESSP"] = rdr.GetInt32("ESSP");

                    htProp["ClientStatusCode"] = rdr.GetString("CLIENT_STATUS_CODE");

                    htProp["DateInstalled"] = rdr.GetString("DATE_INSTALLED");

                    htProp["Addr1"] = rdr.GetString("ADDR1");

                    htProp["Addr2"] = rdr.GetString("ADDR2");

                    htProp["City"] = rdr.GetString("CITY");

                    htProp["State"] = rdr.GetString("STATE");

                    htProp["ZipCode"] = rdr.GetString("ZIP_CODE");

                    htProp["PhoneNumber"] = rdr.GetString("PHONE_NUMBER");

                    htProp["FaxNumber"] = rdr.GetString("FAX_NUMBER");

                    htProp["PrimaryContact"] = rdr.GetString("PRIMARY_CONTACT");

                    htProp["PrimaryTitle"] = rdr.GetString("PRIMARY_TITLE");

                    htProp["SecondaryContact"] = rdr.GetString("SECONDARY_CONTACT");

                    htProp["SecondaryTitle"] = rdr.GetString("SECONDARY_TITLE");

                    htProp["DataEntryContact"] = rdr.GetString("DATA_ENTRY_CONTACT");

                    htProp["DataEntryTitle"] = rdr.GetString("DATA_ENTRY_TITLE");

                    htProp["ReportingContact"] = rdr.GetString("REPORTING_CONTACT");

                    htProp["ReportingTitle"] = rdr.GetString("REPORTING_TITLE");

                    htProp["DeptMgrContact"] = rdr.GetString("DEPT_MGR_CONTACT");

                    htProp["DeptMgrTitle"] = rdr.GetString("DEPT_MGR_TITLE");

                    htProp["AccountingContact"] = rdr.GetString("ACCOUNTING_CONTACT");

                    htProp["AccountingTitle"] = rdr.GetString("ACCOUNTING_TITLE");

                    htProp["DTGProduct"] = rdr.GetString("DTG_PRODUCT");

                    htProp["DTGVersion"] = rdr.GetString("DTG_VERSION");

                    htProp["Hardware"] = rdr.GetString("HARDWARE");

                    htProp["Printer"] = rdr.GetString("PRINTER");

                    htProp["DistributionMedia"] = rdr.GetString("DISTRIBUTION_MEDIA");

                    htProp["ModemPhone"] = rdr.GetString("MODEM_PHONE");

                    htProp["DTGSupportPhone"] = rdr.GetString("DTG_SUPPORT_PHONE");

                    htProp["EvPrefix"] = rdr.GetString("EV_PREFIX");

                    htProp["EvIncYearFlag"] = Convert.ToBoolean(rdr.GetInt16("EV_INC_YEAR_FLAG"));

                    htProp["DBReleaseNumber"] = rdr.GetString("RELEASE_NUMBER");

                    htProp["FundsAccountLink"] = Convert.ToBoolean(rdr.GetInt16("ACC_LINK_FLAG"));

                    htProp["UseFundsSubAcc"] = Convert.ToBoolean(rdr.GetInt16("USE_SUB_ACCOUNT"));

                    htProp["EVTypeAccFlag"] = Convert.ToBoolean(rdr.GetInt16("EV_TYPE_ACC_FLAG"));

                    htProp["SMLimitDirect"] = Convert.ToBoolean(rdr.GetInt16("SM_LIMIT_DIRECT"));

                    htProp["AutoLaunchDiary"] = rdr.GetInt32("AUTO_LAUNCH_DIARY");

                    //If there is not record in the security DB's Settings table, user can not login
                    DataTable dtSettings = RMConfigurationSettings.GetSMTPServerSettings(m_iClientId, connectionStrings);
                    if (dtSettings.Rows.Count > 0)
                    {

                        htProp["SMTPServer"] = dtSettings.Rows[0]["SMTP_SERVER"].ToString();
                        htProp["SenderAlternateDomain"] = dtSettings.Rows[0]["ALTERNATE_DOMAIN"].ToString();
                        htProp["SenderReplytoDomain"] = dtSettings.Rows[0]["REPLYTO_DOMAIN"].ToString();
                    }
                    else
                    {

                        htProp["SMTPServer"] = string.Empty;
                        htProp["SenderAlternateDomain"] = string.Empty;
                        htProp["SenderReplytoDomain"] = string.Empty;
                    }


                    htProp["ExclHolidays"] = Convert.ToBoolean(rdr.GetInt16("EXCL_HOLIDAYS"));
                    htProp["AttachDiaryVis"] = Convert.ToBoolean(rdr.GetInt16("ATTACH_DIARY_VIS"));
                    if (rdr.IsDBNull("USETANDE"))

                        htProp["UseTAndE"] = false;
                    else

                        htProp["UseTAndE"] = Convert.ToBoolean(rdr.GetValue("USETANDE"));


                    htProp["RateLevel"] = rdr.GetInt32("RATE_LEVEL");

                    htProp["TandeAcctId"] = rdr.GetInt32("TANDEACCT_ID");

                    htProp["FroiPreparer"] = Convert.ToBoolean(rdr.GetInt16("FROI_PREPARER"));

                    htProp["FreezeDateFlag"] = rdr.GetInt32("FREEZE_DATE_FLAG");

                    htProp["DateAdjusterFlag"] = rdr.GetInt32("DATE_ADJUSTER_FLAG");

                    htProp["FroiBatHighLvl"] = rdr.GetInt32("FROI_BAT_HIGH_LVL");

                    htProp["FroiBatLowLvl"] = rdr.GetInt32("FROI_BAT_LOW_LVL");

                    htProp["FroiBatCldClm"] = rdr.GetInt32("FROI_BAT_CLD_CLM");

                    htProp["AutoNumWCEmp"] = Convert.ToBoolean(rdr.GetInt16("AUTO_NUM_WC_EMP"));

                    htProp["WCEmpPrefix"] = rdr.GetString("WC_EMP_PREFIX");

                    htProp["EditWCEmpNum"] = Convert.ToBoolean(rdr.GetInt16("EDIT_WC_EMP_NUM"));

                    htProp["AutoNumVin"] = Convert.ToBoolean(rdr.GetInt16("AUTO_NUM_VIN"));

                    htProp["AutoSelectPolicy"] = Convert.ToBoolean(rdr.GetInt16("AUTO_SELECT_POLICY"));

                    htProp["PrevResBackdating"] = Convert.ToBoolean(rdr.GetInt16("PREV_RES_BACKDATING"));

                    htProp["PrevResModifyzero"] = Convert.ToBoolean(rdr.GetInt16("PREV_RES_MODIFYZERO"));

                    htProp["DiaryOrgLevel"] = rdr.GetInt32("DIARY_ORG_LEVEL");

                    htProp["AllowGlobalPeek"] = rdr.GetInt32("ALLOW_GLOBAL_PEEK");

                    htProp["AllowTDFilter"] = rdr.GetInt32("ALLOW_TD_FILTER");

                    htProp["ResShowOrphans"] = rdr.GetInt32("RES_SHOW_ORPHANS");

                    htProp["NoSubDepCheck"] = rdr.GetInt32("NO_SUB_DEP_CHECK");

                    htProp["m_iRowId"] = rdr.GetInt32("ROW_ID");

                    htProp["DeleteAllClaimDiaries"] = rdr.GetInt16("DELETE_ALL_CLAIM_DIARIES");

                    htProp["UseDiariesDen"] = Convert.ToBoolean(rdr.GetInt16("REVIEWED_DIARIES_DEN"));


                    rows = m_DataTable.Select("ColumnName='PRINT_OSHA_DESC'");
                    if (rows.GetLength(0) == 1)

                        htProp["PrintOSHADesc"] = Convert.ToBoolean(rdr.GetInt32("PRINT_OSHA_DESC"));

                    rows = m_DataTable.Select("ColumnName='HIERARCHY_LEVEL'");
                    if (rows.GetLength(0) == 1)

                        htProp["HierarchyLevel"] = rdr.GetString("HIERARCHY_LEVEL");

                    rows = m_DataTable.Select("ColumnName='PRINT_CLAIMS_ADMIN'");
                    if (rows.GetLength(0) == 1)

                        htProp["PrintClaimsAdmin"] = rdr.GetInt32("PRINT_CLAIMS_ADMIN");

                    rows = m_DataTable.Select("ColumnName='BLANK_FIELD_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["BlankFieldFlag"] = rdr.GetString("BLANK_FIELD_FLAG");
                    rows = m_DataTable.Select("ColumnName='FIN_HIST_EVAL'");
                    if (rows.GetLength(0) == 1)

                        htProp["FinHostEval"] = rdr.GetInt16("FIN_HIST_EVAL");


                    rows = m_DataTable.Select("ColumnName='STATE_EVAL'");
                    if (rows.GetLength(0) == 1)

                        htProp["StateEval"] = rdr.GetInt16("STATE_EVAL");




                    rows = m_DataTable.Select("ColumnName='WC_PRINTER_SETUP'");
                    if (rows.GetLength(0) == 1)

                        htProp["WCPrinterSetup"] = rdr.GetString("WC_PRINTER_SETUP");
                    rows = m_DataTable.Select("ColumnName='X_AXIS'");
                    if (rows.GetLength(0) == 1)

                        htProp["XAxis"] = rdr.GetDouble("X_AXIS");
                    rows = m_DataTable.Select("ColumnName='Y_AXIS'");
                    if (rows.GetLength(0) == 1)

                        htProp["YAxis"] = rdr.GetDouble("Y_AXIS");
                    rows = m_DataTable.Select("ColumnName='SECURITY_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["SecurityFlag"] = rdr.GetInt16("SECURITY_FLAG");
                    rows = m_DataTable.Select("ColumnName='DEFAULT_TIME_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["DefaultTimeFlag"] = rdr.GetInt16("DEFAULT_TIME_FLAG");
                    rows = m_DataTable.Select("ColumnName='DEFAULT_DEPT_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["DefaultDeptFlag"] = rdr.GetInt16("DEFAULT_DEPT_FLAG");
                    rows = m_DataTable.Select("ColumnName='FILTER_OTH_PEOPLE'");
                    if (rows.GetLength(0) == 1)

                        htProp["FilterOthPeople"] = rdr.GetInt32("FILTER_OTH_PEOPLE");
                    rows = m_DataTable.Select("ColumnName='FREEZE_EVENT_DESC'");
                    if (rows.GetLength(0) == 1)

                        htProp["FreezeEventDesc"] = rdr.GetInt16("FREEZE_EVENT_DESC");
                    rows = m_DataTable.Select("ColumnName='FREEZE_LOC_DESC'");
                    if (rows.GetLength(0) == 1)

                        htProp["FreezeLocDesc"] = rdr.GetInt16("FREEZE_LOC_DESC");

                    rows = m_DataTable.Select("ColumnName='USE_MAST_BANK_ACCT'");
                    if (rows.GetLength(0) == 1)

                        htProp["UseMastBankAcct"] = Convert.ToBoolean(rdr.GetInt16("USE_MAST_BANK_ACCT"));

                    rows = m_DataTable.Select("ColumnName='USE_RES_FILTER'");
                    if (rows.GetLength(0) == 1)

                        htProp["UseResFilter"] = Convert.ToBoolean(rdr.GetInt16("USE_RES_FILTER"));


                    rows = m_DataTable.Select("ColumnName='ASSIGN_SUB_ACCOUNT'");
                    if (rows.GetLength(0) == 1)

                        htProp["AssignCheckStockToSubAcc"] = Convert.ToBoolean(rdr.GetInt16("ASSIGN_SUB_ACCOUNT"));
                    rows = m_DataTable.Select("ColumnName='FBBAL_DT_OPT'");
                    if (rows.GetLength(0) == 1)

                        htProp["FundsAcountBalanceDateCriteria"] = rdr.GetInt16("FBBAL_DT_OPT");

                    rows = m_DataTable.Select("ColumnName='P2_LOGIN'");
                    if (rows.GetLength(0) == 1)

                        htProp["P2Login"] = rdr.GetString("P2_LOGIN");
                    rows = m_DataTable.Select("ColumnName='P2_PASS'");
                    if (rows.GetLength(0) == 1)

                        htProp["P2Pass"] = rdr.GetString("P2_PASS");
                    rows = m_DataTable.Select("ColumnName='P2_URL'");
                    if (rows.GetLength(0) == 1)

                        htProp["P2Url"] = rdr.GetString("P2_URL");

                    rows = m_DataTable.Select("ColumnName='SERVICEURL'");
                    if (rows.GetLength(0) == 1)
                        htProp["StratwareServiceUrl"] = rdr.GetString("SERVICEURL");
                    rows = m_DataTable.Select("ColumnName='CONSUMERURL'");
                    if (rows.GetLength(0) == 1)
                        htProp["StratawareConsumerUrl"] = rdr.GetString("CONSUMERURL");

                    rows = m_DataTable.Select("ColumnName='DATE_EVENT_DESC'");
                    if (rows.GetLength(0) == 1)

                        htProp["DateEventDesc"] = rdr.GetInt16("DATE_EVENT_DESC");
                    rows = m_DataTable.Select("ColumnName='ORDER_BANK_ACC'");
                    if (rows.GetLength(0) == 1)

                        htProp["OrderBankAcc"] = rdr.GetInt32("ORDER_BANK_ACC");
                    rows = m_DataTable.Select("ColumnName='SUPP_FLD_SEC_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["SuppFldSecFlag"] = rdr.GetInt16("SUPP_FLD_SEC_FLAG");
                    rows = m_DataTable.Select("ColumnName='ENH_HIERARCHY_LIST'");
                    if (rows.GetLength(0) == 1)

                        htProp["EnhHierarchyList"] = rdr.GetInt32("ENH_HIERARCHY_LIST");
                    rows = m_DataTable.Select("ColumnName='EV_CAPTION_LEVEL'");
                    if (rows.GetLength(0) == 1)

                        htProp["EvCaptionLevel"] = rdr.GetInt32("EV_CAPTION_LEVEL");

                    rows = m_DataTable.Select("ColumnName='USE_ENH_POL_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["UseEnhPolFlag"] = rdr.GetInt32("USE_ENH_POL_FLAG");

                    rows = m_DataTable.Select("ColumnName='USE_BILLING_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["UseBillingFlag"] = rdr.GetInt32("USE_BILLING_FLAG");

                    rows = m_DataTable.Select("ColumnName='ORACLE_CASE_INS'");
                    if (rows.GetLength(0) == 1)

                        htProp["OracleCaseIns"] = rdr.GetInt16("ORACLE_CASE_INS");

                    rows = m_DataTable.Select("ColumnName='USE_ACROSOFT_INTERFACE'");
                    if (rows.GetLength(0) == 1)
                        htProp["UseAcrosoftInterface"] = Convert.ToBoolean(rdr.GetInt32("USE_ACROSOFT_INTERFACE"));

                    rows = m_DataTable.Select("ColumnName='MULTIPLE_INSURER'");
                    if (rows.GetLength(0) == 1)

                        htProp["MultipleInsurer"] = Convert.ToBoolean(rdr.GetInt16("MULTIPLE_INSURER"));
                    rows = m_DataTable.Select("ColumnName='MULTIPLE_REINSURER'");
                    if (rows.GetLength(0) == 1)

                        htProp["MultipleReInsurer"] = Convert.ToBoolean(rdr.GetInt16("MULTIPLE_REINSURER"));

                    rows = m_DataTable.Select("ColumnName='POLICY_DROP_DOWN'");
                    if (rows.GetLength(0) == 1)

                        htProp["PolicyDropDown"] = Convert.ToBoolean(rdr.GetInt16("POLICY_DROP_DOWN"));

                    rows = m_DataTable.Select("ColumnName='USE_FL_WC_MAX_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["UseFLMaxRate"] = rdr.GetInt16("USE_FL_WC_MAX_FLAG");

                    rows = m_DataTable.Select("ColumnName='ENH_PRINT_ORDER1'");
                    if (rows.GetLength(0) == 1)

                        htProp["EnhPrintOrder1"] = rdr.GetInt16("ENH_PRINT_ORDER1");
                    rows = m_DataTable.Select("ColumnName='ENH_PRINT_ORDER2'");
                    if (rows.GetLength(0) == 1)

                        htProp["EnhPrintOrder2"] = rdr.GetInt16("ENH_PRINT_ORDER2");
                    rows = m_DataTable.Select("ColumnName='ENH_PRINT_ORDER3'");
                    if (rows.GetLength(0) == 1)

                        htProp["EnhPrintOrder3"] = rdr.GetInt16("ENH_PRINT_ORDER3");


                    rows = m_DataTable.Select("ColumnName='FRZ_EXISTING_NOTES'");
                    if (rows.GetLength(0) == 1)

                        htProp["FreezeExistingNotes"] = rdr.GetInt16("FRZ_EXISTING_NOTES");

                    rows = m_DataTable.Select("ColumnName='NOTE_TYPE'");
                    if (rows.GetLength(0) == 1)
                        htProp["NoteType"] = rdr.GetString("NOTE_TYPE");

                    rows = m_DataTable.Select("ColumnName='USE_BILL_REV_FEE'");
                    if (rows.GetLength(0) == 1)
                        htProp["UseBillReview"] = Convert.ToBoolean(rdr.GetInt16("USE_BILL_REV_FEE"));

                    rows = m_DataTable.Select("ColumnName='ORG_BILL_REV_FEE'");
                    if (rows.GetLength(0) == 1)
                        htProp["OrgBillLevel"] = rdr.GetInt16("ORG_BILL_REV_FEE");

                    rows = m_DataTable.Select("ColumnName='ORG_BILL_REV_FEE_EID'");
                    if (rows.GetLength(0) == 1)
                        htProp["OrgBillLevelEntityId"] = rdr.GetInt16("ORG_BILL_REV_FEE_EID");

                    rows = m_DataTable.Select("ColumnName='CLM_LTR_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["ClaimLetterFlag"] = Convert.ToBoolean(rdr.GetInt16("CLM_LTR_FLAG"));

                    rows = m_DataTable.Select("ColumnName='AUTO_FROIACORD_FLAG'");
                    if (rows.GetLength(0) == 1)

                        htProp["AutoFROIACORDFlag"] = Convert.ToBoolean(rdr.GetInt16("AUTO_FROIACORD_FLAG"));
                    rows = m_DataTable.Select("ColumnName='HOSP_PHYS_ANY_ENT'");
                    if (rows.GetLength(0) == 1)

                        htProp["PhysicianSearchFlag"] = Convert.ToBoolean(rdr.GetInt16("HOSP_PHYS_ANY_ENT"));

                    rows = m_DataTable.Select("ColumnName='SHOW_JURISDICTION'");
                    if (rows.GetLength(0) == 1)

                        htProp["ShowJurisdiction"] = rdr.GetInt16("SHOW_JURISDICTION");


                    rows = m_DataTable.Select("ColumnName='CREATE_WL_RES_RCDS'");
                    if (rows.GetLength(0) == 1)

                        htProp["AutoCrtWrkLossRest"] = Convert.ToBoolean(rdr.GetInt32("CREATE_WL_RES_RCDS"));

                    rows = m_DataTable.Select("ColumnName='USE_LEGACY_COMMENTS'");
                    if (rows.GetLength(0) == 1)

                        htProp["UseLegacyComments"] = Convert.ToBoolean(rdr.GetInt32("USE_LEGACY_COMMENTS"));

                    rows = m_DataTable.Select("ColumnName='RMX_LSS_ENABLE'");
                    if (rows.GetLength(0) == 1)

                        htProp["RMXLSSEnable"] = Convert.ToBoolean(rdr.GetInt32("RMX_LSS_ENABLE"));
                   
                    rows = m_DataTable.Select("ColumnName='ENB_CUSTOM_HIERARHCY'");
                    if (rows.GetLength(0) == 1)

                        htProp["EnableCustomHierarchy"] = rdr.GetInt16("ENB_CUSTOM_HIERARHCY");

                    rows = m_DataTable.Select("ColumnName='CLAIM_LINK_LEVEL'");
                    if (rows.GetLength(0) == 1)

                        htProp["ClaimLinkLevel"] = rdr.GetInt16("CLAIM_LINK_LEVEL");
                    
                    rows = m_DataTable.Select("ColumnName='RMX_AML_ENABLE'");
                    if (rows.GetLength(0) == 1)
                        htProp["RMXAMLEnable"] = Conversion.ConvertObjToBool(rdr.GetInt32("RMX_AML_ENABLE"));

                    rows = m_DataTable.Select("ColumnName='RMX_VP_ENABLE'");
                    if (rows.GetLength(0) == 1)
                        htProp["RMXVPEnable"] = Conversion.ConvertObjToBool(rdr.GetInt32("RMX_VP_ENABLE"));

                    rows = m_DataTable.Select("ColumnName='ODG_RTW_ENABLE'");
                    if (rows.GetLength(0) == 1)
                        htProp["ODGRTWENABLE"] = Conversion.ConvertObjToBool(rdr.GetInt32("ODG_RTW_ENABLE"));
                    
                    rows = m_DataTable.Select("ColumnName='ODG_MT_GL_Enable'");
                    if (rows.GetLength(0) == 1)
                        htProp["ODGRiskScoreEnable"] = Conversion.ConvertObjToBool(rdr.GetInt32("ODG_RISKSCORE_Enable"));

                    rows = m_DataTable.Select("ColumnName='RMX_VP_ENABLE'");
                    if (rows.GetLength(0) == 1)
                        htProp["RMXVPEnable"] = Conversion.ConvertObjToBool(rdr.GetInt32("RMX_VP_ENABLE"));

                }

                this.DataChanged = false;
                blnDataLoaded = true;

                if (m_DBForSettings.ContainsKey(m_sConnectString))
                {
                    m_DBForSettings.Remove(m_sConnectString);
                }
                m_DBForSettings.Add(m_sConnectString, htProp);

            }

            return blnDataLoaded;
        }

        /// <summary>m_sEnhNoteTimeLimit</summary>
        private string m_sEnhNoteTimeLimit;
        /// <summary>m_sEnhNoteEdtRights</summary>
        private int m_sEnhNoteEdtRights;
        /// <summary>Client name.</summary>
        private string m_sClientName;
        /// <summary>OC Fac Address 1.</summary>
        private string m_sOCFacAddr1;
        /// <summary>OC Fac Address 2.</summary>
        private string m_sOCFacAddr2;
        /// <summary>OC Fac Address 3.</summary>
        private string m_sOCFacAddr3;
        /// <summary>OC Fac Address 4.</summary>
        private string m_sOCFacAddr4;
        /// <summary>OC Fac Contact.</summary>
        private string m_sOCFacContact;
        private string m_sOCFacHCFANo;
        /// <summary>OC Fac Name.</summary>
        private string m_sOCFacName;
        /// <summary>OC Fac Phone.</summary>
        private string m_sOCFacPhone;
        /// <summary>Work Monday.</summary>
        private bool m_bWorkMon;
        /// <summary>Work Tuesday.</summary>
        private bool m_bWorkTue;
        /// <summary>Work Wednesday.</summary>
        private bool m_bWorkWed;
        /// <summary>Work Thursday.</summary>
        private bool m_bWorkThu;
        /// <summary>Work Friday.</summary>
        private bool m_bWorkFri;
        /// <summary>Work Saturday.</summary>
        private bool m_bWorkSat;
        /// <summary>Work Sunday.</summary>
        private bool m_bWorkSun;
        /// <summary>Date stamp flag.</summary>
        private bool m_bDateStampFlag;
        /// <summary>Freeze text flag.</summary>
        private bool m_bFreezeTextFlag;
        /// <summary>Shift 1 name.</summary>
        private string m_sShift1Name;
        /// <summary>Shift 2 name.</summary>
        private string m_sShift2Name;
        /// <summary>Shift 3 name.</summary>
        private string m_sShift3Name;
        /// <summary>Shift 1 start.</summary>
        private string m_sShift1Start;
        /// <summary>Shift 2 start.</summary>
        private string m_sShift2Start;
        /// <summary>Shift 3 start.</summary>
        private string m_sShift3Start;
        /// <summary>Shift 1 end.</summary>
        private string m_sShift1End;
        /// <summary>Shift 2 end.</summary>
        private string m_sShift2End;
        /// <summary>Shift 3 end.</summary>
        private string m_sShift3End;
        private int m_iESSP;
        /// <summary>Client status code.</summary>
        private int m_iClientStatusCode;
        /// <summary>Install date.</summary>
        private string m_sDateInstalled;
        /// <summary>Address 1.</summary>
        private string m_sAddr1;
        /// <summary>Address 2.</summary>
        private string m_sAddr2;
        /// <summary>Address 3.</summary>

        /// <summary>City.</summary>
        private string m_sCity;
        /// <summary>State.</summary>
        private string m_sState;
        /// <summary>Zipcode.</summary>
        private string m_sZipCode;
        /// <summary>Phone number.</summary>
        private string m_sPhoneNumber;
        /// <summary>Fax number.</summary>
        private string m_sFaxNumber;
        /// <summary>Primary contact.</summary>
        private string m_sPrimaryContact;
        /// <summary>Primary title.</summary>
        private string m_sPrimaryTitle;
        /// <summary>Secondary contact.</summary>
        private string m_sSecondaryContact;
        /// <summary>Secondary title.</summary>
        private string m_sSecondaryTitle;
        /// <summary>Data entry contact.</summary>
        private string m_sDataEntryContact;
        /// <summary>Data entry title.</summary>
        private string m_sDataEntryTitle;
        /// <summary>Reporting contact.</summary>
        private string m_sReportingContact;
        /// <summary>Reporting title.</summary>
        private string m_sReportingTitle;
        /// <summary>Department manager contact.</summary>
        private string m_sDeptMgrContact;
        /// <summary>Department manager title.</summary>
        private string m_sDeptMgrTitle;
        /// <summary>Accounting contact.</summary>
        private string m_sAccountingContact;
        /// <summary>Accounting title.</summary>
        private string m_sAccountingTitle;
        /// <summary>DTG product.</summary>
        private string m_sDTGProduct;
        /// <summary>DTG version.</summary>
        private string m_sDTGVersion;
        /// <summary>Hardware.</summary>
        private string m_sHardware;
        /// <summary>Printer.</summary>
        private string m_sPrinter;
        /// <summary>Distribution media.</summary>
        private string m_sDistributionMedia;
        /// <summary>Modem phone.</summary>
        private string m_sModemPhone;
        /// <summary>DTG support phone.</summary>
        private string m_sDTGSupportPhone;
        /// <summary>Ev prefix.</summary>
        private string m_sEvPrefix;
        private bool m_bEvIncYearFlag;
        /// <summary>DB release number.</summary>
        private string m_sDBReleaseNumber;
        /// <summary>Funds account link.</summary>
        private bool m_bFundsAccountLink;
        /// <summary>Use funds sub account flag.</summary>
        private bool m_bUseFundsSubAcc;
        /// <summary>Print OSHA description flag.</summary>
        private bool m_bPrintOSHADesc;
        /// <summary>Heirarchy level.</summary>
        private string m_sHierarchyLevel;
        private int m_iPrintClaimsAdmin;
        private bool m_bEVTypeAccFlag;
        private bool m_bSMLimitDirect;
        //private bool m_bResDoNotRecalc;
        /// <summary>SMTP server.</summary>
        private string m_sSMTPServer;
        private string m_sSenderAlternateDomain;
        private string m_sSenderReplytoDomain;
        private bool m_bExclHolidays;
        /// <summary>Use default carrier flag.</summary>
        private bool m_bUseDefaultCarrier;
        private bool m_bAttachDiaryVis;
        private int m_iUseDefCarrier;
        private bool m_bUseTAndE;
        /// <summary>Rate level.</summary>
        private int m_iRateLevel;
        private int m_iTandeAcctId;
        private bool m_bFroiPreparer;
        /// <summary>Freeze date flag.</summary>
        private int m_iFreezeDateFlag;
        /// <summary>Date adjuster flag.</summary>
        private int m_iDateAdjusterFlag;
        private int m_iFroiBatHighLvl;
        private int m_iFroiBatLowLvl;
        private int m_iFroiBatCldClm;
        private bool m_bAutoNumWCEmp;
        private string m_sWCEmpPrefix;
       
        private bool m_bPersonInvolvedPayeeType;
        private bool m_bEditWCEmpNum;

        private bool m_bUseEntityApproval;

        private bool m_bShowLSSInvoice;
        private bool m_bRMXLSSEnable;
        private bool m_bAutoNumVin;
        private bool m_bAutoNumPin;
        private bool m_bAutoSelectPolicy;
        private bool m_bPrevResBackdating;
        private bool m_bPrevResModifyzero;
        private int m_iDiaryOrgLevel;
        private int m_iAllowGlobalPeek;
        private int m_iAllowTDFilter;
        private int m_iResShowOrphans;
        private int m_iNoSubDepCheck;
        private string m_sBlankFieldFlag;
        private int m_iFinHostEval;

        private int m_iStateEval;

        private string m_sWCPrinterSetup;
        private double m_dXAxis;
        private double m_dYAxis;
        private int m_iSecurityFlag;
        private int m_iDefaultTimeFlag;
        private int m_iDefaultDeptFlag;
        private int m_iFilterOthPeople;
        private int m_iFreezeEventDesc;
        private int m_iFreezeLocDesc;
        private int m_iDeleteAllClaimDiaries;

        private bool m_bUseMastBankAcct;
        private bool m_bUseResFilter;
        private bool m_bAllowMultiSplitReserve;
        private bool m_bAssignCheckStockToSubAcc;
        private int m_iFundsAcountBalanceDateCriteria;

        private string m_sP2Login;
        private string m_sP2Pass;
        private string m_sP2Url;
        private int m_iDateEventDesc;
        private int m_iOrderBankAcc;
        private int m_iSuppFldSecFlag;
        private int m_iEnhHierarchyList;
        private int m_iEvCaptionLevel;

        private int m_iOrgTimeZoneLevel;

        private int m_iUseEnhPolFlag;

        private int m_iUseBillingFlag;
        private int m_iOracleCaseIns;
        private bool m_bUseAcrosoftInterface;
        private bool m_bUseToken;
        private bool isEmailIdInToken;
        private int m_bUseIncidentCollection;
        private bool m_bUseCDTIntegration;
        private string m_sCDTIntegrationURL;
        private int m_bUseFLMaxRate;
        private bool m_bUseProgressNoteUsingOutlook;
        private string m_sNoteType;
        private int m_CanvasdocumentType;
        private int m_iEnhPrintOrder1;
        private int m_iEnhPrintOrder2;
        private int m_iEnhPrintOrder3;
        private int m_iFreezeExistingNotes;

        private int m_iShowJurisdiction;

        private int m_iUnitStat;
        private int m_iAutoPopulateDpt;
        private int m_iAutoFillDpteid;
        private bool m_bMultipleInsurer;

        private bool m_bMultipleReInsurer;
        private bool m_bPolicyDropDown;

        private bool m_bAutoCrtWrkLossRest;
        private bool m_bClmLtrFlag;
        private bool m_bAutoFROIACORDFlag;
        private bool m_bUseLegacyComments;
        private bool m_bUseMultipleAddresses;
        private bool m_bUseRuleEngine;
        private bool m_bUseOutlook;
        private bool m_bUseMedicalManagement;
        private bool m_bUseXybionDocumentInterface;
        private string m_sXybionDocumentBaseUrl;
        private string m_sXybionDocumentUserName;
        private bool m_bXybioncommonUser;
        private string m_sXybionDocumentPassword;
        private string m_sXybionDocumentQuery;
        private string m_sXybionDocumentRootFolder;
        private string m_sXybionThirdPartIdentifier;
        private bool m_bUseDocumentSearch;
        private string m_sElasticIndexName;
        private string m_sElasticSearchPWD;
        private string m_sElasticSearchAPI;
        private string m_sElasticSearchUser;
        private int m_iElasticSearchLimit;
        private string m_sElasticSearchURL;
        private int m_iElasticSearchFileSize;
        private bool m_bElasticSearchAllowOCR;
        private string m_sElasticSearchTikaOCRUrl;
        private string m_sElasticSearchTikaNonOCRUrl;
        private int m_iElasticSearchFileUpdateLimit;
        private int m_iElasticSearchFileReIndexLimit;
        private string m_bUseEvaluationExpirationDays;
        private string m_bDatacollectionTemplateModulenumber;
        private string m_bTemporaryAccessCount;
        private bool m_bUseMediaView;
        private int m_iFileSizeLimitForOutlook;
        private bool m_bHistTrackEnable;
        private bool m_bFreezeSuppText;
        private bool m_bFreezePayOrderText;
        private bool m_bHistTrackStatus;
        private bool m_bTaskMgrDiary;
        private bool m_bTaskMgrEmail;
        private bool m_bTaskMgrEmailNotification;//JIRA 34767
        private bool m_bTaskMgrJobFiles; //59378
        private bool m_bUsePaperVisionInterface;
        private bool m_bPhysicianSearchFlag;
        private bool m_bEnhNotesPolicyInClaim;
        private int m_iResultLookUp;
  private bool m_bXybionSSORedirect;
        
        private bool m_bFilterPolicyBasedOnLOB;

        private bool m_bDoOfacCheck;
        private int m_iCodeUserLimit;
        private int m_iQualityMgtFlag;
        private int m_iAutoLaunchDiary;
        private int m_iResultPayeeCheckReview;

        private bool m_bUseGCLOB;
        private bool m_bUseDILOB;
        private bool m_bUsePCLOB;
        private bool m_bUseVALOB;
        private bool m_bUseWCLOB;
        private bool m_bUseHCLOB; //troy9 Added for HMI
        private bool m_bUseLCLOB;
        private bool m_bUseElasticSearch;
        private int m_bUseTempAccess; //SSINGHAL39
        private bool m_bMulBodyInjIllMapping;
        private bool m_bAdjAutoAssign;



        private bool m_bAllowVoidOfClrdPmnts;



        private bool m_bLssChecksOnHold;

        private int iBaseCurrCode;
        private bool m_bUseScriptEditor;
        private bool m_bUseClientProgram;


        private int m_iMaxDiscTier;
        private int m_iMaxDiscounts;


        private bool m_bUsePSOReportingSYS;


        private int m_iCaseMgmtFlag;
        private int m_iUseMultiCurrency;

        private int m_iEnableVSS;
        private int m_iClaimRptType;
        private int m_iAdjAssignmentAutoDiary;
        private int m_iAdjAssignAutoDiaryCLM;
        private int m_iRestrictRequiredDiary;
        private int m_iEnableFAS;
        private string m_sFileLocationSelection;
        private string m_sSharedLocation;
        private string m_sFASServer;
        private string m_sFASUserId;
        private string m_sFASPassword;
        private string m_sFASFolder;
        private string m_sFASSharedLocation;
        private string m_sFASFilelocation;

        private bool m_iNotifyAssigner;
        private bool m_iCurrentDateDiary;

        private int m_iUseClaimantName;

        private bool m_bClaimActLog;
        private bool m_bEditClaimEvtDate;
        private bool m_bAddModifyAddress;
        private bool m_bAllowSummaryForBookedReserve;

        private bool m_bUsePolicyInterface;

        private bool m_bUploadSuppToPolicy;
        private bool m_bPolicyLimitExceeded;
        private bool m_bUseCodeMapping;

        private bool m_bUploadCheckTotal;
            private bool m_bEnableTPAAccess;
            private bool m_bShowMediaViewButton;
        private bool m_ManPayLimits;
		private bool m_PayeeOrder;
        private int m_iPolicyCvgType;
        private int m_iFinancialKeyFilter;
        private int m_iPayHistLimit;
        private int m_iAdjusterTransferGridLimit;
        private int m_iPolicySystemUpdate;
        private int m_iDefaultCountry;
        private bool m_bAllowPolicySearch;


        private bool m_bStatusActive;


        private int m_iStrataWare;
        private int m_iEnableSingleuser;
        private int m_StratawareUserID;
        private string m_StratwareServiceUrl;
        private string m_StratawareConsumerUrl;


        private bool m_bUseBillReview;
        private int m_iOrgBillLevel;
        private int m_iOrgBillLevelEntityId;
        private bool m_bAddAdjAsPI;


        private bool m_bUseDiariesDen;

        private int m_PolicyInterfaceSearchCount;
        private bool m_bMaintainanceMode;
        private bool m_bOpenPointPolicy;

        private bool m_bFNOLReserve;



        private bool m_bNoReqFieldsForPolicySearch;
        private bool m_bUseStagingPolicySystem;
        private bool m_bAllowNotesAtClaimant;
        private bool m_bAllowEditingOfEnhNotesPdfReport; 
        private string m_sEnhNotesPDFReportEditingPassword;
        private int m_iClaimantLength;

        private int m_SearchCodeDescription;
        private bool m_bPolicyAutoExpansion;
        private bool m_bUseEntityRole;

        private int m_iUseInsuredClaimDept;

        private bool m_bUseTPA;
        private bool m_bUseDCIFields;
        private bool m_bUseCLUEFields;

        private bool m_bUseNMVTISReqFields;


        private bool m_bIR;

        private bool m_bAllowAutoLogin;
        private bool m_bPowerViewReadOnly;
        private bool m_bPayeeAddressSelect;
        private bool m_bAutoReadyToPrint;
        private bool m_bUseSilverlight;
        private int m_iUseClaimDelTool;
        private bool m_bUseDigital360;
        private string m_sDigital360Url;
        private string digital360Token;
        private bool m_bUseScope;
        private string m_sScopeUrl;
        private int m_iEnableCustomHierarchy;

        private bool m_bRMXAMLEnable;
        private bool m_bRMXVPEnable;
        private int m_iClaimLinkLevel;
        private bool m_XybionMBREnable;
        private string m_XybionMBRURL;
        private string m_XybionMBRUserName;
        private string m_XybionMBRPassword;
        private string m_XybionMBRDownloadStatus;
        private string m_XybionMBRUploadStatus;
        private string m_XybionTPIName;
        private int m_XybionMBRBankAcc;
        private string m_ODGRTWAPIURL;

        private bool m_ODGRTWEnable;
        private string m_ODGRTWAuthToken;
        private bool m_ODGRiskScoreEnable;
        private string m_ODGMTAPIURL;
        private string m_ODGMTUserName;
        private string m_ODGMTPassword;
        private string m_ODGRCAPIURL;
        private bool m_ODGRCEnable;
        private string m_ODGRCAuthToken;
        private int m_iFasSystem;
        private string m_sTokenAPIHit;
        private string m_ODGInterfaceName;

        private int m_UseEntityCleanupTool;
        private bool m_bChangePayeeName = false;

        private bool m_UsePremonition;
        private string m_PremonitionAppURL;
        private string premonitionTPInd;
        private int m_iEnhancedNotesThresholdExceeded = 0;
        private bool useCountyOfOriginForPrem;
		private int m_DocAttachNotficationDefaultUser;
        private int m_DocAttachNotficationOption;
        private int m_NotifyAdjusterOption;
        private string m_DocAttachEmailBodyFormat;
        private string m_DocAttachEmailSubjectFormat;

        private string importToolFileLocSelection;
        private string importToolSharedLocation;
        private string importToolServer;
        private string importToolUserId;
        private string importToolPassword;
        private string importToolFolder;
        private string importToolStagingConnectionStr;
        private string importToolStagingDatabase;
        private bool enableImportTool;
        private bool useCopart;
		private bool prioritizeAdj;
        private bool useEventPIAtClaim;

        /// <summary>
        ///Gets whether or not BRS has been activated/installed. Make this one to be static function
        ///because it does not need access to the database.
        /// </summary>
        /// <remarks>Removed dependency on the following Registry Key
        ///  (Registry.ClassesRoot.OpenSubKey("BRSWorld3.BRS")!=null);
        /// </remarks>
        public bool IsBRSInstalled()
        {

            bool blnSuccess = false;

            return (Conversion.CastToType<Int32>(this.RetrieveSystemSettings("USE_BRS"), out blnSuccess)) == 0 ? false : true;

        }
        private string GetPropertyString(string prop)
        {
            Hashtable ht = (Hashtable)m_DBForSettings[m_sConnectString];
            if (!ht.ContainsKey(prop))
            {
                LoadSettings();
            }

            if (ht[prop] != null)
            {
                return ht[prop].ToString();
            }
            else
            {
                return string.Empty;
            }
        }
        private bool GetPropertyBool(string prop)
        {
            bool bSuccess = false;
            bool bValue = false;
            Hashtable ht = (Hashtable)m_DBForSettings[m_sConnectString];
            if (!ht.ContainsKey(prop))
            {
                LoadSettings();
            }

            if (ht[prop] != null)
            {
                bValue = Conversion.CastToType<bool>(ht[prop].ToString(), out bSuccess);
            }
            if (bSuccess)
                return bValue;
            else
                return false;
        }
        private int GetPropertyInt(string prop)
        {
            bool bSuccess = false;
            int iValue = 0;
            Hashtable ht = (Hashtable)m_DBForSettings[m_sConnectString];
            if (!ht.ContainsKey(prop))
            {
                LoadSettings();
            }

            if (ht[prop] != null)
            {
                iValue = Conversion.CastToType<int>(ht[prop].ToString(), out bSuccess);
            }
            if (bSuccess)
                return iValue;
            else
                return 0;
        }
        private double GetPropertyDouble(string prop)
        {
            bool bSuccess = false;
            double dblValue = 0;
            Hashtable ht = (Hashtable)m_DBForSettings[m_sConnectString];
            if (!ht.ContainsKey(prop))
            {
                LoadSettings();
            }

            if (ht[prop] != null)
            {
                dblValue = Conversion.CastToType<double>(ht[prop].ToString(), out bSuccess);
            }
            if (bSuccess)
                return dblValue;
            else
                return 0.0;
        }
        private Hashtable GetPropertyHT()
        {
            Hashtable ht = (Hashtable)m_DBForSettings[m_sConnectString];
            if (ht == null)
            {
                ht = new Hashtable();
            }
            return ht;
        }
        /// <summary>Stores whether the data has been modified or not.</summary>
        private bool m_bDataChanged;
        /// <summary>ID of the row of data.</summary>
        private int m_iRowId;

        /// <summary>
        ///Property to access m_sEnhNoteTimeLimit.
        /// </summary>
        public string EnhNoteTimeLimit
        {
            get { return GetPropertyString("EnhNoteTimeLimit"); }
            set
            {
                if (m_sEnhNoteTimeLimit != value)
                {
                    m_bDataChanged = true;
                    Hashtable htProp = GetPropertyHT();
                    htProp["EnhNoteTimeLimit"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sEnhNoteEdtRights.
        /// </summary>
        public int EnhNoteEdtRight
        {
            get { return GetPropertyInt("EnhNoteEdtRight"); }
            set
            {
                if (m_sEnhNoteEdtRights != value)
                {
                    m_bDataChanged = true;
                    Hashtable htProp = GetPropertyHT();
                    htProp["EnhNoteEdtRight"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sClientName.
        /// </summary>
        public string ClientName
        {
            get { return GetPropertyString("ClientName"); }
            set
            {
                if (m_sClientName != value)
                {
                    m_bDataChanged = true;


                    Hashtable htProp = GetPropertyHT();
                    htProp["ClientName"] = value;

                }
            }
        }

        /// <summary>
        ///Property to access m_sOCFacAddr1.
        /// </summary>
        public string OCFacAddr1
        {
            get { return GetPropertyString("OCFacAddr1"); }
            set
            {
                if (m_sOCFacAddr1 != value)
                {
                    m_bDataChanged = true;

                    Hashtable htProp = GetPropertyHT();
                    htProp["OCFacAddr1"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sOCFacAddr2.
        /// </summary>
        public string OCFacAddr2
        {
            get { return GetPropertyString("OCFacAddr2"); }
            set
            {
                if (m_sOCFacAddr2 != value)
                {
                    m_bDataChanged = true;


                    Hashtable htProp = GetPropertyHT();
                    htProp["OCFacAddr2"] = value;

                }
            }
        }

        /// <summary>
        ///Property to access OCFacAddr3.
        /// </summary>
        public string OCFacAddr3
        {
            get { return GetPropertyString("OCFacAddr3"); }
            set
            {
                if (m_sOCFacAddr3 != value)
                {
                    m_bDataChanged = true;


                    Hashtable htProp = GetPropertyHT();
                    htProp["OCFacAddr3"] = value;

                }
            }
        }

        /// <summary>
        ///Property to access m_sOCFacAddr4.
        /// </summary>
        public string OCFacAddr4
        {
            get { return GetPropertyString("OCFacAddr4"); }
            set
            {
                if (m_sOCFacAddr4 != value)
                {
                    m_bDataChanged = true;


                    Hashtable htProp = GetPropertyHT();
                    htProp["OCFacAddr4"] = value;

                }
            }
        }

        /// <summary>
        ///Property to access m_sOCFacContact.
        /// </summary>
        public string OCFacContact
        {
            get { return GetPropertyString("OCFacContact"); }
            set
            {
                if (m_sOCFacContact != value)
                {
                    m_bDataChanged = true;


                    Hashtable htProp = GetPropertyHT();
                    htProp["OCFacContact"] = value;

                }
            }
        }

        /// <summary>
        ///Property to access m_sOCFacHCFANo.
        /// </summary>
        public string OCFacHCFANo
        {
            get { return GetPropertyString("OCFacHCFANo"); }
            set
            {
                if (m_sOCFacHCFANo != value)
                {
                    m_bDataChanged = true;


                    Hashtable htProp = GetPropertyHT();
                    htProp["OCFacHCFANo"] = value;

                }
            }
        }

        /// <summary>
        ///Property to access m_sOCFacName.
        /// </summary>
        public string OCFacName
        {
            get { return GetPropertyString("OCFacName"); }
            set
            {
                if (m_sOCFacName != value)
                {
                    m_bDataChanged = true;


                    Hashtable htProp = GetPropertyHT();
                    htProp["OCFacName"] = value;

                }
            }
        }

        /// <summary>
        ///Property to access m_sOCFacPhone.
        /// </summary>
        public string OCFacPhone
        {
            get { return GetPropertyString("OCFacPhone"); }
            set
            {
                if (m_sOCFacPhone != value)
                {
                    m_bDataChanged = true;


                    Hashtable htProp = GetPropertyHT();
                    htProp["OCFacPhone"] = value;

                }
            }
        }

        public int RowId
        {
            get { return int.Parse(GetPropertyString("m_iRowId")); }
        }
       
        /// <summary>
        ///Property to access m_bWorkMon.
        /// </summary>
        public bool WorkMon
        {
            get { return GetPropertyBool("WorkMon"); }
            set
            {
                if (m_bWorkMon != value)
                {
                    m_bDataChanged = true;
                    m_bWorkMon = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["WorkMon"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_bWorkTue.
        /// </summary>
        public bool WorkTue
        {
            get { return GetPropertyBool("WorkTue"); }
            set
            {
                if (m_bWorkTue != value)
                {
                    m_bDataChanged = true;
                    m_bWorkTue = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["WorkTue"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bWorkWed.
        /// </summary>
        public bool WorkWed
        {
            get { return GetPropertyBool("WorkWed"); }
            set
            {
                if (m_bWorkWed != value)
                {
                    m_bDataChanged = true;
                    m_bWorkWed = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["WorkWed"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bWorkThu.
        /// </summary>
        public bool WorkThu
        {
            get { return GetPropertyBool("WorkThu"); }
            set
            {
                if (m_bWorkThu != value)
                {
                    m_bDataChanged = true;
                    m_bWorkThu = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["WorkThu"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bWorkFri.
        /// </summary>
        public bool WorkFri
        {
            get { return GetPropertyBool("WorkFri"); }
            set
            {
                if (m_bWorkFri != value)
                {
                    m_bDataChanged = true;
                    m_bWorkFri = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["WorkFri"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bWorkSat.
        /// </summary>
        public bool WorkSat
        {
            get { return GetPropertyBool("WorkSat"); }
            set
            {
                if (m_bWorkSat != value)
                {
                    m_bDataChanged = true;
                    m_bWorkSat = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["WorkSat"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bWorkSun.
        /// </summary>
        public bool WorkSun
        {
            get { return GetPropertyBool("WorkSun"); }
            set
            {
                if (m_bWorkSun != value)
                {
                    m_bDataChanged = true;
                    m_bWorkSun = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["WorkSun"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bDateStampFlag.
        /// </summary>
        public bool DateStampFlag
        {
            get { return GetPropertyBool("DateStampFlag"); }
            set
            {
                if (m_bDateStampFlag != value)
                {
                    m_bDataChanged = true;
                    m_bDateStampFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DateStampFlag"] = value;
                }
            }

        }
        /// <summary>
        ///Property to access m_bFreezeTextFlag.
        /// </summary>
        public bool FreezeTextFlag
        {
            get { return GetPropertyBool("FreezeTextFlag"); }
            set
            {
                if (m_bFreezeTextFlag != value)
                {
                    m_bDataChanged = true;
                    m_bFreezeTextFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FreezeTextFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sShift1Name.
        /// </summary>
        public string Shift1Name
        {
            get { return GetPropertyString("Shift1Name"); }
            set
            {
                if (m_sShift1Name != value)
                {
                    m_bDataChanged = true;
                    m_sShift1Name = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Shift1Name"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sShift2Name.
        /// </summary>
        public string Shift2Name
        {
            get { return GetPropertyString("Shift2Name"); }
            set
            {
                if (m_sShift2Name != value)
                {
                    m_bDataChanged = true;
                    m_sShift2Name = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Shift2Name"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sShift3Name.
        /// </summary>
        public string Shift3Name
        {
            get { return GetPropertyString("Shift3Name"); }
            set
            {
                if (m_sShift3Name != value)
                {
                    m_bDataChanged = true;
                    m_sShift3Name = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Shift3Name"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sShift1Start.
        /// </summary>
        public string Shift1Start
        {
            get { return GetPropertyString("Shift1Start"); }
            set
            {
                if (m_sShift1Start != value)
                {
                    m_bDataChanged = true;
                    m_sShift1Start = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Shift1Start"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sShift2Start.
        /// </summary>
        public string Shift2Start
        {
            get { return GetPropertyString("Shift2Start"); }
            set
            {
                if (m_sShift2Start != value)
                {
                    m_bDataChanged = true;
                    m_sShift2Start = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Shift2Start"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sShift3Start.
        /// </summary>
        public string Shift3Start
        {
            get { return GetPropertyString("Shift3Start"); }
            set
            {
                if (m_sShift3Start != value)
                {
                    m_bDataChanged = true;
                    m_sShift3Start = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Shift3Start"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sShift1End.
        /// </summary>
        public string Shift1End
        {
            get { return GetPropertyString("Shift1End"); }
            set
            {
                if (m_sShift1End != value)
                {
                    m_bDataChanged = true;
                    m_sShift1End = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Shift1End"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sShift2End.
        /// </summary>
        public string Shift2End
        {
            get { return GetPropertyString("Shift2End"); }
            set
            {
                if (m_sShift2End != value)
                {
                    m_bDataChanged = true;
                    m_sShift2End = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Shift2End"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sShift3End.
        /// </summary>
        public string Shift3End
        {
            get { return GetPropertyString("Shift3End"); }
            set
            {
                if (m_sShift3End != value)
                {
                    m_bDataChanged = true;
                    m_sShift3End = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Shift3End"] = value;
                }
            }
        }
        /// <summary>
        ///Property to access m_iESSP.
        /// </summary>
        public int ESSP
        {
            get { return GetPropertyInt("ESSP"); }
            set
            {
                if (m_iESSP != value)
                {
                    m_bDataChanged = true;
                    m_iESSP = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["ESSP"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iClientStatusCode.
        /// </summary>
        public int ClientStatusCode
        {
            get { return GetPropertyInt("ClientStatusCode"); }
            set
            {
                if (m_iClientStatusCode != value)
                {
                    m_bDataChanged = true;
                    m_iClientStatusCode = value;


                    Hashtable htProp = GetPropertyHT();
                    htProp["ClientStatusCode"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sDateInstalled.
        /// </summary>
        public string DateInstalled
        {
            get { return GetPropertyString("DateInstalled"); }
            set
            {
                if (m_sDateInstalled != value)
                {
                    m_bDataChanged = true;
                    m_sDateInstalled = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DateInstalled"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sAddr1.
        /// </summary>
        public string Addr1
        {
            get { return GetPropertyString("Addr1"); }
            set
            {
                if (m_sAddr1 != value)
                {
                    m_bDataChanged = true;
                    m_sAddr1 = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Addr1"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sAddr2.
        /// </summary>
        public string Addr2
        {
            get { return GetPropertyString("Addr2"); }
            set
            {
                if (m_sAddr2 != value)
                {
                    m_bDataChanged = true;
                    m_sAddr2 = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Addr2"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sCity.
        /// </summary>
        public string City
        {
            get { return GetPropertyString("City"); }
            set
            {
                if (m_sCity != value)
                {
                    m_bDataChanged = true;
                    m_sCity = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["City"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sState.
        /// </summary>
        public string State
        {
            get { return GetPropertyString("State"); }
            set
            {
                if (m_sState != value)
                {
                    m_bDataChanged = true;
                    m_sState = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["State"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sZipCode.
        /// </summary>
        public string ZipCode
        {
            get { return GetPropertyString("ZipCode"); }
            set
            {
                if (m_sZipCode != value)
                {
                    m_bDataChanged = true;
                    m_sZipCode = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["ZipCode"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sPhoneNumber.
        /// </summary>
        public string PhoneNumber
        {
            get { return GetPropertyString("PhoneNumber"); }
            set
            {
                if (m_sPhoneNumber != value)
                {
                    m_bDataChanged = true;
                    m_sPhoneNumber = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["PhoneNumber"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sFaxNumber.
        /// </summary>
        public string FaxNumber
        {
            get { return GetPropertyString("FaxNumber"); }
            set
            {
                if (m_sFaxNumber != value)
                {
                    m_bDataChanged = true;
                    m_sFaxNumber = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FaxNumber"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sPrimaryContact.
        /// </summary>
        public string PrimaryContact
        {
            get { return GetPropertyString("PrimaryContact"); }
            set
            {
                if (m_sPrimaryContact != value)
                {
                    m_bDataChanged = true;
                    m_sPrimaryContact = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["PrimaryContact"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sPrimaryTitle.
        /// </summary>
        public string PrimaryTitle
        {
            get { return GetPropertyString("PrimaryTitle"); }
            set
            {
                if (m_sPrimaryTitle != value)
                {
                    m_bDataChanged = true;
                    m_sPrimaryTitle = value;


                    Hashtable htProp = GetPropertyHT();
                    htProp["PrimaryTitle"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sSecondaryContact.
        /// </summary>
        public string SecondaryContact
        {
            get { return GetPropertyString("SecondaryContact"); }
            set
            {
                if (m_sSecondaryContact != value)
                {
                    m_bDataChanged = true;
                    m_sSecondaryContact = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["SecondaryContact"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sSecondaryTitle.
        /// </summary>
        public string SecondaryTitle
        {
            get { return GetPropertyString("SecondaryTitle"); }
            set
            {
                if (m_sSecondaryTitle != value)
                {
                    m_bDataChanged = true;
                    m_sSecondaryTitle = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["SecondaryTitle"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sDataEntryContact.
        /// </summary>
        public string DataEntryContact
        {
            get { return GetPropertyString("DataEntryContact"); }
            set
            {
                if (m_sDataEntryContact != value)
                {
                    m_bDataChanged = true;
                    m_sDataEntryContact = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DataEntryContact"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sDataEntryTitle.
        /// </summary>
        public string DataEntryTitle
        {
            get { return GetPropertyString("DataEntryTitle"); }
            set
            {
                if (m_sDataEntryTitle != value)
                {
                    m_bDataChanged = true;
                    m_sDataEntryTitle = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DataEntryTitle"] = value;
                }
            }
        }
        /// <summary>
        ///Property to access m_sReportingContact.
        /// </summary>
        public string ReportingContact
        {
            get { return GetPropertyString("ReportingContact"); }
            set
            {
                if (m_sReportingContact != value)
                {
                    m_bDataChanged = true;
                    m_sReportingContact = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["ReportingContact"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sReportingTitle.
        /// </summary>
        public string ReportingTitle
        {
            get { return GetPropertyString("ReportingTitle"); }
            set
            {
                if (m_sReportingTitle != value)
                {
                    m_bDataChanged = true;
                    m_sReportingTitle = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["ReportingTitle"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sDeptMgrContact.
        /// </summary>
        public string DeptMgrContact
        {
            get { return GetPropertyString("DeptMgrContact"); }
            set
            {
                if (m_sDeptMgrContact != value)
                {
                    m_bDataChanged = true;
                    m_sDeptMgrContact = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DeptMgrContact"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sDeptMgrTitle.
        /// </summary>
        public string DeptMgrTitle
        {
            get { return GetPropertyString("DeptMgrTitle"); }
            set
            {
                if (m_sDeptMgrTitle != value)
                {
                    m_bDataChanged = true;
                    m_sDeptMgrTitle = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DeptMgrTitle"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sAccountingContact.
        /// </summary>
        public string AccountingContact
        {
            get { return GetPropertyString("AccountingContact"); }
            set
            {
                if (m_sAccountingContact != value)
                {
                    m_bDataChanged = true;
                    m_sAccountingContact = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AccountingContact"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sAccountingTitle.
        /// </summary>
        public string AccountingTitle
        {
            get { return GetPropertyString("AccountingTitle"); }
            set
            {
                if (m_sAccountingTitle != value)
                {
                    m_bDataChanged = true;
                    m_sAccountingTitle = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AccountingTitle"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sDTGProduct.
        /// </summary>
        public string DTGProduct
        {
            get { return GetPropertyString("DTGProduct"); }
            set
            {
                if (m_sDTGProduct != value)
                {
                    m_bDataChanged = true;
                    m_sDTGProduct = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DTGProduct"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sDTGVersion.
        /// </summary>
        public string DTGVersion
        {
            get { return GetPropertyString("DTGVersion"); }
            set
            {
                if (m_sDTGVersion != value)
                {
                    m_bDataChanged = true;
                    m_sDTGVersion = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DTGVersion"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sHardware.
        /// </summary>
        public string Hardware
        {
            get { return GetPropertyString("Hardware"); }
            set
            {
                if (m_sHardware != value)
                {
                    m_bDataChanged = true;
                    m_sHardware = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Hardware"] = value;
                }
            }
        }
        /// <summary>
        ///Property to access m_sPrinter.
        /// </summary>
        public string Printer
        {
            get { return GetPropertyString("Printer"); }
            set
            {
                if (m_sPrinter != value)
                {
                    m_bDataChanged = true;
                    m_sPrinter = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["Printer"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sDistributionMedia.
        /// </summary>
        public string DistributionMedia
        {
            get { return GetPropertyString("DistributionMedia"); }
            set
            {
                if (m_sDistributionMedia != value)
                {
                    m_bDataChanged = true;
                    m_sDistributionMedia = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DistributionMedia"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sModemPhone.
        /// </summary>
        public string ModemPhone
        {
            get { return GetPropertyString("ModemPhone"); }
            set
            {
                if (m_sModemPhone != value)
                {
                    m_bDataChanged = true;
                    m_sModemPhone = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["ModemPhone"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sDTGSupportPhone.
        /// </summary>
        public string DTGSupportPhone
        {
            get { return GetPropertyString("DTGSupportPhone"); }
            set
            {
                if (m_sDTGSupportPhone != value)
                {
                    m_bDataChanged = true;
                    m_sDTGSupportPhone = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DTGSupportPhone"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sEvPrefix.
        /// </summary>
        public string EvPrefix
        {
            get { return GetPropertyString("EvPrefix"); }
            set
            {
                if (m_sEvPrefix != value)
                {
                    m_bDataChanged = true;
                    m_sEvPrefix = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["EvPrefix"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_bEvIncYearFlag.
        /// </summary>
        public bool EvIncYearFlag
        {
            get { return GetPropertyBool("EvIncYearFlag"); }
            set
            {
                if (m_bEvIncYearFlag != value)
                {
                    m_bDataChanged = true;
                    m_bEvIncYearFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["EvIncYearFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sDBReleaseNumber.
        /// </summary>
        public string DBReleaseNumber
        {
            get { return GetPropertyString("DBReleaseNumber"); }
            set
            {
                if (m_sDBReleaseNumber != value)
                {
                    m_bDataChanged = true;
                    m_sDBReleaseNumber = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DBReleaseNumber"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_bFundsAccountLink.
        /// </summary>
        public bool FundsAccountLink
        {
            get { return GetPropertyBool("FundsAccountLink"); }
            set
            {
                if (m_bFundsAccountLink != value)
                {
                    m_bDataChanged = true;
                    m_bFundsAccountLink = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FundsAccountLink"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bUseFundsSubAcc.
        /// </summary>
        public bool UseFundsSubAcc
        {
            get { return GetPropertyBool("UseFundsSubAcc"); }
            set
            {
                if (m_bUseFundsSubAcc != value)
                {
                    m_bDataChanged = true;
                    m_bUseFundsSubAcc = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseFundsSubAcc"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bPrintOSHADesc.
        /// </summary>
        public bool PrintOSHADesc
        {
            get { return GetPropertyBool("PrintOSHADesc"); }
            set
            {
                if (m_bPrintOSHADesc != value)
                {
                    m_bDataChanged = true;
                    m_bPrintOSHADesc = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["PrintOSHADesc"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sHierarchyLevel.
        /// </summary>
        public string HierarchyLevel
        {
            get { return GetPropertyString("HierarchyLevel"); }
            set
            {
                if (m_sHierarchyLevel != value)
                {
                    m_bDataChanged = true;
                    m_sHierarchyLevel = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["HierarchyLevel"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_iPrintClaimsAdmin.
        /// </summary>
        public int PrintClaimsAdmin
        {
            get { return GetPropertyInt("PrintClaimsAdmin"); }
            set
            {
                if (m_iPrintClaimsAdmin != value)
                {
                    m_bDataChanged = true;
                    m_iPrintClaimsAdmin = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["PrintClaimsAdmin"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bEVTypeAccFlag.
        /// </summary>
        public bool EVTypeAccFlag
        {
            get { return GetPropertyBool("EVTypeAccFlag"); }
            set
            {
                if (m_bEVTypeAccFlag != value)
                {
                    m_bDataChanged = true;
                    m_bEVTypeAccFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["EVTypeAccFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bSMLimitDirect.
        /// </summary>
        public bool SMLimitDirect
        {
            get { return GetPropertyBool("SMLimitDirect"); }
            set
            {
                if (m_bSMLimitDirect != value)
                {
                    m_bDataChanged = true;
                    m_bSMLimitDirect = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["SMLimitDirect"] = value;
                }
            }

        }


        /// <summary>
        ///Property to access m_sSMPTServer.
        /// </summary>
        public string SMTPServer
        {
            get { return GetPropertyString("SMTPServer"); }
            set
            {
                if (m_sSMTPServer != value)
                {
                    m_bDataChanged = true;
                    m_sSMTPServer = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["SMTPServer"] = value;
                }
            }
        }


        /// <summary>
        ///Property to access m_sSMPTServer.
        /// </summary>
        public string SenderAlternateDomain
        {
            get { return GetPropertyString("SenderAlternateDomain"); }
            set
            {
                if (m_sSenderAlternateDomain != value)
                {
                    m_bDataChanged = true;
                    m_sSenderAlternateDomain = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["SenderAlternateDomain"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sSMPTServer.
        /// </summary>
        public string SenderReplytoDomain
        {
            get { return GetPropertyString("SenderReplytoDomain"); }
            set
            {
                if (m_sSenderReplytoDomain != value)
                {
                    m_bDataChanged = true;
                    m_sSenderReplytoDomain = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["SenderReplytoDomain"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_bExclHolidays.
        /// </summary>
        public bool ExclHolidays
        {
            get { return GetPropertyBool("ExclHolidays"); }
            set
            {
                if (m_bExclHolidays != value)
                {
                    m_bDataChanged = true;
                    m_bExclHolidays = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["ExclHolidays"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bUseDefaultCarrier.
        /// </summary>
        public bool UseDefaultCarrier
        {
            get { return GetPropertyBool("UseDefaultCarrier"); }
            set
            {
                if (m_bUseDefaultCarrier != value)
                {
                    m_bDataChanged = true;
                    m_bUseDefaultCarrier = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseDefaultCarrier"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bAttachDiaryVis.
        /// </summary>
        public bool AttachDiaryVis
        {
            get { return GetPropertyBool("AttachDiaryVis"); }
            set
            {
                if (m_bAttachDiaryVis != value)
                {
                    m_bDataChanged = true;
                    m_bAttachDiaryVis = value;


                    Hashtable htProp = GetPropertyHT();
                    htProp["AttachDiaryVis"] = value;
                }
            }

        }


        /// <summary>
        ///Property to access m_iUseDefCarrier.
        /// </summary>
        public int UseDefCarrier
        {
            get { return GetPropertyInt("UseDefCarrier"); }
            set
            {
                if (m_iUseDefCarrier != value)
                {
                    m_bDataChanged = true;
                    m_iUseDefCarrier = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseDefCarrier"] = value;
                }
            }

        }
        /// <summary>
        ///Property to access m_bUseAcrosoftInterface
        /// </summary>
        public bool UseAcrosoftInterface
        {
            get { return GetPropertyBool("UseAcrosoftInterface"); }
            set
            {
                if (m_bUseAcrosoftInterface != value)
                {
                    m_bDataChanged = true;
                    m_bUseAcrosoftInterface = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseAcrosoftInterface"] = value;
                }
            }
        }


        /// <summary>
        ///Property to access m_bUseFLMaxRate
        /// </summary>
        public int UseFLMaxRate
        {
            get { return GetPropertyInt("UseFLMaxRate"); }
            set
            {
                if (m_bUseFLMaxRate != value)
                {
                    m_bDataChanged = true;
                    m_bUseFLMaxRate = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseFLMaxRate"] = value;
                }
            }

        }


        public int EnhPrintOrder1
        {
            get { return GetPropertyInt("EnhPrintOrder1"); }
            set
            {
                if (m_iEnhPrintOrder1 != value)
                {
                    m_bDataChanged = true;
                    m_iEnhPrintOrder1 = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["EnhPrintOrder1"] = value;
                }
            }

        }
        public int EnhPrintOrder2
        {
            get { return GetPropertyInt("EnhPrintOrder2"); }
            set
            {
                if (m_iEnhPrintOrder2 != value)
                {
                    m_bDataChanged = true;
                    m_iEnhPrintOrder2 = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["EnhPrintOrder2"] = value;
                }
            }

        }

        public int EnhPrintOrder3
        {
            get { return GetPropertyInt("EnhPrintOrder3"); }
            set
            {
                if (m_iEnhPrintOrder3 != value)
                {
                    m_bDataChanged = true;
                    m_iEnhPrintOrder3 = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["EnhPrintOrder3"] = value;
                }
            }

        }


        public int ShowJurisdiction
        {
            get { return GetPropertyInt("ShowJurisdiction"); }
            set
            {
                if (m_iShowJurisdiction != value)
                {
                    m_bDataChanged = true;
                    m_iShowJurisdiction = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["ShowJurisdiction"] = value;
                }
            }

        }



        /// <summary>
        /// Property to access m_iFreezeExistingNotes
        /// </summary>
        public int FreezeExistingNotes
        {
            get { return GetPropertyInt("FreezeExistingNotes"); }
            set
            {
                if (m_iFreezeExistingNotes != value)
                {
                    m_bDataChanged = true;
                    m_iFreezeExistingNotes = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FreezeExistingNotes"] = value;
                }
            }
        }



        public int AutoLaunchDiary
        {
            get { return GetPropertyInt("AutoLaunchDiary"); }
            set
            {
                if (m_iAutoLaunchDiary != value)
                {
                    m_bDataChanged = true;
                    m_iAutoLaunchDiary = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AutoLaunchDiary"] = value;
                }
            }

        }


        /// <summary>
        ///Property to access m_bUseTAndE.
        /// </summary>
        public bool UseTAndE
        {
            get { return GetPropertyBool("UseTAndE"); }
            set
            {
                if (m_bUseTAndE != value)
                {
                    m_bDataChanged = true;
                    m_bUseTAndE = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseTAndE"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iRateLevel.
        /// </summary>
        public int RateLevel
        {
            get { return GetPropertyInt("RateLevel"); }
            set
            {
                if (m_iRateLevel != value)
                {
                    m_bDataChanged = true;
                    m_iRateLevel = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["RateLevel"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iTandeAcctId.
        /// </summary>
        public int TandeAcctId
        {
            get { return GetPropertyInt("TandeAcctId"); }
            set
            {
                if (m_iTandeAcctId != value)
                {
                    m_bDataChanged = true;
                    m_iTandeAcctId = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["TandeAcctId"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bFroiPreparer.
        /// </summary>
        public bool FroiPreparer
        {
            get { return GetPropertyBool("FroiPreparer"); }
            set
            {
                if (m_bFroiPreparer != value)
                {
                    m_bDataChanged = true;
                    m_bFroiPreparer = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FroiPreparer"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iFreezeDateFlag.
        /// </summary>
        public int FreezeDateFlag
        {
            get { return GetPropertyInt("FreezeDateFlag"); }
            set
            {
                if (m_iFreezeDateFlag != value)
                {
                    m_bDataChanged = true;
                    m_iFreezeDateFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FreezeDateFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iDateAdjusterFlag.
        /// </summary>
        public int DateAdjusterFlag
        {
            get { return GetPropertyInt("DateAdjusterFlag"); }
            set
            {
                if (m_iDateAdjusterFlag != value)
                {
                    m_bDataChanged = true;
                    m_iDateAdjusterFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DateAdjusterFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iFroiBatHighLvl.
        /// </summary>
        public int FroiBatHighLvl
        {
            get { return GetPropertyInt("FroiBatHighLvl"); }
            set
            {
                if (m_iFroiBatHighLvl != value)
                {
                    m_bDataChanged = true;
                    m_iFroiBatHighLvl = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FroiBatHighLvl"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iFroiBatLowLvl.
        /// </summary>
        public int FroiBatLowLvl
        {
            get { return GetPropertyInt("FroiBatLowLvl"); }
            set
            {
                if (m_iFroiBatLowLvl != value)
                {
                    m_bDataChanged = true;
                    m_iFroiBatLowLvl = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FroiBatLowLvl"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iFroiBatCldClm.
        /// </summary>
        public int FroiBatCldClm
        {
            get { return GetPropertyInt("FroiBatCldClm"); }
            set
            {
                if (m_iFroiBatCldClm != value)
                {
                    m_bDataChanged = true;
                    m_iFroiBatCldClm = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FroiBatCldClm"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bAutoNumWCEmp.
        /// </summary>
        public bool AutoNumWCEmp
        {
            get { return GetPropertyBool("AutoNumWCEmp"); }
            set
            {
                if (m_bAutoNumWCEmp != value)
                {
                    m_bDataChanged = true;
                    m_bAutoNumWCEmp = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AutoNumWCEmp"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sWCEmpPrefix.
        /// </summary>
        public string WCEmpPrefix
        {
            get { return GetPropertyString("WCEmpPrefix"); }
            set
            {
                if (m_sWCEmpPrefix != value)
                {
                    m_bDataChanged = true;
                    m_sWCEmpPrefix = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["WCEmpPrefix"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_bEditWCEmpNum.
        /// </summary>
        public bool EditWCEmpNum
        {
            get { return GetPropertyBool("EditWCEmpNum"); }
            set
            {
                if (m_bEditWCEmpNum != value)
                {
                    m_bDataChanged = true;
                    m_bEditWCEmpNum = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["EditWCEmpNum"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bAutoNumVin.
        /// </summary>
        public bool AutoNumVin
        {
            get { return GetPropertyBool("AutoNumVin"); }
            set
            {
                if (m_bAutoNumVin != value)
                {
                    m_bDataChanged = true;
                    m_bAutoNumVin = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AutoNumVin"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bAutoSelectPolicy.
        /// </summary>
        public bool AutoSelectPolicy
        {
            get { return GetPropertyBool("AutoSelectPolicy"); }
            set
            {
                if (m_bAutoSelectPolicy != value)
                {
                    m_bDataChanged = true;
                    m_bAutoSelectPolicy = value;


                    Hashtable htProp = GetPropertyHT();
                    htProp["AutoSelectPolicy"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bPrevResBackdating.
        /// </summary>
        public bool PrevResBackdating
        {
            get { return GetPropertyBool("PrevResBackdating"); }
            set
            {
                if (m_bPrevResBackdating != value)
                {
                    m_bDataChanged = true;
                    m_bPrevResBackdating = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AutoSelectPolicy"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bPrevResModifyzero.
        /// </summary>
        public bool PrevResModifyzero
        {
            get { return GetPropertyBool("PrevResModifyzero"); }
            set
            {
                if (m_bPrevResModifyzero != value)
                {
                    m_bDataChanged = true;
                    m_bPrevResModifyzero = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["PrevResModifyzero"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iDiaryOrgLevel.
        /// </summary>
        public int DiaryOrgLevel
        {
            get { return GetPropertyInt("DiaryOrgLevel"); }
            set
            {
                if (m_iDiaryOrgLevel != value)
                {
                    m_bDataChanged = true;
                    m_iDiaryOrgLevel = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DiaryOrgLevel"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iAllowGlobalPeek.
        /// </summary>
        public int AllowGlobalPeek
        {
            get { return GetPropertyInt("AllowGlobalPeek"); }
            set
            {
                if (m_iAllowGlobalPeek != value)
                {
                    m_bDataChanged = true;
                    m_iAllowGlobalPeek = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AllowGlobalPeek"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iAllowTDFilter.
        /// </summary>
        public int AllowTDFilter
        {
            get { return GetPropertyInt("AllowTDFilter"); }
            set
            {
                if (m_iAllowTDFilter != value)
                {
                    m_bDataChanged = true;
                    m_iAllowTDFilter = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AllowTDFilter"] = value;
                }
            }

        }
        /// <summary>
        ///Property to access m_iResShowOrphans.
        /// </summary>
        public int ResShowOrphans
        {
            get { return GetPropertyInt("ResShowOrphans"); }
            set
            {
                if (m_iResShowOrphans != value)
                {
                    m_bDataChanged = true;
                    m_iResShowOrphans = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["ResShowOrphans"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iNoSubDepCheck.
        /// </summary>
        public int NoSubDepCheck
        {
            get { return GetPropertyInt("NoSubDepCheck"); }
            set
            {
                if (m_iNoSubDepCheck != value)
                {
                    m_bDataChanged = true;
                    m_iNoSubDepCheck = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["NoSubDepCheck"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sBlankFieldFlag.
        /// </summary>
        public string BlankFieldFlag
        {
            get { return GetPropertyString("BlankFieldFlag"); }
            set
            {
                if (m_sBlankFieldFlag != value)
                {
                    m_bDataChanged = true;
                    m_sBlankFieldFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["BlankFieldFlag"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_iFinHostEval.
        /// </summary>
        public int FinHostEval
        {
            get { return GetPropertyInt("FinHostEval"); }
            set
            {
                if (m_iFinHostEval != value)
                {
                    m_bDataChanged = true;
                    m_iFinHostEval = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FinHostEval"] = value;
                }
            }

        }


        /// <summary>
        /// Added by rkaur7 for Utility changes of Policy
        ///Property to access m_StateEval.
        /// </summary>
        public int StateEval
        {
            get { return GetPropertyInt("StateEval"); }
            set
            {
                if (m_iStateEval != value)
                {
                    m_bDataChanged = true;
                    m_iStateEval = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["StateEval"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_sWCPrinterSetup.
        /// </summary>
        public string WCPrinterSetup
        {
            get { return GetPropertyString("WCPrinterSetup"); }
            set
            {
                if (m_sWCPrinterSetup != value)
                {
                    m_bDataChanged = true;
                    m_sWCPrinterSetup = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["WCPrinterSetup"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_dXAxis.
        /// </summary>
        public double XAxis
        {
            get { return GetPropertyDouble("XAxis"); }
            set
            {
                if (m_dXAxis != value)
                {
                    m_bDataChanged = true;
                    m_dXAxis = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["XAxis"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_dYAxis.
        /// </summary>
        public double YAxis
        {
            get { return GetPropertyDouble("YAxis"); }
            set
            {
                if (m_dYAxis != value)
                {
                    m_bDataChanged = true;
                    m_dYAxis = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["YAxis"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iSecurityFlag.
        /// </summary>
        public int SecurityFlag
        {
            get { return GetPropertyInt("SecurityFlag"); }
            set
            {
                if (m_iSecurityFlag != value)
                {
                    m_bDataChanged = true;
                    m_iSecurityFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["SecurityFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iDefaultTimeFlag.
        /// </summary>
        public int DefaultTimeFlag
        {
            get { return GetPropertyInt("DefaultTimeFlag"); }
            set
            {
                if (m_iDefaultTimeFlag != value)
                {
                    m_bDataChanged = true;
                    m_iDefaultTimeFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DefaultTimeFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iDefaultDeptFlag.
        /// </summary>
        public int DefaultDeptFlag
        {
            get { return GetPropertyInt("DefaultDeptFlag"); }
            set
            {
                if (m_iDefaultDeptFlag != value)
                {
                    m_bDataChanged = true;
                    m_iDefaultDeptFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DefaultDeptFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iFilterOthPeople.
        /// </summary>
        public int FilterOthPeople
        {
            get { return GetPropertyInt("FilterOthPeople"); }
            set
            {
                if (m_iFilterOthPeople != value)
                {
                    m_bDataChanged = true;
                    m_iFilterOthPeople = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FilterOthPeople"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iFreezeEventDesc.
        /// </summary>
        public int FreezeEventDesc
        {
            get { return GetPropertyInt("FreezeEventDesc"); }
            set
            {
                if (m_iFreezeEventDesc != value)
                {
                    m_bDataChanged = true;
                    m_iFreezeEventDesc = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FreezeEventDesc"] = value;
                }
            }

        }
        /// <summary>
        ///Property to access m_iFreezeLocDesc.
        /// </summary>
        public int FreezeLocDesc
        {
            get { return GetPropertyInt("FreezeLocDesc"); }
            set
            {
                if (m_iFreezeLocDesc != value)
                {
                    m_bDataChanged = true;
                    m_iFreezeLocDesc = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FreezeLocDesc"] = value;
                }
            }

        }
        /// <summary>
        ///Property to access m_iUseMastBankAcct.
        /// </summary>		
        public bool UseMastBankAcct
        {
            get { return GetPropertyBool("UseMastBankAcct"); }
            set
            {
                if (m_bUseMastBankAcct != value)
                {
                    m_bDataChanged = true;
                    m_bUseMastBankAcct = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseMastBankAcct"] = value;
                }
            }

        }

        // created by stara Mits 16667 05/14/09      
        ///<summary>
        ///Property to access m_bUseResFilter
        /// </summary>
        public bool UseResFilter
        {
            get { return GetPropertyBool("UseResFilter"); }
            set
            {
                if (m_bUseResFilter != value)
                {
                    m_bDataChanged = true;
                    m_bUseResFilter = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseResFilter"] = value;
                }
            }

        }

        public bool AllowMultiSplitReserve
        {
            get
            {
                m_bAllowMultiSplitReserve = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ALLOW_MSPLIT_RESERVE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bAllowMultiSplitReserve;

                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///Property to access m_bAssignCheckStockToSubAcc.
        /// </summary>
        public bool AssignCheckStockToSubAcc
        {
            get { return GetPropertyBool("AssignCheckStockToSubAcc"); }
            set
            {
                if (m_bAssignCheckStockToSubAcc != value)
                {
                    m_bAssignCheckStockToSubAcc = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AssignCheckStockToSubAcc"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_iFundsAcountBalanceDateCriteria.
        /// </summary>
        public int FundsAcountBalanceDateCriteria
        {
            get { return GetPropertyInt("FundsAcountBalanceDateCriteria"); }
            set
            {
                if (m_iFundsAcountBalanceDateCriteria != value)
                {
                    m_iFundsAcountBalanceDateCriteria = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["FundsAcountBalanceDateCriteria"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sP2Login.
        /// </summary>
        public string P2Login
        {
            get { return GetPropertyString("P2Login"); }
            set
            {
                if (m_sP2Login != value)
                {
                    m_bDataChanged = true;
                    m_sP2Login = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["P2Login"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_sP2Pass.
        /// </summary>
        public string P2Pass
        {
            get { return GetPropertyString("P2Pass"); }
            set
            {
                if (m_sP2Pass != value)
                {
                    m_bDataChanged = true;
                    m_sP2Pass = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["P2Pass"] = value;
                }
            }
        }

        public bool PowerViewReadOnly
        {
            get
            {
                try
                {
                    bool blnSuccess = false;
                    string powerViewReadonly = RetrieveSystemSettings("POWERVIEWREADONLY");
                    m_bPowerViewReadOnly = powerViewReadonly != string.Empty ? (Conversion.CastToType<Int32>(powerViewReadonly, out blnSuccess) == -1 ? true : false) : false;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_bPowerViewReadOnly;
            }
        }
        /// <summary>
        ///Property to access m_sP2URL.
        /// </summary>
        public string P2Url
        {
            get { return GetPropertyString("P2Url"); }
            set
            {
                if (m_sP2Url != value)
                {
                    m_bDataChanged = true;
                    m_sP2Url = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["P2Url"] = value;
                }
            }
        }

        public string StratwareServiceUrl
        {
            get { return GetPropertyString("StratwareServiceUrl"); }
            set
            {
                if (m_StratawareConsumerUrl != value)
                {
                    m_bDataChanged = true;
                    m_StratawareConsumerUrl = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["StratwareServiceUrl"] = value;
                }
            }
        }
        public string StratawareConsumerUrl
        {
            get { return GetPropertyString("StratawareConsumerUrl"); }
            set
            {
                if (m_StratawareConsumerUrl != value)
                {
                    m_bDataChanged = true;
                    m_StratawareConsumerUrl = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["StratawareConsumerUrl"] = value;
                }
            }
        }

        /// <summary>
        ///Property to access m_iDateEventDesc.
        /// </summary>
        public int DateEventDesc
        {
            get { return GetPropertyInt("DateEventDesc"); }
            set
            {
                if (m_iDateEventDesc != value)
                {
                    m_bDataChanged = true;
                    m_iDateEventDesc = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DateEventDesc"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iOrderBankAcc.
        /// </summary>
        public int OrderBankAcc
        {
            get { return GetPropertyInt("OrderBankAcc"); }
            set
            {
                if (m_iOrderBankAcc != value)
                {
                    m_bDataChanged = true;
                    m_iOrderBankAcc = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["OrderBankAcc"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iSuppFldSecFlag.
        /// </summary>
        public int SuppFldSecFlag
        {
            get { return GetPropertyInt("SuppFldSecFlag"); }
            set
            {
                if (m_iSuppFldSecFlag != value)
                {
                    m_bDataChanged = true;
                    m_iSuppFldSecFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["SuppFldSecFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iEnhHierarchyList.
        /// </summary>
        public int EnhHierarchyList
        {
            get { return GetPropertyInt("EnhHierarchyList"); }
            set
            {
                if (m_iEnhHierarchyList != value)
                {
                    m_bDataChanged = true;
                    m_iEnhHierarchyList = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["EnhHierarchyList"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iEvCaptionLevel.
        /// </summary>
        public int EvCaptionLevel
        {
            get { return GetPropertyInt("EvCaptionLevel"); }
            set
            {
                if (m_iEvCaptionLevel != value)
                {
                    m_bDataChanged = true;
                    m_iEvCaptionLevel = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["EvCaptionLevel"] = value;
                }
            }

        }


        /// <summary>
        ///Property to access m_iOrgTimeZoneLevel.
        /// </summary>
        public int OrgTimeZoneLevel
        {

            get
            {

                m_iOrgTimeZoneLevel = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ORG_TIMEZONE_LEVEL"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("ORG_TIMEZONE_LEVEL")) : 0;
                if (blnSuccess)
                    return m_iOrgTimeZoneLevel;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }



        /// <summary>
        ///Property to access m_iUseEnhPolFlag.
        /// </summary>
        public int UseEnhPolFlag
        {
            get { return GetPropertyInt("UseEnhPolFlag"); }
            set
            {
                if (m_iUseEnhPolFlag != value)
                {
                    m_bDataChanged = true;
                    m_iUseEnhPolFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseEnhPolFlag"] = value;
                }
            }
        }


        public int UseClaimantName
        {

            get
            {

                m_iUseClaimantName = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_CLAIMANT_NAME"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("USE_CLAIMANT_NAME")) : 0;
                if (blnSuccess)
                    return m_iUseClaimantName;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }



        public bool UsePolicyInterface
        {

            get
            {
                m_bUsePolicyInterface = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_POLICY_INTERFACE"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bUsePolicyInterface;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool PolicyLimitExceeded
        {

            get
            {
                m_bPolicyLimitExceeded = (Conversion.CastToType<Int32>(RetrieveSystemSettings("CHECK_POLICY_LIMIT"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bPolicyLimitExceeded;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool StatusActive
        {

            get
            {
                m_bStatusActive = (Conversion.CastToType<Int32>(RetrieveSystemSettings("STATUS_ACTIVE"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bStatusActive;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool EditclaimEvtDate
        {

            get
            {
                m_bEditClaimEvtDate = (Conversion.CastToType<Int32>(RetrieveSystemSettings("EDIT_CLAIM_EVT_DATE"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bEditClaimEvtDate;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int StrataWare
        {
            get
            {
                m_iStrataWare = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_STRATAWARE"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("USE_STRATAWARE")) : 0;
                if (blnSuccess)
                    return m_iStrataWare;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int EnableSingleuser
        {
            get
            {
                m_iEnableSingleuser = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ENABLESINGLEUSER"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("ENABLESINGLEUSER")) : 0;
                if (blnSuccess)
                    return m_iEnableSingleuser;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }



        public bool UseSilverlight
        {
            get
            {
                m_bUseSilverlight = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_SILVERLIGHT"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseSilverlight;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }
            set
            {
                AssignSystemSettings("USE_SILVERLIGHT", value.ToString().ToUpper() == "TRUE" ? "-1" : "0", false);
            }
        }
        public bool UploadSuppToPolicy
        {
            get
            {
                return false;
            }
        }

        public bool UseCodeMapping
        {
            get
            {
                m_bUseCodeMapping = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_CODE_MAPPING"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bUseCodeMapping;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public bool EnableTPAAccess
        {
            get
            {
                m_bEnableTPAAccess = (Conversion.CastToType<Int32>(RetrieveSystemSettings("Enable_TPA_Access"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bEnableTPAAccess;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool UploadCheckTotal
        {
            get
            {
                m_bUploadCheckTotal = (Conversion.CastToType<Int32>(RetrieveSystemSettings("UPLOAD_CHECK_TOTAL"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bUploadCheckTotal;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        /// Policy system Interface : Will be used to open  Media View in GC and WC when checked.
        /// </summary>
        public bool ShowMediaViewButton
        {

            get
            {
                m_bShowMediaViewButton = (Conversion.CastToType<Int32>(RetrieveSystemSettings("SHOW_MEDIA_VIEW"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bShowMediaViewButton;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public bool AllowPolicySearch
        {
            get
            {
                m_bAllowPolicySearch = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ALLOW_POLICY_SEARCH"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bAllowPolicySearch;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int PayHistLimit
        {
            get
            {
                m_iPayHistLimit = (Conversion.CastToType<Int32>(RetrieveSystemSettings("PAY_HISTORY_LIMIT"), out blnSuccess));

                if (blnSuccess)
                    return m_iPayHistLimit;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        //dbisht6 
        public int AdjusterTransferGridLimit
        {
            get
            {
                m_iAdjusterTransferGridLimit = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ADJTRNSFR_GRID_LIMIT"), out blnSuccess));

                if (blnSuccess)
                    return m_iAdjusterTransferGridLimit;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        //dbisht6 end

        public int PolicySystemUpdate
        {

            get
            {
                return 1;

            }
        }
        public int PolicyCvgType
        {

            get
            {
                m_iPolicyCvgType = (Conversion.CastToType<Int32>(RetrieveSystemSettings("POLICY_CVG_TYPE"), out blnSuccess));

                if (blnSuccess)
                    return m_iPolicyCvgType;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int FilterfinancialkeywithPolicyLOB
        {
            get
            {
                m_iFinancialKeyFilter = (Conversion.CastToType<Int32>(RetrieveSystemSettings("FINANCIAL_KEY_FILTER"), out blnSuccess));

                if (blnSuccess)
                    return m_iFinancialKeyFilter;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool ChkManPayLimits 
        {

            get
            {
                m_ManPayLimits = (Conversion.CastToType<Int32>(RetrieveSystemSettings("CHK_MAN_PAY_LIMITS"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_ManPayLimits;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool ChkPayeeOrder
        {
            get
            {
                m_PayeeOrder = (Conversion.CastToType<Int32>(RetrieveSystemSettings("CHK_PAYEE_ORDER"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_PayeeOrder;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
	   
        public int DefaultCountry 
        {

            get
            {
                m_iDefaultCountry = (Conversion.CastToType<Int32>(RetrieveSystemSettings("DEFAULT_COUNTRY"), out blnSuccess));

                if (blnSuccess)
                    return m_iDefaultCountry;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int UseInsuredClaimDept
        {

            get
            {
                m_iUseInsuredClaimDept = (Conversion.CastToType<Int32>(RetrieveSystemSettings("INS_CLM_DEPT_FLAG"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("INS_CLM_DEPT_FLAG")) : 0;
                if (blnSuccess)
                    return m_iUseInsuredClaimDept;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int UnitStat
        {
            get
            {
                m_iUnitStat = (Conversion.CastToType<Int32>(RetrieveSystemSettings("UNIT_STAT"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("UNIT_STAT")) : 0;
                if (blnSuccess)
                    return m_iUnitStat;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int AutoPopulateDpt
        {
            get
            {
                m_iAutoPopulateDpt = (Conversion.CastToType<Int32>(RetrieveSystemSettings("AUTO_POPU_DPT"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("AUTO_POPU_DPT")) : 0;
                if (blnSuccess)
                    return m_iAutoPopulateDpt;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int AutoFillDpteid
        {
            get
            {
                m_iAutoFillDpteid = (Conversion.CastToType<Int32>(RetrieveSystemSettings("AUTO_POPU_DPT_ID"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("AUTO_POPU_DPT_ID")) : 0;
                if (blnSuccess)
                    return m_iAutoFillDpteid;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///Property to access m_iUseEnhPolFlag.
        /// </summary>

        /// <summary>
        ///Property to access m_iUseBillingFlag.
        /// </summary>
        public int UseBillingFlag
        {
            get { return GetPropertyInt("UseBillingFlag"); }
            set
            {
                if (m_iUseBillingFlag != value)
                {
                    m_bDataChanged = true;
                    m_iUseBillingFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseBillingFlag"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_iOracleCaseIns.
        /// </summary>
        public int OracleCaseIns
        {
            get { return GetPropertyInt("OracleCaseIns"); }
            set
            {
                if (m_iOracleCaseIns != value)
                {
                    m_bDataChanged = true;
                    m_iOracleCaseIns = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["OracleCaseIns"] = value;
                }
            }

        }
        /// <summary>
        ///Property to access m_bMultipleInsurer
        /// </summary>
        public bool MultipleInsurer
        {
            get { return GetPropertyBool("MultipleInsurer"); }
            set
            {
                if (m_bMultipleInsurer != value)
                {
                    m_bDataChanged = true;
                    m_bMultipleInsurer = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["MultipleInsurer"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bMultipleReInsurer
        /// </summary>
        public bool MultipleReInsurer
        {
            get { return GetPropertyBool("MultipleReInsurer"); }
            set
            {
                if (m_bMultipleReInsurer != value)
                {
                    m_bDataChanged = true;
                    m_bMultipleReInsurer = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["MultipleReInsurer"] = value;
                }
            }

        }

        /// <summary>
        ///Property to access m_bPolicyDropDown 
        /// </summary>
        public bool PolicyDropDown
        {
            get { return GetPropertyBool("PolicyDropDown"); }
            set
            {
                if (m_bPolicyDropDown != value)
                {
                    m_bDataChanged = true;
                    m_bPolicyDropDown = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["PolicyDropDown"] = value;
                }
            }

        }
        /// <summary>
        ///Property to access m_bDataChanged.
        /// </summary>
        public bool DataChanged
        {
            get { return m_bDataChanged; }
            set { m_bDataChanged = true; m_bDataChanged = value; }
        }

        ///Property to access m_iDeleteAllClaimDiaries.
        /// </summary>
        public int DeleteAllClaimDiaries
        {
            get { return GetPropertyInt("DeleteAllClaimDiaries"); }
            set
            {
                if (m_iDeleteAllClaimDiaries != value)
                {
                    m_bDataChanged = true;
                    m_iDeleteAllClaimDiaries = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["DeleteAllClaimDiaries"] = value;
                }
            }

        }
        //Animesh Inserted RMSC Bill Review
        /// <summary>
        ///Property to access m_bUseBillReview.
        /// </summary>
        public bool UseBillReview
        {
            get { return GetPropertyBool("UseBillReview"); }
            set
            {
                if (m_bUseBillReview != value)
                {
                    m_bDataChanged = true;
                    m_bUseBillReview = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseBillReview"] = value;
                }
            }

        }
        public int OrgBillLevel
        {
            get { return GetPropertyInt("OrgBillLevel"); }
            set
            {
                if (m_iOrgBillLevel != value)
                {
                    m_bDataChanged = true;
                    m_iOrgBillLevel = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["OrgBillLevel"] = value;
                }
            }
        }
        
        public int OrgBillLevelEntityId
        {
            get { return GetPropertyInt("OrgBillLevelEntityId"); }
            set
            {
                if (m_iOrgBillLevelEntityId != value)
                {
                    m_bDataChanged = true;
                    m_iOrgBillLevelEntityId = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["OrgBillLevelEntityId"] = value;
                }
            }
        }


        /// <summary>
        ///Property to access m_EnableWorkLossRestriction.
        /// </summary>
        public bool AutoCrtWrkLossRest
        {
            get { return GetPropertyBool("AutoCrtWrkLossRest"); }
            set
            {
                if (m_bAutoCrtWrkLossRest != value)
                {
                    m_bDataChanged = true;
                    m_bAutoCrtWrkLossRest = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AutoCrtWrkLossRest"] = value;
                }
            }

        }


        /// <summary>
        /// Property to access m_bClmLtrFlag
        /// </summary>
        public bool ClaimLetterFlag
        {
            get { return GetPropertyBool("ClaimLetterFlag"); }
            set
            {
                if (m_bClmLtrFlag != value)
                {
                    m_bDataChanged = true;
                    m_bClmLtrFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["ClaimLetterFlag"] = value;
                }
            }

        }

        /// <summary>
        /// To allow user to void cleared payments.
        /// </summary>
        public bool AllowVoidOfClrdPmnts
        {
            get
            {
                m_bAllowVoidOfClrdPmnts = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ALLOW_VOID_CLRD_PMTS"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                {
                    return m_bAllowVoidOfClrdPmnts;
                }
                else
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                }
            }
        }


        /// <summary>
        /// Property to access m_bAutoFROIACORDFlag
        /// </summary>
        public bool AutoFROIACORDFlag
        {
            get { return GetPropertyBool("AutoFROIACORDFlag"); }
            set
            {
                if (m_bAutoFROIACORDFlag != value)
                {
                    m_bDataChanged = true;
                    m_bAutoFROIACORDFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["AutoFROIACORDFlag"] = value;
                }
            }
        }

        /// <summary>
        /// If comments stays in the table CLAIM/EVENT instead of table COMMENTS_TEXT
        /// </summary>
        public bool UseLegacyComments
        {
            get { return GetPropertyBool("UseLegacyComments"); }
            set
            {
                if (m_bUseLegacyComments != value)
                {
                    m_bDataChanged = true;
                    m_bUseLegacyComments = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseLegacyComments"] = value;
                }
            }
        }

        /// <summary>
        /// Property to access m_iEnhNotesPolicyInClaim
        /// </summary>
        public bool EnhNotesPolicyClaimView
        {
            get
            {
                m_bEnhNotesPolicyInClaim = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ENH_NOTE_POL_CLAIM"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bEnhNotesPolicyInClaim;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        /// Add Emp Data Elements. To allow user to use Multiple Addresses.
        /// </summary>
        public bool UseMultipleAddresses
        {
            get
            {

                m_bUseMultipleAddresses = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_MUL_ADDRESSES"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseMultipleAddresses;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool UseRuleEngine
        {
            get
            {

                m_bUseRuleEngine = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_RULE_ENGINE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseRuleEngine;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool UseMedicalManagement
        {
            get
            {

                m_bUseMedicalManagement = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_MED_MNGMT"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseMedicalManagement;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        /// Property to access m_bUseProgressNoteUsingOutlook.
        /// </summary>
        public bool UseProgressNoteUsingOutlook
        {
            get
            {

                m_bUseProgressNoteUsingOutlook = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_PROGNOTE_OUTLK"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseProgressNoteUsingOutlook;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        /// Property to access  draftvalue.
        /// </summary>
        public bool UseDraftNotes
        {
            get
            {
                string decryptedvalue = RMCryptography.DecryptString(RetrieveSystemSettings("USE_DRFTNOTE_SETTNGS"));
                string draftvalue = decryptedvalue.Split(':')[0];

                try
                {
                    if (!string.IsNullOrEmpty(draftvalue))
                    {
                        return Conversion.ConvertObjToBool(draftvalue, m_iClientId);
                    }
                }
                catch
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                }
               return false;
            }
        }       

        /// <summary>
        /// Property to access  m_bUseAdjusterTrackingHistory.
        /// </summary>

        public bool UseAdjusterStatusTracking
        {
            get
            {
                string decryptedvalue = RMCryptography.DecryptString(RetrieveSystemSettings("USE_ADJ_STATUS_TRACK"));
                string adjstatusvalue = decryptedvalue.Split(':')[0];

                try
                {
                    if (!string.IsNullOrEmpty(adjstatusvalue))
                    {
                        return Conversion.ConvertObjToBool(adjstatusvalue, m_iClientId);
                    }
                }
                catch
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                }

                return false;
            }
        }

        /// <summary>
        /// Property to access m_bUseXybionDocumentInterface.
        /// </summary>
        public bool UseXybionDocumentInterface
        {
            get
            {
                m_bUseXybionDocumentInterface = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_XYBION_DOC_KEY"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseXybionDocumentInterface;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///Property to access m_sXybionDocumentBaseUrl.
        /// </summary>
        public string XybionDocumentBaseUrl
        {
            get
            {
                try
                {
                    m_sXybionDocumentBaseUrl = (Convert.ToString(RetrieveSystemSettings("XYBION_DOC_BASE_URL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XYBION_DOC_BASE_URL")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sXybionDocumentBaseUrl;
            }

        }

        /// <summary>
        ///Property to access m_sXybionDocumentUserName.
        /// </summary>
        public string XybionDocumentUserName
        {
            get
            {
                try
                {
                    m_sXybionDocumentUserName = (Convert.ToString(RetrieveSystemSettings("XYBION_DOC_USER_ID"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XYBION_DOC_USER_ID")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sXybionDocumentUserName;
            }

        }


        /// <summary>
        ///Property to access m_sXybionDocumentUserName.
        /// </summary>
        public bool XybioncommonUser
        {
            get
            {
                m_bXybioncommonUser = (Conversion.CastToType<Int32>(RetrieveSystemSettings("XYBION_COM_USER"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bXybioncommonUser;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }

        }

        /// <summary>
        ///Property to access m_sXybionDocumentPassword.
        /// </summary>
        public string XybionDocumentPassword
        {
            get
            {
                try
                {
                    m_sXybionDocumentPassword = (Convert.ToString(RetrieveSystemSettings("XYBION_DOC_PASS"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XYBION_DOC_PASS")) : string.Empty;
                    if (!string.IsNullOrEmpty(m_sXybionDocumentPassword))
                    { m_sXybionDocumentPassword = Claims.Security.Encryption.RMCryptography.DecryptString(m_sXybionDocumentPassword); }
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sXybionDocumentPassword;
            }

        }

        /// <summary>
        ///Property to access m_sXybionDocumentQuery.
        /// </summary>
        public string XybionDocumentQuery
        {
            get
            {
                try
                {
                    m_sXybionDocumentQuery = (Convert.ToString(RetrieveSystemSettings("XYBION_DOC_QUERY_ID"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XYBION_DOC_QUERY_ID")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sXybionDocumentQuery;
            }

        }

        /// <summary>
        ///Property to access m_sXybionDocumentRootFolder.
        /// </summary>
        public string XybionDocumentRootFolder

        {
            get
            {
                try
                {
                    m_sXybionDocumentRootFolder = (Convert.ToString(RetrieveSystemSettings("XYBION_DOC_ROOT_ID"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XYBION_DOC_ROOT_ID")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sXybionDocumentRootFolder;
            }

        }

        /// <summary>
        ///Property to access m_sXybionThirdPartIdentifier.
        /// </summary>
        public string XybionThirdPartIdentifier
        {
            get
            {
                try
                {
                    m_sXybionThirdPartIdentifier = (Convert.ToString(RetrieveSystemSettings("XYBION_TP_IDENTIFIER"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XYBION_TP_IDENTIFIER")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sXybionThirdPartIdentifier;
            }

        }

        public bool UseDocumentSearch
        {
            get
            {

                m_bUseDocumentSearch = (Conversion.CastToType<Int32>(RetrieveSystemSettings("IS_ELASTIC_ENABLED"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseDocumentSearch;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public string ElasticSearchURL
        {
            get
            {
                try
                {
                    m_sElasticSearchURL = (Convert.ToString(RetrieveSystemSettings("ELASTC_SEARCH_URL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ELASTC_SEARCH_URL")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sElasticSearchURL;
            }
        }
        public string ElasticIndexName
        {
            get
            {
                try
                {
                    m_sElasticIndexName = (Convert.ToString(RetrieveSystemSettings("ELASTIC_INDEX_NAME"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ELASTIC_INDEX_NAME")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sElasticIndexName;
            }
        }
        public string ElasticSearchPWD
        {
            get
            {
                try
                {
                    m_sElasticSearchPWD = (Convert.ToString(RetrieveSystemSettings("ELASTIC_SEARCH_PWD"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ELASTIC_SEARCH_PWD")) : string.Empty;
                    if (!string.IsNullOrEmpty(m_sElasticSearchPWD))
                    { m_sElasticSearchPWD = Claims.Security.Encryption.RMCryptography.DecryptString(m_sElasticSearchPWD); }

                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sElasticSearchPWD;
            }
        }
        public string ElasticSearchUser
        {
            get
            {
                try
                {
                    m_sElasticSearchUser = (Convert.ToString(RetrieveSystemSettings("ELASTIC_USER"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ELASTIC_USER")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sElasticSearchUser;
            }
        }
        public string ElasticSearchAPI
        {
            get
            {
                try
                {
                    m_sElasticSearchAPI = (Convert.ToString(RetrieveSystemSettings("ELASTIC_SEARCH_API"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ELASTIC_SEARCH_API")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sElasticSearchAPI;
            }
        }
        public int ElasticSearchLimit
        {
            get
            {
                m_iElasticSearchLimit = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ELASTIC_LIMIT"), out blnSuccess));
                if (blnSuccess)
                    return m_iElasticSearchLimit;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }



        public bool ElasticSearchAllowOCR
        {
            get
            {
                m_bElasticSearchAllowOCR = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ELASTIC_ALLOW_OCR"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bElasticSearchAllowOCR;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        public int ElasticSearchFileSize
        {
            get
            {
                m_iElasticSearchFileSize = Conversion.CastToType<Int32>(RetrieveSystemSettings("ELASTIC_FILE_SIZE"), out blnSuccess);
                if (blnSuccess)
                    return m_iElasticSearchFileSize;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        public string ElasticSearchTikaOCRUrl
        {
            get
            {
                try
                {
                    m_sElasticSearchTikaOCRUrl = (Convert.ToString(RetrieveSystemSettings("ELASTIC_TIKA_OCR"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ELASTIC_TIKA_OCR")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sElasticSearchTikaOCRUrl;
            }
        }
        public string ElasticSearchTikaNonOCRUrl
        {
            get
            {
                try
                {
                    m_sElasticSearchTikaNonOCRUrl = (Convert.ToString(RetrieveSystemSettings("ELASTIC_TIKA_NONOCR"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ELASTIC_TIKA_NONOCR")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sElasticSearchTikaNonOCRUrl;
            }
        }

        public int ElasticSearchFileUpdateLimit
        {
            get
            {
                m_iElasticSearchFileUpdateLimit = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ELASTIC_FILE_UPD_LT"), out blnSuccess));
                if (blnSuccess)
                    return m_iElasticSearchFileUpdateLimit;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int ElasticSearchFileReIndexLimit
        {
            get
            {
                m_iElasticSearchFileReIndexLimit = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ELASTIC_REINDEX_LT"), out blnSuccess));
                if (blnSuccess)
                    return m_iElasticSearchFileReIndexLimit;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///Property to access m_sImportToolFileLocSelection.
        /// </summary>
        public string ImportToolFileLocSelection
        {
            get
            {
                try
                {
                    importToolFileLocSelection = (Convert.ToString(RetrieveSystemSettings("IT_FILE_LOCATION"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("IT_FILE_LOCATION")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return importToolFileLocSelection;
            }
        }

        /// <summary>
        ///Property to access m_sImportToolSharedLocation.
        /// </summary>
        public string ImportToolSharedLocation
        {
            get
            {
                try
                {
                    importToolSharedLocation = (Convert.ToString(RetrieveSystemSettings("IT_SHARED_LOCATION"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("IT_SHARED_LOCATION")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return importToolSharedLocation;
            }
        }

        /// <summary>
        ///Property to access m_sImportToolServer.
        /// </summary>
        public string ImportToolServer
        {
            get
            {
                try
                {
                    importToolServer = (Convert.ToString(RetrieveSystemSettings("IT_SFTP_SERVER"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("IT_SFTP_SERVER")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return importToolServer;
            }
        }

        /// <summary>
        ///Property to access m_sImportToolUserId.
        /// </summary>
        public string ImportToolUserId
        {
            get
            {
                try
                {
                    importToolUserId = (Convert.ToString(RetrieveSystemSettings("IT_SFTP_USER_ID"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("IT_SFTP_USER_ID")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return importToolUserId;
            }
        }

        /// <summary>
        ///Property to access m_sImportToolPassword.
        /// </summary>
        public string ImportToolPassword
        {
            get
            {
                try
                {
                    importToolPassword = (Convert.ToString(RetrieveSystemSettings("IT_SFTP_PASSWORD"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("IT_SFTP_PASSWORD")) : string.Empty;
                    if (!string.IsNullOrEmpty(importToolPassword))
                    { importToolPassword = RMCryptography.DecryptString(importToolPassword); }
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return importToolPassword;
            }
        }


        /// <summary>
        ///Property to access m_sImportToolFolder.
        /// </summary>
        public string ImportToolStagingConnectionStr
        {
            get
            {
                try
                {
                    importToolStagingConnectionStr = (Convert.ToString(RetrieveSystemSettings("IT_STAG_CONN"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("IT_STAG_CONN")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return importToolStagingConnectionStr;
            }
        }

        /// <summary>
        /// <summary>
        ///Property to access m_sImportToolFolder.
        /// </summary>
        public string ImportToolFolder
        {
            get
            {
                try
                {
                    importToolFolder = (Convert.ToString(RetrieveSystemSettings("IT_SFTP_FOLDER"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("IT_SFTP_FOLDER")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return importToolFolder;
            }
        }

        /// <summary>
        /// <summary>
        ///Property to access m_sImportToolStagingDatabase.
        /// </summary>
        public string ImportToolStagingDatabase
        {
            get
            {
                try
                {
                    importToolStagingDatabase = (Convert.ToString(RetrieveSystemSettings("IT_STAG_DB"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("IT_STAG_DB")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return importToolStagingDatabase;
            }
        }


        public string EvaluationModeTime
        {
            get
            {
                m_bUseEvaluationExpirationDays = (Convert.ToString(RetrieveSystemSettings("EVAL_EXPIRATION_TIME"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("EVAL_EXPIRATION_TIME")) : string.Empty;
                if (blnSuccess)
                    return m_bUseEvaluationExpirationDays;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }

        }

        public string DatacollectionTemplateModulenumber
        {
            get
            {
                try
                {
                    m_bDatacollectionTemplateModulenumber = (Conversion.ConvertObjToStr(RetrieveSystemSettings("LICENSE_DC_TEMPLATES"))) != string.Empty ? Conversion.ConvertObjToStr(RetrieveSystemSettings("LICENSE_DC_TEMPLATES")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_bDatacollectionTemplateModulenumber;
            }

           

        }
        public string TemporaryAcessCount
        {
            get
            {
                m_bTemporaryAccessCount = (Convert.ToString(RetrieveSystemSettings("TEMP_ACCESS_COUNT"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("TEMP_ACCESS_COUNT")) : string.Empty;
                if (blnSuccess)
                    return m_bTemporaryAccessCount;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }

        }

        public int CanvasDocumentType
        {
            get
            {
                m_CanvasdocumentType = (Conversion.CastToType<Int32>(RetrieveSystemSettings("CANVAS_DOCUMENT_TYPE"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("CANVAS_DOCUMENT_TYPE")) : 0;
                if (blnSuccess)
                    return m_CanvasdocumentType;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// </summary>
        public bool XybionSSORedirect
        {
            get
            {

                m_bXybionSSORedirect = (Conversion.CastToType<Int32>(RetrieveSystemSettings("XYBION_SSO_REDIRECT"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bXybionSSORedirect;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///Outlook email Utility Setting
        /// </summary>
        public bool UseOutlook
        {
            get
            {
                m_bUseOutlook = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_OUTLOOK"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseOutlook;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///Use Media View Setting
        /// </summary>
        public bool UseMediaViewInterface
        {
            get
            {
                m_bUseMediaView = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_MEDIA_VIEW"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseMediaView;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        /// <summary>
        ///Outlook File size limit 
        /// </summary>
        public int FileSizeLimitForOutlook
        {
            get
            {
                m_iFileSizeLimitForOutlook = Conversion.CastToType<Int32>(RetrieveSystemSettings("SIZE_LIMIT_OUTLOOK"), out blnSuccess);
                if (blnSuccess)
                    return m_iFileSizeLimitForOutlook;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }

        }
        /// <summary>
        /// Task Manager Diary
        /// </summary>
        public bool TaskMgrDiary
        {

            get
            {
                m_bTaskMgrDiary = (Conversion.CastToType<Int32>(RetrieveSystemSettings("TASK_MGR_DIARY"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bTaskMgrDiary;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        public bool TaskMgrEmail
        {

            get
            {
                m_bTaskMgrEmail = (Conversion.CastToType<Int32>(RetrieveSystemSettings("TASK_MGR_EMAIL"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bTaskMgrEmail;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool TaskMgrEmailNotification //tmalhotra3: JIRA 4613
        {

            get
            {
                m_bTaskMgrEmailNotification = (Conversion.CastToType<Int32>(RetrieveSystemSettings("TM_EMAIL_NOTI"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bTaskMgrEmailNotification;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// <summary>
        ///Task Manager Job Files Sending Flag 
        /// </summary>
        public bool TaskMgrJobFiles
        {

            get
            {
                m_bTaskMgrJobFiles = (Conversion.CastToType<Int32>(RetrieveSystemSettings("TASK_MGR_JOBFILES"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bTaskMgrJobFiles;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// <summary>
        /// Flag if set will include physician med in the search results for physician.
        /// </summary>

        public bool PhysicianSearchFlag
        {
            get { return GetPropertyBool("PhysicianSearchFlag"); }
            set
            {
                if (m_bPhysicianSearchFlag != value)
                {
                    m_bDataChanged = true;
                    m_bPhysicianSearchFlag = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["PhysicianSearchFlag"] = value;
                }
            }
        }

        public bool AutoNumPin
        {
            get
            {
                m_bAutoNumPin = (Conversion.CastToType<Int32>(RetrieveSystemSettings("AUTO_NUM_PIN"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bAutoNumPin;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool HistTrackEnable
        {
            get
            {
                m_bHistTrackEnable = (Conversion.CastToType<Int32>(RetrieveSystemSettings("HIST_TRACK_ENABLE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bHistTrackEnable;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
            set
            {
                AssignSystemSettings("HIST_TRACK_ENABLE", value.ToString().ToUpper() == "TRUE" ? "-1" : "0", false);
            }
        }

        public bool FreezeSuppText
        {
            get
            {
                m_bFreezeSuppText = (Conversion.CastToType<Int32>(RetrieveSystemSettings("FREEZE_SUP_TEXT_FLAG"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bFreezeSuppText;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
            set
            {
                AssignSystemSettings("FREEZE_SUP_TEXT_FLAG", value.ToString().ToUpper() == "TRUE" ? "-1" : "0", false);
            }
        }


        public bool FreezePayOrderText
        {
            get
            {
                m_bFreezePayOrderText = (Conversion.CastToType<Int32>(RetrieveSystemSettings("FREEZE_PAY_TEXT_FLAG"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bFreezePayOrderText;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
            set
            {
                AssignSystemSettings("FREEZE_PAY_TEXT_FLAG", value.ToString().ToUpper() == "TRUE" ? "-1" : "0", false);
            }
        }

        public bool HistTrackStatus
        {
            get
            {
                m_bHistTrackStatus = (Conversion.CastToType<Int32>(RetrieveSystemSettings("HIST_TRACK_STATUS"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bHistTrackStatus;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
            set
            {
                AssignSystemSettings("HIST_TRACK_STATUS", value.ToString().ToUpper() == "TRUE" ? "-1" : "0", false);
            }
        }

        /// <summary>
        /// //PaperVisionMerge
        /// </summary>
        public bool UsePaperVisionInterface
        {
            get
            {
                m_bUsePaperVisionInterface = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_PAPERVISION"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUsePaperVisionInterface;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
            set
            {
                AssignSystemSettings("USE_PAPERVISION", value.ToString().ToUpper() == "TRUE" ? "-1" : "0", false);
            }
        }


        ///<summary>
        ///Property to access m_bUseEntityApproval
        ///</summary>
        public bool UseEntityApproval
        {
            get
            {
                m_bUseEntityApproval = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_ENTITY_APPROVAL"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseEntityApproval;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        ///<summary>
        ///Property to access m_bShowLSSInvoice
        ///</summary>
        public bool ShowLSSInvoice
        {
            get
            {
                m_bShowLSSInvoice = (Conversion.CastToType<Int32>(RetrieveSystemSettings("SHOW_LSS_INVOICE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bShowLSSInvoice;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// <summary>
        ///Property to access m_bRMXLSSEnable
        /// </summary>
        public bool RMXLSSEnable
        {
            get { return GetPropertyBool("RMXLSSEnable"); }
            set
            {
                if (m_bRMXLSSEnable != value)
                {
                    m_bDataChanged = true;
                    m_bRMXLSSEnable = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["RMXLSSEnable"] = value;
                }
            }
        }

        ///<summary>       
        ///Property to access m_bFilterPolicyBasedOnLOB
        ///</summary>
        public bool FilterPolicyBasedOnLOB
        {
            get
            {
                m_bFilterPolicyBasedOnLOB = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_POLICY_LOB"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bFilterPolicyBasedOnLOB;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Date : 07/02/2010
        ///Author : Sumit Kumar
        ///Description : Property to access m_bUseGCLOB
        ///</summary>
        public bool UseGCLOB
        {
            get
            {
                m_bUseGCLOB = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_GC_LOB"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseGCLOB;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Property to access m_bUseDILOB
        ///</summary>
        public bool UseDILOB
        {
            get
            {
                m_bUseDILOB = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_DI_LOB"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseDILOB;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Property to access m_bUsePCLOB
        ///</summary>
        public bool UsePCLOB
        {
            get
            {
                m_bUsePCLOB = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_PC_LOB"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUsePCLOB;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Description : Property to access m_bUseVALOB
        ///</summary>
        public bool UseVALOB
        {
            get
            {
                m_bUseVALOB = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_VA_LOB"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseVALOB;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Description : Property to access m_bUseWCLOB
        ///</summary>
        public bool UseWCLOB
        {
            get
            {
                m_bUseWCLOB = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_WC_LOB"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseWCLOB;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Description : Property to access m_bUseHCLOB
        ///</summary>
        public bool UseHCLOB
        {
            get
            {
                m_bUseHCLOB = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_HC_LOB"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseHCLOB;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Description : Property to access m_bUseLCLOB
        ///</summary>
        public bool UseLCLOB
        {
            get
            {
                m_bUseLCLOB = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_LC_LOB"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseLCLOB;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Description : Property to access m_bUseTempAccTempAccess
        ///</summary>
        public bool UseElasticSearch
        {
            get
            {
                m_bUseElasticSearch = (Conversion.CastToType<Int32>(RetrieveSystemSettings("IS_ELASTIC_ENABLED"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseElasticSearch;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Description : Property to access m_bUseTempAccess
        ///</summary>
        public int UseTempAccess
        {
            get
            {
                m_bUseTempAccess = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_TEMP_ACCESS_LINK"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("USE_TEMP_ACCESS_LINK")) : 0;
                if (blnSuccess)
                    return m_bUseTempAccess;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool UseMulBodyInjIllMapping
        {
            get
            {
                m_bMulBodyInjIllMapping = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_MUL_BODY_INJ_ILL"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bMulBodyInjIllMapping;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// <summary>
        /// Adjuster Auto Assign
        /// </summary>
        public bool AdjAutoAssign
        {
            get
            {
                m_bAdjAutoAssign = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ADJ_AUTOASSIGN_FLAG"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bAdjAutoAssign;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// <summary>
        /// This will decide the number of records that are shown on quick lookup screen
        /// </summary>

        public int ResultQuickLkpUp
        {
            get
            {
                m_iResultLookUp = Conversion.CastToType<Int32>(RetrieveSystemSettings("QCKLKPUP_USER_LIMIT"), out blnSuccess);
                if (blnSuccess)
                    return m_iResultLookUp;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///CQuality Management Flag
        /// </summary>
        public int QualityMgtFlag
        {
            get
            {
                m_iQualityMgtFlag = Conversion.CastToType<Int32>(RetrieveSystemSettings("QUALITY_MGT_FLAG"), out blnSuccess);
                if (blnSuccess)
                    return m_iQualityMgtFlag;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// <summary>
        ///Codes User Limit,Maximum number of records displayed
        /// </summary>
        public int CodeUserLimit
        {
            get
            {
                m_iCodeUserLimit = Conversion.CastToType<Int32>(RetrieveSystemSettings("CODES_USER_LIMIT"), out blnSuccess);
                if (blnSuccess)
                    return m_iCodeUserLimit;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///ybhaskar:OFAC Check Utility Setting
        /// </summary>
        public bool DoOfacCheck
        {
            get
            {
                m_bDoOfacCheck = (Conversion.CastToType<Int32>(RetrieveSystemSettings("DO_OFAC_CHECK"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bDoOfacCheck;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        ///<summary>
        ///Records per Page for the Payee Check Review Screen
        /// </summary>
        public int ResultPayeeCheckReview
        {
            get
            {
                m_iResultPayeeCheckReview = Conversion.CastToType<Int32>(RetrieveSystemSettings("RECORDS_PAYEE_REVIEW"), out blnSuccess);
                if (blnSuccess)
                    return m_iResultPayeeCheckReview;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///  MITS 21970 date 10/01/2010
        /// </summary>
        public bool LssChecksOnHold
        {
            get
            {
                m_bLssChecksOnHold = (Conversion.CastToType<Int32>(RetrieveSystemSettings("LSS_CHECKS_ON_HOLD"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bLssChecksOnHold;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }




        public bool IsPayeeAddressSelect
        {
            get
            {
                try
                {
                    bool blnSuccess = false;
                    string PayeeAddressSelect = RetrieveSystemSettings("PAYEE_ADDRESS_SELECT");
                    m_bPayeeAddressSelect = PayeeAddressSelect != string.Empty ? (Conversion.CastToType<Int32>(PayeeAddressSelect, out blnSuccess) == -1 ? true : false) : false;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_bPayeeAddressSelect;
            }
        }

        public bool AutoReadyToPrint
        {
            get
            {
                try
                {
                    bool blnSuccess = false;
                    string sAutoReadyToPrint = RetrieveSystemSettings("AUTO_READY_TO_PRINT");
                    m_bAutoReadyToPrint = sAutoReadyToPrint != string.Empty ? (Conversion.CastToType<Int32>(sAutoReadyToPrint, out blnSuccess) == -1 ? true : false) : false;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_bAutoReadyToPrint;
            }
        }


        public int MaxDiscTier
        {
            get
            {
                m_iMaxDiscTier = (Conversion.CastToType<Int32>(RetrieveSystemSettings("MAX_DISC_TIER"), out blnSuccess));
                if (blnSuccess)
                    return m_iMaxDiscTier;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int MaxDiscounts
        {
            get
            {
                m_iMaxDiscounts = (Conversion.CastToType<Int32>(RetrieveSystemSettings("MAX_DISCOUNTS"), out blnSuccess));
                if (blnSuccess)
                    return m_iMaxDiscounts;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool UseScriptEditor
        {
            get
            {
                m_bUseScriptEditor = (Conversion.CastToType<Int32>(RetrieveSystemSettings("SCRPT_EDI_FLAG"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseScriptEditor;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// RMA-78412 mahmed37 starts
        public bool UseClientProgram
        {
            get
            {
                m_bUseClientProgram = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_CLIENT_PROGRAM"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseClientProgram;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// RMA-78412 mahmed37 ends.
        public bool UsePSOReportingSys
        {
            get
            {
                m_bUsePSOReportingSYS = (Conversion.CastToType<Int32>(RetrieveSystemSettings("PSO_REP_FLAG"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUsePSOReportingSYS;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int CaseMgmtFlag
        {
            get
            {
                m_iCaseMgmtFlag = (Conversion.CastToType<Int32>(RetrieveSystemSettings("CASE_MGT_FLAG"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("CASE_MGT_FLAG")) : 0;
                if (blnSuccess)
                    return m_iCaseMgmtFlag;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        //Merged by Prateek Narula MITS 32705 JIRA # RMA- 26666
        /// <summary>
        /// Claim Deletion Tool
        /// </summary>
        public bool UseClaimDelTool
        {
            get
            {
                m_iUseClaimDelTool = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_CLAIM_DEL_TOOL"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("USE_CLAIM_DEL_TOOL")) : 0;
                if (blnSuccess)
                {
                    return (m_iUseClaimDelTool == -1 ? true : false);
                }
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }

        }

        public bool UseEntityCleanupTool
        {
            get
            {
                m_UseEntityCleanupTool = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_ENTITY_CLEANUP"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("USE_ENTITY_CLEANUP")) : 0;
                if (blnSuccess)
                {
                    return (m_UseEntityCleanupTool == -1 ? true : false);
                }
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }
        }
        
        public bool ChangePayeeName
        {
            get
            {
                m_bChangePayeeName = (Conversion.CastToType<Int32>(RetrieveSystemSettings("CHANGE_PAYEE_NAME"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                {
                    return m_bChangePayeeName;
                }
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }

        }
        public bool UsePremonition
        {
            get
            {
                m_UsePremonition = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_PREMONITION"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_UsePremonition;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }


        }

        public bool PrioritizeAdj
        {
            get
            {
                prioritizeAdj = (Conversion.CastToType<Int32>(RetrieveSystemSettings("PRIORITIZE_ADJUSTERS"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return prioritizeAdj;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }


        }

        public string PremonitionAppURL
        {
            get
            {
                try
                {
                    m_PremonitionAppURL = (Convert.ToString(RetrieveSystemSettings("PREMONITION_APP_URL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("PREMONITION_APP_URL")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_PremonitionAppURL;
            }

        }

        public string DocAttachEmailSubjectFormat
        {
            get
            {
                try
                {
                    m_DocAttachEmailSubjectFormat = (Conversion.ConvertObjToStr(RetrieveSystemSettings("DOC_ATT_EML_SUB_FMT"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("DOC_ATT_EML_SUB_FMT")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_DocAttachEmailSubjectFormat;
            }

        }

        public string DocAttachEmailBodyFormat
        {
            get
            {
                try
                {
                    m_DocAttachEmailBodyFormat = (Conversion.ConvertObjToStr(RetrieveSystemSettings("DOC_ATT_EML_BDY_FMT"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("DOC_ATT_EML_BDY_FMT")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_DocAttachEmailBodyFormat;
            }

        }
        public string PremonitionTPInd
        {
            get
            {
                try
                {
                    premonitionTPInd = (Convert.ToString(RetrieveSystemSettings("PREMONITION_TP_IND"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("PREMONITION_TP_IND")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return premonitionTPInd;
            }

        }

        /// <summary>
        ///Property to access useCountyOfOriginForPrem.
        /// </summary>
        public bool UseCountyOfOriginforPrem
        {
            get
            {
                try
                {

                    useCountyOfOriginForPrem = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_EVENTCOUNTY_PREM"), out blnSuccess)) == 0 ? false : true;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }

                return useCountyOfOriginForPrem;
            }
        }

        ///</summary>
        public bool AddPersonInvolvedAsPayeeType
        {
            get
            {
                m_bPersonInvolvedPayeeType = (Conversion.CastToType<Int32>(RetrieveSystemSettings("PI_AS_PAYEE_TYPE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bPersonInvolvedPayeeType;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

       
        public bool AddOrgHierarchyAsPayeeType
        {
            get
            {
                m_bPersonInvolvedPayeeType = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ORG_HIER_PAYEE_TYPE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bPersonInvolvedPayeeType;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        /// <summary>

        ///</summary>
        public bool AdjusterAutoExpanstioFlag
        {
            get
            {
                m_bPersonInvolvedPayeeType = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ADJ_AUTO_EXPANSION"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bPersonInvolvedPayeeType;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        /// <summary>

        ///</summary>
        public bool PolicyAutoExpansionFlag
        {
            get
            {
                m_bPolicyAutoExpansion = (Conversion.CastToType<Int32>(RetrieveSystemSettings("POL_AUTO_EXPANSION"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bPolicyAutoExpansion;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        /// <summary>

        /// </summary>
        public bool ClaimActivityLog
        {
            get
            {
                m_bClaimActLog = (Conversion.CastToType<Int32>(RetrieveSystemSettings("CLAIM_ACT_LOG"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bClaimActLog;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool AddModifyAddress
        {
            get
            {
                m_bAddModifyAddress = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ADD_ADDRESS_FLAG"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bAddModifyAddress;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public bool AllowSummaryForBookedReserve
        {
            get
            {
                m_bAllowSummaryForBookedReserve = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ALW_SMR_BOOKED_RES"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bAllowSummaryForBookedReserve;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }

        }


        public bool NotifyAssigner
        {
            get
            {
                m_iNotifyAssigner = (Conversion.CastToType<Int32>(RetrieveSystemSettings("NOTIFY_ASSIGNER"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_iNotifyAssigner;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        public bool CurrentDateForDiary
        {
            get
            {
                m_iCurrentDateDiary = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_CUR_DATE_DIARY"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_iCurrentDateDiary;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int ClaimantLength
        {
            get
            {
                m_iClaimantLength = (Conversion.CastToType<Int32>(RetrieveSystemSettings("CLAIMANT_LENGTH"), out blnSuccess)) == 0 ? 0 : Convert.ToInt32(RetrieveSystemSettings("CLAIMANT_LENGTH"));
                if (blnSuccess)
                    return m_iClaimantLength;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
            set
            {
                AssignSystemSettings("CLAIMANT_LENGTH", value.ToString(), false);
            }
        }

        public int BaseCurrencyType
        {
            get
            {
                iBaseCurrCode = (Conversion.CastToType<Int32>(RetrieveSystemSettings("BASE_CURRENCY_CODE"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("BASE_CURRENCY_CODE")) : 0;
                if (blnSuccess)
                    return iBaseCurrCode;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        public int UseMultiCurrency
        {
            get
            {
                m_iUseMultiCurrency = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_MULTI_CURRENCY"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("USE_MULTI_CURRENCY")) : 0;
                if (blnSuccess)
                    return m_iUseMultiCurrency;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int EnableVSS
        {
            get
            {
                m_iEnableVSS = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ENABLE_VSS"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("ENABLE_VSS")) : 0;
                if (blnSuccess)
                    return m_iEnableVSS;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool UseCDTIntegration
        {
            get
            {
                m_bUseCDTIntegration = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_CDTIntegration"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseCDTIntegration;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string CDTIntegrationURL
        {
            get
            {
                try
                {
                    m_sCDTIntegrationURL = (Convert.ToString(RetrieveSystemSettings("CDTIntegrationURL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("CDTIntegrationURL")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sCDTIntegrationURL;
            }
        }

        public bool UseToken
        {
            get
            {
                m_bUseToken = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_TOKEN"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseToken;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool IsEmailIdInToken
        {
            get
            {
                isEmailIdInToken = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ADD_EMAIL_TOKEN"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return isEmailIdInToken;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int UseIncidentCollection
        {
            get
            {
                m_bUseIncidentCollection = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_INCIDENT_DATA"), out blnSuccess));
                if (blnSuccess)
                    return m_bUseIncidentCollection;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int ClaimDateRptType
        {
            get
            {
                m_iClaimRptType = (Conversion.CastToType<Int32>(RetrieveSystemSettings("RPT_DATE_AUTO_FLAG"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("RPT_DATE_AUTO_FLAG")) : 0;
                if (blnSuccess)
                    return m_iClaimRptType;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int ScheduleEnhancedNotesThresholdExceeded
        {
            get
            {
                m_iEnhancedNotesThresholdExceeded = Conversion.CastToType<Int32>(RetrieveSystemSettings("ENH_NOTE_LMT_EXCEED"), out blnSuccess);
                if (blnSuccess)
                    return m_iEnhancedNotesThresholdExceeded;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }
        }

        /// <summary>
        ///Add adjuster as Person Involved
        /// </summary>
        public bool AddAdjAsPI
        {
            get
            {
                m_bAddAdjAsPI = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ADD_ADJ_AS_PI"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bAddAdjAsPI;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        /// Add FNOL setting for FNOL reserve
        /// </summary>
        public bool FNOLReserve
        {
            get
            {
                m_bFNOLReserve = (Conversion.CastToType<Int32>(RetrieveSystemSettings("FNOL_RESERVE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bFNOLReserve;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///Add adjuster setting for Auto Diary
        /// </summary>
        public int AdjAssignmentAutoDiary
        {
            get
            {
                m_iAdjAssignmentAutoDiary = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ADJ_ASIGN_AUTO_DIARY"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("ADJ_ASIGN_AUTO_DIARY")) : 0;
                if (blnSuccess)
                    return m_iAdjAssignmentAutoDiary;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int AdjAssignAutoDiaryClm
        {
            get
            {
                m_iAdjAssignAutoDiaryCLM = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ADJ_AUTO_DIARY_CLM"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("ADJ_AUTO_DIARY_CLM")) : 0;
                if (blnSuccess)
                    return m_iAdjAssignAutoDiaryCLM;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///Property to access m_iEnableFAS.
        /// </summary>
        public int EnableFAS
        {
            get
            {
                try
                {
                    m_iEnableFAS = (Convert.ToInt32(RetrieveSystemSettings("ENABLE_FAS"))) != 0 ? Convert.ToInt32(RetrieveSystemSettings("ENABLE_FAS")) : 0;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }

                return m_iEnableFAS;
            }
        }
        /// <summary>
        ///Property to access m_sFileLocationSelection.
        /// </summary>
        public string FileLocationSelection
        {
            get
            {
                try
                {
                    m_sFileLocationSelection = (Convert.ToString(RetrieveSystemSettings("FILE_LOCATION"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("FILE_LOCATION")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sFileLocationSelection;
            }
        }

        /// <summary>
        ///Property to access m_sSharedLocation.
        /// </summary>
        public string SharedLocation
        {
            get
            {
                try
                {
                    m_sSharedLocation = (Convert.ToString(RetrieveSystemSettings("SHARED_LOCATION"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("SHARED_LOCATION")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sSharedLocation;
            }
        }

        /// <summary>
        ///Property to access m_sFASServer.
        /// </summary>
        public string FASServer
        {
            get
            {
                try
                {
                    m_sFASServer = (Convert.ToString(RetrieveSystemSettings("FAS_SERVER"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("FAS_SERVER")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sFASServer;
            }
        }

        /// <summary>
        ///Property to access m_sFASUserId.
        /// </summary>
        public string FASUserId
        {
            get
            {
                try
                {
                    m_sFASUserId = (Convert.ToString(RetrieveSystemSettings("FAS_USER_ID"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("FAS_USER_ID")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sFASUserId;
            }
        }

        /// <summary>
        ///Property to access m_sFASPassword.
        /// </summary>
        public string FASPassword
        {
            get
            {
                try
                {
                    m_sFASPassword = (Convert.ToString(RetrieveSystemSettings("FAS_PASSWORD"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("FAS_PASSWORD")) : string.Empty;
                    if (!string.IsNullOrEmpty(m_sFASPassword))
                    { m_sFASPassword = Claims.Security.Encryption.RMCryptography.DecryptString(m_sFASPassword); }
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sFASPassword;
            }
        }

        public string FASFileLocation
        {
            get
            {
                try
                {
                    m_sFASFilelocation = (Convert.ToString(RetrieveSystemSettings("FILE_LOCATION"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("FILE_LOCATION")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sFASFilelocation;
            }
        }
        public string FASSharedLocation
        {
            get
            {
                try
                {
                    m_sFASSharedLocation = (Convert.ToString(RetrieveSystemSettings("SHARED_LOCATION"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("SHARED_LOCATION")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sFASSharedLocation;
            }
        }

        /// <summary>
        ///Property to access m_sFASFolder.
        /// </summary>
        public string FASFolder
        {
            get
            {
                try
                {
                    m_sFASFolder = (Convert.ToString(RetrieveSystemSettings("FAS_FOLDER"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("FAS_FOLDER")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sFASFolder;
            }
        }

        /// <summary>
        ///Unable to turn off Check Denied Diaries - Property to handle this
        /// </summary>
        public bool UseDiariesDen
        {
            get { return GetPropertyBool("UseDiariesDen"); }
            set
            {
                if (m_bUseDiariesDen != value)
                {
                    m_bDataChanged = true;
                    m_bUseDiariesDen = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["UseDiariesDen"] = value;
                }
            }
        }

        /// <summary>
        ///Point Policy Interface 
        /// </summary>
        public int PolicySearchCount
        {
            get
            {
                m_PolicyInterfaceSearchCount = (Conversion.CastToType<Int32>(RetrieveSystemSettings("POLICY_SEARCH_COUNT"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("POLICY_SEARCH_COUNT")) : 0;
                if (blnSuccess)
                    return m_PolicyInterfaceSearchCount;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public int StratawareUserID
        {
            get
            {
                m_StratawareUserID = (Conversion.CastToType<Int32>(RetrieveSystemSettings("STRATAWARE_USER_ID"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("STRATAWARE_USER_ID")) : 0;
                if (blnSuccess)
                    return m_StratawareUserID;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int DocAttachNotficationDefaultUser
        {
            get
            {
                m_DocAttachNotficationDefaultUser = (Conversion.CastToType<Int32>(RetrieveSystemSettings("DOC_ATT_NTY_DLT_USR"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("DOC_ATT_NTY_DLT_USR")) : 0;
                if (blnSuccess)
                    return m_DocAttachNotficationDefaultUser;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int DocAttachNotficationOption
        {
            get
            {
                m_DocAttachNotficationOption = (Conversion.CastToType<Int32>(RetrieveSystemSettings("DOC_ATTCH_NTFY_OPT"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("DOC_ATTCH_NTFY_OPT")) : 0;
                if (blnSuccess)
                    return m_DocAttachNotficationOption;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public int NotifyAdjusterOption
        {
            get
            {
                m_NotifyAdjusterOption = (Conversion.CastToType<Int32>(RetrieveSystemSettings("NOTIFY_ADJU_OPTION"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("NOTIFY_ADJU_OPTION")) : 0;
                if (blnSuccess)
                    return m_NotifyAdjusterOption;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        /// Policy system Interface : Will be used to open  External policy in the Point's application in GC and WC when checked.
        /// </summary>
        public bool OpenPointPolicy
        {

            get
            {
                m_bOpenPointPolicy = (Conversion.CastToType<Int32>(RetrieveSystemSettings("OPEN_POINT_POLICY"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bOpenPointPolicy;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool AllowAutoLogin
        {
            get
            {
                m_bAllowAutoLogin = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ALLOW_AUTO_LOGIN"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bAllowAutoLogin;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        public bool NoReqFieldsForPolicySearch
        {

            get
            {
                m_bNoReqFieldsForPolicySearch = (Conversion.CastToType<Int32>(RetrieveSystemSettings("NO_REQ_FLD_POLSEARCH"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bNoReqFieldsForPolicySearch;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool UseStagingPolicySystem
        {
            get
            {

                m_bUseStagingPolicySystem = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_STAGING_POL_SYS"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseStagingPolicySystem;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }



        /// <summary>
        /// Property to access m_bAllowNotesAtClaimant
        /// </summary>
        public bool AllowNotesAtClaimant
        {
            get
            {
                m_bAllowNotesAtClaimant = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ENH_NOTE_CLMNT"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bAllowNotesAtClaimant;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

       
        public bool AllowEditingOfEnhNotesPdfReport
        {
            get
            {
                m_bAllowEditingOfEnhNotesPdfReport = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ENH_NOTE_PDF_EDITING"), out blnSuccess)) == 0 ? false : true;

                if (blnSuccess)
                    return m_bAllowEditingOfEnhNotesPdfReport;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        public string EnhNotesPDFReportEditingPassword
        {
            get
            {
                try
                {
                    m_sEnhNotesPDFReportEditingPassword = (Convert.ToString(RetrieveSystemSettings("ENH_NOTE_PDF_PASWORD"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ENH_NOTE_PDF_PASWORD")) : string.Empty;
                    if (!string.IsNullOrEmpty(m_sEnhNotesPDFReportEditingPassword))
                    { m_sEnhNotesPDFReportEditingPassword = Claims.Security.Encryption.RMCryptography.DecryptString(m_sEnhNotesPDFReportEditingPassword); }
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sEnhNotesPDFReportEditingPassword;

            }
        }
       
        /// <summary>
        /// Add a new property for search code description
        /// </summary>
        public int SearchCodeDescription
        {

            get
            {
                m_SearchCodeDescription = (Conversion.CastToType<Int32>(RetrieveSystemSettings("SEARCH_CODE_DESC"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("SEARCH_CODE_DESC")) : 0;
                if (blnSuccess)
                    return m_SearchCodeDescription;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// <summary>
        ///OrgHierarchy as Payee Type (-1 True ; 0 False) from GeneralSystemParameterSetup : Start
        ///</summary>
        public bool UseEntityRole
        {
            get
            {
                m_bUseEntityRole = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_ENTITY_ROLE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseEntityRole;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        
        public bool MaintainanceMode
        {
            get
            {
                m_bMaintainanceMode = (Conversion.CastToType<Int32>(RetrieveSystemSettings("MAINTENANCE_MODE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bMaintainanceMode;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }
        }

        ///<summary>
        ///Description : Property to access m_bUseTPA
        ///</summary>
        public bool UseTPA
        {
            get
            {
                m_bUseTPA = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_TPA"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseTPA;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        
        ///<summary>
        ///Description : Property to access m_bUseDigital360
        ///</summary>
        public bool UseDigital360
        {
            get
            {
                m_bUseDigital360 = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_DIGITAL_360"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseDigital360;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }


        ///<summary>
        ///Property to access m_sDigital360Url.
        /// </summary>
        public string Digital360Url
        {
            get
            {
                try
                {
                    m_sDigital360Url = (Convert.ToString(RetrieveSystemSettings("DIGITAL_360_URL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("DIGITAL_360_URL")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sDigital360Url;
            }
        }
        
        ///<summary>
        ///Property to access digital360Token.
        /// </summary>
        public string Digital360Token
        {
            get
            {
                try
                {
                    digital360Token = (Convert.ToString(RetrieveSystemSettings("DIGITAL_360_TOKEN"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("DIGITAL_360_TOKEN")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return digital360Token;
            }
        }

        ///<summary>
        ///Description : Property to access Scope
        ///</summary>
        public bool UseScope
        {
            get
            {
                m_bUseScope = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_SCOPE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseScope;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
       
        
        ///<summary>
        ///Add a new property for Scope URL.
        /// </summary>
        public string ScopeUrl
        {
            get
            {
                try
                {
                    m_sScopeUrl = (Convert.ToString(RetrieveSystemSettings("SCOPE_URL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("SCOPE_URL")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sScopeUrl;
            }
        }

        private string m_sEventTypeCode;
        public string EventTypeCode
        {
            get
            {
                try
                {
                    m_sEventTypeCode = (Convert.ToString(RetrieveSystemSettings("EVENT_TYPE_CODE"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("EVENT_TYPE_CODE")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sEventTypeCode;
            }
        }

        private string m_sEventStatusCode;
        public string EventStatusCode
        {
            get
            {
                try
                {
                    m_sEventStatusCode = (Convert.ToString(RetrieveSystemSettings("EVENT_STATUS_CODE"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("EVENT_STATUS_CODE")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sEventStatusCode;
            }
        }

        /// <summary>
        /// Property to access m_sNoteType
        /// </summary>
        public string NoteType
        {
            get { return GetPropertyString("NoteType"); }
            set
            {
                if (m_sNoteType != value)
                {
                    m_bDataChanged = true;
                    m_sNoteType = value;

                    Hashtable htProp = GetPropertyHT();
                    htProp["NoteType"] = value;
                }
            }
        }

        private string m_sClaimTypeCode;
        public string ClaimTypeCode
        {
            get
            {
                try
                {
                    m_sClaimTypeCode = (Convert.ToString(RetrieveSystemSettings("CLAIM_TYPE_CODE"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("CLAIM_TYPE_CODE")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sClaimTypeCode;
            }
        }

       
        private int m_iAmlBankAcc;

        public int AmlBankAcc
        {
            get
            {
                try
                {
                    m_iAmlBankAcc = Conversion.CastToType<Int32>(RetrieveSystemSettings("AML_BNKACT"), out blnSuccess);

                }
                catch (Exception e)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), e);
                }
                return m_iAmlBankAcc;
            }
        }

        private string m_sTransTypeCodeAml;

        public string TransTypeCodeAml
        {
            get
            {
                try
                {
                    m_sTransTypeCodeAml = (Convert.ToString(RetrieveSystemSettings("AML_TRANS_TYPE"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("AML_TRANS_TYPE")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sTransTypeCodeAml;
            }
        }

        private string m_sReserveTypeCodeAml;

        public string ReserveTypeCodeAml
        {
            get
            {
                try
                {
                    m_sReserveTypeCodeAml = (Convert.ToString(RetrieveSystemSettings("AML_RESERVE_TYPE"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("AML_RESERVE_TYPE")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sReserveTypeCodeAml;
            }
        }

        private string m_sReserveSubtypecodeAml;

        public string ReserveSubtypecodeAml
        {
            get
            {
                try
                {
                    m_sReserveSubtypecodeAml = (Convert.ToString(RetrieveSystemSettings("AML_RESERVE_SUB_TYPE"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("AML_RESERVE_SUB_TYPE")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sReserveSubtypecodeAml;
            }
        }

        private string m_sAddurl;

        /// <summary>
        /// Amali Add Claim URL
        /// </summary>
        public string AddAmaliClaimURL
        {
            get
            {
                try
                {
                    m_sAddurl = (Convert.ToString(RetrieveSystemSettings("AML_ADD_URL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("AML_ADD_URL")) : string.Empty;
                }
                catch (Exception)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                }
                return m_sAddurl;
            }
        }

        private string m_sAmaliApiPwd;

        /// <summary>
        /// Amali Get Token password
        /// </summary>
        public string AmaliAPIPwd
        {
            get
            {
                try
                {
                    m_sAmaliApiPwd = (Convert.ToString(RetrieveSystemSettings("AML_PWD"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("AML_PWD")) : string.Empty;
                }
                catch (Exception)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                }
                return m_sAmaliApiPwd;
            }
        }

        private string m_sAmaliTokenURL;

        /// <summary>
        /// Amali Get Token URL
        /// </summary>
        public string AmaliTokenApiUrl
        {
            get
            {
                try
                {
                    m_sAmaliTokenURL = (Convert.ToString(RetrieveSystemSettings("AML_TOKEN_URL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("AML_TOKEN_URL")) : string.Empty;
                }
                catch (Exception)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                }
                return m_sAmaliTokenURL;
            }
        }

        private string m_sAmaliApiUser;

        /// <summary>
        /// Amali Get Token URL
        /// </summary>
        public string AmaliApiUser
        {
            get
            {
                try
                {
                    m_sAmaliApiUser = (Convert.ToString(RetrieveSystemSettings("AML_USER"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("AML_USER")) : string.Empty;
                }
                catch (Exception)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
                }
                return m_sAmaliApiUser;
            }
        }
        private string m_sClaimStatusCode;
        public string ClaimStatusCode
        {
            get
            {
                try
                {
                    m_sClaimStatusCode = (Convert.ToString(RetrieveSystemSettings("CLAIM_STATUS_CODE"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("CLAIM_STATUS_CODE")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sClaimStatusCode;
            }
        }

        private string m_sDepartmentCode;
        public string DepartmentCode
        {
            get
            {
                try
                {
                    m_sDepartmentCode = (Convert.ToString(RetrieveSystemSettings("DEPARTMENT_CODE"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("DEPARTMENT_CODE")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sDepartmentCode;
            }
        }

        private string m_sCreateClaim;
        public string CreateClaim
        {
            get
            {
                try
                {
                    m_sCreateClaim = (Convert.ToString(RetrieveSystemSettings("CREATE_CLAIM"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("CREATE_CLAIM")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sCreateClaim;
            }
        }

        private string m_sClaimLob;
        public string ClaimLob
        {
            get
            {
                try
                {
                    m_sClaimLob = (Convert.ToString(RetrieveSystemSettings("CLAIM_LOB"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("CLAIM_LOB")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sClaimLob;
            }
        }

        private string m_sPolicyLobCode;
        public string PolicyLobCode
        {
            get
            {
                try
                {
                    m_sPolicyLobCode = (Convert.ToString(RetrieveSystemSettings("POLICY_LOB_CODE"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("POLICY_LOB_CODE")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sPolicyLobCode;
            }
        }

        public bool UseDCIReportingFields
        {
            get
            {
                m_bUseDCIFields = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_DCI_FIELDS"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseDCIFields;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool UseCLUEReportingFields
        {
            get
            {
                m_bUseCLUEFields = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_CLUE_FIELDS"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseCLUEFields;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }



        public bool UseNMVTISReqFields
        {
            get
            {
                m_bUseNMVTISReqFields = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_NMVTIS_FIELDS"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bUseNMVTISReqFields;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }



        public bool UseImgRight
        {
            get
            {
                m_bIR = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_IMAGE_RIGHT"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bIR;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        public bool UseImgRightWebService
        {
            get
            {
                m_bIR = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_IMAGE_RIGHT_WS"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bIR;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }



        private bool m_bDateStampHTMLText = false;
        public bool DateStampHTMLText
        {

            get
            {
                try
                {
                    bool blnSuccess = false;
                    string DateStampHTMLText = RetrieveSystemSettings("DATE_STAMP_HTML");
                    m_bDateStampHTMLText = DateStampHTMLText != string.Empty ? (Conversion.CastToType<Int32>(DateStampHTMLText, out blnSuccess) == -1 ? true : false) : false;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_bDateStampHTMLText;
            }
        }

        private int m_MemoHeight = 110;
        public int MemoHeight
        {
            get
            {
                try
                {
                    string MemoHeight = RetrieveSystemSettings("MEMO_HEIGHT");
                    m_MemoHeight = (string.IsNullOrEmpty(MemoHeight)) ? 110 : Convert.ToInt32(MemoHeight);
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_MemoHeight;
            }
        }

      
        public int RestrictRequiredDiary
        {
            get
            {
                m_iRestrictRequiredDiary = (Conversion.CastToType<Int32>(RetrieveSystemSettings("RES_REQ_DIARY"), out blnSuccess)) != 0 ? Convert.ToInt32(RetrieveSystemSettings("RES_REQ_DIARY")) : 0;
                if (blnSuccess)
                    return m_iRestrictRequiredDiary;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
       
        /// <summary>
        ///Property to access m_iDefaultTimeFlag.
        /// </summary>
        public int EnableCustomHierarchy
        {

            get
            {
                m_iEnableCustomHierarchy = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ENB_CUSTOM_HIERARHCY"), out blnSuccess));

                if (blnSuccess)
                    return m_iEnableCustomHierarchy;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }

        }

        /// <summary>
        ///Property to access m_iDefaultTimeFlag.
        /// </summary>
        public int ClaimLinkLevel
        {

            get
            {
                m_iClaimLinkLevel = (Conversion.CastToType<Int32>(RetrieveSystemSettings("CLAIM_LINK_LEVEL"), out blnSuccess));

                if (blnSuccess)
                    return m_iClaimLinkLevel;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
       
        public bool ScheduleExecutiveSummaryInOfflineMode
        {
            get
            {
                m_bExecSummaryInOfflineMode = (Conversion.CastToType<Int32>(RetrieveSystemSettings("EXECSUMMARY_OFFLINE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bExecSummaryInOfflineMode;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }
        }
        public int ScheduleExecutiveSummaryNotesThreshold
        {
            get
            {
                m_iExecSummaryNotesThreshold = Conversion.CastToType<Int32>(RetrieveSystemSettings("EXECSUMM_NOTE_LIMIT"), out blnSuccess);
                if (blnSuccess)
                    return m_iExecSummaryNotesThreshold;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }
        }
        public int ScheduleExecSummarySplitThreshold
        {
            get
            {
                m_iExecSummarySplitThreshold = Conversion.CastToType<Int32>(RetrieveSystemSettings("EXECSUMM_SPLIT_LIMIT"), out blnSuccess);
                if (blnSuccess)
                    return m_iExecSummarySplitThreshold;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }
        }

        public int ScheduleEnhancedNotesThreshold
        {
            get
            {
                m_iEnhancedNotesThreshold = Conversion.CastToType<Int32>(RetrieveSystemSettings("ENH_NOTE_LIMIT"), out blnSuccess);
                if (blnSuccess)
                    return m_iEnhancedNotesThreshold;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure"));
            }
        }
        
        /// <summary>
        ///Property to access m_bRMXAMLEnable
        /// </summary>
        public bool RMXVPEnable
        {
            get
            {
                m_bRMXVPEnable = (Conversion.CastToType<Int32>(RetrieveSystemSettings("RMX_VP_ENABLE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bRMXVPEnable;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

        /// <summary>
        ///Property to access m_bRMXAMLEnable
        /// </summary>
        public bool RMXAMLEnable
        {
            get
            {
                m_bRMXAMLEnable = (Conversion.CastToType<Int32>(RetrieveSystemSettings("RMX_AML_ENABLE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_bRMXAMLEnable;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
		

        /// <summary>
        ///Property to access m_XybionMBREnable
        /// </summary>

        public bool XybionMBREnable
        {

            get
            {
                m_XybionMBREnable = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_XYBION_MBR"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_XybionMBREnable;

                else 
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            
            }
           
        }
      
        /// <summary>
        ///Property to access m_XybionEOBURL
        /// </summary>
        public string XybionMBRURL

        {

            get
            {
                try
                {

                    m_XybionMBRURL = (Convert.ToString(RetrieveSystemSettings("XybionMBRURL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XybionMBRURL")) : string.Empty;
                    

                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }

                return m_XybionMBRURL;
            }
        }

        /// <summary>
        ///Property to access m_XybionEOBURL
        /// </summary>
        public string XybionTPIName

        {
            get
            {
                try
                {

                    m_XybionTPIName = (Convert.ToString(RetrieveSystemSettings("XYBION_TPI_NAME"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XYBION_TPI_NAME")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_XybionTPIName;
            }
        }

        /// <summary>
        ///Property to access m_XybionUserName
        /// </summary>
        public string XybionMBRUserName
        {

            get
            {
                try
                {
                    m_XybionMBRUserName = (Convert.ToString(RetrieveSystemSettings("Xybion_MBR_UserName"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("Xybion_MBR_UserName")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_XybionMBRUserName ;
            }
        }
        /// <summary>
        ///Property to access m_XybionPassword
        /// </summary>
        public string XybionMBRPassword
        {

            get
            {
                try
                {
                    m_XybionMBRPassword = (Convert.ToString(RetrieveSystemSettings("Xybion_MBR_Password"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("Xybion_MBR_Password")) : string.Empty;

                    if (!string.IsNullOrEmpty(m_XybionMBRPassword))
                    {
                        m_XybionMBRPassword = Claims.Security.Encryption.RMCryptography.DecryptString(m_XybionMBRPassword);
                    }

                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_XybionMBRPassword;
            }
        }
       
        /// <summary>
        ///Property to access m_XybionInterfaceIdentifier
        /// </summary>
        public string XybionMBRDownloadStatus
        {
            get
            {
                try
                {
                    m_XybionMBRDownloadStatus = (Convert.ToString(RetrieveSystemSettings("XYBION_MBR_DOWNLOAD"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XYBION_MBR_DOWNLOAD")) : string.Empty;
                }

                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_XybionMBRDownloadStatus;
            }
        }

        public string XybionMBRUploadStatus
        {
            get
            {
                try
                {
                    m_XybionMBRUploadStatus = (Convert.ToString(RetrieveSystemSettings("XYBION_MBR_UPLOAD"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("XYBION_MBR_UPLOAD")) : string.Empty;
                }

                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_XybionMBRUploadStatus;
            }
        }
       
        public int XybionMBRBankAccXyb
        {
            get
            {
                try
                {
                    m_XybionMBRBankAcc = Conversion.CastToType<Int32>(RetrieveSystemSettings("XYBION_MBR_BANK_ACC"), out blnSuccess);

                }
                catch (Exception e)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), e);
                }
                return m_XybionMBRBankAcc;
            }
        }

        
        /// <summary>
        ///Property to access m_ODGRTWEnable
        ///RMA-60481 ODG Integration 
        /// </summary>
        public bool ODGRTWEnable
        {

            get
            {
                m_ODGRTWEnable = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ODG_RTW_ENABLE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_ODGRTWEnable;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));

            }
        }
        /// <summary>
        ///Property to access m_ODGRTWAPIUrl
        /// </summary>
        public string ODGRTWAPIUrl
        {
            get
            {
                try
                {
                    m_ODGRTWAPIURL = (Convert.ToString(RetrieveSystemSettings("ODG_RTWAPI_URL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ODG_RTWAPI_URL")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_ODGRTWAPIURL;
            }
        }
        /// <summary>
        ///Property to access m_ODGRTWAuthToken
        /// </summary>
        public string ODGRTAuthToken
        {
            get
            {
                try
                {
                    m_ODGRTWAuthToken = (Convert.ToString(RetrieveSystemSettings("ODG_RTWAuth_Token"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ODG_RTWAuth_Token")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_ODGRTWAuthToken; ;
            }
        }

        /// <summary>
        ///Property to access m_ODGRCAPIURL
        ///ODGRC Integration 
        /// </summary>
        public string ODGRCAPIUrl
        {
            get
            {
                try
                {
                    m_ODGRCAPIURL = (Convert.ToString(RetrieveSystemSettings("ODG_RCAPI_URL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ODG_RCAPI_URL")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_ODGRCAPIURL;
            }
        }

        /// <summary>
        ///Property to access m_ODGRCAuthToken
        ///ODGRC Integration 
        /// </summary>
        public string ODGRCAUTHTOKEN
        {
            get
            {
                try
                {
                    m_ODGRCAuthToken = (Convert.ToString(RetrieveSystemSettings("ODG_RCAUTH_TOKEN"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ODG_RCAUTH_TOKEN")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_ODGRCAuthToken; ;
            }
        }

        /// <summary>
        ///Property to access m_ODGRCEnable
        /// ODG Integration 
        /// </summary>
        public bool ODGRCENABLE
        {
            get
            {
                m_ODGRCEnable = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ODG_RC_ENABLE"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_ODGRCEnable;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));

            }
        }

        /// <summary>
        ///Property to access m_ODGMDAEnable
        /// </summary>
        public bool ODGRiskScoreEnable
        {

            get
            {
                m_ODGRiskScoreEnable = (Conversion.CastToType<Int32>(RetrieveSystemSettings("ODG_RISKSCORE_Enable"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return m_ODGRiskScoreEnable;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
        /// <summary>
        ///Property to access m_ODGMDAAPIURL 
        /// </summary>
        public string ODGRMTURL
        {
            get
            {
                try
                {
                    m_ODGMTAPIURL = (Convert.ToString(RetrieveSystemSettings("ODGR_MTURL"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ODGR_MTURL")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_ODGMTAPIURL; ;
            }
        }
        /// <summary>
        ///Property to access m_ODGMDAUserName
        /// </summary>
        public string ODGMTUserName
        {
            get
            {
                try
                {
                    m_ODGMTUserName = (Convert.ToString(RetrieveSystemSettings("ODG_MTUser_Name"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ODG_MTUser_Name")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_ODGMTUserName; ;
            }
        }
        /// <summary>
        ///Property to access m_ODGMDAPassword
        /// </summary>
        public string ODGMTPwd
        {
            get
            {
                try
                {
                    m_ODGMTPassword = (Convert.ToString(RetrieveSystemSettings("ODG_MTPwd"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ODG_MTPwd")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_ODGMTPassword;
            }
        }

        /// <summary>
        ///Property to access m_ODGInterfaceName.
        /// </summary>
        public string ODGInterfaceName
        {
            get
            {
                try
                {
                    m_ODGInterfaceName = (Convert.ToString(RetrieveSystemSettings("ODG_INTERFACE_NAME"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("ODG_INTERFACE_NAME")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_ODGInterfaceName;
            }

        }

        public int FASSystem
        {
            get
            {
                m_iFasSystem = (Conversion.CastToType<Int32>(RetrieveSystemSettings("FAS_SYSTEM"), out blnSuccess));

                if (blnSuccess)
                    return m_iFasSystem;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
         ///<summary>
        ///Accesing Copart properrty.
        /// </summary>
        public bool UseCopart
        {
            get
            {
                useCopart = (Conversion.CastToType<Int32>(RetrieveSystemSettings("USE_COPART"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return useCopart;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }
		
        public string TokenAPIHit
        {
            get
            {
                try
                {
                    m_sTokenAPIHit = (Convert.ToString(RetrieveSystemSettings("TOKEN_API_HIT"))) != string.Empty ? Convert.ToString(RetrieveSystemSettings("TOKEN_API_HIT")) : string.Empty;
                }
                catch (Exception ee)
                {
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId), ee);
                }
                return m_sTokenAPIHit;
            }
        }

        ///<summary>
        /// Property to access UseEventPIAtClaimLevel.
        /// </summary>
        public bool UseEventPIAtClaimLevel
        {
            get
            {
                useEventPIAtClaim = (Conversion.CastToType<Int32>(RetrieveSystemSettings("EVENT_PIAT_CLAIM"), out blnSuccess)) == 0 ? false : true;
                if (blnSuccess)
                    return useEventPIAtClaim;
                else
                    throw new RMAppException(Globalization.GetString("SysSettings.CastFailure", m_iClientId));
            }
        }

    }

    /// <summary>
    /// The Structure to store the Settings from the Sys_settings
    /// </summary>
    internal class SystemSettings
    {
        internal SystemSettings()
        {
        }
        // Create Public Properties to access the variables
        public int RowId
        {
            get;
            set;
        }
        public string ParamKey
        {
            get;
            set;
        }
        public string ParamValue
        {
            get;
            set;
        }


        public string ParamDataType
        {
            get;
            set;
        }

        public bool DataChanged
        {
            get;
            set;
        }


    }
}
