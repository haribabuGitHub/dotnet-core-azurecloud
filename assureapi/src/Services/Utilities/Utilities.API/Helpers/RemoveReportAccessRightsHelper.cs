// <copyright file="RemoveReportAccessRightsHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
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
    public static class RemoveReportAccessRightsHelper
    {
        /// <summary>
        /// RemoveReportAccessResponse.
        /// </summary>
        /// <param name="listrow">Listrow.</param>
        /// <returns>Return list.</returns>
        public static RemoveReportAccessRightsListSupp RemoveReportAccessResponse(List<RemoveReportAccessRights> listrow)
        {
            RemoveReportAccessRightsListSupp listSuppRow = new RemoveReportAccessRightsListSupp
            {
                RemoveReportAccessRights = listrow.OrderBy(x => x.UserId).ToList(),
            };
            return listSuppRow;
        }

        /// <summary>
        /// GetRemoveReportAccess.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="removeReportAccessRightsAdaptor">The removeReportAccessRightsAdaptor.</param>
        /// <returns>GrantReportAccess.</returns>
        internal static RemoveReportAccessRightsMapping GetRemoveReportAccess(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IRemoveReportAccessRightsAdaptor removeReportAccessRightsAdaptor)
        {
            RemoveReportAccessRightsMapping removeReportAccessResponse = new RemoveReportAccessRightsMapping();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = InputDocForReportAccess();
            removeReportAccessRightsAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                RemoveReportAccessRightsList response = xmlDocumentOut.OuterXml.DeserializeXML<RemoveReportAccessRightsList>();
                removeReportAccessResponse = new RemoveReportAccessRightsMapping()
                {
                    RemoveReportAccessRightsListRow = RemoveReportAccessResponse(response.RemoveReportAccessRights),
                };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return removeReportAccessResponse;
        }

        /// <summary>
        /// DeleteRemoveReportAccessRights.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="removeReportAccessRightsAdaptor">The removeReportAccessRightsAdaptor.</param>
        /// <param name="userId">The userId.</param>
        /// <param name="reportId">The reportId.</param>
        /// <returns>output of Update RemoveReportAccess Records.</returns>
        internal static bool DeleteRemoveReportAccessRights(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IRemoveReportAccessRightsAdaptor removeReportAccessRightsAdaptor, int userId, int reportId)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            XmlDocument xmlTemplate = InputDocForReportAccessDelete(userId, reportId);
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);

            bool output = removeReportAccessRightsAdaptor.Save(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return output;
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
        /// InputDocForReportAccess.
        /// </summary>
        /// <returns>Input Doc For Report Access.</returns>
        internal static XmlDocument InputDocForReportAccess()
        {
            XElement templateObject = XElement.Parse(@"
             <RemoveReportAccessRightsList> 
             </RemoveReportAccessRightsList>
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
            objXmlNode = objXmlDoc.SelectSingleNode("//RemoveReportAccessRightsList");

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

        /// <summary>
        /// InputDocForReportAccessSave.
        /// </summary>
        /// <param name="userId">The userId.</param>
        /// <param name="reportId">The reportId.</param>
        /// <returns>Input xml.</returns>
        internal static XmlDocument InputDocForReportAccessDelete(int userId, int reportId)
        {
            XmlDocument objXmlDoc;
            XmlNode objXmlNode;

            objXmlDoc = InputDocForReportAccess();
            objXmlNode = objXmlDoc.SelectSingleNode("//RemoveReportAccessRightsList");

            if (objXmlNode != null)
            {
                XmlElement objXmlRootElem = objXmlDoc.CreateElement("Users");
                objXmlRootElem.InnerText = userId.ToString();

                objXmlNode.AppendChild(objXmlRootElem as XmlNode);

                objXmlRootElem = objXmlDoc.CreateElement("Reports");
                objXmlRootElem.InnerText = reportId.ToString();

                objXmlNode.AppendChild(objXmlRootElem as XmlNode);
            }

            return objXmlDoc;
        }
    }
}
