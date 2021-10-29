namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;

    /// <summary>
    ///Purpose :   This class Creates, Edits, Fetches Report Access Management information.
    /// </summary>
    public class ReportAccessMgmt : UtilitiesUIListBase
    {
        #region Private variables
        /// <summary>
        /// Connection String List property.
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// ClientId property
        /// </summary>
        private readonly int clientId;
        #endregion

        #region Constructor
        /// <summary>
        /// ReportAccessMgmt
        /// </summary>
        /// <param name="p_sConnString"></param>
        /// <param name="p_iClientId"></param>
        /// <param name="p_UserLogin"></param>
        /// <param name="configJson"></param>
        /// <param name="ConnectionStringKeys"></param>
        public ReportAccessMgmt(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            clientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        #endregion

        #region Public Functions
        /// <summary>
        /// Function Saves Report Access Management information
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public bool Save(XmlDocument p_objXmlDocument)
        {
            string sUserId = "";
            string sReportId = "";
            ArrayList objQuerySm;
            ArrayList objQueryOsha;
            XmlNode objTempNode;
            try
            {
                objQuerySm = new ArrayList();
                objQueryOsha = new ArrayList();
                objTempNode = p_objXmlDocument.SelectSingleNode("/RemoveReportAccessRightsList/Reports");
                if (objTempNode != null && objTempNode.InnerText != null)
                {
                    sReportId = objTempNode.InnerText;
                }
                objTempNode = p_objXmlDocument.SelectSingleNode("/RemoveReportAccessRightsList/Users");
                if (objTempNode != null && objTempNode.InnerText != null)
                {
                    sUserId = objTempNode.InnerText;
                }

                string sQuery = "DELETE FROM TM_REPORTS_PERM WHERE USER_ID =" + sUserId + " AND REPORT_ID=" + sReportId;
                objQueryOsha.Add(sQuery);
                UTILITY.Save(objQueryOsha, connectionStrings.TaskManagerDataSource, clientId);

                bool bReturnValue = true;
                return bReturnValue;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ReportAccessMgmt.Save.Error", clientId), p_objEx);
            }
        }

        /// <summary>
        /// Retrieves data to load on to the screen
        /// </summary>
        /// <returns>XmlDocument containing data to be shown on screen</returns>
        public XmlDocument Get(XmlDocument p_objXmlIn)
        {
            XmlDocument objDOM = null;
            XmlNode objXMLNode;
            XmlElement objXmlRootElem;
            XmlElement objElemParent;
            try
            {
                objXMLNode = p_objXmlIn.SelectSingleNode("//RemoveReportAccessRightsList");
                if (objXMLNode != null)
                {
                    GetReportDetails(out List<(int userId, string reportName, string reportDesc, string name, int reportId)> reportDetails);

                    reportDetails.ForEach(x =>
                    {
                        objElemParent = p_objXmlIn.CreateElement("RemoveReportAccessRights");
                        objXmlRootElem = p_objXmlIn.CreateElement("UserId");
                        objXmlRootElem.InnerText = x.userId.ToString();
                        objElemParent.AppendChild(objXmlRootElem as XmlNode);

                        objXmlRootElem = p_objXmlIn.CreateElement("UserName");
                        objXmlRootElem.InnerText = x.name;
                        objElemParent.AppendChild(objXmlRootElem as XmlNode);

                        objXmlRootElem = p_objXmlIn.CreateElement("ReportId");
                        objXmlRootElem.InnerText = x.reportId.ToString();
                        objElemParent.AppendChild(objXmlRootElem as XmlNode);

                        objXmlRootElem = p_objXmlIn.CreateElement("ReportName");
                        objXmlRootElem.InnerText = x.reportName;
                        objElemParent.AppendChild(objXmlRootElem as XmlNode);

                        objXmlRootElem = p_objXmlIn.CreateElement("ReportDesc");
                        objXmlRootElem.InnerText = x.reportDesc;
                        objElemParent.AppendChild(objXmlRootElem as XmlNode);
                        objXMLNode.AppendChild(objElemParent);

                        objXmlRootElem = p_objXmlIn.CreateElement("UserList");
                        objXmlRootElem.InnerText = x.name;
                        objXmlRootElem.SetAttribute("UserId", x.userId.ToString());
                        objXmlRootElem.SetAttribute("Type", "U");
                        objElemParent.AppendChild(objXmlRootElem as XmlNode);

                        objXmlRootElem = p_objXmlIn.CreateElement("ReportList");
                        objXmlRootElem.InnerText = x.reportId.ToString();
                        objElemParent.AppendChild(objXmlRootElem as XmlNode);
                    });

                    objDOM = p_objXmlIn;
                }

                return objDOM;
            }

            catch (RMAppException)
            {
                throw;
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ReportAccessMgmt.Get.Error", clientId), p_objEx);
            }
        }

        private void GetReportDetails(out List<(int userId, string reportName, string reportDesc, string name, int reportId)> reportDetails)
        {
            Dictionary<string, int> sqlParameters;
            reportDetails = new List<(int userId, string reportName, string reportDesc, string name, int reportId)>();
            List <(int userId, string reportName, string reportDesc, int reportId)> details = new List<(int userId, string reportName, string reportDesc,int reportId)>();
            StringBuilder sboshaSql = new StringBuilder();
            sboshaSql.Append("SELECT USER_ID, TM_REPORTS.REPORT_ID, REPORT_NAME, REPORT_DESC FROM TM_REPORTS, TM_REPORTS_PERM  WHERE TM_REPORTS_PERM.REPORT_ID = TM_REPORTS.REPORT_ID");
            sboshaSql.Append(" ORDER BY USER_ID,REPORT_NAME");
            using DbReader objReader = DbFactory.GetDbReader(connectionStrings.TaskManagerDataSource, sboshaSql.ToString());
            while (objReader.Read())
            {
                details.Add((objReader.GetInt("USER_ID"), objReader.GetString("REPORT_NAME"), objReader.GetString("REPORT_DESC"), objReader.GetInt("REPORT_ID")));
            }

            StringBuilder sbSecSql = new StringBuilder();
            sbSecSql.Append("SELECT USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME");
            sbSecSql.Append(" FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID AND USER_TABLE.USER_ID = ~UserId~");
            foreach (var (userId, reportName, reportDesc, reportId) in details)
            {
                sqlParameters = new Dictionary<string, int>
                {
                    { "UserId", userId }
                };

                using DbReader objDbRdr = DbFactory.ExecuteReader(connectionStrings.RMXSecurity, sbSecSql.ToString(), sqlParameters);
                if (objDbRdr != null && objDbRdr.Read())
                {
                    string name = $"{objDbRdr.GetString("LOGIN_NAME")} ({objDbRdr.GetString("FIRST_NAME")} {objDbRdr.GetString("LAST_NAME")})";
                    reportDetails.Add((userId, reportName, reportDesc, name, reportId));

                }
            }           
        }
        #endregion
    }
}

