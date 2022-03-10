// <copyright file="FundsDormancyHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.FundsDormancy;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// FundsDormancyHelper.
    /// </summary>
    public static class FundsDormancyHelper
    {
        /// <summary>
        /// Get the FundsDormancy List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="fundsDormancyAdaptor">The fundsDormancyAdaptor.</param>
        /// <returns>The FundsDormancy List.</returns>
        internal static FundsDormancyMapping GetFundsDormancyList(UserLogin objUserLogin, IConfiguration configKeys, string connectionStringKeys, IFundsDormancySetup fundsDormancyAdaptor)
        {
            FundsDormancyMapping objFundsDormancyMapping = new FundsDormancyMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate();
            fundsDormancyAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                List<FundsDormancy> fundslist = new List<FundsDormancy>();

                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//FundsDormancyList/listrow"))
                {
                    XmlNode dormancyRowId = objListHead.SelectSingleNode("./DormancyRowId");
                    XmlNode jurisdiction = objListHead.SelectSingleNode("./Jurisdiction");
                    XmlNode unclaimedDays = objListHead.SelectSingleNode("./UnclaimedDays");
                    XmlNode escheatDays = objListHead.SelectSingleNode("./EscheatDays");

                    FundsDormancy listItem = new FundsDormancy()
                    {
                        DormancyRowId = Conversion.ConvertStrToInteger(dormancyRowId.InnerText),
                        Jurisdiction = jurisdiction.InnerText,
                        UnclaimedDays = Conversion.ConvertStrToInteger(unclaimedDays.InnerText),
                        JurisdictionId = Conversion.ConvertStrToInteger(jurisdiction.Attributes["codeid"].Value),
                        EscheatDays = Conversion.ConvertStrToInteger(escheatDays.InnerText),
                    };
                    fundslist.Add(listItem);
                }

                objFundsDormancyMapping.Embedded = new FundsDormancyList() { FundsDormancy = fundslist };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return objFundsDormancyMapping;
        }

        /// <summary>
        /// Saves the FundsDormancy.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionstring Keys.</param>
        /// <param name="fundsDormancyAdaptor">The fundsDormancyAdaptor.</param>
        /// <param name="fundsDormancy">The fundsDormancy.</param>
        /// <returns>Saves FundsDormancy.</returns>
        internal static FundsDormancy SaveFundsDormancy(UserLogin objUserLogin, int clientId, IConfiguration configKeys, string connectionStringKeys, IFundsDormancySetup fundsDormancyAdaptor, FundsDormancy fundsDormancy)
        {
            FundsDormancy fundsDormancyResponse = new FundsDormancy();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforSave(fundsDormancy);

            fundsDormancyAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return fundsDormancyResponse;
        }

        /// <summary>
        /// Updates the FundsDormancy.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionstring Keys.</param>
        /// <param name="fundsDormancyAdaptor">The fundsDormancyAdaptor.</param>
        /// <param name="dormancyrowId">The dormancyrowId.</param>
        /// <param name="fundsDormancy">The fundsDormancy.</param>
        /// <returns>Updates FundsDormancy.</returns>
        internal static FundsDormancy UpdateFundsDormancy(UserLogin objUserLogin, int clientId, IConfiguration configKeys, string connectionStringKeys, IFundsDormancySetup fundsDormancyAdaptor, int dormancyrowId, FundsDormancy fundsDormancy)
        {
            FundsDormancy fundsDormancyResponse = new FundsDormancy();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforUpdate(dormancyrowId, fundsDormancy);

            fundsDormancyAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return fundsDormancyResponse;
        }

        /// <summary>
        /// Deletes the FundsDormancy.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionstring Keys.</param>
        /// <param name="fundsDormancyAdaptor">The fundsDormancyAdaptor.</param>
        /// <param name="dormancyrowId">The viewId.</param>
        /// <returns>true if deleted.</returns>
        internal static bool DeleteFundsDormancy(UserLogin objUserLogin, IConfiguration configKeys, string connectionStringKeys, IFundsDormancySetup fundsDormancyAdaptor, int dormancyrowId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforDelete(dormancyrowId);
            success = fundsDormancyAdaptor.Delete(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>
        /// Get message template for delete.
        /// </summary>
        /// <param name="selectedRowId">The SelectedRowid.</param>
        /// <returns>Message Template.</returns>
        internal static XmlDocument GetMessageTemplateforDelete(int selectedRowId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<FundsDormancy>");
            sXml = sXml.Append("<control name='FundsDormancyGrid'>");
            sXml = sXml.Append(selectedRowId.ToString());
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("</FundsDormancy>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get message template for save.
        /// </summary>
        /// <param name="fundsDormancy">The fundsDormancy.</param>
        /// <returns>Message Template for save.</returns>
        internal static XmlDocument GetMessageTemplateforSave(FundsDormancy fundsDormancy)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<form title='FundsDormancy' name='FundsDormancySetup'>");
            sXml = sXml.Append("<group title='FundsDormancy' name='FundsDormancySetup'>");
            sXml = sXml.Append("<displaycolumn>");
            sXml = sXml.Append("<control name='DormancyRowId' type='id'>");
            sXml = sXml.Append(fundsDormancy.DormancyRowId != 0 ? fundsDormancy.DormancyRowId.ToString() : string.Empty);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='JurisdictionId' type= 'id'>");
            sXml = sXml.Append(fundsDormancy.JurisdictionId);
            sXml = sXml.Append("</control>");
            sXml.Append("<control name = 'Jurisdiction' codeid ='" + fundsDormancy.JurisdictionId.ToString() + @"' type = 'code' ></control>");
            sXml = sXml.Append("<control name='UnclaimedDays' type= 'text'>");
            sXml = sXml.Append(fundsDormancy.UnclaimedDays.ToString());
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='EscheatDays' type= 'text'>");
            sXml = sXml.Append(fundsDormancy.EscheatDays);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("</displaycolumn>");
            sXml = sXml.Append("</group></form>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get message template for update.
        /// </summary>
        /// <param name="dormancyrowId">The dormancyrowId.</param>
        /// <param name="fundsDormancy">The fundsDormancy.</param>
        /// <returns>Message Template for update.</returns>
        internal static XmlDocument GetMessageTemplateforUpdate(int dormancyrowId, FundsDormancy fundsDormancy)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<form title='FundsDormancy' name='FundsDormancySetup'>");
            sXml = sXml.Append("<group title='FundsDormancy' name='FundsDormancySetup'>");
            sXml = sXml.Append("<displaycolumn>");
            sXml = sXml.Append("<control name='DormancyRowId' type ='id'>");
            sXml = sXml.Append(fundsDormancy.DormancyRowId);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='JurisdictionId' type = 'id'>");
            sXml = sXml.Append(fundsDormancy.JurisdictionId);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name = 'Jurisdiction' type = 'code' codeid = '" + fundsDormancy.JurisdictionId + "'>");
            sXml = sXml.Append(fundsDormancy.Jurisdiction);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='UnclaimedDays' type= 'text'>");
            sXml = sXml.Append(fundsDormancy.UnclaimedDays.ToString());
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='EscheatDays' type= 'text'>");
            sXml = sXml.Append(fundsDormancy.EscheatDays);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("</displaycolumn>");
            sXml = sXml.Append("</group></form>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get message template.
        /// </summary>
        /// <returns>Message Template.</returns>
        internal static XmlDocument GetMessageTemplate()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<FundsDormancy>");
            sXml = sXml.Append("<FundsDormancyList>");
            sXml = sXml.Append("<listhead>");
            sXml = sXml.Append("<DormancyRowId>Dormancy Row Id</DormancyRowId>");
            sXml = sXml.Append("<Jurisdiction>Jurisdiction</Jurisdiction>");
            sXml = sXml.Append("<UnclaimedDays>Unclaimed Days</UnclaimedDays>");
            sXml = sXml.Append("<EscheatDays>Escheat Days</EscheatDays>");
            sXml = sXml.Append("</listhead></FundsDormancyList></FundsDormancy>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }
    }
}