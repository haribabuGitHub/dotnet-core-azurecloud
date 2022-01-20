namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Utilities.Application.Models;

    public class OshaAvailableReports
    {

        private readonly string connectionStrTM;
        private readonly string userID;
        private readonly string userEmailId;
        private readonly int clientId = 0;
        
        /// <summary>
        ///constructor
        /// </summary>
        public OshaAvailableReports(UserLogin objUserLogin, int p_iClientId, ConnectionStrings ConnectionStringKeys)
        {
            clientId = p_iClientId;
            connectionStrTM = ConnectionStringKeys.TaskManagerDataSource;
            userID = Convert.ToString(objUserLogin.UserId);
            userEmailId = objUserLogin.objUser.Email;
        }

        #region GetReportDetails
        ///<Summary>
        /// Gets the details of OSHA reports
        ///</Summary>
        public bool GetReportDetails(XmlDocument p_objXmlDocIn, ref OshaAvailableReportList oshaAvailableReportList)
        {
            string sSQL;
            XmlElement objSMXMLEle;
            string sMenuRequestType = string.Empty;

            try
            {
                oshaAvailableReportList.AvailableReportList = new List<OshaAvailableReport>();

                if (p_objXmlDocIn.SelectSingleNode("//MenuRequestType") != null)
                {
                    objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//MenuRequestType");
                    sMenuRequestType = objSMXMLEle.InnerText;
                }

                sSQL = sMenuRequestType.Equals("adminavailablereports") ? @"select  TM_REPORTS.REPORT_ID AS REPORTID ,TM_REPORTS.REPORT_NAME AS REPORTNAME,TM_REPORTS.REPORT_DESC AS REPORTDESC, TM_REPORTS.PRIVACY_CASE AS PRIVACYCASE FROM TM_REPORTS 
                            Join TM_REPORTS_PERM on TM_REPORTS.REPORT_ID=TM_REPORTS_PERM.REPORT_ID ORDER BY TM_REPORTS.REPORT_NAME"
                        : @"select  TM_REPORTS.REPORT_ID AS REPORTID ,TM_REPORTS.REPORT_NAME AS REPORTNAME,TM_REPORTS.REPORT_DESC AS REPORTDESC, TM_REPORTS.PRIVACY_CASE AS PRIVACYCASE FROM TM_REPORTS 
                            Join TM_REPORTS_PERM on TM_REPORTS.REPORT_ID=TM_REPORTS_PERM.REPORT_ID WHERE TM_REPORTS_PERM.USER_ID =" + userID + "ORDER BY TM_REPORTS.REPORT_NAME";

                using (DbReader objReader = DbFactory.GetDbReader(connectionStrTM, sSQL))
                {
                    while (objReader.Read())
                    {
                        OshaAvailableReport oshaAvailableReport = new OshaAvailableReport
                        {
                            ReportId = objReader.GetValue("REPORTID").ToString(),
                            ReportName = objReader.GetValue("REPORTNAME").ToString(),
                            ReportDesc = objReader.GetValue("REPORTDESC").ToString(),
                            PrivacyCase = Conversion.ConvertObjToInt(objReader.GetValue("PRIVACYCASE"), clientId)
                        };
                        oshaAvailableReportList.AvailableReportList.Add(oshaAvailableReport);
                    }
                }

                sSQL = @"select TASK_TYPE_ID FROM TM_TASK_TYPE WHERE NAME='OSHA Reports'";
                using (DbReader objReader = DbFactory.GetDbReader(connectionStrTM, sSQL))
                {
                    if (objReader.Read())
                    {
                        oshaAvailableReportList.OSHATaskTypeID = objReader.GetValue("TASK_TYPE_ID").ToString();
                    }
                }
            }
            catch (Exception p_objExcepion)
            {
                throw new RMAppException("Error in GetReportDetails() in OshaAvailableReport : ", p_objExcepion);
            }
            return true;

        }
        #endregion

        # region GetXMLByReportID
        ///<Summary>
        /// Gets the XML based on ReportId
        ///</Summary>
        public bool GetXMLByReportID(XmlDocument p_objXmlDocIn, ref DownloadReport downloadReportXml)
        {
            string sMenuRequestType = string.Empty;
            try
            {
                string ReportValue = p_objXmlDocIn.SelectSingleNode("//ReportID").InnerText;
                int ReportID = Convert.ToInt32(ReportValue);

                if (p_objXmlDocIn.SelectSingleNode("//MenuRequestType") != null)
                {
                    XmlElement objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//MenuRequestType");
                    sMenuRequestType = objSMXMLEle.InnerText;
                }

                string sSQL;
              
                sSQL = sMenuRequestType.Equals("adminavailablereports") ? "SELECT TMR.REPORT_XML FROM TM_REPORTS TMR JOIN TM_REPORTS_PERM TMRP ON TMR.REPORT_ID=TMRP.REPORT_ID WHERE TMR.REPORT_ID =" + ReportID
                    : "SELECT TMR.REPORT_XML FROM TM_REPORTS TMR JOIN TM_REPORTS_PERM TMRP ON TMR.REPORT_ID=TMRP.REPORT_ID WHERE TMRP.USER_ID =" + userID + "AND TMR.REPORT_ID =" + ReportID;

                using (DbReader objReader = DbFactory.GetDbReader(connectionStrTM, sSQL))
                {
                    while (objReader.Read())
                    {
                        string reportText = objReader.GetValue("REPORT_XML").ToString();
                        var byteArray = Encoding.UTF8.GetBytes(reportText);
                        downloadReportXml.ReportXml = Convert.ToBase64String(byteArray);
                       
                    }
                }

                downloadReportXml.EmailID = userEmailId;
                
            }
            catch (Exception p_objExcepion)
            {
                throw new RMAppException("Error in GetXMLByReportID() in OshaAvailableReport : ", p_objExcepion);
            }
            
            return true;

        }
        #endregion

    }
}
