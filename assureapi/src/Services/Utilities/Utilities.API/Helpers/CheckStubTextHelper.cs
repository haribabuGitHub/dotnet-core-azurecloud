// <copyright file="CheckStubTextHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.CheckStubText;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>Check Stub Text helper.</summary>
    public static class CheckStubTextHelper
    {
        /// <summary>InputTemplate For Get .</summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputDocForCheckStubText()
        {
            XElement templateObject = XElement.Parse(@"
               <CheckStubTextMappingList>
                  <listhead>
                    <StateId>State Id</StateId>
                    <TransTypeCode type='code'> Trans type Code </TransTypeCode>
                    <CheckStubText> Check Stub Text </CheckStubText>
                    <RowId>RowId</RowId>
                   </listhead>
               </CheckStubTextMappingList> 
                ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>SaveTemplate .</summary>
        /// <param name="checkStubText">The inputClaimType object.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument SaveTemplate(CheckStubText checkStubText)
        {
            checkStubText.ListStateId = checkStubText.ListStateCode.Select(c => c.Id).ToList();
            checkStubText.ListTransTypeId = checkStubText.ListTransTypeCode.Select(c => c.Id).ToList();
            string states = string.Join(' ', checkStubText.ListStateId);
            string transtypes = string.Join(' ', checkStubText.ListTransTypeId);
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<CheckStubTextMappingList> ");
            sXml.Append("<control name = 'RowId'>" + checkStubText.RowId + "</control>");
            sXml.Append("<control name = 'States' codeid ='" + states + @"' type = 'code' ></control>");
            sXml.Append("<control name = 'TransTypeCode' codeid ='" + transtypes + @"' type = 'code' ></control>");
            sXml.Append("<control name = 'CheckStubText'>" + checkStubText.StubText + "</control>");
            sXml.Append("</CheckStubTextMappingList> ");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get message template for delete.
        /// </summary>
        /// <param name="selectedRowId">The SelectedRowid.</param>
        /// <returns>Message Template.</returns>
        internal static XmlDocument GetMessageTemplateforDelete(int selectedRowId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<CheckStubTextMappingList>");
            sXml = sXml.Append("<control name='RowId'>");
            sXml = sXml.Append(selectedRowId.ToString());
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("</CheckStubTextMappingList>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Gets Check Stub text list.
        /// </summary>
        /// <param name="checkStubTextsAdaptor">checkStubTextsAdaptor.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">ConnectionStringKeys.</param>
        /// <returns>CheckStubTextMapping.</returns>
        internal static CheckStubTextMapping GetCheckStubTexts(ICheckStubTextsAdaptor checkStubTextsAdaptor, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            CheckStubTextMapping checkStubTextMapping = new CheckStubTextMapping();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            checkStubTextsAdaptor.Get(InputDocForCheckStubText(), ref p_objXmlOut, ref businessAdaptorErrors, userLogin, userLogin.ClientId, configJson, connectionStringKeys);

            if (!string.IsNullOrEmpty(p_objXmlOut.OuterXml))
            {
                CheckStubTextMappingList checkStubTextMappingList = p_objXmlOut.OuterXml.DeserializeXML<CheckStubTextMappingList>();
                List<CheckStubText> checkStubTextList = new List<CheckStubText>();
                foreach (Listrow item in checkStubTextMappingList.Listrow)
                {
                    CheckStubText checkStubText = new CheckStubText();
                    checkStubText.RowId = item.RowId;
                    checkStubText.StateId = item.StateId.Codeid;
                    checkStubText.State = item.StateId.Text;
                    checkStubText.TransTypeId = item.TransTypeCode.Codeid;
                    checkStubText.TransType = item.TransTypeCode.Text;
                    checkStubText.StubText = item.CheckStubText;
                    checkStubText.ListStateId = new List<int>();
                    checkStubText.ListStateId.Add(checkStubText.StateId);
                    checkStubText.ListTransTypeId = new List<int>();
                    checkStubText.ListTransTypeId.Add(checkStubText.TransTypeId);
                    Codes transtypecode = new Codes() { Id = checkStubText.TransTypeId, Desc = checkStubText.TransType };
                    Codes statecode = new Codes() { Id = checkStubText.StateId, Desc = checkStubText.State };
                    checkStubText.ListTransTypeCode.Add(transtypecode);
                    checkStubText.ListStateCode.Add(statecode);
                    checkStubTextList.Add(checkStubText);
                }

                checkStubTextMapping.Embedded = new CheckStubTextList() { CheckStubTexts = checkStubTextList };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return checkStubTextMapping;
        }

        /// <summary>
        /// Saves Check Stub.
        /// </summary>
        /// <param name="checkStubTextAdaptor">checkStubTextAdaptor.</param>
        /// <param name="checkStubText">checkStubText.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">ConnectionStringKeys.</param>
        /// <returns>CheckStubText.</returns>
        internal static CheckStubText SaveCheckStubText(ICheckStubTextAdaptor checkStubTextAdaptor, CheckStubText checkStubText, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            CheckStubText checkStubTextResponse = new CheckStubText();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            XmlDocument xmlTemplate = SaveTemplate(checkStubText);
            checkStubTextAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, userLogin, userLogin.ClientId, configJson, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return checkStubTextResponse;
        }

        /// <summary>
        /// Deletes Check Stub text.
        /// </summary>
        /// <param name="checkStubTextAdaptor">checkStubTextAdaptor.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="rowId">rowId.</param>
        /// <returns>Sucess response.</returns>
        internal static bool DeleteCheckStubText(ICheckStubTextAdaptor checkStubTextAdaptor, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, int rowId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforDelete(rowId);
            success = checkStubTextAdaptor.Delete(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }
    }
}