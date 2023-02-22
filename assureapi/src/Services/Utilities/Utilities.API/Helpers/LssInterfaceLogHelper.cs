// <copyright file="LssInterfaceLogHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Collections;
    using System.IO;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Models.LssInterfaceLog;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// LssInterface  Log Helper.
    /// </summary>
    public static class LssInterfaceLogHelper
    {
        /// <summary>
        /// Load Lss Interface Logs.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="lssInterfaceLogAdaptor">The lssInterfaceLogAdaptor.</param>
        /// <param name="lssLogSearchInput">The lssLogSearchInput.</param>
        /// <returns>The LssInterfaceLog List.</returns>
        internal static LssInterfaceList LoadLssInterfaceLogs(UserLogin objUserLogin, ILssInterfaceLogAdaptor lssInterfaceLogAdaptor, LssLogSearch lssLogSearchInput)
        {
            LssInterfaceList lssInterfaceLogListResponse = new LssInterfaceList();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForLogSearch(lssLogSearchInput);
            lssInterfaceLogAdaptor.Search(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].ErrorDescription);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                lssInterfaceLogListResponse = LssInterfaceLogList(xmlDocumentOut);
            }

            return lssInterfaceLogListResponse;
        }

        /// <summary>
        /// Load Search Parameters.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="lssInterfaceLogAdaptor">The lssInterfaceLogAdaptor.</param>
        /// <returns>The LoadSearchParameters List.</returns>
        internal static LssLogSearch LoadSearchParameters(UserLogin objUserLogin, ILssInterfaceLogAdaptor lssInterfaceLogAdaptor)
        {
            LssLogSearch lssLogSearchresponse = new LssLogSearch();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForParameters();
            lssInterfaceLogAdaptor.Search(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].ErrorDescription);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                SearchResults searchResults = xmlDocumentOut.OuterXml.DeserializeXML<SearchResults>();
                lssLogSearchresponse.PacketType = searchResults?.PacketType;
                lssLogSearchresponse.RequestType = searchResults?.RequestType;
                lssLogSearchresponse.Status = searchResults?.Status;
            }

            return lssLogSearchresponse;
        }

        /// <summary>
        /// Send LssInterface Logs.
        /// </summary>
        /// <param name="objUserLogin">The userlogin object.</param>
        /// <param name="lssInterfaceLogAdaptor">The lssinterfacelog adaptor.</param>
        /// <param name="lssLogSearchInput">The lssLogSearchInput.</param>
        /// <returns>true if lssinterfacelogs are sent.</returns>
        internal static bool SendLssInterfaceLogs(UserLogin objUserLogin, ILssInterfaceLogAdaptor lssInterfaceLogAdaptor, LssLogSearch lssLogSearchInput)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForLogSearch(lssLogSearchInput);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].ErrorDescription);
            }

            bool resendLogFlag = lssInterfaceLogAdaptor.Resend(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            return resendLogFlag;
        }

        /// <summary>
        /// Get MessageTemplate For Log Search.
        /// </summary>
        /// <param name="lssLogSearchInput">The lssLogSearchInput.</param>
        /// <returns>MessageTemplate For Log Search.</returns>
        internal static XmlDocument GetMessageTemplateForLogSearch(LssLogSearch lssLogSearchInput)
        {
            XmlElement objElement;
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<SearchParam>");
            xml.Append("<RequestId>" + lssLogSearchInput.RequestValue + "</RequestId>");
            xml.Append("<FromDate>" + lssLogSearchInput.LogFromDate + "</FromDate>");
            xml.Append("<ToDate>" + lssLogSearchInput.LogToDate + "</ToDate>");
            xml.Append("<PacketType />");
            xml.Append("<RequestType />");
            xml.Append(" <Status />");
            xml.Append("<FirstTime/>");
            xml.Append(" <ShortCode>" + lssLogSearchInput.ShortCode + "</ShortCode>");
            xml.Append(" <RqUIds>" + lssLogSearchInput.RequestIds + "</RqUIds>");
            xml.Append(" <DXRequestId>" + lssLogSearchInput.RequestValue + "</DXRequestId>");
            xml.Append("</SearchParam>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("SearchParam/PacketType");

            if (!string.IsNullOrEmpty(lssLogSearchInput.PacketTypeId))
            {
                objElement.InnerXml = lssLogSearchInput.PacketTypeId;
            }

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("SearchParam/RequestType");
            if (!string.IsNullOrEmpty(lssLogSearchInput.RequestTypeId))
            {
                objElement.InnerXml = lssLogSearchInput.RequestTypeId;
            }

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("SearchParam/Status");
            if (!string.IsNullOrEmpty(lssLogSearchInput.StatusId))
            {
                objElement.InnerXml = lssLogSearchInput.StatusId;
            }

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("SearchParam/DXRequestId");
            if (!string.IsNullOrEmpty(lssLogSearchInput.DxcRequestId))
            {
                objElement.InnerXml = lssLogSearchInput.DxcRequestId;
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get MessageTemplate For Log Search.
        /// </summary>
        /// <returns>MessageTemplate For Log Parameters.</returns>
        internal static XmlDocument GetMessageTemplateForParameters()
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<SearchParam>");
            xml.Append("<RequestId></RequestId>");
            xml.Append("<FromDate></FromDate>");
            xml.Append("<ToDate></ToDate>");
            xml.Append("<PacketType />");
            xml.Append("<RequestType />");
            xml.Append(" <Status />");
            xml.Append("<FirstTime/>");
            xml.Append(" <ShortCode></ShortCode>");
            xml.Append(" <RqUIds></RqUIds>");
            xml.Append(" <DXRequestId></DXRequestId>");
            xml.Append("</SearchParam>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// LssInterfaceLogList.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        private static LssInterfaceList LssInterfaceLogList(XmlDocument xmlDocumentOut)
        {
            LssInterfaceList lssInterfaceLogListResponse = new LssInterfaceList();
            XmlDocument rowStatus = new XmlDocument();
            lssInterfaceLogListResponse.Embedded = xmlDocumentOut.OuterXml.DeserializeXML<SearchResultLogList>();

            foreach (var row in lssInterfaceLogListResponse.Embedded.LogsList)
            {
                LogListResponse(row, rowStatus);
            }

            return lssInterfaceLogListResponse;
        }

        private static void LogListResponse(LogListRow rowList, XmlDocument rowStatus)
        {
            ArrayList requestIds;
            if (!string.IsNullOrEmpty(rowList.ResponsePacket) && rowList.Status.ToLower().Equals("failed"))
            {
                rowStatus.LoadXml(rowList.ResponsePacket);
                if (rowStatus.SelectSingleNode("//MsgStatus") != null)
                {
                    rowList.StatusDesc = rowStatus.SelectSingleNode("//MsgStatus/MsgStatusDesc").InnerText;
                }
            }

            if (!string.IsNullOrEmpty(rowList.ResponsePacket) && rowList.Status.ToLower().Equals("failed")
           && rowList.RequestType.ToLower().Equals("pushfromrmx"))
            {
                rowStatus.LoadXml(rowList.ResponsePacket);
                if (rowStatus.SelectNodes("//RqUID") != null)
                {
                    requestIds = new ArrayList();
                    foreach (XmlNode xndNode in rowStatus.SelectNodes("//RqUID"))
                    {
                        requestIds.Add(xndNode.InnerText);
                    }

                    rowList.RequestIds = string.Join(",", requestIds.ToArray());
                }
            }

            var xmlData = new XmlDocument();
            if (!string.IsNullOrEmpty(rowList.RequestPacket))
            {
                xmlData.LoadXml(rowList.RequestPacket);
                rowList.RequestPacketXml = FormatXmlWithIdentation(rowList.RequestPacket);
            }

            if (!string.IsNullOrEmpty(rowList.ResponsePacket))
            {
                xmlData.LoadXml(rowList.ResponsePacket);
                rowList.ResponsePacketXml = FormatXmlWithIdentation(rowList.ResponsePacket);
            }
        }

        private static string FormatXmlWithIdentation(string unformattedXmlString)
        {
            var rdr = XmlReader.Create(new StringReader(unformattedXmlString));
            var sb = new StringBuilder();
            var xmlSettingsWithIndentation = new XmlWriterSettings
            {
                Indent = true,
                OmitXmlDeclaration = true,
            };

            using (var writer = XmlWriter.Create(sb, xmlSettingsWithIndentation))
            {
                writer.WriteNode(rdr, true);
            }

            return sb.ToString();
        }
    }
}
