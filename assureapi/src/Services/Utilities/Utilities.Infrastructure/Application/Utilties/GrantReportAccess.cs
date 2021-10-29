namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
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
    ///Purpose :   This class Creates, Edits, Fetches Users Report Access Permissions information.
    /// </summary>
    public class GrantReportAccess : UtilitiesUIListBase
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
        /// GrantReportAccess
        /// </summary>
        /// <param name="p_sConnString"></param>
        /// <param name="p_iClientId"></param>
        /// <param name="p_UserLogin"></param>
        /// <param name="configJson"></param>
        /// <param name="ConnectionStringKeys"></param>
        public GrantReportAccess(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            clientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }
        #endregion

        #region Public Functions
        /// <summary>
        /// Function Saves Users Report Access Permissions information
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public bool Save(XmlDocument p_objXmlDocument)
        {
            DbReader objReader = null;
            bool bReturnValue = false;
            string[] arrUsers = null;
            string[] arrReports = null;
            try
            {
                ArrayList objQuery = new ArrayList();

                XmlNode objTempNode = p_objXmlDocument.SelectSingleNode("/ReportsAccess/Reports");
                if (objTempNode != null && objTempNode.InnerText != null)
                {
                    arrReports = objTempNode.InnerText.Split(",".ToCharArray());

                }

                objTempNode = p_objXmlDocument.SelectSingleNode("/ReportsAccess/Users");
                if (objTempNode != null && objTempNode.InnerText != null)
                {
                    arrUsers = objTempNode.InnerText.Split(",".ToCharArray());
                }
                if (arrUsers != null && arrReports != null)
                {
                    for (int i = 0; i < arrUsers.Length; i++)
                    {
                        for (int j = 0; j < arrReports.Length; j++)

                        {
                            UpdateReports(arrUsers, arrReports, ref objQuery, i, j);
                        }
                    }
                }
                UTILITY.Save(objQuery, connectionStrings.TaskManagerDataSource, clientId);
                bReturnValue = true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("GrantReportAccess.Save.Error", clientId), p_objEx);
            }
            finally
            {
                if (objReader != null)
                    objReader.Dispose();
            }
            return bReturnValue;
        }

        /// <summary>
        /// UpdateReports.
        /// </summary>
        /// <param name="arrUsers"></param>
        /// <param name="arrReports"></param>
        /// <param name="objQuery"></param>
        /// <param name="i"></param>
        /// <param name="j"></param>
        /// <returns></returns>
        private void UpdateReports(string[] arrUsers, string[] arrReports,ref ArrayList objQuery, int i, int j)
        {
            DbReader objReader;
            string sSql = string.Format("SELECT USER_ID FROM TM_REPORTS_PERM WHERE USER_ID={0} AND REPORT_ID={1}", arrUsers[i], arrReports[j]);
            string sQuery;            
            using (objReader = DbFactory.GetDbReader(connectionStrings.TaskManagerDataSource, sSql))
            {
                if (!objReader.Read())
                {
                    sQuery = string.Format("INSERT INTO TM_REPORTS_PERM (USER_ID, REPORT_ID) VALUES( {0},{1})", arrUsers[i], arrReports[j]);
                }
                else
                {
                    sQuery = string.Format("UPDATE TM_REPORTS_PERM SET USER_ID={0},REPORT_ID={1} WHERE USER_ID={0} AND REPORT_ID={1}", arrUsers[i], arrReports[j]);
                }
            }
            objQuery.Add(sQuery);            
        }

        /// <summary>
        /// Retrieves data to load on to the screen
        /// </summary>
        /// <returns>XmlDocument containing data to be shown on screen</returns>
        public XmlDocument GetGrantReportAccess()
        {
            try
            {
                XmlDocument objDOM = new XmlDocument();

                XmlElement objElemParent = objDOM.CreateElement("ReportsAccessList");
                objDOM.AppendChild(objElemParent);

                StringBuilder sbSql = new StringBuilder();
                sbSql.Append("SELECT TM_REPORTS.REPORT_ID, REPORT_NAME, REPORT_DESC FROM TM_REPORTS ORDER BY REPORT_NAME");
                XmlElement objElemChild = objDOM.CreateElement("ReportsTM");
                objDOM.FirstChild.AppendChild(objElemChild);
                XmlElement objElemTemp;
                DbReader objReader;
                using (objReader = DbFactory.GetDbReader(connectionStrings.TaskManagerDataSource, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("option");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("REPORT_ID")));
                        string sReportName = Conversion.ConvertObjToStr(objReader.GetValue("REPORT_NAME"));
                        string sReportDesc = Conversion.ConvertObjToStr(objReader.GetValue("REPORT_DESC"));
                        objElemTemp.InnerText = sReportName + " - " + sReportDesc;
                        objElemChild.AppendChild(objElemTemp);
                    }
                }

                objElemChild = objDOM.CreateElement("Users");
                objDOM.FirstChild.AppendChild(objElemChild);
                sbSql = new StringBuilder();

                sbSql.Append("SELECT DISTINCT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME");
                sbSql.Append(" FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID");
                sbSql.Append(" ORDER BY USER_DETAILS_TABLE.LOGIN_NAME");

                using (objReader = DbFactory.GetDbReader(connectionStrings.RMXSecurity, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        string sLName = Conversion.ConvertObjToStr(objReader.GetValue("LAST_NAME"));
                        string sFName = Conversion.ConvertObjToStr(objReader.GetValue("FIRST_NAME"));
                        sLName = sFName + " " + sLName;
                        string sName = Conversion.ConvertObjToStr(objReader.GetValue("LOGIN_NAME"));
                        sName = sName + " (" + sLName + ")";
                        objElemTemp = objDOM.CreateElement("option");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("USER_ID")));
                        objElemTemp.InnerText = sName;
                        objElemChild.AppendChild(objElemTemp);
                    }
                }

                return objDOM;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("GrantReportAccess.Get.Error", clientId), p_objEx);
            }
        }
        #endregion
    }
}

