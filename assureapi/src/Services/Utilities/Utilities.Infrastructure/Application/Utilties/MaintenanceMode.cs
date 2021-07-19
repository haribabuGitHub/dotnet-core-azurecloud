namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;    

    public class MaintenanceMode : UtilitiesUIListBase
    {
        #region "Member Variables"
                       
        /// <summary>
        /// IConfiguration Service.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        private readonly int clientId = 0;

        private bool _isDisposed = false;

        private SysSettings m_objSysSetting = null;

        #endregion

        #region Constructor/Destructor

        public MaintenanceMode(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            clientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        ~MaintenanceMode()
        {
            this.DisposeMaintenanceMode();
        }

        public void DisposeMaintenanceMode()
        {
            if (!_isDisposed)
            {
                _isDisposed = true;   
            }
        }

        #endregion

        #region Initialize

        private new void Initialize()
        {
            try
            {
                m_objSysSetting = new SysSettings(ConnectString, clientId, configKeys, connectionStrings);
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
                throw new RMAppException(Globalization.GetString("MaintenanceMode.Initialize.Error", clientId), p_objEx);
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// wrapper method to save all the maintenance mode details.
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <returns></returns>
        public bool SaveMaintModeDetails(XmlDocument p_objXmlIn)
        {
            bool blnResult = false;
            XmlNode objXML ;
            List<int[]> lUsrGrpId = null;            
            string sMaintMode;
            SysSettings objSysSetting;
            try
            {
                lUsrGrpId = new List<int[]>();
                if (m_objSysSetting is null)
                {
                    objSysSetting = new SysSettings(ConnectString, clientId, true, configKeys, connectionStrings);
                }

                objXML = p_objXmlIn.SelectSingleNode("//MaintenanceMode/UnAuthMsg");
                if (objXML is object)
                {
                    SetUnauthUserMsg(objXML.InnerText);
                }

                objXML = p_objXmlIn.SelectSingleNode("//MaintenanceMode/TaskManagerSetting");
                if (objXML is object)
                {
                    SaveParmNameValues("TASK_MNGR_MNTNCE", objXML.InnerText);
                    this.SetTaskManagerActivityStatus(objXML.InnerText);
                }

                objXML = p_objXmlIn.SelectSingleNode("//MaintenanceMode/MaintenanceModeSetting");
                if (objXML is object)
                {
                    sMaintMode = objXML.InnerText;
                    if (SaveParmNameValues("MAINTENANCE_MODE", sMaintMode))
                    {
                        if (string.Compare(sMaintMode, "-1") == 0)
                        {
                            objXML = p_objXmlIn.SelectSingleNode("//MaintenanceMode/AuthUsers");
                            UserGroupID(objXML, ref lUsrGrpId);
                            this.SaveMaintAuthUserGroupList(lUsrGrpId);
                            m_objSysSetting.ResetSettings();                            
                        }
                        else
                        {
                            SaveParmNameValues("TASK_MNGR_MNTNCE", "0");
                            this.SetTaskManagerActivityStatus("-1");
                            m_objSysSetting.ResetSettings();
                        }
                    }
                }

                blnResult = true;
            }
            catch (RMAppException)
            {
                blnResult = false;
                throw;
            }
            catch (Exception p_objEx)
            {
                blnResult = false;
                throw new RMAppException(Globalization.GetString("MaintenanceMode.SetUserGroupIDs.Error", clientId), p_objEx);
            }
            finally
            {                
                if (lUsrGrpId != null)
                {
                    lUsrGrpId.Clear();                    
                }
            }

            return blnResult;
        }

        private void UserGroupID(XmlNode objXML, ref List<int[]> lUsrGrpId)
        {
            if (objXML is object)
            {
                foreach (XmlNode objXmlNodeList in objXML.ChildNodes)
                {
                    lUsrGrpId.Add(new int[] { Conversion.ConvertStrToInteger( objXmlNodeList.InnerText.Split(new string[] {"!~"}, StringSplitOptions.RemoveEmptyEntries)[0]),
                                                                Conversion.ConvertStrToInteger( objXmlNodeList.InnerText.Split(new string[] {"!~"}, StringSplitOptions.RemoveEmptyEntries)[1])});                    

                }
            }
        }

        /// <summary>
        /// Get all the details from the database for maintenance mode.
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <returns></returns>
        public bool GetMaintenanceStatus(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut)
        {
            bool blnSuccess = false;
            XmlElement objXmlRootElem;
            XmlElement objXmlElem;
            XmlNode objXMLNode;
            XmlAttribute objXmlAttr;

            try
            {
                SysSettings objSysSetting = new SysSettings(ConnectString, clientId, true, configKeys, connectionStrings);

                objXMLNode = p_objXmlIn.SelectSingleNode("//MaintenanceMode");
                if (objXMLNode != null)
                {
                    objXmlRootElem = p_objXmlIn.CreateElement("AuthUsers");
                    if (objSysSetting.AuthUserList.Count == 0)
                    {
                        objXmlElem = p_objXmlIn.CreateElement("IDS");
                        objXmlAttr = p_objXmlIn.CreateAttribute("Name");
                        objXmlAttr.Value = "";
                        objXmlElem.Attributes.Append(objXmlAttr);
                        objXmlElem.InnerText = "!~";
                        objXmlRootElem.AppendChild(objXmlElem as XmlNode);
                    }
                    else
                    {
                        foreach (var lAuthUseritem in objSysSetting.AuthUserList)
                        {
                            objXmlElem = p_objXmlIn.CreateElement("IDS");
                            objXmlAttr = p_objXmlIn.CreateAttribute("Name");
                            objXmlAttr.Value = this.GetLoginName(lAuthUseritem.Key.ToString(), lAuthUseritem.Value.ToString());
                            objXmlElem.Attributes.Append(objXmlAttr);
                            objXmlElem.InnerText = lAuthUseritem.Key.ToString() + "!~" + lAuthUseritem.Value.ToString();
                            objXmlRootElem.AppendChild(objXmlElem as XmlNode);
                        }
                    }

                    objXMLNode.AppendChild(objXmlRootElem as XmlNode);

                    objXmlRootElem = p_objXmlIn.CreateElement("MaintenanceModeSetting");
                    objXmlRootElem.InnerText = objSysSetting.RetrieveSystemSettings("MAINTENANCE_MODE"); 

                    objXMLNode.AppendChild(objXmlRootElem as XmlNode);

                    objXmlRootElem = p_objXmlIn.CreateElement("TaskManagerSetting");
                    objXmlRootElem.InnerText = objSysSetting.RetrieveSystemSettings("TASK_MNGR_MNTNCE");

                    objXMLNode.AppendChild(objXmlRootElem as XmlNode);

                    objXmlRootElem = p_objXmlIn.CreateElement("UnAuthMsg");
                    objXmlRootElem.InnerText = objSysSetting.UnAuthUserMsg;

                    objXMLNode.AppendChild(objXmlRootElem as XmlNode);

                    p_objXmlOut = p_objXmlIn;
                    blnSuccess = true;
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MaintenanceMode.GetMaintenanceStatus.Error", clientId), p_objEx);
            }
           
            return blnSuccess;
        }

        #endregion

        #region Private Methods       

        /// <summary>
        /// Get the login name to display in the User ListBox
        /// </summary>
        /// <param name="p_sUserId"></param>
        /// <param name="p_sGroupId"></param>
        /// <returns></returns>
        private string GetLoginName(string p_sUserId, string p_sGroupId)
        {
            StringBuilder sSql;
            StringBuilder sSql1;
            DbReader objDbRdr;
            string sLoginName = string.Empty;
            Dictionary<string, object> sqlParameters;

            try
            {
                sSql = new StringBuilder();
                sqlParameters = new Dictionary<string, object>();

                if (string.Compare(p_sUserId, "0") != 0)
                {
                    sqlParameters.Add("UserId", p_sUserId);
                    sSql.Append(" SELECT DISTINCT USER_TABLE.LAST_NAME, USER_TABLE.FIRST_NAME, USER_DETAILS_TABLE.LOGIN_NAME ");
                    sSql.Append(" FROM USER_TABLE, USER_DETAILS_TABLE WHERE USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID ");
                    sSql.Append(" AND USER_TABLE.USER_ID = ~UserId~ ");

                    using (objDbRdr = DbFactory.ExecuteReader(connectionStrings.RMXSecurity, sSql.ToString(), sqlParameters))
                    {
                        if (objDbRdr != null && objDbRdr.Read())
                        {
                            sLoginName = $"{objDbRdr.GetString("LAST_NAME")}, {objDbRdr.GetString("FIRST_NAME")}(Login Name: {objDbRdr.GetString("LOGIN_NAME")})";
                        }
                    }
                }
                if (string.Compare(p_sGroupId, "0") != 0)
                {
                    sSql1 = new StringBuilder();
                    sqlParameters.Clear();
                    sqlParameters.Add("GroupId", p_sGroupId);
                    sSql1.Append(" SELECT GROUP_NAME FROM USER_GROUPS ");
                    sSql1.Append(" WHERE GROUP_ID = ~GroupId~ ");
                    
                    using (objDbRdr = DbFactory.ExecuteReader(ConnectString, sSql1.ToString(), sqlParameters))
                    {
                        if (objDbRdr != null && objDbRdr.Read())
                        {
                            sLoginName = objDbRdr.GetString("GROUP_NAME");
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
                throw new RMAppException(Globalization.GetString("MaintenanceMode.GetLoginName.Error", clientId), p_objEx);
            }
            
            return sLoginName;
        }
        
        /// <summary>
        /// Saves the users / group id's to MAINTENANCE_AUTH_USER
        /// </summary>
        /// <param name="p_iAuthUserGroup">User/Group ID to insert</param>
        /// <returns></returns>
        private void SaveMaintAuthUserGroupList(List<int[]> p_iAuthUserGroup)
        {
            DbWriter writer;            

            try
            {
                if (p_iAuthUserGroup.Count > 0)
                    this.DeleteMaintAuthUserGroupList();
                writer = DbFactory.GetDbWriter(ConnectString);

                foreach (var lListItem in p_iAuthUserGroup)
                {

                    writer.Tables.Add("MAINTENANCE_AUTH_USER");
                    writer.Fields.Add("USER_ID", lListItem[0]);
                    writer.Fields.Add("GROUP_ID", lListItem[1]);
                    writer.Execute();
                    writer.Reset(true);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MaintenanceMode.SaveMaintAuthUserGroupList.Error", clientId), p_objEx);
            }
        }

        /// <summary>
        /// Save the unauthorized user message
        /// </summary>
        /// <param name="p_sUnauthMsr"></param>
        /// <returns></returns>
        private void SetUnauthUserMsg(string p_sUnauthMsr)
        {
            StringBuilder sSql;
            int iRowsAffected;

            try
            {
                sSql = new StringBuilder();
                sSql.AppendFormat(" UPDATE MAINTENANCE_UNAUTH_MSG SET CUSTOM_MESSAGE = '{0}' ", p_sUnauthMsr.Replace("'", "''"));
                sSql.Append(" WHERE MAINT_UNAUTH_ID = 1 ");

                iRowsAffected = DbFactory.ExecuteNonQuery(ConnectString, sSql.ToString());                                  
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MaintenanceMode.SetUnauthUserMsg.Error", clientId), p_objEx);
            }
        }

        /// <summary>
        /// Changes the status of task in the Task Database as required
        /// </summary>
        /// <param name="p_sTaskStatus"></param>
        /// <returns></returns>
        private void SetTaskManagerActivityStatus(string p_sTaskStatus)
        {
            StringBuilder sSql;

            try
            {
                if (string.Compare(p_sTaskStatus, "-1") == 0)
                {
                    sSql = new StringBuilder();
                    sSql.Append(" UPDATE TM_SCHEDULE SET SCHEDULE_STATE = 1 WHERE SCHEDULE_STATE = 10 ");
                                        
                    DbFactory.ExecuteNonQuery(connectionStrings.TaskManagerDataSource, sSql.ToString());

                    sSql = new StringBuilder();
                    sSql.Append(" UPDATE TM_JOBS SET JOB_STATE_ID = 1 WHERE JOB_STATE_ID = 10 ");

                    DbFactory.ExecuteNonQuery(connectionStrings.TaskManagerDataSource, sSql.ToString());
                }
                else
                {
                    sSql = new StringBuilder();
                    sSql.Append(" UPDATE TM_SCHEDULE SET SCHEDULE_STATE = 10 WHERE SCHEDULE_STATE = 1 ");

                    DbFactory.ExecuteNonQuery(connectionStrings.TaskManagerDataSource, sSql.ToString());
                    sSql = new StringBuilder();

                    sSql.Append(" UPDATE TM_JOBS SET JOB_STATE_ID = 10 WHERE JOB_STATE_ID = 1 ");

                    DbFactory.ExecuteNonQuery(connectionStrings.TaskManagerDataSource, sSql.ToString());

                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MaintenanceMode.SetTaskManagerActivityStatus.Error", clientId), p_objEx);
            }
        }

        /// <summary>
        /// Deletes the MAINTENANCE_AUTH_USER table
        /// </summary>
        /// <returns></returns>
        private void DeleteMaintAuthUserGroupList()
        {
            StringBuilder sSql;
            int iRowsAffected;
           
            try
            {
                sSql = new StringBuilder();
                sSql.Append(" DELETE MAINTENANCE_AUTH_USER ");

                iRowsAffected = DbFactory.ExecuteNonQuery(ConnectString, sSql.ToString());                
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MaintenanceMode.SaveMaintAuthUserGroupList.Error", clientId), p_objEx);
            }           
        }

        /// <summary>
        /// Saves the value in PARMS_NAME_VALUE table
        /// </summary>
        /// <param name="p_sParamName"></param>
        /// <param name="p_sParamValue"></param>
        /// <returns></returns>
        private bool SaveParmNameValues(string p_sParamName, string p_sParamValue)
        {
            bool blnResult = false;
            StringBuilder sSql = null;
            int iRowsAffected;
            try
            {
                sSql = new StringBuilder();
                sSql.AppendFormat("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '{0}' WHERE PARM_NAME = '{1}'", p_sParamValue, p_sParamName);

                iRowsAffected = DbFactory.ExecuteNonQuery(ConnectString, sSql.ToString());
                if (iRowsAffected > 0)
                    blnResult = true;
            }
            catch (RMAppException)
            {
                blnResult = false;
                throw;
            }
            catch (Exception p_objEx)
            {
                blnResult = false;
                throw new RMAppException(Globalization.GetString("MaintenanceMode.SaveParmNameValues.Error", clientId), p_objEx);
            }
            finally
            {
                if (sSql != null)
                {
                    sSql.Remove(0, sSql.Length);
                }
            }

            return blnResult;
        }       

        #endregion
    }
}
