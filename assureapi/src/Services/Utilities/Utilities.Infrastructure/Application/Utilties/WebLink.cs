namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using Microsoft.Extensions.Configuration;
    using System.Xml;
    using Claims.Common;
    using Claims.Models;
    using System;
    using Claims.Cache;
    using Claims.Security;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using System.Text;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Web Link Application Class.
    /// </summary>
    public class WebLink : UtilitiesUIListBase
    {
        private readonly string m_sUserName;

        private readonly string m_sSecDsn;

        private readonly int m_iClientId;

        private readonly int m_iDSNId;

        private readonly IConfiguration localConfig;

        private readonly ConnectionStrings connectionstringkeys;

        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="userlogin">user login.</param>
        public WebLink(UserLogin userlogin) : base(userlogin, userlogin.ClientId)
        {
            m_sUserName = userlogin.LoginName;
            ConnectString = userlogin.objRiskmasterDatabase.ConnectionString;
            localConfig = userlogin.Configuration;
            connectionstringkeys = userlogin.ConnectionStrings;
            m_iClientId = userlogin.ClientId;
            m_iDSNId = userlogin.objRiskmasterDatabase.DataSourceId;
            m_sSecDsn = userlogin.ConnectionStrings.RMXSecurity;
        }

        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            string sSql;
            XmlElement objXMLElement;
            XmlNode objXMLNode;
            XmlNode objXMLNode2;
            DbReader objReader;
            DbReader objReader2;

            try
            {
                using (DbConnection objConn = DbFactory.GetDbConnection(ConnectString))
                {
                    objConn.Open();
                    sSql = "SELECT ROW_ID,TYPE,ITEM,VALUE,USE_AS_SUPPLEMENTAL_LINK FROM SYS_SETTINGS";

                    objXMLNode = p_objXmlDocument.SelectSingleNode("//WebLink");
                    using (objReader = objConn.ExecuteReader(sSql))
                    {
                        while (objReader.Read())
                        {
                            objXMLElement = p_objXmlDocument.CreateElement("control");
                            string id = objReader["ROW_ID"].ToString();
                            objXMLElement.SetAttribute("id", id);
                            objXMLElement.SetAttribute("Type", objReader["TYPE"].ToString());
                            objXMLElement.SetAttribute("URLShortName", objReader["ITEM"].ToString());
                            objXMLElement.SetAttribute("URLString", objReader["VALUE"].ToString());
                            string supplement = objReader["USE_AS_SUPPLEMENTAL_LINK"].ToString();
                            if (supplement == "" || supplement == "0")
                            {
                                objXMLElement.SetAttribute("UseAsSupplementalLink", "FALSE");
                            }
                            else
                            {
                                objXMLElement.SetAttribute("UseAsSupplementalLink", "TRUE");
                            }
                            objXMLNode.AppendChild(objXMLElement);

                            string sql = "SELECT USER_ID FROM WEB_LINKS_PERMISSION WHERE ROW_ID = ~id~";
                            dictParams.Clear();
                            dictParams.Add("id", id);
                            using (objReader2 = DbFactory.ExecuteReader(ConnectString, sql, dictParams))
                            {
                                if (objReader2.Read() && objReader2["USER_ID"].ToString() == "0")
                                {
                                    objXMLNode2 = objXMLNode.SelectSingleNode($"//control[@id= {id} ]");
                                    objXMLElement = p_objXmlDocument.CreateElement("UserList");
                                    objXMLElement.SetAttribute("value", "0");
                                    objXMLElement.SetAttribute("URLType", "PUBLIC");
                                    objXMLElement.InnerText = "ALL USERS";
                                    objXMLNode2.AppendChild(objXMLElement);
                                    objXMLNode.AppendChild(objXMLNode2);
                                }
                                else
                                {
                                    p_objXmlDocument = GetPrivateURLData(p_objXmlDocument, id);
                                }
                            }
                        }
                    }
                }

                return p_objXmlDocument;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("WebLink.Get.Error", m_iClientId), ex);
            }
        }

        public XmlDocument GetPrivateURLData(XmlDocument p_objXmlDoc, string id)
        {
            string sSql;
            DbReader objReader;
            XmlNode objNode;
            XmlElement objElement;

            sSql = "SELECT USER_ID FROM WEB_LINKS_PERMISSION WHERE ROW_ID = ~id~";
            using (objReader = DbFactory.ExecuteReader(ConnectString, sSql, dictParams))
            {
                objNode = p_objXmlDoc.SelectSingleNode($"//control[@id='{id}']");

                objElement = p_objXmlDoc.CreateElement("UserList");
                while (objReader.Read())
                {
                    if (objReader["USER_ID"].ToString() != "0")
                    {
                        objElement.SetAttribute("URLType", "PRIVATE");
                        GetUserData(p_objXmlDoc, objElement, Conversion.ConvertObjToInt(objReader["USER_ID"], m_iClientId));

                        objNode.AppendChild(objElement);
                    }
                }
            }

            return p_objXmlDoc;
        }

        public XmlElement GetUserData(XmlDocument p_objXmlDoc, XmlElement objElement, int userId)
        {
            XmlElement objRowTxt;
            LocalCache objCache;
            DbReader objReader;

            objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionstringkeys);
            string sSql = "SELECT LOGIN_NAME FROM USER_DETAILS_TABLE WHERE USER_ID = ~userId~";
            dictParams.Clear();
            dictParams.Add("userId", userId.ToString());
            using (objReader = DbFactory.ExecuteReader(m_sSecDsn, sSql, dictParams))
            {
                if (objReader.Read() && objReader["LOGIN_NAME"].ToString() != null)
                {
                    objRowTxt = p_objXmlDoc.CreateElement("UserListOption");
                    objRowTxt.SetAttribute("value", userId.ToString());
                    objRowTxt.InnerText = objCache.GetSystemLoginName(userId, m_iDSNId, m_sSecDsn, m_iClientId);
                    objElement.AppendChild(objRowTxt);
                }
            }
            objCache.Dispose();

            return objElement;
        }

        public XmlDocument SaveUrl(XmlDocument p_objXmlDoc)
        {

            bool bIsNew = false;
            string sURLType;
            string sURLValue;
            string sURLDescription;

            string sSelectedUsers = null;
            DbWriter dbWriter;
            string sUseAsSupplementalLink;
            int iUseAsSupplementalLink;
            int irowId = 0;
            try
            {
                if (p_objXmlDoc.SelectSingleNode("/form/group/WebLink/rowId") != null && p_objXmlDoc.SelectSingleNode("/form/group/WebLink/rowId").InnerText != "0")
                {
                    irowId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("/form/group/WebLink/rowId").InnerText);
                }

                if (irowId == 0)
                {
                    irowId = Claims.Common.Utilities.GetNextUID(ConnectString, "SYS_SETTINGS", m_iClientId);
                    bIsNew = true;
                }

                sURLType = p_objXmlDoc.SelectSingleNode("/form/group/WebLink/URLType").InnerText;

                if (p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/SelectedUsersID") != null)
                {
                    sSelectedUsers = p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/SelectedUsersID").InnerText;
                }

                sURLValue = p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/URLShortName").InnerText;

                string sSql = "SELECT COUNT(*) FROM SYS_SETTINGS WHERE ITEM = ~sURLValue~";
                dictParams.Add("sURLValue", sURLValue);
                int count = Convert.ToInt32(DbFactory.ExecuteScalar(ConnectString, sSql, dictParams));

                sURLDescription = p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/URLString").InnerText;
                sURLDescription = System.Web.HttpUtility.HtmlDecode(sURLDescription);

                sUseAsSupplementalLink = p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/UseAsSupplementalLink").InnerText;
                iUseAsSupplementalLink = sUseAsSupplementalLink.ToLower() == "true" ? -1 : 0;

                dbWriter = DbFactory.GetDbWriter(ConnectString);
                dbWriter.Tables.Add("SYS_SETTINGS");
                if (bIsNew)
                {
                    dbWriter.Fields.Add("ROW_ID", irowId);
                }
                dbWriter.Fields.Add("TYPE", "URL");
                dbWriter.Fields.Add("COMPONENT", "");
                if (bIsNew)
                {
                    //Enhancement required if table structure changes for SYS_SETTINGS table in future.
                    if (count == 0)
                    {
                        dbWriter.Fields.Add("ITEM", sURLValue);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("ValidationURLUniqueShortNameCheck", m_iClientId));
                    }
                }
                else
                {
                    UpdateItemDetails(dbWriter, irowId, count, sURLValue);
                }
                dbWriter.Fields.Add("VALUE", sURLDescription);
                dbWriter.Fields.Add("DESCRIPTION", null);
                dbWriter.Fields.Add("CATEGORY", null);
                dbWriter.Fields.Add("DTTM_RCD_ADDED", Conversion.ToDbDate(Conversion.GetOverRideDate(m_iClientId, localConfig, connectionstringkeys)));
                dbWriter.Fields.Add("ADDED_BY_USER", m_sUserName);
                dbWriter.Fields.Add("UPDATED_BY_USER", m_sUserName);
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDate(Conversion.GetOverRideDate(m_iClientId, localConfig, connectionstringkeys)));
                dbWriter.Fields.Add("USE_AS_SUPPLEMENTAL_LINK", iUseAsSupplementalLink);
                if (!bIsNew)
                {
                    dbWriter.Where.Add("ROW_ID = " + irowId);
                }

                dbWriter.Execute();
                dbWriter.Dispose();
                SaveDetails(irowId, sSelectedUsers, sURLType);
                return p_objXmlDoc;

            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WebLink.SaveUrl.Error", m_iClientId), p_objEx);
            }

        }

        public DbWriter UpdateItemDetails(DbWriter dbWriter, int irowId, int count, string sURLValue)
        {
            string sql = "SELECT ITEM FROM SYS_SETTINGS WHERE ROW_ID = ~rowId~";
            dictParams.Add("rowId", irowId.ToString());
            string shortName = DbFactory.ExecuteScalar(ConnectString, sql, dictParams).ToString();
            if ((count == 0 && shortName != sURLValue) || (count > 0 && shortName == sURLValue))
            {
                dbWriter.Fields.Add("ITEM", sURLValue);
            }
            else
            {
                throw new RMAppException(Globalization.GetString("ValidationURLUniqueShortNameCheck", m_iClientId));
            }
            return dbWriter;
        }


        public void SaveDetails(int irowId, string sSelectedUsers, string sURLType)
        {
            string sSql;
            StringBuilder sbSql;
            DbConnection objConn;
            string[] arrUsers;

            try
            {
                using (objConn = DbFactory.GetDbConnection(ConnectString))
                {
                    sSql = "DELETE FROM WEB_LINKS_PERMISSION WHERE ROW_ID = ~irowId~";
                    dictParams.Add("irowId", irowId.ToString());
                    DbFactory.ExecuteScalar(ConnectString, sSql, dictParams);
                    sbSql = new StringBuilder();
                    if (sURLType.ToUpper() == "PUBLIC")
                    {
                        sbSql.Append("INSERT INTO WEB_LINKS_PERMISSION VALUES (~irowId~,0)");
                        DbFactory.ExecuteScalar(ConnectString, sbSql.ToString(), dictParams);
                    }
                    else
                    {
                        arrUsers = sSelectedUsers.Split(' ');
                        HashSet<string> hash = new(arrUsers);
                        arrUsers = hash.ToArray();
                        if (arrUsers.Length > 0)
                        {
                            for (int i = 0; i < arrUsers.Length; i++)
                            {
                                if (arrUsers[i].ToString().Trim() != "")
                                {
                                    sbSql.Length = 0;
                                    sbSql.Append("INSERT INTO WEB_LINKS_PERMISSION VALUES (~irowId~,~arrUsers~)");
                                    dictParams.Clear();
                                    dictParams.Add("irowId", irowId.ToString());
                                    dictParams.Add("arrUsers", arrUsers[i].ToString());
                                    DbFactory.ExecuteScalar(ConnectString, sbSql.ToString(), dictParams);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("WebLink.SaveUrl.Error", m_iClientId), ex);
            }
        }

        public XmlDocument DeleteUrl(XmlDocument p_objXmlDoc)
        {
            string sSql;
            int irowId = 0;
            try
            {
                if (p_objXmlDoc.SelectSingleNode("/form/group/WebLink/rowId") != null && p_objXmlDoc.SelectSingleNode("form/group/WebLink/rowId").InnerText != "0")
                {
                    irowId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("/form/group/WebLink/rowId").InnerText);
                }

                sSql = "DELETE FROM SYS_SETTINGS WHERE ROW_ID = ~irowId~";
                dictParams.Add("irowId", irowId.ToString());
                DbFactory.ExecuteReader(ConnectString, sSql, dictParams);

                sSql = "DELETE FROM WEB_LINKS_PERMISSION WHERE ROW_ID = ~irowId~";
                DbFactory.ExecuteReader(ConnectString, sSql, dictParams);
                if (p_objXmlDoc.SelectSingleNode("/form/group/WebLink/rowId") != null)
                {
                    p_objXmlDoc.SelectSingleNode("/form/group/WebLink/rowId").InnerText = "0";
                }

                if (p_objXmlDoc.SelectSingleNode("/form/group/WebLink/URLType") != null)
                {
                    p_objXmlDoc.SelectSingleNode("/form/group/WebLink/URLType").InnerText = "";
                }

                if (p_objXmlDoc.SelectSingleNode("/form/group/WebLink/SelectedUsers") != null)
                {
                    p_objXmlDoc.SelectSingleNode("/form/group/WebLink/SelectedUsers").InnerText = "";
                }

                if (p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/URLShortName") != null)
                {
                    p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/URLShortName").InnerText = "";
                }

                if (p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/URLString") != null)
                {
                    p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/URLString").InnerText = "";
                }
                if (p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/UseAsSupplementalLink") != null)
                {
                    p_objXmlDoc.SelectSingleNode("/form/group/displaycolumn/control/UseAsSupplementalLink").InnerText = "False";
                }
                return p_objXmlDoc;
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WebLink.Delete.Error", m_iClientId), p_objEx);
            }

        }

    }
}