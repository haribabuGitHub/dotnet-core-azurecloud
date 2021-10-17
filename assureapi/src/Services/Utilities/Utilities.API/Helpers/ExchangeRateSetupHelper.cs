// <copyright file="ExchangeRateSetupHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// ExchangeRateSetupHelper.
    /// </summary>
    public static class ExchangeRateSetupHelper
    {
        /// <summary>
        /// Get the ExchangeRate List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="exchangerate">The exchangerate.</param>
        /// <returns>The Exchangerate List.</returns>
        internal static ExchangeRateMapping GetExchangeRateList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IExchangeRateSetup exchangerate)
        {
            ExchangeRateMapping objExchangeRateMapping = new ExchangeRateMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate();
            exchangerate.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                List<ExchangeRateSetup> currencylist = new List<ExchangeRateSetup>();

                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//ExchangeRateList/listrow"))
                {
                    XmlNode rowId = objListHead.SelectSingleNode("./CurrencyRowId");
                    XmlNode sourceCurrency = objListHead.SelectSingleNode("./SourceCurrency");
                    XmlNode destinationCurrency = objListHead.SelectSingleNode("./DestinationCurrency");
                    XmlNode exchangeRate = objListHead.SelectSingleNode("./ExchangeRate");

                    ExchangeRateSetup listItem = new ExchangeRateSetup()
                    {
                        RowId = Conversion.ConvertStrToInteger(rowId.InnerText),
                        SourceCurrency = sourceCurrency.InnerText,
                        DestinationCurrency = destinationCurrency.InnerText,
                        SourceCurrencyId = Conversion.ConvertStrToInteger(sourceCurrency.Attributes["codeid"].Value),
                        DestinationCurrencyId = Conversion.ConvertStrToInteger(destinationCurrency.Attributes["codeid"].Value),
                        ExchangeRate = exchangeRate.InnerText,
                    };
                    currencylist.Add(listItem);
                }

                objExchangeRateMapping.Embedded = new ExchangeRateSetupList() { ExchangeRateSetups = currencylist };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return objExchangeRateMapping;
        }

        /// <summary>
        /// Save the ExchangeRate.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="exchangerate">The exchangerate.</param>
        /// <param name="exchangeRateSetup">The exchangerateSetup.</param>
        /// <returns>Save ExchangeRate.</returns>
        internal static ExchangeRateSetup SaveExchangeRate(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IExchangeRateSetup exchangerate, ExchangeRateSetup exchangeRateSetup)
        {
            ExchangeRateSetup querySearchListResponse = new ExchangeRateSetup();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforSave(exchangeRateSetup);

            exchangerate.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return querySearchListResponse;
        }

        /// <summary>
        /// Delete the ExchangeRate.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="exchangerate">The exchangerate.</param>
        /// <param name="viewId">The viewId.</param>
        /// <returns>true if deleted.</returns>
        internal static bool DeleteExchangeRate(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IExchangeRateSetup exchangerate, int viewId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforDelete(viewId);
            success = exchangerate.Delete(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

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
            StringBuilder sXml = new StringBuilder("<MultiCurrency>");
            sXml = sXml.Append("<control name='MultiCurrencySetupGrid'>");
            sXml = sXml.Append(selectedRowId.ToString());
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("</MultiCurrency>");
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
        /// <param name="exchangeRateSetup">The exchangeRateSetup.</param>
        /// <returns>Message Template for delete.</returns>
        internal static XmlDocument GetMessageTemplateforSave(ExchangeRateSetup exchangeRateSetup)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<form name='MultiCurrencySetup' title='MultiCurrency'>");
            sXml = sXml.Append("<group name='MultiCurrencySetup' title='MultiCurrency'>");
            sXml = sXml.Append("<displaycolumn>");
            sXml = sXml.Append("<control name='CurrencyRowId' type='id'>");
            sXml = sXml.Append(exchangeRateSetup.RowId != 0 ? exchangeRateSetup.RowId.ToString() : string.Empty);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='SourceCurrencyId' type='id'>");
            sXml = sXml.Append(exchangeRateSetup.SourceCurrencyId.ToString());
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='DestinationCurrencyId' type='id'>");
            sXml = sXml.Append(exchangeRateSetup.DestinationCurrencyId.ToString());
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='SourceCurrency' type='code' codeid='" + exchangeRateSetup.SourceCurrencyId + @"'>");
            sXml = sXml.Append(exchangeRateSetup.SourceCurrency);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='DestinationCurrency' type='code' codeid='" + exchangeRateSetup.DestinationCurrencyId + @"'>");
            sXml = sXml.Append(exchangeRateSetup.DestinationCurrency);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='ExchangeRate' type='numeric'>");
            sXml = sXml.Append(exchangeRateSetup.ExchangeRate);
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
            StringBuilder sXml = new StringBuilder("<ExchangeRates>");
            sXml = sXml.Append("<ExchangeRateList>");
            sXml = sXml.Append("<listhead>");
            sXml = sXml.Append("<CurrencyRowId>Row Id</CurrencyRowId>");
            sXml = sXml.Append("<SourceCurrency>Source Currency</SourceCurrency>");
            sXml = sXml.Append("<DestinationCurrency>Destination Currency</DestinationCurrency>");
            sXml = sXml.Append("<ExchangeRate>Exchange Rate</ExchangeRate>");
            sXml = sXml.Append("</listhead></ExchangeRateList></ExchangeRates>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }
    }
}