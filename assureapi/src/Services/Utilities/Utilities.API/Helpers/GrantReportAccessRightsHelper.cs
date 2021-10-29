// <copyright file="GrantReportAccessRightsHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.ReportAccessRights;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// GrantReportAccessRightsHelper.
    /// </summary>
    public static class GrantReportAccessRightsHelper
    {
        /// <summary>
        /// GetGrantReportAccess.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="grantReportAccessRightsAdaptor">The grantReportAccessRightsAdaptor.</param>
        /// <returns>GrantReportAccess.</returns>
        internal static GrantReportAccessRightsList GetGrantReportAccess(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IGrantReportAccessRightsAdaptor grantReportAccessRightsAdaptor)
        {
            GrantReportAccessRightsList grantReportAccessResponse = new GrantReportAccessRightsList();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = InputDocForReportAccess();
            grantReportAccessRightsAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                grantReportAccessResponse = xmlDocumentOut.OuterXml.DeserializeXML<GrantReportAccessRightsList>();
                XmlNode xreportvalues = xmlDocumentOut.SelectSingleNode("//ReportsTM");
                if (xreportvalues != null)
                {
                    grantReportAccessResponse.ReportsTM = GrantReportAccessRightsHelper.FillReportAccessList(xreportvalues);
                }

                XmlNode xuservalues = xmlDocumentOut.SelectSingleNode("//Users");
                if (xuservalues != null)
                {
                    grantReportAccessResponse.Users = GrantReportAccessRightsHelper.FillReportAccessList(xuservalues);
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return grantReportAccessResponse;
        }

        /// <summary>
        /// FillReportAccessList.
        /// </summary>
        /// <param name="xmlNode">xmlNode.</param>
        /// <returns>ReportAccess List.</returns>
        internal static List<GrantReportAccessRights> FillReportAccessList(XmlNode xmlNode)
        {
            GrantReportAccessRights listItem;
            List<GrantReportAccessRights> reportsAccess = new List<GrantReportAccessRights>();
            if (xmlNode != null && xmlNode.InnerXml != "0")
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlNode.OuterXml);
                XmlNodeList xmlNodeList = doc.SelectNodes("//option");
                foreach (XmlNode objdoc in xmlNodeList)
                {
                    string tableLabel = objdoc.InnerText;
                    string tableValue = objdoc.Attributes["value"].Value;
                    listItem = new GrantReportAccessRights()
                    {
                        Value = tableValue,
                        Label = tableLabel,
                    };
                    reportsAccess.Add(listItem);
                }
            }

            return reportsAccess;
        }

        /// <summary>
        /// SaveGrantReportAccess.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="grantReportAccessRightsAdaptor">The grantReportAccessRightsAdaptor.</param>
        /// <param name="reportAccessResponse">The reportAccessResponse.</param>
        /// <returns>output of Update GrantReportAccess Records.</returns>
        internal static bool SaveGrantReportAccess(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IGrantReportAccessRightsAdaptor grantReportAccessRightsAdaptor, SaveGrantReportAccessRights reportAccessResponse)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            XmlDocument xmlTemplate = InputDocForReportAccessSave(reportAccessResponse);
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);

            bool output = grantReportAccessRightsAdaptor.Save(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return output;
        }

        /// <summary>
        /// InputDocForReportAccess.
        /// </summary>
        /// <returns>Input Doc For Report Access.</returns>
        internal static XmlDocument InputDocForReportAccess()
        {
            XElement templateObject = XElement.Parse(@"
             <ReportsAccess>                    
             </ReportsAccess>
            ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputDocForReportAccessSave.
        /// </summary>
        /// <param name="reportAccessResponse">reportAccessResponse.</param>
        /// <returns>Input xml.</returns>
        internal static XmlDocument InputDocForReportAccessSave(SaveGrantReportAccessRights reportAccessResponse)
        {
            XmlDocument objXmlDoc;
            XmlNode objXmlNode;

            objXmlDoc = InputDocForReportAccess();
            objXmlNode = objXmlDoc.SelectSingleNode("//ReportsAccess");

            if (objXmlNode != null)
            {
                XmlElement objXmlRootElem = objXmlDoc.CreateElement("Users");
                objXmlRootElem.InnerText = reportAccessResponse.Users;

                objXmlNode.AppendChild(objXmlRootElem as XmlNode);

                objXmlRootElem = objXmlDoc.CreateElement("Reports");
                objXmlRootElem.InnerText = reportAccessResponse.ReportsTM;

                objXmlNode.AppendChild(objXmlRootElem as XmlNode);
            }

            return objXmlDoc;
        }
    }
}
