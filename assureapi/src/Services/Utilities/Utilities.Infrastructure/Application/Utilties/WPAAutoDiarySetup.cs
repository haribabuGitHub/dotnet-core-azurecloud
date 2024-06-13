using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Settings;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Xml;
using Claims.Models;
using Microsoft.AspNetCore.Hosting;


namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   WPA Auto Diary Setup Wizard Form 
    /// </summary>
    public class WpaAutoDiarySetup
    {
        public static Dictionary<string, Dictionary<string, string>> XFilters { get; set; } = null;

        public static Dictionary<string, Dictionary<string, string>> Filters
        {
            get
            {
                if (XFilters == null)
                {
                    XFilters = new Dictionary<string, Dictionary<string, string>>();
                }

                return XFilters;
            }
        }
        /// <summary>
        /// Info setting Object
        /// </summary>
        private InfoSetting objInfoSet;

        /// <summary>
        /// Database type
        /// </summary>
        private readonly int m_iDbType = 0;

        /// <summary>
        /// Info definition Object
        /// </summary>
        private InfoDefinition objInfoDef;

        /// <summary>
        /// Private variable for connection string
        /// </summary>
        readonly string m_sConnStr;

        /// <summary>
        /// Dsn Id
        /// </summary>
        readonly int m_iDsnId = 0;
        private readonly int m_iClientId = 0;
        
        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="p_sUser">User Name</param>
        /// <param name="p_sPwd">Password</param>
        /// <param name="p_sDsn">Dsn Name</param>
        public WpaAutoDiarySetup(string p_sUser, string p_sPwd, string p_sDsn, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, UserLogin userLogin)
        {
            UserLogin objUserLogin;
            objInfoSet = new InfoSetting();
            objInfoDef = new InfoDefinition();
            m_iClientId = p_iClientId;
            objUserLogin = userLogin;
            m_sConnStr = objUserLogin.objRiskmasterDatabase.ConnectionString;
            m_iDbType = (int)objUserLogin.objRiskmasterDatabase.DbType;
            m_iDsnId = objUserLogin.objRiskmasterDatabase.DataSourceId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;

        }

        struct MultiParamStruct
        {
            public int iPtr;
            public int iFilterNum;
            public int iNumFilters;
            public int iDbType;
            public bool bEnd;
            public string sKeyWord;
            public bool bUseEnhPolforGL;
            public bool bUseEnhPolforAL;
            public bool bUseEnhPolforPC;
            public bool bUseEnhPolforWC;
        }

        struct MultiParamsStruct
        {
            public int iRowId;
            public int iDefIndex;
            public int iSendCreate;
            public int iSendUpdate;
            public int iSendAdj;
            public int iRecurringdays;
            public int iSendAdjSupervisor;

            public int iSendNotifyDys;
            public int iRouteDays;
            public int iPriority;
            public int iTaskEst;
            public int iTaskEstTyp;
            public int iTimBillable;
            public int iExpSchedule;
            public int iExpEmail;
            public int iBstPracId;
            public int iDueDays;
            public int iSendSupFlds;
            public int iSecurityMgmtRelationship;
            public int iEscalate_Highestlevel;
            public string sAutoName;
            public string sDefName;
            public string sInstruct;
            public string sProcDt;
            public string sSendSupName;
           
        }

        private static void GetEscalateHighestLevel(InfoSetting objInfoSet, XmlElement objElm)
        {
            switch (objInfoSet.Escalate_Highest_Level.ToString())
            {
                case "1":
                    objElm.InnerText = "1";
                    break;
                case "-1":
                    objElm.InnerText = "1";
                    break;
                case "2":
                    objElm.InnerText = "2";
                    break;
                case "3":
                    objElm.InnerText = "3";
                    break;
                case "4":
                    objElm.InnerText = "4";
                    break;
                default:
                    objElm.InnerText = "0";
                    break;
            }
        }

        /// <summary>
        /// Gets the xml structure with data for the first step of the wizard
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml document structure</param>
        /// <returns>Xml document with data and its structure for UI</returns>
        public XmlDocument Get(XmlDocument p_objXmlDoc, IWebHostEnvironment hosting)
        {
            XmlElement objDefElm = null;
            XmlElement objElm = null;
            int iDefId = 0;
            XmlElement objElementTemp = null;
            try
            {

                objDefElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DefId");
                if (objDefElm != null)
                    iDefId = Conversion.ConvertStrToInteger(objDefElm.InnerText);

                if (iDefId > 0)
                    LoadInfoSet(p_objXmlDoc, iDefId, hosting);

                if (objInfoSet.Index <= 0)
                    LoadInfoDef(p_objXmlDoc, -1, hosting);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DiaryTemplate/level[@value='" + objInfoSet.Index + "']");

                if (objElm != null)
                {
                    objElementTemp = (XmlElement)p_objXmlDoc.SelectSingleNode("//DiaryTemplate");
                    objElementTemp.SetAttribute("selectedid", objElm.GetAttribute("value"));
                    objElm.SetAttribute("selected", "1");
                }

                Getxmlvalue(p_objXmlDoc);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Escalate_Highestlevel");
                if (objElm != null)
                {
                    GetEscalateHighestLevel(objInfoSet, objElm);
                }

                CreateElementone(iDefId, ref p_objXmlDoc);

                return p_objXmlDoc;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WPAAutoDiarySetup.Get.Error", m_iClientId), p_objEx);
            }

        }

        private void Getxmlvalue(XmlDocument p_objXmlDoc)
        {
            XmlElement objElm = null;
            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DiaryName");
                if (objElm != null)
                { 
                objElm.InnerText = objInfoSet.Name; 
                }
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//PriorityLevel");
                if (objElm != null)
                {
                    objElm.SetAttribute("selectedid", objInfoSet.Priority.ToString());
                }
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Recurringflag");
                if (objElm != null)
                {
                    objElm.InnerText=objInfoSet.RecurringDiary.ToString().ToLower();
                }
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DefIndex");
                if (objElm != null)
                {
                objElm.InnerText = objInfoSet.Index.ToString();
                }
                 objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//NoOfDays");
                if (objElm != null)
                {
                 objElm.InnerText = objInfoSet.iDueDays.ToString();
                }

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Security_Mgmt_Relationship");
                if (objElm != null)
                {
                    objElm.InnerText = (objInfoSet.Security_Mgmt_Relationship.ToString() == "1" || objInfoSet.Security_Mgmt_Relationship.ToString() == "-1") ? "1" : "0";

                }


        }

        private void CreateElementone(int iDefId, ref XmlDocument p_objXmlDoc)
        {
            XmlElement objAvlFltrs = (XmlElement)p_objXmlDoc.SelectSingleNode("//Filters/AvlFilters");
            for (int iCtr = 0; iCtr <= objInfoDef.NumFilters - 1; iCtr++)
            {
                XmlElement objNewElm = p_objXmlDoc.CreateElement("level");
                objNewElm.SetAttribute("templateid", objInfoDef.FilterDef[iCtr].TemplateId.ToString());
                objNewElm.SetAttribute("id", objInfoDef.FilterDef[iCtr].ID.ToString());
                objNewElm.SetAttribute("name", objInfoDef.FilterDef[iCtr].Name);
                if(objInfoDef.FilterDef[iCtr].Recurrautodiaryflag!=null)
                { objNewElm.SetAttribute("recurrflag", objInfoDef.FilterDef[iCtr].Recurrautodiaryflag); }
                objNewElm.SetAttribute("SQLFill", objInfoDef.FilterDef[iCtr].SQLFill);
                objNewElm.SetAttribute("FilterType", objInfoDef.FilterDef[iCtr].FilterType.ToString());
                if (objInfoDef.FilterDef[iCtr].DefValue != null)
                    objNewElm.SetAttribute("DefValue", objInfoDef.FilterDef[iCtr].DefValue.ToString());
                else
                    objNewElm.SetAttribute("DefValue", string.Empty);

                if (!string.IsNullOrEmpty(objInfoDef.FilterDef[iCtr].Database))
                    objNewElm.SetAttribute("Database", objInfoDef.FilterDef[iCtr].Database.ToString());
                else
                    objNewElm.SetAttribute("Database", string.Empty);

                objAvlFltrs.AppendChild(objNewElm);
            }

            CreateElement(ref p_objXmlDoc, iDefId);
        }

        private void CheckUser(DataSet objDs, string flag, XmlElement objElm, string userObject, string userIdPath, string userNamePath, ref XmlDocument p_objXmlDoc)
        {
            string[] arrStrng = null;
            string sTempId = string.Empty;
            string sTempName = string.Empty;
            arrStrng = userObject.Split(',');
            for (int iCtr = 0; iCtr <= arrStrng.Length - 2; iCtr++)
            {

                objDs.Tables[0].DefaultView.RowFilter = "DSNID = " + m_iDsnId + " AND USER_ID=" + arrStrng[iCtr];
                if (objDs.Tables[0].DefaultView.Count > 0)
                {
                    string sSQL = "SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME " +
                " FROM USER_DETAILS_TABLE,USER_TABLE" +
                " WHERE USER_DETAILS_TABLE.DSNID = " + m_iDsnId + " AND USER_DETAILS_TABLE.USER_ID=" + arrStrng[iCtr] +
                    " AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID";
                    GetUserName(sSQL, out string userName);

                    sTempName = $"{sTempName}{objDs.Tables[0].DefaultView[0]["LOGIN_NAME"]}|";
                    XmlElement objNewElm = p_objXmlDoc.CreateElement("level");
                    objNewElm.SetAttribute("id", arrStrng[iCtr]);
                    sTempId = $"{sTempId}{arrStrng[iCtr]}|";
                    objNewElm.SetAttribute("type", flag);
                    objNewElm.SetAttribute("username", userName);
                    objNewElm.SetAttribute("usertype", "user");
                    objNewElm.SetAttribute("name", objDs.Tables[0].DefaultView[0]["LOGIN_NAME"].ToString());
                    objElm.AppendChild(objNewElm);
                }

            }
            if (sTempId.Length > 0)
                sTempId = sTempId.Substring(0, sTempId.Length - 1);
            if (sTempName.Length > 0)
                sTempName = sTempName.Substring(0, sTempName.Length - 1);

            ((XmlElement)p_objXmlDoc.SelectSingleNode(userIdPath)).InnerText = sTempId;
            ((XmlElement)p_objXmlDoc.SelectSingleNode(userNamePath)).InnerText = sTempName;
        }

        private void GetUserName(string sSQL, out string userName)
        {
            userName = string.Empty;
            using (DbConnection objConn = DbFactory.GetDbConnection(connectionStrings.RMXSecurity))
            {
                objConn.Open();
                using (DbReader objRdr = objConn.ExecuteReader(sSQL))
                {
                    if (objRdr.Read())
                    {
                        string lastName = objRdr.GetString("LAST_NAME");
                        string firstName = objRdr.GetString("FIRST_NAME");
                        if (lastName != "")
                        {
                            userName = lastName + ", " + firstName;
                        }
                        else
                        {
                            userName = firstName;
                        }


                    }
                }
            }
        }

        private static void CheckGroup(DataSet objDsGroups, string flag, XmlElement objElm, string groupObject, string groupIdPath, string groupNamePath, ref XmlDocument p_objXmlDoc)
        {
            string[] arrStrng = null;
            XmlElement objNewElm = null;
            string sTempId = string.Empty;
            string sTempName = string.Empty;
            arrStrng = groupObject.Split(',');
            for (int iCtr = 0; iCtr <= arrStrng.Length - 2; iCtr++)
            {
                objDsGroups.Tables[0].DefaultView.RowFilter = "GROUP_ID=" + arrStrng[iCtr];
                objNewElm = p_objXmlDoc.CreateElement("level");
                objNewElm.SetAttribute("id", arrStrng[iCtr]);
                objNewElm.SetAttribute("usertype", "group");
                objNewElm.SetAttribute("type", flag);
                if (objDsGroups.Tables[0].DefaultView.Count > 0)
                {

                    sTempId = $"{sTempId}{arrStrng[iCtr]}|";

                    objNewElm.SetAttribute("name", objDsGroups.Tables[0].DefaultView[0]["GROUP_NAME"].ToString());
                    sTempName = $"{sTempName}{objDsGroups.Tables[0].DefaultView[0]["GROUP_NAME"]}|";
                }
                objElm.AppendChild(objNewElm);
            }
            if (sTempId.Length > 0)
                sTempId = sTempId.Substring(0, sTempId.Length - 1);
            if (sTempName.Length > 0)
                sTempName = sTempName.Substring(0, sTempName.Length - 1);

            ((XmlElement)p_objXmlDoc.SelectSingleNode(groupIdPath)).InnerText = sTempId;
            ((XmlElement)p_objXmlDoc.SelectSingleNode(groupNamePath)).InnerText = sTempName;
        }


        private void CreateXMLDoc(ref XmlDocument p_objXmlDoc)
        {
            string sSecDsn = connectionStrings.RMXSecurity;
            XmlElement objElm = null;

            using (DataSet objDs = DbFactory.GetDataSet(sSecDsn, "SELECT * FROM USER_DETAILS_TABLE", m_iClientId))
            {
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/SendUsers");
                if (objInfoSet.SendUsers != null)
                {
                    CheckUser(objDs, "1", objElm, objInfoSet.SendUsers, "//SendDiariesTo/SendUsersIdList", "//SendDiariesTo/SendUsersNameList", ref p_objXmlDoc);
                }


                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UsersNotified/UsersNotifiedLevelList");
                if (objInfoSet.NotifyUsers != null)
                {
                    CheckUser(objDs, "2", objElm, objInfoSet.NotifyUsers, "//UsersNotified/UsersNotifiedIdList", "//UsersNotified/UsersNotifiedNameList", ref p_objXmlDoc);
                }


                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UsersRouted/UsersRoutedLevels");
                if (objInfoSet.RouteUsers != null)
                {
                    CheckUser(objDs, "3", objElm, objInfoSet.RouteUsers, "//UsersRouted/UsersRoutedIdList", "//UsersRouted/UsersRoutedNameList",  ref p_objXmlDoc);
                }
            }

            using (DataSet objDsGroups = DbFactory.GetDataSet(m_sConnStr, "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS", m_iClientId))
            {
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/SendGroups");
                if (objInfoSet.SendGroups != null)
                {
                    CheckGroup(objDsGroups, "4", objElm, objInfoSet.SendGroups, "//SendDiariesTo/SendGroupsIdList", "//SendDiariesTo/SendGroupsNameList", ref p_objXmlDoc);
                }

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/GroupsNotified");
                if (objInfoSet.NotifyGroups != null)
                {
                    CheckGroup(objDsGroups, "5", objElm, objInfoSet.NotifyGroups, "//SendDiariesTo/GroupsNotifiedIdList", "//SendDiariesTo/GroupsNotifiedNameList", ref p_objXmlDoc);
                }

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/GroupsRouted");
                if (objInfoSet.RouteGroups != null)
                {
                    CheckGroup(objDsGroups, "6", objElm, objInfoSet.RouteGroups, "//SendDiariesTo/GroupsRoutedIdList", "//SendDiariesTo/GroupsRoutedNameList", ref p_objXmlDoc);
                }
            }
        }

        private static void NextSibling(XmlNode node, ref bool bLastItemRequired, ref string sPrevious, ref Dictionary<string, string> temp)
        {

            if (node.NextSibling != null)
            {
                bLastItemRequired = false;
                Dictionary<string, string> temp2 = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kv in temp)
                {
                    temp2.Add(kv.Key, kv.Value);
                }
                Filters.Add(sPrevious, temp2);
                temp.Clear();
                temp.Add(node.Attributes["id"].Value, node.Attributes["SQLFill"].Value);
            }
            else
            {
                bLastItemRequired = false;
                Dictionary<string, string> temp2 = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kv in temp)
                {
                    temp2.Add(kv.Key, kv.Value);
                }
                Filters.Add(sPrevious, temp2);
            }
        }

        private void XmlNodeList(ref XmlDocument p_objXmlDoc, out string sPrevious, out bool bLastItemRequired, out Dictionary<string, string> temp)
        {
            sPrevious = string.Empty;
            bLastItemRequired = false;
            FillSuppCombo(ref p_objXmlDoc);
            XmlNodeList xmlNodeList = p_objXmlDoc.SelectNodes("//Filters/*/level");
            temp = new Dictionary<string, string>();

            foreach (XmlNode node in xmlNodeList)
            {
                if (!Filters.ContainsKey(node.Attributes["templateid"].Value))
                {
                    if (!temp.ContainsKey(node.Attributes["id"].Value))
                    {
                        temp.Add(node.Attributes["id"].Value, node.Attributes["SQLFill"].Value);
                        bLastItemRequired = true;
                    }
                    else
                    {
                        NextSibling(node, ref bLastItemRequired, ref sPrevious, ref temp);
                    }
                    sPrevious = node.Attributes["templateid"].Value;
                    node.Attributes["SQLFill"].Value = string.Empty;
                }
            }
        }

        private void CreateElementActivities(ref XmlDocument p_objXmlDoc)
        {
            string[] arrStrng = null;
            XmlElement objNewElm = null;
            XmlElement objElm = null;
            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//WorkActivity/WorkActivityLevelList");
            if (objInfoSet.Activities != null)
            {
                string sTempId = string.Empty;
                string sTempName = string.Empty;
                arrStrng = objInfoSet.Activities.Split(',');
                for (int iCtr = 0; iCtr <= arrStrng.Length - 2; iCtr++)
                {
                    objNewElm = p_objXmlDoc.CreateElement("level");
                    objNewElm.SetAttribute("id", arrStrng[iCtr].Substring(0, arrStrng[iCtr].IndexOf("|")));
                    sTempId = $"{sTempId}{arrStrng[iCtr].Substring(0, arrStrng[iCtr].IndexOf("|"))}|";
                    objNewElm.SetAttribute("name", arrStrng[iCtr].Substring(arrStrng[iCtr].IndexOf("|") + 1, arrStrng[iCtr].Length - arrStrng[iCtr].IndexOf("|") - 1));
                    sTempName = $"{sTempName}{arrStrng[iCtr].Substring(arrStrng[iCtr].IndexOf("|") + 1, arrStrng[iCtr].Length - arrStrng[iCtr].IndexOf("|") - 1)}|";
                    objElm.AppendChild(objNewElm);
                }
                if (sTempId.Length > 0)
                    sTempId = sTempId.Substring(0, sTempId.Length - 1);
                if (sTempName.Length > 0)
                    sTempName = sTempName.Substring(0, sTempName.Length - 1);
                ((XmlElement)p_objXmlDoc.SelectSingleNode("//WorkActivityIdList")).InnerText = sTempId;
                ((XmlElement)p_objXmlDoc.SelectSingleNode("//WorkActivityNameList")).InnerText = sTempName;
            }
            CreateXMLDoc(ref p_objXmlDoc);

        }

        private void CreateElementobjSec(ref XmlDocument p_objXmlDoc)
        {
            XmlElement objElm = null;
            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//NotificationDays");
            if (objElm != null)
                objElm.InnerText = objInfoSet.NotifyDays.ToString();

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UsersRouted/ReRoutedDays");
            if (objElm != null)
                objElm.InnerText = objInfoSet.RouteDays.ToString();

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//EstTime");
            if (objElm != null)
                objElm.InnerText = objInfoSet.TaskEst.ToString();

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//MinsHrs");
            if (objElm != null)
                objElm.InnerText = objInfoSet.TaskEstType.ToString();
            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ExportToEmailFlag");
            if (objElm != null)
            {
                objElm.InnerText = objInfoSet.ExportEmail.ToString();
            }
            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//TimeAssoFlag");
            if (objElm != null)
                objElm.InnerText = objInfoSet.TimeBillable.ToString();

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Instruction");
            if (objElm != null)
                objElm.InnerText = objInfoSet.Instruct;

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DiaryDate");
            if (objElm != null)
                objElm.InnerText = objInfoSet.ProcessDate;
            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/AdjAssigSupervisor");
            if (objElm != null)
            {
                objElm.InnerText = (objInfoSet.SendAdjSupervisor.ToString() == "1" || objInfoSet.SendAdjSupervisor.ToString() == "-1") ? "1" : "0";

            }
        }


        private void CreateElementobj(ref XmlDocument p_objXmlDoc)
        {
            XmlElement objElm = null;
            CreateElementActivities(ref p_objXmlDoc);

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/UserCreated");
            if (objElm != null)
            {
                objElm.InnerText = (objInfoSet.SendCreate.ToString() == "1" || objInfoSet.SendCreate.ToString() == "-1") ? "1" : "0";

            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UserModified");
            if (objElm != null)
            {
                objElm.InnerText = (objInfoSet.SendUpdate.ToString() == "1" || objInfoSet.SendUpdate.ToString() == "-1") ? "1" : "0";

            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/AdjAssig");
            if (objElm != null)
            {
                objElm.InnerText = (objInfoSet.SendAdj.ToString() == "1" || objInfoSet.SendAdj.ToString() == "-1") ? "1" : "0";
            }
               
              CreateElementobjSec(ref p_objXmlDoc);
        }

        private void CreateSelFltrs(ref XmlDocument p_objXmlDoc)
        {
            XmlElement objSelFltrs = (XmlElement)p_objXmlDoc.SelectSingleNode("//Filters/SelectedFilters");
            for (int iCtr = 0; iCtr <= objInfoSet.NumFilters - 1; iCtr++)
            {
                XmlElement objFltrElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Filters/AvlFilters/level[@id='" + objInfoSet.FilterSet[iCtr].Number + "']");
                if (objFltrElm != null)
                {
                    XmlElement objNewElm = p_objXmlDoc.CreateElement("level");
                    objNewElm.SetAttribute("id", objFltrElm.GetAttribute("id"));
                    objNewElm.SetAttribute("templateid", objInfoSet.Index.ToString());
                    objNewElm.SetAttribute("name", objFltrElm.GetAttribute("name"));
                    objNewElm.SetAttribute("number", objInfoSet.FilterSet[iCtr].Number.ToString());
                    objNewElm.SetAttribute("data", objInfoSet.FilterSet[iCtr].Data.ToString());
                    objNewElm.SetAttribute("SQLFill", objFltrElm.GetAttribute("SQLFill"));
                    objNewElm.SetAttribute("FilterType", objFltrElm.GetAttribute("FilterType"));
                    objNewElm.SetAttribute("DefValue", objFltrElm.GetAttribute("DefValue"));

                    if (objFltrElm.HasAttribute("Database"))
                        objNewElm.SetAttribute("Database", objFltrElm.GetAttribute("Database"));
                    else
                        objNewElm.SetAttribute("Database", string.Empty);

                    objSelFltrs.AppendChild(objNewElm);
                }
            }
        }

        private void CreateElement(ref XmlDocument p_objXmlDoc, int iDefId)
        {
            XmlElement objElm = null;
            if (iDefId > 0)
            {

                CreateSelFltrs(ref p_objXmlDoc);

                CreateElementobj(ref p_objXmlDoc);
            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/EventSuppUser");
            if (objElm != null)
            {
                objElm.InnerText = (objInfoSet.SendSuppField == -1 || objInfoSet.SendSuppField == 1) ? "1" : "0";

            }

            string sPrevious = string.Empty;
            XmlNodeList(ref p_objXmlDoc, out sPrevious, out bool bLastItemRequired, out Dictionary<string, string> temp);

            objElm = p_objXmlDoc.SelectSingleNode("//Filters/*/level") as XmlElement;

            if (objElm != null && objElm.HasAttribute("templateid") && bLastItemRequired)
            {

                Dictionary<string, string> temp4 = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kv in temp)
                {
                    temp4.Add(kv.Key, kv.Value);
                }
                Filters.Add(sPrevious, temp4);

            }
        }

        private void SaveobjElements(ref MultiParamsStruct multiparameters, ref XmlDocument p_objXmlDoc)
        {
            XmlElement objElm = null;
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//NotificationDays");
                if (objElm != null)
                    multiparameters.iSendNotifyDys = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//UsersRouted/ReRoutedDays");
                if (objElm != null)
                    multiparameters.iRouteDays = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//PriorityLevel");
                if (objElm != null)
                    multiparameters.iPriority = Conversion.ConvertStrToInteger(objElm.GetAttribute("selectedid"));

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//EstTime");
                if (objElm != null)
                    multiparameters.iTaskEst = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//MinsHrs");
                if (objElm != null)
                    multiparameters.iTaskEstTyp = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//TimeAssoFlag");
                if (objElm != null)
                    multiparameters.iTimBillable = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ExportToEmailFlag");
                if (objElm != null)
                    multiparameters.iExpEmail = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Instruction");
                if (objElm != null)
                    multiparameters.sInstruct = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DiaryDate");
                if (objElm != null)
                    multiparameters.sProcDt = Conversion.GetDate(objElm.InnerText);
                if (multiparameters.iRowId == 0)
                    multiparameters.iBstPracId = 0;

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/EventSuppUser");
                if (objElm != null)
                    multiparameters.iSendSupFlds = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/SuppField");
                if (objElm != null)
                    multiparameters.sSendSupName = objElm.GetAttribute("selectedname");

                if (multiparameters.iRowId == 0)
                {
                    multiparameters.iRowId = Claims.Common.Utilities.GetNextUID(m_sConnStr, "WPA_AUTO_SET", m_iClientId);
                }
        }

        private void SaveobjElement(ref MultiParamsStruct multiparameters, ref XmlDocument p_objXmlDoc)
        {
            XmlElement objElm = null;
            try
            {
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DefId");
                if (objElm != null)
                    multiparameters.iRowId = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DiaryName");
                if (objElm != null)
                    multiparameters.sAutoName = objElm.InnerText;
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Recurringflag");
                if (objElm != null && objElm.InnerText=="True")
                {
                    multiparameters.iRecurringdays = 1;
                }
                    

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DiaryTemplate");
                if (objElm != null)
                {
                    multiparameters.sDefName = objElm.GetAttribute("selectedname");
                    multiparameters.iDefIndex = Conversion.ConvertStrToInteger(objElm.Attributes["selectedid"].Value);
                }

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Security_Mgmt_Relationship");
                if (objElm != null)
                    multiparameters.iSecurityMgmtRelationship = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Escalate_Highestlevel");
                if (objElm != null)
                    multiparameters.iEscalate_Highestlevel = Conversion.ConvertStrToInteger(objElm.InnerText);
                

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//NoOfDays");
                if (objElm != null)
                    multiparameters.iDueDays = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/UserCreated");
                if (objElm != null)
                    multiparameters.iSendCreate = Conversion.ConvertStrToInteger(objElm.InnerText);
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/UserModified");
                if (objElm != null)
                    multiparameters.iSendUpdate = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/AdjAssig");
                if (objElm != null)
                    multiparameters.iSendAdj = Conversion.ConvertStrToInteger(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/AdjAssigSupervisor");
                if (objElm != null)
                    multiparameters.iSendAdjSupervisor = Conversion.ConvertStrToInteger(objElm.InnerText);

                SaveobjElements(ref multiparameters, ref p_objXmlDoc);

            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WPAAutoDiarySetup.Save.Err", m_iClientId), p_objEx);
            }
        }


        /// <summary>
        /// Saves the data for autodiary wizard
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml document with data to be saved</param>
        /// <returns>Saved xml document</returns>
        public XmlDocument Save(XmlDocument p_objXmlDoc)
        {
            DbTransaction objTran = null;
            string[] arrIds;
            string[] arrNames;
            MultiParamsStruct multiparameters = new MultiParamsStruct
            {
                iRowId = 0,
                iDefIndex = 0,
                iSendCreate = 0,
                iSendUpdate = 0,
                iSendAdj = 0,

                iSendAdjSupervisor = 0,
                iRecurringdays = 0,
                iSendNotifyDys = 0,
                iRouteDays = 0,
                iPriority = 0,
                iTaskEst = 0,
                iTaskEstTyp = 0,
                iTimBillable = 0,
                iExpSchedule = 0,
                iExpEmail = 0,
                iBstPracId = 0,
                iDueDays = 0,
                iSendSupFlds = 0,
                iSecurityMgmtRelationship = 0,
                iEscalate_Highestlevel = 0,
                sAutoName = "",
                sDefName = "",
                
                sInstruct = "",
                sProcDt = "",
                sSendSupName = ""
            };
            XmlNodeList objNodLst;
            DbCommand objCommand;
            try
            {
                SaveobjElement(ref multiparameters, ref p_objXmlDoc);
                using (DbConnection objConn = DbFactory.GetDbConnection(m_sConnStr))
                {
                    objConn.Open();
                    objCommand = objConn.CreateCommand();
                    objCommand.CommandText = "DELETE FROM WPA_AUTO_SET WHERE AUTO_ROW_ID = " + multiparameters.iRowId;
                    objCommand.ExecuteNonQuery();

                    string strSQL = string.Empty;
                    Dictionary<string, object> dictParams = new Dictionary<string, object>();
                    using (DbConnection objCon = DbFactory.GetDbConnection(m_sConnStr))
                    {
                        strSQL = string.Format("INSERT INTO WPA_AUTO_SET (AUTO_ROW_ID, AUTO_NAME, DEF_NAME, DEF_INDEX," +
                       "SEND_CREATED, SEND_UPDATED, SEND_ADJUSTER,SEND_ADJUSTER_SUPERVISOR, NOTIFICATION_DAYS, ROUTE_DAYS, PRIORITY, TASK_ESTIMATE," +
                       "TASK_EST_TYPE, TIME_BILLABLE_FLAG, EXPORT_SCHEDULE, INSTRUCTIONS, PROCESS_DATE, BEST_PRACT_ID, DUE_DAYS, " +
                       "SEND_SUPPFIELD, SEND_SUPPFIELDNAME,SECURITY_MGMT_RELATIONSHIP,ESCALATE_HIGHEST_LEVEL,EXPORT_EMAIL) VALUES("
                       + "{0},{1},{2},{3},"
                       + "{4},{5},{6},{7},{8},{9},{10},{11},"
                       + "{12},{13},{14},{15},{16},{17},{18},"
                       + "{19},{20},{21},{22},{23})",
                       "~iRowId~", "~sAutoName~", "~sDefName~", "~iDefIndex~", "~iSendCreate~", "~iSendUpdate~", "~iSendAdj~", "~iSendAdjSupervisor~",
                       "~iSendNotifyDys~", "~iRouteDays~", "~iPriority~", "~iTaskEst~", "~iTaskEstTyp~", "~iTimBillable~", "~iExpSchedule~", "~sInstruct~",
                       "~sProcDt~", "~iBstPracId~", "~iDueDays~", "~iSendSupFlds~", "~sSendSupName~", "~iSecurityMgmtRelationship~", "~iEscalate_Highestlevel~", " ~iExpEmail~");

                        dictParams.Add("iRowId", multiparameters.iRowId);
                        dictParams.Add("sAutoName", multiparameters.sAutoName);
                        dictParams.Add("sDefName", multiparameters.sDefName);
                        dictParams.Add("iDefIndex", multiparameters.iDefIndex);
                        dictParams.Add("iSendCreate", multiparameters.iSendCreate);
                        dictParams.Add("iSendUpdate", multiparameters.iSendUpdate);
                        dictParams.Add("iSendAdj", multiparameters.iSendAdj);
                        dictParams.Add("iSendAdjSupervisor", multiparameters.iSendAdjSupervisor);
                        dictParams.Add("iSendNotifyDys", multiparameters.iSendNotifyDys);
                        dictParams.Add("iRouteDays", multiparameters.iRouteDays);
                        dictParams.Add("iPriority", multiparameters.iPriority);
                        dictParams.Add("iTaskEst", multiparameters.iTaskEst);
                        dictParams.Add("iTaskEstTyp", multiparameters.iTaskEstTyp);
                        dictParams.Add("iTimBillable", multiparameters.iTimBillable);
                        dictParams.Add("iExpSchedule", multiparameters.iExpSchedule);
                        dictParams.Add("sInstruct", multiparameters.sInstruct);
                        dictParams.Add("sProcDt", multiparameters.sProcDt);
                        dictParams.Add("iBstPracId", multiparameters.iBstPracId);
                        dictParams.Add("iDueDays", multiparameters.iDueDays);
                        dictParams.Add("iSendSupFlds", multiparameters.iSendSupFlds);
                        dictParams.Add("sSendSupName", multiparameters.sSendSupName);
                        dictParams.Add("iSecurityMgmtRelationship", multiparameters.iSecurityMgmtRelationship);
                        dictParams.Add("iEscalate_Highestlevel", multiparameters.iEscalate_Highestlevel);
                        dictParams.Add("iExpEmail", multiparameters.iExpEmail);

                        DbFactory.ExecuteNonQuery(m_sConnStr, strSQL, dictParams);
                    }

                    objNodLst = p_objXmlDoc.SelectNodes("//Filters/SelectedFilters/level");
                    objCommand.CommandText = "DELETE FROM WPA_AUTO_FILTER WHERE AUTO_ID = " + multiparameters.iRowId;
                    objCommand.ExecuteNonQuery();
                    foreach (XmlNode objNod in objNodLst)
                    {
                        objCommand.CommandText = "INSERT INTO WPA_AUTO_FILTER(AUTO_ID,RECURRING_FLAG,FILTER_INDEX,FILTER_DATA) VALUES(" +
                             multiparameters.iRowId + "," + multiparameters.iRecurringdays + ","+((XmlElement)objNod).GetAttribute("id") + ",'" + ((XmlElement)objNod).GetAttribute("data") + "')";
                        objCommand.ExecuteNonQuery();
                    }

                    objCommand.CommandText = "DELETE FROM WPA_AUTO_ACT WHERE AUTO_ID = " + multiparameters.iRowId;
                    objCommand.ExecuteNonQuery();
                    if (((XmlElement)p_objXmlDoc.SelectSingleNode("//WorkActivity/WorkActivityIdList")).InnerText.Trim() != string.Empty)
                    {
                        arrIds = ((XmlElement)p_objXmlDoc.SelectSingleNode("//WorkActivity/WorkActivityIdList")).InnerText.Split('|');
                        arrNames = ((XmlElement)p_objXmlDoc.SelectSingleNode("//WorkActivity/WorkActivityNameList")).InnerText.Split('|');
                        for (int iCtr = 0; iCtr < arrIds.Length; iCtr++)
                        {
                            dictParams = new Dictionary<string, object>();

                            strSQL = string.Format("INSERT INTO WPA_AUTO_ACT(AUTO_ID,ACTIVITY_CODE,ACTIVITY_TEXT) VALUES({0},{1},{2})", "~iRowId~", "~arrIds~", "~arrNames~");
                            dictParams.Add("iRowId", multiparameters.iRowId);
                            dictParams.Add("arrIds", arrIds[iCtr]);
                            dictParams.Add("arrNames", arrNames[iCtr]);

                            DbFactory.ExecuteNonQuery(m_sConnStr, strSQL, dictParams);
                        }
                    }
                    objTran = objConn.BeginTransaction();
                    objCommand.Transaction = objTran;
                    objCommand.CommandText = "DELETE FROM WPA_AUTO_USER WHERE AUTO_ID = " + multiparameters.iRowId;
                    objCommand.ExecuteNonQuery();


                    p_objXmlDoc = SaveXmlElement(p_objXmlDoc, objCommand, multiparameters.iRowId);
                    objTran.Commit();
                }
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                if (objTran != null)
                    objTran.Rollback();
                throw new RMAppException(Globalization.GetString("WPAAutoDiarySetup.Save.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objTran != null)
                {
                    objTran.Dispose();
                }
            }
        }

        /// <summary>
        /// SaveXmlElement
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        private XmlDocument SaveXmlElement(XmlDocument p_objXmlDoc, DbCommand objCommand, int iRowId)
        {
            string[] arrIds;
            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/SendUsersIdList")).InnerText.Trim() != string.Empty)
            {
                arrIds = ((XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/SendUsersIdList")).InnerText.Replace(',', '|').Trim('|').Split('|'); //pkandhari Jira 6412
                for (int iCtr = 0; iCtr < arrIds.Length; iCtr++)
                {
                    objCommand.CommandText = "INSERT INTO WPA_AUTO_USER(AUTO_ID,USER_ID,USER_TYPE) VALUES(" +
                                    iRowId + "," + arrIds[iCtr] + ",'1')";
                    objCommand.ExecuteNonQuery();
                }
            }

            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//UsersNotified/UsersNotifiedIdList")).InnerText.Trim() != string.Empty)
            {
                arrIds = ((XmlElement)p_objXmlDoc.SelectSingleNode("//UsersNotified/UsersNotifiedIdList")).InnerText.Replace(',', '|').Trim('|').Split('|');
                for (int iCtr = 0; iCtr < arrIds.Length; iCtr++)
                {
                    objCommand.CommandText = "INSERT INTO WPA_AUTO_USER(AUTO_ID,USER_ID,USER_TYPE) VALUES(" +
                        iRowId + "," + arrIds[iCtr] + ",'2')";
                    objCommand.ExecuteNonQuery();
                }
            }

            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//UsersRouted/UsersRoutedIdList")).InnerText.Trim() != string.Empty)
            {
                arrIds = ((XmlElement)p_objXmlDoc.SelectSingleNode("//UsersRouted/UsersRoutedIdList")).InnerText.Replace(',', '|').Trim('|').Split('|'); //pkandhari Jira 6412
                for (int iCtr = 0; iCtr < arrIds.Length; iCtr++)
                {
                    objCommand.CommandText = "INSERT INTO WPA_AUTO_USER(AUTO_ID,USER_ID,USER_TYPE) VALUES(" +
                        iRowId + "," + arrIds[iCtr] + ",'3')";
                    objCommand.ExecuteNonQuery();
                }
            }
            p_objXmlDoc = SaveXmlElementSec(p_objXmlDoc, objCommand, iRowId);
            return p_objXmlDoc;

        }

        private static XmlDocument SaveXmlElementSec(XmlDocument p_objXmlDoc, DbCommand objCommand, int iRowId)
        {
            string[] arrIds;
            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/SendGroupsIdList")).InnerText.Trim() != string.Empty)
            {
                arrIds = ((XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/SendGroupsIdList")).InnerText.Replace(',', '|').Trim('|').Split('|');
                for (int iCtr = 0; iCtr < arrIds.Length; iCtr++)
                {
                    objCommand.CommandText = "INSERT INTO WPA_AUTO_USER(AUTO_ID,USER_ID,USER_TYPE) VALUES(" +
                            iRowId + "," + arrIds[iCtr] + ",'4')";
                    objCommand.ExecuteNonQuery();
                }
            }

            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/GroupsNotifiedIdList")).InnerText.Trim() != string.Empty)
            {
                arrIds = ((XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/GroupsNotifiedIdList")).InnerText.Replace(',', '|').Trim('|').Split('|');
                for (int iCtr = 0; iCtr < arrIds.Length; iCtr++)
                {
                    objCommand.CommandText = "INSERT INTO WPA_AUTO_USER(AUTO_ID,USER_ID,USER_TYPE) VALUES(" +
                        iRowId + "," + arrIds[iCtr] + ",'5')";
                    objCommand.ExecuteNonQuery();
                }
            }

            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/GroupsRoutedIdList")).InnerText.Trim() != string.Empty)
            {
                arrIds = ((XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/GroupsRoutedIdList")).InnerText.Replace(',', '|').Trim('|').Split('|');
                for (int iCtr = 0; iCtr < arrIds.Length; iCtr++)
                {
                    objCommand.CommandText = "INSERT INTO WPA_AUTO_USER(AUTO_ID,USER_ID,USER_TYPE) VALUES(" +
                        iRowId + "," + arrIds[iCtr] + ",'6')";
                    objCommand.ExecuteNonQuery();
                }
            }
            return p_objXmlDoc;
        }

        /// <summary>
        /// Gets the InfoSet data
        /// </summary>
        /// <param name="p_objXml">Input xml document with data</param>
        /// <param name="p_ID">Auto Row Id</param>
        private void LoadInfoSet(XmlDocument p_objXml, int p_ID, IWebHostEnvironment hosting)
        {
            int iFilter = 0;
            int Recurrflag = 0;

            try
            {
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT * FROM WPA_AUTO_SET WHERE AUTO_ROW_ID = " + p_ID))
                {
                    if (objRdr != null && objRdr.Read())
                    {
                        LoadInfoDef(p_objXml, objRdr.GetInt32("DEF_INDEX"), hosting);
                        objInfoSet.Name = objRdr.GetString("AUTO_NAME");
                        p_objXml.SelectSingleNode("//DiaryName").InnerText = objRdr.GetString("AUTO_NAME");
                        objInfoSet.Index = objRdr.GetInt32("DEF_INDEX");
                        objInfoSet.DefName = objInfoSet.Name;
                        objInfoSet.SendCreate = objRdr.GetInt16("SEND_CREATED");
                        objInfoSet.SendUpdate = objRdr.GetInt16("SEND_UPDATED");
                        objInfoSet.SendAdj = objRdr.GetInt16("SEND_ADJUSTER");
                        
                        objInfoSet.SendAdjSupervisor = objRdr.GetInt16("SEND_ADJUSTER_SUPERVISOR");
                        objInfoSet.NotifyDays = objRdr.GetInt32("NOTIFICATION_DAYS");
                        objInfoSet.RouteDays = objRdr.GetInt32("ROUTE_DAYS");
                        objInfoSet.Priority = objRdr.GetInt32("PRIORITY");
                        objInfoSet.TaskEst = objRdr.GetInt32("TASK_ESTIMATE");
                        objInfoSet.TaskEstType = objRdr.GetInt32("TASK_EST_TYPE");
                        objInfoSet.TimeBillable = objRdr.GetInt16("TIME_BILLABLE_FLAG");
                        objInfoSet.ExpSchedule = objRdr.GetInt32("EXPORT_SCHEDULE");
                        objInfoSet.ExportEmail = objRdr.GetInt32("EXPORT_EMAIL");
                        objInfoSet.Instruct = objRdr.GetString("INSTRUCTIONS");
                        objInfoSet.ProcessDate = objRdr.GetString("PROCESS_DATE");
                        objInfoSet.iDueDays = objRdr.GetInt16("DUE_DAYS");
                        objInfoSet.SendSuppField = objRdr.GetInt16("SEND_SUPPFIELD");
                        objInfoSet.SendSuppFieldName = objRdr.GetString("SEND_SUPPFIELDNAME");
                        objInfoSet.Escalate_Highest_Level = objRdr.GetInt16("ESCALATE_HIGHEST_LEVEL");
                        objInfoSet.Security_Mgmt_Relationship = objRdr.GetInt16("SECURITY_MGMT_RELATIONSHIP");
                    }
                }

                objInfoSet.FilterSet = new FilterSetting[100];
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT * FROM WPA_AUTO_FILTER WHERE AUTO_ID = " + p_ID))
                {
                    if (objRdr != null)
                    {
                        while (objRdr.Read())
                        {
                            objInfoSet.FilterSet[iFilter].Number = objRdr.GetInt32("FILTER_INDEX");
                            objInfoSet.FilterSet[iFilter].Data = objRdr.GetString("FILTER_DATA");
                             Recurrflag = objRdr.GetInt32("RECURRING_FLAG");
                            iFilter += 1;
                        }
                    }
                }
                objInfoSet.RecurringDiary = Recurrflag == 1 ;
                objInfoSet.NumFilters = iFilter;
                StringBuilder activitieNames = new StringBuilder();
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT * FROM WPA_AUTO_ACT WHERE AUTO_ID = " + p_ID))
                {
                    if (objRdr != null)
                    {
                        while (objRdr.Read())
                        {
                            activitieNames.Append(objRdr.GetInt32("ACTIVITY_CODE") + "|" + objRdr.GetString("ACTIVITY_TEXT") + ",");
                        }
                        objInfoSet.Activities = activitieNames.ToString();
                    }
                }
                //Get Activities


                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT * FROM WPA_AUTO_USER WHERE AUTO_ID = " + p_ID))
                {
                    if (objRdr != null)
                    {
                        while (objRdr.Read())
                        {
                            Detailsswitch(objRdr);
                        }
                    }
                }
                //Get Users
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WPAAutoDiarySetup.LoadInfoSet.Err", m_iClientId), p_objEx);
            }

        }

        private void Detailsswitch(DbReader objRdr)
        {
            switch (objRdr.GetInt32("USER_TYPE").ToString())
            {
                case "1":
                    objInfoSet.SendUsers += objRdr.GetInt32("USER_ID") + ",";
                    break;
                case "2":
                    objInfoSet.NotifyUsers += objRdr.GetInt32("USER_ID") + ",";
                    break;
                case "3":
                    objInfoSet.RouteUsers += objRdr.GetInt32("USER_ID") + ",";
                    break;
                case "4":
                    objInfoSet.SendGroups += objRdr.GetInt32("USER_ID") + ",";
                    break;
                case "5":
                    objInfoSet.NotifyGroups += objRdr.GetInt32("USER_ID") + ",";
                    break;
                case "6":
                    objInfoSet.RouteGroups += objRdr.GetInt32("USER_ID") + ",";
                    break;
            }
        }

        private void LoadInfoDefMultiparam(ref MultiParamStruct multiparam, XmlDocument p_objXml, string sLine, int p_ID, ref int iInfoNum, ref XmlElement objNewTmplate)
        {

            if (p_ID > 0)
            {
                multiparam.iFilterNum = -1;
                objInfoDef.NumFilters = 0;
            }
            multiparam.iNumFilters = -1;
            iInfoNum += 1;
            objInfoDef.Name = multiparam.sKeyWord;
            if (multiparam.iNumFilters == -1)
            {
                if (sLine.ToUpper() == "[POLICY REVIEW]")
                {

                    if (!multiparam.bUseEnhPolforAL || !multiparam.bUseEnhPolforGL || !multiparam.bUseEnhPolforPC || !multiparam.bUseEnhPolforWC)

                    {

                        objNewTmplate = p_objXml.CreateElement("level");
                        objNewTmplate.SetAttribute("name", multiparam.sKeyWord);
                    }
                }
                else if (sLine.ToUpper() == "[POLICY MANAGEMENT REVIEW]")
                {

                    if (multiparam.bUseEnhPolforAL || multiparam.bUseEnhPolforGL || multiparam.bUseEnhPolforPC || multiparam.bUseEnhPolforWC)

                    {

                        objNewTmplate = p_objXml.CreateElement("level");
                        objNewTmplate.SetAttribute("name", multiparam.sKeyWord);

                    }
                }
                else
                {

                    objNewTmplate = p_objXml.CreateElement("level");
                    objNewTmplate.SetAttribute("name", multiparam.sKeyWord);

                }
            }
        }

        private bool LoadInfoFile(ref MultiParamStruct multiparam, XmlDocument p_objXml, string sLine, int p_ID, XmlElement objTmplate, ref int iInfoNum, ref XmlElement objNewTmplate)
        {
            if (sLine.Substring(0, 1) == "[")
            {
                multiparam.sKeyWord = sLine.Substring(1, sLine.Length - 2);
                if (multiparam.sKeyWord.ToUpper() == "FILTER")
                {
                    multiparam.iFilterNum += 1;
                    multiparam.iNumFilters += 1;
                    objInfoDef.NumFilters++;
                }
                else
                {
                    if (multiparam.bEnd)
                        return true;
                    LoadInfoDefMultiparam(ref multiparam, p_objXml, sLine, p_ID, ref iInfoNum, ref objNewTmplate);
                }
            }
            else
            {
                bool isFilterSkipped = !string.IsNullOrEmpty(objInfoDef.Name)
&& ((objInfoDef.Name.ToUpper() == "POLICY REVIEW") &&
                    !(!multiparam.bUseEnhPolforAL || !multiparam.bUseEnhPolforGL || !multiparam.bUseEnhPolforPC || !multiparam.bUseEnhPolforWC));
                if (!isFilterSkipped)
                {
                    LoadInfoDefSwitch(ref multiparam, sLine, objNewTmplate, objTmplate, ref p_ID);
                }
            }
            return false;
        }

        private void LoadInfoFileLoad(MultiParamStruct multiparam, XmlDocument p_objXml, string sFileName, int p_ID, XmlElement objTmplate, ref int iInfoNum, ref XmlElement objNewTmplate)
        {

            using (StreamReader objSRdr = new StreamReader(sFileName))
            {
                string sLine = "";
                while ((sLine = objSRdr.ReadLine()) != null)
                {
                    bool test = false;
                    sLine = sLine.Trim();
                    if (string.IsNullOrWhiteSpace(sLine))
                    {
                        continue;
                    }

                    test = LoadInfoFile(ref multiparam, p_objXml, sLine, p_ID, objTmplate, ref iInfoNum, ref objNewTmplate);
                    if (test)
                        break;

                }
            }
        }


        /// <summary>
        /// Load the Info Definition data
        /// </summary>
        /// <param name="p_objXml">Input xml document with data</param>
        /// <param name="p_ID">row id</param>
        /// <returns>xml document with data</returns>
        public XmlDocument LoadInfoDef(XmlDocument p_objXml, int p_ID, IWebHostEnvironment hosting)
        {

            MultiParamStruct multiparam = new MultiParamStruct
            {
                iPtr = 0,
                iFilterNum = -1,
                iNumFilters = 0,
                iDbType = 0,
                bEnd = false,
                sKeyWord = "",
                bUseEnhPolforGL = false,
                bUseEnhPolforAL = false,
                bUseEnhPolforPC = false,
                bUseEnhPolforWC = false
            };
            const int LOB_FOR_GC = 241;
            const int LOB_FOR_WC = 243;
            const int LOB_FOR_VA = 242;
            const int LOB_FOR_PC = 845;
            XmlElement objNewTmplate = null;
            int iInfoNum = 0;
            try
            {
                objInfoDef.NumFilters = 0;
                ColLobSettings objLobSettings = new ColLobSettings(m_sConnStr, m_iClientId);
                multiparam.bUseEnhPolforAL = objLobSettings[LOB_FOR_VA].UseEnhPolFlag == -1;
                multiparam.bUseEnhPolforGL = objLobSettings[LOB_FOR_GC].UseEnhPolFlag == -1;
                multiparam.bUseEnhPolforPC = objLobSettings[LOB_FOR_PC].UseEnhPolFlag == -1;
                multiparam.bUseEnhPolforWC = objLobSettings[LOB_FOR_WC].UseEnhPolFlag == -1;
				string sFileName = Path.Combine(hosting.ContentRootPath, Path.Combine("App_Data", "WPA", "wpainfo.def"));
				objInfoDef.FilterDef = new FilterDefinition[182];

                XmlElement objTmplate = (XmlElement)p_objXml.SelectSingleNode("//DiaryTemplate");
                XmlElement objDiaryTemp = p_objXml.CreateElement("AutoDiaryTemplate");
                p_objXml.DocumentElement.AppendChild(objDiaryTemp);

                if (File.Exists(sFileName))
                {
                    LoadInfoFileLoad(multiparam, p_objXml, sFileName, p_ID, objTmplate, ref iInfoNum, ref objNewTmplate);
                    if (p_ID > objInfoDef.ID)
                        objInfoDef.Name = "";
                }
                return p_objXml;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WPAAutoDiarySetup.LoadInfoDef.Err", m_iClientId), p_objEx);
            }
        }


        private void SwitchID(ref MultiParamStruct multiparam, string sValue, XmlElement objNewTmplate, XmlElement objTmplate, int p_ID)
        {
            if (multiparam.iNumFilters == -1)
            {
                objInfoDef.ID = Conversion.ConvertStrToInteger(sValue);
                if (p_ID == Conversion.ConvertStrToInteger(sValue))
                    multiparam.bEnd = true;

                if (p_ID > 0)
                {
                    if (multiparam.bEnd)
                    {
                        objNewTmplate.SetAttribute("value", sValue);
                        objTmplate.AppendChild(objNewTmplate);
                    }
                }
                else
                {

                    objNewTmplate.SetAttribute("value", sValue);
                    objTmplate.AppendChild(objNewTmplate);
                }

            }
            else
            {
                objInfoDef.FilterDef[multiparam.iFilterNum].ID = Conversion.ConvertStrToInteger(sValue);
                objInfoDef.FilterDef[multiparam.iFilterNum].TemplateId = objInfoDef.ID;
            }
        }

        private void SwitchSQL(MultiParamStruct multiparam, string sValue)
        {
            if (sValue.Substring(0, 1) == "[")
            {
                multiparam.iPtr = sValue.IndexOf("]");
                string sTmp = sValue.Substring(2, multiparam.iPtr - 2);
                sValue = sValue.Substring(0, multiparam.iPtr + 1);
                switch (sTmp.ToUpper())
                {
                    case "SQLSERVER":
                        multiparam.iDbType = (int)eDatabaseType.DBMS_IS_SQLSRVR;
                        break;
                    case "SYBASE":
                        multiparam.iDbType = (int)eDatabaseType.DBMS_IS_SYBASE;
                        break;
                    case "INFORMIX":
                        multiparam.iDbType = (int)eDatabaseType.DBMS_IS_INFORMIX;
                        break;
                    case "ORACLE":
                        multiparam.iDbType = (int)eDatabaseType.DBMS_IS_ORACLE;
                        break;
                    case "DB2":
                        multiparam.iDbType = (int)eDatabaseType.DBMS_IS_DB2;
                        break;
                    default:
                        multiparam.iDbType = (int)eDatabaseType.DBMS_IS_ACCESS;
                        break;
                }
                if (multiparam.iDbType == m_iDbType)
                {
                    objInfoDef.tmpSQL = sValue;
                    if (multiparam.iFilterNum >= 0)
                        objInfoDef.FilterDef[multiparam.iFilterNum].SQLWhere = sValue;
                }
            }
            else
            {
                objInfoDef.tmpSQL = sValue;
                if (multiparam.iFilterNum >= 0)
                    objInfoDef.FilterDef[multiparam.iFilterNum].SQLWhere = sValue;
            }
        }

        private void LoadInfoDefSwitch(ref MultiParamStruct multiparam, string sLine, XmlElement objNewTmplate, XmlElement objTmplate, ref int p_ID)
        {
            multiparam.iPtr = sLine.IndexOf("=");
            if (sLine.Substring(0, 2) == "//" || multiparam.iPtr == 0)
                multiparam.iPtr = 1;

            multiparam.sKeyWord = sLine.Substring(0, multiparam.iPtr);
            string sValue = sLine.Substring(multiparam.iPtr + 1, sLine.Length - multiparam.iPtr - 1).Trim();
            switch (multiparam.sKeyWord.ToUpper())
            {
                case "DATABASE":
                    objInfoDef.FilterDef[multiparam.iFilterNum].Database = sValue;
                    break;

                case "NAME":
                    objInfoDef.FilterDef[multiparam.iFilterNum].Name = sValue;
                    break;
                case "RECURRFLAG":
                    objInfoDef.FilterDef[multiparam.iFilterNum].Recurrautodiaryflag = sValue;
                    break;
                case "ID":
                    SwitchID(ref multiparam, sValue, objNewTmplate, objTmplate, p_ID);
                    break;
                case "ATTACH_TABLE":
                    objInfoDef.AttachTable = multiparam.sKeyWord;
                    break;
                case "ATTACH_COLUMN":
                    objInfoDef.AttachCol = multiparam.sKeyWord;
                    break;
                case "ATTACH_DESC":
                    objInfoDef.AttachDesc = multiparam.sKeyWord;
                    break;
                case "SQLFILL":
                    objInfoDef.FilterDef[multiparam.iFilterNum].SQLFill = sValue;
                    objInfoDef.tmpSQL = sValue;
                    break;
                case "SQLFROM":
                    objInfoDef.FilterDef[multiparam.iFilterNum].SQLFrom = sValue;
                    objInfoDef.tmpSQL = sValue;
                    break;
                case "SQLWHERE":
                case "TMPSQL":

                case "SQL":
                    SwitchSQL(multiparam, sValue);
                    break;
                case "TYPE":
                    switch (sValue.ToUpper())
                    {
                        case "CHECKBOX":
                            objInfoDef.FilterDef[multiparam.iFilterNum].FilterType = 1;
                            break;
                        case "LIST":
                            objInfoDef.FilterDef[multiparam.iFilterNum].FilterType = 2;
                            break;
                        case "TOPX":
                            objInfoDef.FilterDef[multiparam.iFilterNum].FilterType = 3;
                            break;
                        case "COMBO":
                            objInfoDef.FilterDef[multiparam.iFilterNum].FilterType = 4;
                            break;
                        case "DURATION":
                            objInfoDef.FilterDef[multiparam.iFilterNum].FilterType = 5;
                            break;
                        case "NO_OPTION":
                            objInfoDef.FilterDef[multiparam.iFilterNum].FilterType = 6;
                            break;
                        default:
                            objInfoDef.FilterDef[multiparam.iFilterNum].FilterType = 0;
                            break;
                    }
                    break;
                case "MIN":
                    // MIN and DEFAULT have the same logic
                    switch (sValue)
                    {
                        case "CURRENT_YEAR":
                            objInfoDef.FilterDef[multiparam.iFilterNum].FilterMin = System.DateTime.Now.Year;
                            break;
                        default:
                            objInfoDef.FilterDef[multiparam.iFilterNum].FilterMin = Conversion.ConvertStrToLong(sValue);
                            break;
                    }
                    break;
                case "DEFAULT":
                    objInfoDef.FilterDef[multiparam.iFilterNum].DefValue = sValue;
                    break;
                case "MAX":
                    objInfoDef.FilterDef[multiparam.iFilterNum].FilterMax = Conversion.ConvertStrToLong(sValue);
                    break;
                case "TABLE":
                    objInfoDef.FilterDef[multiparam.iFilterNum].table = sValue;
                    break;

            }
        }

        public XmlDocument GetAutoDiaryWorkActivities(XmlDocument p_objXmlDoc, UserLogin objUser)
        {
            int iDiaryId = 0;
            XmlElement objRootElement;
            XmlElement objChildElement;
            XmlDocument objReturnDoc;
            try
            {
                XmlElement objDiary = (XmlElement)p_objXmlDoc.SelectSingleNode("//DiaryId");
                if (objDiary != null)
                    iDiaryId = Conversion.ConvertStrToInteger(objDiary.InnerText);

                objReturnDoc = new XmlDocument();
                objRootElement = objReturnDoc.CreateElement("WorkActivities");
                objRootElement.SetAttribute("diaryid", iDiaryId.ToString());
                objReturnDoc.AppendChild(objRootElement);

                eDatabaseType edt = DbFactory.GetDatabaseType(m_sConnStr);
                string DateforDB = "";
                if (edt == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    DateforDB = "GETDATE()";
                }
                else { DateforDB = " TO_CHAR(sysdate,'YYYYMMDD')"; }


                string sSQL = "SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT, GLOSSARY " +
        " WHERE GLOSSARY.SYSTEM_TABLE_NAME = 'WPA_ACTIVITIES' " +
        " AND CODES.CODE_ID = CODES_TEXT.CODE_ID " +
        " AND CODES.TABLE_ID = GLOSSARY.TABLE_ID " +
        " AND (CODES.DELETED_FLAG=0 OR CODES.DELETED_FLAG IS NULL)" +
        " AND (CODES_TEXT.LANGUAGE_CODE = 1033) " +
        " AND (GLOSSARY.DELETED_FLAG=0 OR GLOSSARY.DELETED_FLAG IS NULL) " +
        " AND (NULLIF(codes.EFF_END_DATE,'NULL') >= " + DateforDB + " or CODES.EFF_END_DATE IS NULL) " +
        "AND (NULLIF(CODES.EFF_START_DATE,'NULL') <= " + DateforDB + " or CODES.EFF_START_DATE IS NULL or CODES.EFF_START_DATE = 'NULL') " +
        " ORDER BY CODES_TEXT.CODE_DESC";
                StringBuilder sbSQL = null;
                sbSQL = CommonFunctions.PrepareMultilingualQuery(sSQL, "WPA_ACTIVITIES", objUser.objUser.NlsCode, configKeys);
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sbSQL.ToString()))
                {

                    if (objRdr != null)
                    {
                        while (objRdr.Read())
                        {
                            objChildElement = objReturnDoc.CreateElement("activity");
                            objChildElement.SetAttribute("id", objRdr.GetInt32("CODE_ID").ToString());
                            objChildElement.InnerText = objRdr.GetString(1) + " - " + objRdr.GetString(2);//skhare7 MITS 31259
                            objRootElement.AppendChild(objChildElement);
                        }

                    }
                }
                return objReturnDoc;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WPAAutoDiarySetup.GetAutoDiaryWorkActivities.Err", m_iClientId), p_objEx);
            }
        }

        private void FillSuppCombo(ref XmlDocument p_objXmlDoc)
        {
            XmlElement objSuppField;
            XmlElement objNewElm;
            try
            {
                string sSQL = "SELECT SYS_FIELD_NAME,CODE_FILE_ID FROM SUPP_DICTIONARY WHERE FIELD_TYPE = 8 AND";
                sSQL += " SUPP_TABLE_NAME = 'EVENT_SUPP' AND DELETE_FLAG = 0";

                objSuppField = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendDiariesTo/SuppField");

                objNewElm = p_objXmlDoc.CreateElement("level");
                objNewElm.SetAttribute("id", "0");
                objNewElm.InnerText = string.Empty;
                objSuppField.AppendChild(objNewElm);
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    if (objRdr != null)
                    {
                        while (objRdr.Read())
                        {
                            objNewElm = p_objXmlDoc.CreateElement("level");
                            objNewElm.SetAttribute("id", objRdr.GetInt32("CODE_FILE_ID").ToString());
                            objNewElm.InnerText = "EVENT_SUPP." + objRdr.GetString("SYS_FIELD_NAME");
                            if (objNewElm.InnerText == objInfoSet.SendSuppFieldName)
                                objSuppField.SetAttribute("selectedid", objRdr.GetInt32("CODE_FILE_ID").ToString());
                            objSuppField.AppendChild(objNewElm);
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
                throw new RMAppException(Globalization.GetString("WPAAutoDiarySetup.Get.Error", m_iClientId), p_objEx);
            }
        }
    }
}
