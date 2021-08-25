// <copyright file="ClientInformation.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models;
    using Conversion = Claims.Common.Conversion;

    /// <summary>
    ///Purpose :   Client Information Details form
    /// </summary>
    public class ClientInformation : UtilitiesUIBase
    {

        /// <summary>
        /// String array for database fields mapping
        /// </summary>
        private readonly string[,] arrFields = {
            {"RowId", "ROW_ID"},
            {"ClientName", "CLIENT_NAME"},
            {"Essp", "ESSP"},
            {"Address1", "ADDR1"},
            {"Address2", "ADDR2"},
            {"City", "CITY"},
            {"State", "STATE"},
            {"Zip", "ZIP_CODE"},
            {"Product", "DTG_PRODUCT"},
            {"Printer", "PRINTER"},
            {"taxid","TAX_ID"},
            {"Hardware", "HARDWARE"},
            {"InstallationDate", "DATE_INSTALLED"},
            {"Phone", "PHONE_NUMBER"},
            {"Fax", "FAX_NUMBER"},
            {"ClientStatus", "CLIENT_STATUS_CODE"},
            {"Version", "DTG_VERSION"},
            {"Support", "DTG_SUPPORT_PHONE"},
            {"DistributionMedia","DISTRIBUTION_MEDIA"},

            {"PrimaryContact","PRIMARY_CONTACT"},
            {"PrimaryTitle","PRIMARY_TITLE"},
            {"SecondaryContact","SECONDARY_CONTACT"},
            {"SecondaryTitle","SECONDARY_TITLE"},
            {"DataEntryContact","DATA_ENTRY_CONTACT"},
            {"DataEntryTitle","DATA_ENTRY_TITLE"},
            {"ReportingContact","REPORTING_CONTACT"},
            {"ReportingTitle","REPORTING_TITLE"},
            {"DeptMgrContact","DEPT_MGR_CONTACT"},
            {"DeptMgrTitle","DEPT_MGR_TITLE"},
            {"AccountingContact","ACCOUNTING_CONTACT"},
            {"AccountingTitle","ACCOUNTING_TITLE"},
            {"DoingBusinessAs","DOING_BUS_AS"},
            {"LegalName","LEGAL_NAME"}
                                  };

        /// <summary>
        /// Default Constructor with Connection String
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        /// 
        readonly int m_iClientId = 0;
        private readonly UserLogin m_UserLogin = null;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        public ClientInformation(string p_sConnString, int p_iClientID, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientID, configJson, ConnectionStringKeys)
        {
            localConfig = configJson;
            ConnectString = p_sConnString;
            m_iClientId = p_iClientID;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        public ClientInformation(UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(oUserLogin, configJson, ConnectionStringKeys)
        {
            localConfig = configJson;
            m_UserLogin = oUserLogin;
            ConnectString = oUserLogin.objRiskmasterDatabase.ConnectionString;
            m_iClientId = oUserLogin.ClientId;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        /// <summary>
        /// Initialize Private variables and properties
        /// </summary>
        new private void Initialize()
        {
            base.TableName = "SYS_PARMS";
            base.KeyField = "ROW_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }

        /// <summary>
        /// Gets the xml structure for a new record
        /// </summary>
        /// <param name="p_objXMLDocument">XML Doc</param>
        /// <returns>Xmldocument with structure</returns>
        public XmlDocument New(XmlDocument p_objXMLDocument)
        {
            try
            {
                return p_objXMLDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClientInformation.New.Err", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Gets the data along with the XML Structure
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with xml structure</param>
        /// <returns>xml document with data and the xml layout structure</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                base.Get();
                XmlDocument XMLRef = XMLDoc;
                GetClientInfoMMSEAData(ref XMLRef);
                return XMLRef;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClientInformation.Get.Err", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Deletes a particular record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>Next record after the deleted record</returns>
        public XmlDocument Delete(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                base.Delete();
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClientInformation.Delete.Err", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Saves the xml data to the database
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data to be saved</param>
        /// <returns>Saved data with xml structure</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                base.Save();
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClientInformation.Save.Err", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Move to the first record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>Xml document with the data</returns>
        public XmlDocument MoveFirst(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                base.MoveFirst();
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClientInformation.MoveFirst.Err", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Move to the Last Record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>Xml document with the data</returns>
        public XmlDocument MoveLast(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                base.MoveLast();
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClientInformation.MoveLast.Err", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Move to the Previous Record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>Xml document with the data</returns>
        public XmlDocument MovePrevious(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                base.MovePrevious();
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClientInformation.MovePrevious.Err", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Move to the Next Record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>Xml document with the data</returns>
        public XmlDocument MoveNext(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                base.MoveNext();
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClientInformation.MoveNext.Err", m_iClientId), p_objEx);
            }
        }

        public XmlDocument GetClientInfoMMSEAData(ref XmlDocument XMLDoc)
        {
            string sCodeType = "";
            string sCodeDesc = "";
            try
            {
                XmlElement objRoot = XMLDoc.CreateElement("CMMSEAXData");
                XMLDoc.DocumentElement.AppendChild(objRoot);

                XmlElement objListHead = null;
                XmlElement objListOption = null;

                objListHead = XMLDoc.CreateElement("listhead");
                StringBuilder sNode = new StringBuilder("<LobCode>Line of Business</LobCode>");
                sNode.Append("<SecondLobCode>Second Line Of Business</SecondLobCode>");
                sNode.Append("<ReporterId>Reporter ID</ReporterId>");
                sNode.Append("<SiteId>Office Code/Site ID</SiteId>");
                sNode.Append("<ScheduleCode>Medicare Filing Schedule</ScheduleCode>");
                sNode.Append("<RecoveryAgentName>Recovery Agent Name</RecoveryAgentName>");
                sNode.Append("<Address1>Recovery Agent Addr1</Address1>");
                sNode.Append("<Address2>Recovery Agent Addr2</Address2>");
                sNode.Append("<City>Recovery Agent City</City>");
                sNode.Append("<State>Recovery Agent State</State>");
                sNode.Append("<Zip>Recovery Agent Zip</Zip>");


                objListHead.InnerXml = sNode.ToString();
                objRoot.AppendChild(objListHead);
                string sSQL = "SELECT * FROM ENTITY_X_MMSEA WHERE ENTITY_ID=-2";
                DbReader drEntXMMSEA = DbFactory.ExecuteReader(base.ConnectString, sSQL);


                while (drEntXMMSEA.Read())
                {
                    LocalCache objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                    objCache.GetCodeInfo(Conversion.ConvertObjToInt(drEntXMMSEA["REPORT_SCHED_CODE"], m_iClientId), ref sCodeType, ref sCodeDesc);
                    string sScheduleCode = sCodeType + " " + sCodeDesc;
                    objCache.GetStateInfo((Conversion.ConvertObjToInt(drEntXMMSEA["RECOVERY_AGENT_STATE_ID"], m_iClientId)), ref sCodeType, ref sCodeDesc);
                    string sState = sCodeType + " " + sCodeDesc;
                    objListOption = XMLDoc.CreateElement("option");
                    sNode.Length = 0;
                    sNode.Append("<LobCode>");
                    sNode.Append(GetCodeInfo(Conversion.ConvertObjToInt(drEntXMMSEA["LINE_OF_BUS_CODE"], m_iClientId)));
                    sNode.Append("</LobCode>");
                    sNode.AppendFormat("<SecondLobCode>{0}</SecondLobCode>", GetCodeInfo(Conversion.ConvertObjToInt(drEntXMMSEA["SECOND_LOB_CODE"], m_iClientId)));
                    sNode.AppendFormat("<ReporterId>{0}</ReporterId>", Conversion.ConvertObjToStr(drEntXMMSEA["MMSEA_REPRTER_TEXT"]));
                    sNode.AppendFormat("<SiteId>{0}</SiteId>", Conversion.ConvertObjToStr(drEntXMMSEA["MMSEA_OFE_STE_TEXT"]));
                    sNode.AppendFormat("<ScheduleCode>{0}</ScheduleCode>", sScheduleCode);
                    sNode.AppendFormat("<EntMMSEARowID>{0}</EntMMSEARowID>", Conversion.ConvertObjToStr(drEntXMMSEA["ENT_MMSEA_ROW_ID"]));
                    sNode.AppendFormat("<EntityEID>{0}</EntityEID>", Conversion.ConvertObjToStr(drEntXMMSEA["ENTITY_ID"]));
                    sNode.AppendFormat("<AddedByUser>{0}</AddedByUser>", Conversion.ConvertObjToStr(drEntXMMSEA["ADDED_BY_USER"]));
                    sNode.AppendFormat("<DttmRcdLastUpd>{0}</DttmRcdLastUpd>", Conversion.ConvertObjToStr(drEntXMMSEA["DTTM_RCD_LAST_UPD"]));
                    sNode.AppendFormat("<DttmRcdAdded>{0}</DttmRcdAdded>", Conversion.ConvertObjToStr(drEntXMMSEA["DTTM_RCD_ADDED"]));
                    sNode.AppendFormat("<RecoveryAgentName>{0}</RecoveryAgentName>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_NAME"]));
                    sNode.AppendFormat("<Address1>{0}</Address1>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_ADDR1"]));
                    sNode.AppendFormat("<Address2>{0}</Address2>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_ADDR2"]));
                    sNode.AppendFormat("<City>{0}</City>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_CITY"]));
                    sNode.AppendFormat("<State>{0}</State>", sState);
                    sNode.AppendFormat("<Zip>{0}</Zip>", Conversion.ConvertObjToStr(drEntXMMSEA["RECOVERY_AGENT_ZIP_CODE"]));
                    sNode.AppendFormat("<DttmRcdLastUpd>{0}</DttmRcdLastUpd>", Conversion.ConvertObjToStr(drEntXMMSEA["DTTM_RCD_LAST_UPD"]));
                    sNode.AppendFormat("<DttmRcdAdded>{0}</DttmRcdAdded>", Conversion.ConvertObjToStr(drEntXMMSEA["DTTM_RCD_ADDED"]));
                    sNode.AppendFormat("<UpdatedByUser>{0}</UpdatedByUser>", Conversion.ConvertObjToStr(drEntXMMSEA["UPDATED_BY_USER"]));
                    objListOption.InnerXml = sNode.ToString();
                    objRoot.AppendChild(objListOption);

                }
                switch (drEntXMMSEA)
                {
                    case null:
                        break;
                    default:
                        drEntXMMSEA.Dispose();
                        drEntXMMSEA.Close();
                        break;
                }

                objListOption = XMLDoc.CreateElement("option");
                XmlAttribute objXmlAttribute = XMLDoc.CreateAttribute("type");
                objXmlAttribute.InnerText = "new";
                objListOption.Attributes.Append(objXmlAttribute);

                sNode.Length = 0;
                sNode.Append("<LobCode></LobCode>");
                sNode.Append("<SecondLobCode></SecondLobCode>");
                sNode.Append("<ReporterId></ReporterId>");
                sNode.Append("<SiteId></SiteId>");
                sNode.Append("<ScheduleCode></ScheduleCode>");
                sNode.Append("<EntMMSEARowID></EntMMSEARowID>");
                sNode.Append("<EntityEID></EntityEID>");
                sNode.Append("<AddedByUser></AddedByUser>");
                sNode.Append("<DttmRcdLastUpd></DttmRcdLastUpd>");
                sNode.Append("<DttmRcdAdded></DttmRcdAdded>");
                sNode.Append("<UpdatedByUser></UpdatedByUser>");
                sNode.Append("<RecoveryAgentName></RecoveryAgentName>");
                sNode.Append("<Address1></Address1>");
                sNode.Append("<Address2></Address2>");
                sNode.Append("<City></City>");
                sNode.Append("<State></State>");
                sNode.Append("<Zip></Zip>");
                objListOption.InnerXml = sNode.ToString();
                objRoot.AppendChild(objListOption);

                XMLDoc.DocumentElement.AppendChild(objRoot);
            }
            catch (RecordNotFoundException p_objException)
            {
                throw new InvalidValueException("CMMSEAXData.GetClientInfoMMSEAData.EntityMMSEARowIdNotFound", p_objException);
            }
            return XMLDoc;
        }

        /// <summary>
        /// Get MMSEA Medicare List.
        /// </summary>
        /// <param name="objCache">LocalCache  Instance.</param>
        /// <returns>MMSEA Medicare List.</returns>
        public List<CmmseaModel> GetMMSEAMedicareList(UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            List<CmmseaModel> lstMMSEAMedicare = new List<CmmseaModel>();
            CmmseaModel objMMSEA;
            string shortCode = string.Empty;
            string description = string.Empty;
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                sSQL = sSQL.Append("SELECT ENT_MMSEA_ROW_ID, LINE_OF_BUS_CODE, SECOND_LOB_CODE, MMSEA_REPRTER_TEXT, MMSEA_OFE_STE_TEXT, ");
                sSQL.Append("REPORT_SCHED_CODE, RECOVERY_AGENT_NAME, RECOVERY_AGENT_ADDR1, RECOVERY_AGENT_ADDR2, RECOVERY_AGENT_CITY, ");
                sSQL.Append("RECOVERY_AGENT_STATE_ID, RECOVERY_AGENT_ZIP_CODE, MMSEA_TIN_EDT_FLAG FROM ENTITY_X_MMSEA WHERE ENTITY_ID = -2");
                using (DbReader objReader = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParams))
                {
                    while (objReader.Read())
                    {
                        objMMSEA = new CmmseaModel
                        {
                            EntMMSEARowID = objReader.GetInt32("ENT_MMSEA_ROW_ID"),
                            LineOfBusCode = objReader.GetInt32("LINE_OF_BUS_CODE"),
                            LineOfBusCodeValue = this.GetCodeInfo(objReader.GetInt32("LINE_OF_BUS_CODE")),
                            SecondLobCode = objReader.GetInt32("SECOND_LOB_CODE"),
                            SecondLobCodeValue = this.GetCodeInfo(objReader.GetInt32("SECOND_LOB_CODE")),
                            MMSEAReporterID = objReader.GetString("MMSEA_REPRTER_TEXT"),
                            MMSEAOfficeSiteID = objReader.GetString("MMSEA_OFE_STE_TEXT"),
                            ScheduleCodeId = objReader.GetInt32("REPORT_SCHED_CODE"),
                            RecoveryAgentName = objReader.GetString("RECOVERY_AGENT_NAME"),
                            Address1 = objReader.GetString("RECOVERY_AGENT_ADDR1"),
                            Address2 = objReader.GetString("RECOVERY_AGENT_ADDR2"),
                            City = objReader.GetString("RECOVERY_AGENT_CITY"),
                            StateCodeId = objReader.GetInt32("RECOVERY_AGENT_STATE_ID"),
                            MMSEAZip = objReader.GetString("RECOVERY_AGENT_ZIP_CODE"),
                            MMSEATINEditFlag = objReader.GetInt32("MMSEA_TIN_EDT_FLAG") != 0,
                            MMSEATinValue = objReader.GetInt32("MMSEA_TIN_EDT_FLAG") == 0 ? "False" : "True",
                        };

                        LocalCache objCache = new LocalCache(oUserLogin.objRiskmasterDatabase.ConnectionString, oUserLogin.ClientId, configJson, connectionStringKeys);
                        objCache.GetCodeInfo(objReader.GetInt32("REPORT_SCHED_CODE"), ref shortCode, ref description);
                        objMMSEA.ScheduleCode = shortCode + " " + description;
                        objCache.GetCodeInfo(objReader.GetInt32("RECOVERY_AGENT_STATE_ID"), ref shortCode, ref description);
                        objMMSEA.State = shortCode + " " + description;
                        lstMMSEAMedicare.Add(objMMSEA);
                    }
                }

                return lstMMSEAMedicare;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Get.Error", oUserLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Deletes MMSEA Medicare Row.
        /// </summary>
        /// <param name="mmseaMdeicareRowId">mapping RowId.</param>
        /// <returns>true if deleted.</returns>
        public bool DeleteMMSEAMedicareRow(int mmseaMdeicareRowId)
        {
            Dictionary<string, int> dictParams = new Dictionary<string, int>();
            try
            {
                string sSQL = "DELETE FROM ENTITY_X_MMSEA WHERE ENT_MMSEA_ROW_ID = ~ROW_ID~";
                dictParams.Add("ROW_ID", mmseaMdeicareRowId);
                DbFactory.ExecuteScalar(m_UserLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);
                return true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Delete.Error", m_UserLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Saves MMSEA Medicare List.
        /// </summary>
        /// <param name="objMmsea">MMSEA Model Instance.</param>
        /// <returns>True if saved.</returns>
        public bool CreateMMSEAMedicareList(CmmseaModel objMmsea)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            int lobCode = default;
            int secondLobCode = default;
            int rowId = default;
            StringBuilder sql = new StringBuilder();
            bool success = false;
            try
            {
                if (!string.IsNullOrEmpty(m_UserLogin.objRiskmasterDatabase.ConnectionString))
                {
                    this.ValidateData(objMmsea, m_UserLogin, dictParams, ref lobCode, ref secondLobCode, ref rowId);
                    objMmsea.EntityEID = -2;
                    objMmsea.MMSEATin = -1; // Flag would be -1 if New record is added or OfficeId is changed.
                    dictParams.Clear();
                    sql = sql.Append("INSERT INTO ENTITY_X_MMSEA(ENT_MMSEA_ROW_ID, ENTITY_ID ,MMSEA_REPRTER_TEXT, MMSEA_OFE_STE_TEXT, LINE_OF_BUS_CODE,MMSEA_TIN_EDT_FLAG, ");
                    sql.Append("ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD, REPORT_SCHED_CODE, SECOND_LOB_CODE, RECOVERY_AGENT_NAME, RECOVERY_AGENT_ADDR1, ");
                    sql.Append("RECOVERY_AGENT_ADDR2, RECOVERY_AGENT_CITY, RECOVERY_AGENT_STATE_ID, RECOVERY_AGENT_ZIP_CODE) ");
                    sql.Append("VALUES( ~ROW_ID~ , ~EntityId~, ~ReporterId~ , ~OfficeSiteId~ , ~Lob~ , ~TinEditFlag~, ");
                    sql.Append("~AddedBy~ , ~UpdatedBy~, ~AddedOn~ , ~UpdatedOn~ , ~ScheduleCode~, ~SecondLob~ , ~AgentName~, ~Address1~, ~Address2~, ~City~, ~State~, ~Zip~)");
                    dictParams.Add("ROW_ID", Utilities.GetNextUID(m_UserLogin.objRiskmasterDatabase.ConnectionString, "ENTITY_X_MMSEA", m_UserLogin.ClientId));
                    dictParams.Add("EntityId", objMmsea.EntityEID);
                    dictParams.Add("ReporterId", objMmsea.MMSEAReporterID);
                    dictParams.Add("OfficeSiteId", objMmsea.MMSEAOfficeSiteID);
                    dictParams.Add("Lob", objMmsea.LineOfBusCode);
                    dictParams.Add("TinEditFlag", objMmsea.MMSEATINEditFlag);
                    dictParams.Add("AddedBy", m_UserLogin.LoginName);
                    dictParams.Add("UpdatedBy", m_UserLogin.LoginName);
                    dictParams.Add("AddedOn", DateTime.Now);
                    dictParams.Add("UpdatedOn", DateTime.Now);
                    dictParams.Add("ScheduleCode", objMmsea.ScheduleCode);
                    dictParams.Add("SecondLob", objMmsea.SecondLobCode);
                    dictParams.Add("AgentName", objMmsea.RecoveryAgentName);
                    dictParams.Add("Address1", objMmsea.Address1);
                    dictParams.Add("Address2", objMmsea.Address2);
                    dictParams.Add("City", objMmsea.City);
                    dictParams.Add("State", objMmsea.State);
                    dictParams.Add("Zip", objMmsea.MMSEAZip);
                    DbFactory.ExecuteScalar(m_UserLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams);
                    success = true;
                }

                return success;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("RMUtilities.SaveDedReserveMapping.Error", m_UserLogin.ClientId), p_objExp);
            }
        }

        /// <summary>
        /// Saves MMSEA Medicare List.
        /// </summary>
        /// <param name="objMmsea">MMSEA Model Instance.</param>
        /// <returns>True if saved.</returns>
        public bool SaveMMSEAMedicareList(CmmseaModel objMmsea)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            int lobCode = default;
            int secondLobCode = default;
            int rowId = default;
            StringBuilder sql = new StringBuilder();
            bool success = false;
            try
            {
                if (!string.IsNullOrEmpty(m_UserLogin.objRiskmasterDatabase.ConnectionString))
                {
                    this.ValidateData(objMmsea, m_UserLogin, dictParams, ref lobCode, ref secondLobCode, ref rowId);
                    objMmsea.EntityEID = -2;
                    if (objMmsea.EntMMSEARowID > 0)
                    {
                        objMmsea.MMSEATin = objMmsea.MMSEATINEditFlag ? -1 : 0;
                    }
                    else
                    {
                        objMmsea.MMSEATin = -1; // Flag would be -1 if New record is added or OfficeId is changed.
                    }

                    dictParams.Clear();
                    sql.Append("UPDATE ENTITY_X_MMSEA SET ENTITY_ID = ~EntityId~, MMSEA_REPRTER_TEXT = ~ReporterId~, MMSEA_OFE_STE_TEXT = ~OfficeSiteId~, ");
                    sql.Append("LINE_OF_BUS_CODE = ~Lob~, MMSEA_TIN_EDT_FLAG = ~TinEditFlag~, REPORT_SCHED_CODE = ~ScheduleCode~, SECOND_LOB_CODE = ~SecondLob~,");
                    sql.Append("RECOVERY_AGENT_NAME = ~AgentName~, RECOVERY_AGENT_ADDR1 = ~Address1~, RECOVERY_AGENT_ADDR2 = ~Address2~, RECOVERY_AGENT_CITY = ~City~,");
                    sql.Append("RECOVERY_AGENT_STATE_ID = ~State~, RECOVERY_AGENT_ZIP_CODE = ~Zip~,");
                    sql.Append(" UPDATED_BY_USER = ~UpdatedBy~, DTTM_RCD_LAST_UPD = ~UpdatedOn~ WHERE ENT_MMSEA_ROW_ID = ~ROW_ID~");
                    dictParams.Add("EntityId", objMmsea.EntityEID);
                    dictParams.Add("ReporterId", objMmsea.MMSEAReporterID);
                    dictParams.Add("OfficeSiteId", objMmsea.MMSEAOfficeSiteID);
                    dictParams.Add("Lob", objMmsea.LineOfBusCode);
                    dictParams.Add("TinEditFlag", objMmsea.MMSEATINEditFlag);
                    dictParams.Add("ScheduleCode", objMmsea.ScheduleCode);
                    dictParams.Add("SecondLob", objMmsea.SecondLobCode);
                    dictParams.Add("AgentName", objMmsea.RecoveryAgentName);
                    dictParams.Add("Address1", objMmsea.Address1);
                    dictParams.Add("Address2", objMmsea.Address2);
                    dictParams.Add("City", objMmsea.City);
                    dictParams.Add("State", objMmsea.State);
                    dictParams.Add("Zip", objMmsea.MMSEAZip);
                    dictParams.Add("UpdatedBy", m_UserLogin.LoginName);
                    dictParams.Add("UpdatedOn", DateTime.Now);
                    dictParams.Add("ROW_ID", objMmsea.EntMMSEARowID);
                    DbFactory.ExecuteNonQuery(m_UserLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams);
                    success = true;
                }

                return success;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("RMUtilities.SaveDedReserveMapping.Error", m_UserLogin.ClientId), p_objExp);
            }
        }

        private void ValidateData(CmmseaModel objMmsea, UserLogin userLogin, Dictionary<string, object> dictParams, ref int lobCode, ref int secondLobCode, ref int rowId)
        {
            if (!string.IsNullOrEmpty(userLogin.objRiskmasterDatabase.ConnectionString))
            {
                string sSql = "SELECT COUNT(*) FROM ENTITY_X_MMSEA WHERE ENTITY_ID = ~EntityId~";
                dictParams.Add("EntityId", objMmsea.EntityEID);
                int count = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams), userLogin.ClientId);
                sSql = "SELECT * FROM ENTITY_X_MMSEA WHERE ENTITY_ID = ~EntityId~";
                using DbReader objReader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                if (objReader.Read())
                {
                    rowId = objReader.GetInt32("ENT_MMSEA_ROW_ID");
                    lobCode = objReader.GetInt32("LINE_OF_BUS_CODE");
                    secondLobCode = objReader.GetInt32("SECOND_LOB_CODE");
                    if (objMmsea.LineOfBusCode != -3)
                    {
                        if (secondLobCode == 0)
                        {
                            this.ProcessSecondLob(objMmsea, userLogin, lobCode, rowId);
                        }
                        else
                        {
                            this.ProcessOtherLOB(objMmsea, userLogin, lobCode, secondLobCode, rowId);
                        }
                    }
                    else
                    {
                        this.ValidateLineOfBusiness(objMmsea, userLogin, lobCode, rowId, count);
                    }
                }
            }
        }

        private void ValidateLineOfBusiness(CmmseaModel objMmsea, UserLogin objUserLogin, int lobCode, int rowId, int count)
        {
            if (lobCode != -3 && objMmsea.EntMMSEARowID < 0)
            {
                throw new RMAppException(Globalization.GetString("ErrorLOBAlreadyUsed", objUserLogin.ClientId));
            }
            else if (lobCode != -3 && objMmsea.EntMMSEARowID > 0 && count > 1)
            {
                throw new RMAppException(Globalization.GetString("ErrorLOBAlreadyUsed", objUserLogin.ClientId));
            }
            else
            {
                if (lobCode == objMmsea.LineOfBusCode && objMmsea.EntMMSEARowID != rowId)
                {
                    throw new RMAppException(Globalization.GetString("ErrorLOBAlreadyUsed", objUserLogin.ClientId));
                }
            }
        }

        private void ProcessOtherLOB(CmmseaModel objMmsea, UserLogin objUserLogin, int lobCode, int secondLobCode, int rowId)
        {
            if (objMmsea.EntMMSEARowID != rowId && (lobCode == objMmsea.LineOfBusCode || secondLobCode == objMmsea.LineOfBusCode || lobCode == objMmsea.SecondLobCode || secondLobCode == objMmsea.SecondLobCode))
            {
                if ((lobCode == objMmsea.LineOfBusCode) || (secondLobCode == objMmsea.LineOfBusCode))
                {
                    throw new RMAppException(Globalization.GetString("ErrorLOBAlreadyUsed", objUserLogin.ClientId));
                }
                else
                {
                    throw new RMAppException(Globalization.GetString("ErrorSecondLOBAlreadyUsed", objUserLogin.ClientId));
                }
            }
        }

        private void ProcessSecondLob(CmmseaModel objMmsea, UserLogin objUserLogin, int lobCode, int rowId)
        {
            if (lobCode == -3 && objMmsea.EntMMSEARowID < 0)
            {
                throw new RMAppException(Globalization.GetString("ErrorLOBAlreadyUsed", objUserLogin.ClientId));
            }
            else if (objMmsea.EntMMSEARowID != rowId)
            {
                if (lobCode == objMmsea.LineOfBusCode)
                {
                    throw new RMAppException(Globalization.GetString("ErrorLOBAlreadyUsed", objUserLogin.ClientId));
                }
                else if (objMmsea.SecondLobCode != 0 && lobCode == objMmsea.SecondLobCode)
                {
                    throw new RMAppException(Globalization.GetString("ErrorSecondLOBAlreadyUsed", objUserLogin.ClientId));
                }
            }
        }

        private string GetCodeInfo(int sLobCode)
        {
            return sLobCode switch
            {
                0 => string.Empty,
                241 => "GC - General Claims",
                242 => "VA - Vehicle Accident Claims",
                243 => "WC - Workers' Compensation",
                847 => "HC - Health Claims",
                844 => "DI - Non Occupational Claims",
                845 => "PC - Property Claims",
                846 => "LC - Life Claims",
                _ => "All",
            };
        }
    }
}
