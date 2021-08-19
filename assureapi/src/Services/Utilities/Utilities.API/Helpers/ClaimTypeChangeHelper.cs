// <copyright file="ClaimTypeChangeHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Security;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.ClaimTypeChange;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// ClaimTypeChangeHelper.
    /// </summary>
    public static class ClaimTypeChangeHelper
    {
        /// <summary>SaveTemplate .</summary>
        /// <param name="inputClaimType">The inputClaimType object.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument SaveTemplate(ClaimType inputClaimType)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<ClaimTypeChangeOption> ");
            sXml.Append("<control name = 'RowId' />");
            sXml.Append("<control name = 'Lob' codetable = 'LINE_OF_BUSINESS' codeid ='" + inputClaimType.LobId + @"' type = 'code' >" + SecurityElement.Escape(inputClaimType.Lob) + @" </control>");
            sXml.Append("<control name = 'CurClaimType' codetable = 'CLAIM_TYPE' codeid ='" + inputClaimType.CurClaimTypeId + @"' type = 'code' > " + SecurityElement.Escape(inputClaimType.CurClaimType) + @" </control>");
            sXml.Append("<control name = 'NewClaimType' codetable = 'CLAIM_TYPE' codeid ='" + inputClaimType.NewClaimTypeId + @"' type = 'code' > " + SecurityElement.Escape(inputClaimType.NewClaimType) + @" </control>");
            sXml.Append("<control name = 'TrigType' codetable = 'TRANS_TYPES' codeid ='" + inputClaimType.TrigTypeId + @"' type = 'code' > " + SecurityElement.Escape(inputClaimType.TrigType) + @" </control>");
            sXml.Append("<control name = 'IncSchChecks' codetable = 'PSO_YES_NO' codeid ='" + inputClaimType.IncSchChecksId + @"' type = 'code' > " + SecurityElement.Escape(inputClaimType.IncSchChecks) + @" </control>");
            sXml.Append("</ClaimTypeChangeOption> ");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>UpdateTemplate .</summary>
        /// <param name="updateClaimType">The updateClaimType object.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument UpdateTemplate(ClaimType updateClaimType)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<ClaimTypeChangeOption> ");
            sXml.Append("<control name = 'RowId'>" + updateClaimType.RowId + @"  </control>");
            sXml.Append("<control name = 'Lob' codetable = 'LINE_OF_BUSINESS' codeid ='" + updateClaimType.LobId + @"' type = 'code' >" + SecurityElement.Escape(updateClaimType.Lob) + @" </control>");
            sXml.Append("<control name = 'CurClaimType' codetable = 'CLAIM_TYPE' codeid ='" + updateClaimType.CurClaimTypeId + @"' type = 'code' > " + SecurityElement.Escape(updateClaimType.CurClaimType) + @" </control>");
            sXml.Append("<control name = 'NewClaimType' codetable = 'CLAIM_TYPE' codeid ='" + updateClaimType.NewClaimTypeId + @"' type = 'code' > " + SecurityElement.Escape(updateClaimType.NewClaimType) + @" </control>");
            sXml.Append("<control name = 'TrigType' codetable = 'TRANS_TYPES' codeid ='" + updateClaimType.TrigTypeId + @"' type = 'code' > " + SecurityElement.Escape(updateClaimType.TrigType) + @" </control>");
            sXml.Append("<control name = 'IncSchChecks' codetable = 'PSO_YES_NO' codeid ='" + updateClaimType.IncSchChecksId + @"' type = 'code' > " + SecurityElement.Escape(updateClaimType.IncSchChecks) + @" </control>");
            sXml.Append("</ClaimTypeChangeOption> ");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>InputTemplate For Get .</summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputDocForClaimTypeChange()
        {
            XElement templateObject = XElement.Parse(@"
               <ClaimList>
                  <listhead>
                    <Lob type='code'>Line Of Business</Lob>
                    <CurClaimType type='code'> Current Claim type </CurClaimType>
                    <NewClaimType type ='code'> New Claim type </NewClaimType>
                    <TrigType type='code'> Triggering Transaction Type </TrigType>
                    <IncSchChecks type ='code'> Include AutoChecks </IncSchChecks>
                    <RowId>RowId</RowId>
                   </listhead>
               </ClaimList> 
                ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>DeleteTemplate .</summary>
        /// <param name="rowId">The rowId.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument DeleteTemplate(int rowId)
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<ClaimTypeChangeOption>");
            xml.Append("<DeletionListName>ClaimList</DeletionListName>");
            xml.Append("<control name='RowId'>" + rowId + "</control>");
            xml.Append("</ClaimTypeChangeOption>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>GetClaimType list .</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="claimTypeChangeOptionsAdaptor">The claimTypeChangeOptionsAdaptor.</param>
        /// <returns>ListClaimType.</returns>
        internal static ListClaimType GetClaimTypeList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IClaimTypeChangeOptionsAdaptor claimTypeChangeOptionsAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlTemplate;
            XmlDocument xmlDocumentOut = new XmlDocument();
            xmlTemplate = ClaimTypeChangeHelper.InputDocForClaimTypeChange();
            claimTypeChangeOptionsAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            ClaimType claimtype;
            ListClaimType lstclaimtype = new ListClaimType();
            List<ClaimType> listclaimtype = new List<ClaimType>();
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                ClaimList claimresponse = xmlDocumentOut.OuterXml.DeserializeXML<ClaimList>();
                foreach (var item in claimresponse.Listrow)
                {
                    if (item.IncSchChecks.Text == null)
                    {
                        item.IncSchChecks.Text = string.Empty;
                    }

                    claimtype = new ClaimType()
                    {
                        RowId = item.RowId,
                        IncSchChecks = item.IncSchChecks.Text,
                        IncSchChecksId = item.IncSchChecks.Codeid,
                        Lob = item.Lob.Text,
                        LobId = item.Lob.Codeid,
                        NewClaimType = item.NewClaimType.Text,
                        NewClaimTypeId = item.NewClaimType.Codeid,
                        TrigType = item.TrigType.Text,
                        TrigTypeId = item.TrigType.Codeid,
                        CurClaimType = item.CurClaimType.Text,
                        CurClaimTypeId = item.CurClaimType.Codeid,
                    };

                    listclaimtype.Add(claimtype);
                }

                lstclaimtype.ClaimType = listclaimtype;
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return lstclaimtype;
        }

        /// <summary>SaveClaimType.</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="claimTypeChangeOptionAdaptor">The claimTypeChangeOptionAdaptor.</param>
        /// <param name="claimtype">The claimtype.</param>
        /// <returns>ClaimType.</returns>
        internal static ClaimType SaveClaimType(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IClaimTypeChangeOptionAdaptor claimTypeChangeOptionAdaptor, ClaimType claimtype)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate;
            xmlTemplate = ClaimTypeChangeHelper.SaveTemplate(claimtype);
            claimTypeChangeOptionAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return claimtype;
        }

        /// <summary>DeleteClaimType.</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="claimTypeChangeOptionAdaptor">The claimTypeChangeOptionAdaptor.</param>
        /// <param name="rowId">The rowId.</param>
        /// <returns>bool value.</returns>
        internal static bool DeleteClaimType(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IClaimTypeChangeOptionAdaptor claimTypeChangeOptionAdaptor, int rowId)
        {
            bool returnStatus;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate;
            xmlTemplate = ClaimTypeChangeHelper.DeleteTemplate(rowId);
            returnStatus = claimTypeChangeOptionAdaptor.Delete(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return returnStatus;
        }

        /// <summary>UpdateClaimType.</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="claimTypeChangeOptionAdaptor">The claimTypeChangeOptionAdaptor.</param>
        /// <param name="claimtype">The claimtype.</param>
        /// <returns>ClaimType.</returns>
        internal static ClaimType UpdateClaimType(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IClaimTypeChangeOptionAdaptor claimTypeChangeOptionAdaptor, ClaimType claimtype)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate;
            xmlTemplate = ClaimTypeChangeHelper.UpdateTemplate(claimtype);
            claimTypeChangeOptionAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return claimtype;
        }
    }
}