// <copyright file="OshaAvailableReportsHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// OshaAvailableReportsHelper.
    /// </summary>
    public static class OshaAvailableReportsHelper
    {
        /// <summary>
        /// Get OSHA Available Reports.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="oshaAvailableReportAdaptor">The sortMasterAdaptor.</param>
        /// <returns>OSHA Available Reports.</returns>
        internal static OshaAvailableReportList GetOshaAvailableReports(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IOshaAvailableReportAdaptor oshaAvailableReportAdaptor)
        {
            OshaAvailableReportList oSHAAvailableReportListResponse = new OshaAvailableReportList();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);

            XmlDocument xmlTemplate = InputDocForOshaAvailableReports(0);
            oshaAvailableReportAdaptor.GetOshaAvailableReports(xmlTemplate, ref oSHAAvailableReportListResponse, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return oSHAAvailableReportListResponse;
        }

        /// <summary>
        /// Get OSHA Available Reports For Download.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="oshaAvailableReportAdaptor">The oshaAvailableReportAdaptor.</param>
        /// <param name="reportId">The Report Id.</param>
        /// <returns>OSHA Available Reports.</returns>
        internal static DownloadReport GetOshaAvailableReportsById(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IOshaAvailableReportAdaptor oshaAvailableReportAdaptor, int reportId)
        {
            DownloadReport downloadReportResponse = new DownloadReport();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlTemplate = InputDocForOshaAvailableReports(reportId);
            oshaAvailableReportAdaptor.GetXMLByReportID(xmlTemplate, ref downloadReportResponse, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return downloadReportResponse;
        }

        /// <summary>
        /// InputDocForOshaAvailableReports.
        /// </summary>
        /// <param name="reportId">The Report Id.</param>
        /// <returns>InputDoc For OSHA Available Reports.</returns>
        internal static XmlDocument InputDocForOshaAvailableReports(int reportId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Document><ParmaList><ReportName></ReportName><ReportDesc></ReportDesc><ReportID>" + reportId + "</ReportID><MenuRequestType>adminavailablereports</MenuRequestType></ParmaList></Document></Message>");

            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }
    }
}
