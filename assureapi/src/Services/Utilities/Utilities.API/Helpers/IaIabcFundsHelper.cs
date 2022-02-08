// <copyright file="IaIabcFundsHelper.cs" company="PlaceholderCompany">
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
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.IAIABCFunds;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// The IAIABCFunds Helper Class.
    /// </summary>
    public static class IaIabcFundsHelper
    {
        /// <summary>
        /// Get the IAIABCFunds List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="iAIABCFunds">The iaiabcfunds.</param>
        /// <returns>The IAIABCFunds List.</returns>
        internal static IaIabcFundsMapping Get(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IIaIabcFunds iAIABCFunds)
        {
            IaIabcFundsMapping objmapping = new IaIabcFundsMapping();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate();
            iAIABCFunds.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                List<IaIabcFundsBenifits> fundslist1 = new List<IaIabcFundsBenifits>();
                List<IaIabcFundsPtdType> fundslist2 = new List<IaIabcFundsPtdType>();

                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//control[@name='IAIABCBenefitsList']/listrow"))
                {
                    XmlNode benifitsrowId = objListHead.SelectSingleNode("./rowtext[@name='radiolist3']/@value");
                    XmlNode iAIABCBenefitsId = objListHead.SelectSingleNode("./rowtext[@name='IAIABCBenefitType']");
                    XmlNode iAIABCBenefits = objListHead.SelectSingleNode("./rowtext[@name='IAIABCBenefitType']/@title");
                    XmlNode transactionTypeId = objListHead.SelectSingleNode("./rowtext[@name='IAIABCTransactionType']");
                    XmlNode transactionType = objListHead.SelectSingleNode("./rowtext[@name='IAIABCTransactionType']/@title");

                    IaIabcFundsBenifits listItem = new IaIabcFundsBenifits()
                    {
                        BenefitsRowId = Conversion.ConvertStrToInteger(benifitsrowId.InnerText),
                        IAIABCBenefitTypeId = Conversion.ConvertStrToInteger(iAIABCBenefitsId.InnerText),
                        IAIABCBenefitType = iAIABCBenefits.InnerText,
                        IAIABCTransactionTypeId = Conversion.ConvertStrToInteger(transactionTypeId.InnerText),
                        IAIABCTransactionType = transactionType.InnerText,
                    };

                    fundslist1.Add(listItem);
                }

                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//control[@name='IAIABCPaidToDateList']/listrow"))
                {
                    XmlNode paidtodatrowId = objListHead.SelectSingleNode("./rowtext[@name='radiolist6']/@value");
                    XmlNode iAIABCPTDTypeId = objListHead.SelectSingleNode("./rowtext[@name='IAIABCPTDType']");
                    XmlNode iAIABCPTDType = objListHead.SelectSingleNode("./rowtext[@name='IAIABCPTDType']/@title");
                    XmlNode iAIABCPTDTransactionTypeId = objListHead.SelectSingleNode("./rowtext[@name='IAIABCPaidToDatTransactionType']");
                    XmlNode iAIABCPTDTransactionType = objListHead.SelectSingleNode("./rowtext[@name='IAIABCPaidToDatTransactionType']/@title");

                    IaIabcFundsPtdType listItem = new IaIabcFundsPtdType()
                    {
                        PaidToDatRowId = Conversion.ConvertStrToInteger(paidtodatrowId.InnerText),
                        IAIABCPTDTypeId = Conversion.ConvertStrToInteger(iAIABCPTDTypeId.InnerText),
                        IAIABCPTDType = iAIABCPTDType.InnerText,
                        IAIABCPaidToDatTransactionTypeId = Conversion.ConvertStrToInteger(iAIABCPTDTransactionTypeId.InnerText),
                        IAIABCPaidToDatTransactionType = iAIABCPTDTransactionType.InnerText,
                    };
                    fundslist2.Add(listItem);
                }

                objmapping.Embedded = new IaIabcFundsList() { IAIABCBenifits = fundslist1, IAIABCPTD = fundslist2 };

                objmapping.BenefitsType = new List<ComboItems>();
                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//control[@name='IAIABCBenefits']/option"))
                {
                    XmlNode benefitslabel = objListHead.SelectSingleNode(".");
                    XmlNode benefitsvalue = objListHead.SelectSingleNode("@value");
                    ComboItems combolist = new ComboItems()
                    {
                        Value = benefitsvalue.InnerText,
                        Label = benefitslabel.InnerText,
                    };
                    objmapping.BenefitsType.Add(combolist);
                    objmapping.BenefitsType.RemoveAll(item => item.Value == string.Empty);
                }

                objmapping.TransactionType = new List<ComboItems>();
                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//control[@name='TransactionTypeBenefits']/option"))
                {
                    XmlNode benefitslabel = objListHead.SelectSingleNode(".");
                    XmlNode benefitsvalue = objListHead.SelectSingleNode("@value");
                    ComboItems combolist = new ComboItems()
                    {
                        Value = benefitsvalue.InnerText,
                        Label = benefitslabel.InnerText,
                    };
                    objmapping.TransactionType.Add(combolist);
                    objmapping.TransactionType.RemoveAll(item => item.Value == string.Empty);
                }

                objmapping.PtdType = new List<ComboItems>();
                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//control[@name='IAIABCPaidToDate']/option"))
                {
                    XmlNode benefitslabel = objListHead.SelectSingleNode(".");
                    XmlNode benefitsvalue = objListHead.SelectSingleNode("@value");
                    ComboItems combolist = new ComboItems()
                    {
                        Value = benefitsvalue.InnerText,
                        Label = benefitslabel.InnerText,
                    };
                    objmapping.PtdType.Add(combolist);
                    objmapping.PtdType.RemoveAll(item => item.Value == string.Empty);
                }

                objmapping.PtdTransactionType = new List<ComboItems>();
                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//control[@name='TransactionTypePaidToDate']/option"))
                {
                    XmlNode benefitslabel = objListHead.SelectSingleNode(".");
                    XmlNode benefitsvalue = objListHead.SelectSingleNode("@value");
                    ComboItems combolist = new ComboItems()
                    {
                        Value = benefitsvalue.InnerText,
                        Label = benefitslabel.InnerText,
                    };
                    objmapping.PtdTransactionType.Add(combolist);
                    objmapping.PtdTransactionType.RemoveAll(item => item.Value == string.Empty);
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return objmapping;
        }

        /// <summary>
        /// Save the IAIABC Funds Benifits.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="iIaIabcFunds">The interface iaiabcfunds.</param>
        /// <param name="fundsBenifits">The fundsBenifits.</param>
        /// <returns>The IAIABCFunds List.</returns>
        /// <returns>Save IAIABC Funds Benifits.</returns>
        internal static IaIabcFundsBenifits SaveFundsBenefits(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IIaIabcFunds iIaIabcFunds, IaIabcFundsBenifits fundsBenifits)
        {
            IaIabcFundsBenifits iaiabcfundsbenifits = new IaIabcFundsBenifits();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = TemplateforSaveBenifits(fundsBenifits);

            iIaIabcFunds.SaveBenefits(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return iaiabcfundsbenifits;
        }

        /// <summary>
        /// Save the IAIABC Funds Transaction.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="iIaIabcfunds">The interface iaiabcfunds.</param>
        /// <param name="fundsTransaction">The funds transaction.</param>
        /// <returns>Save IAIABC Funds Transaction.</returns>
        internal static IaIabcFundsPtdType SaveFundsTransaction(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IIaIabcFunds iIaIabcfunds, IaIabcFundsPtdType fundsTransaction)
        {
            IaIabcFundsPtdType querySearchListResponse = new IaIabcFundsPtdType();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = TemplateforSaveTransaction(fundsTransaction);

            iIaIabcfunds.SavePaidToDate(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return querySearchListResponse;
        }

        /// <summary>
        /// Delete the Delete Benefits.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="iIaIabcfunds">The iaiabcfunds.</param>
        /// <param name="viewId">The viewId.</param>
        /// <returns>true if deleted.</returns>
        internal static bool DeleteIaIabcFundsBenefits(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IIaIabcFunds iIaIabcfunds, int viewId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = TemplateMessageforDeleteBenefitsMapping(viewId);
            success = iIaIabcfunds.DeleteBenefitsMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>
        /// Delete the Delete Paid To Date Mapping.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="iIaIabcfunds">The iaiabcfunds.</param>
        /// <param name="viewId">The viewId.</param>
        /// <returns>true if deleted.</returns>
        internal static bool DeleteIaIabcFundsTransaction(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IIaIabcFunds iIaIabcfunds, int viewId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = TemplateMessageforDeletePaidToDateMapping(viewId);
            success = iIaIabcfunds.DeletePaidToDateMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>
        /// Gets the Template.
        /// </summary>
        /// <returns>XML Node data.</returns>
        internal static XmlDocument GetMessageTemplate()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<form>");
            sXml = sXml.Append("<group>");
            sXml = sXml.Append("<displaycolumn>");
            sXml = sXml.Append("<control name='IAIABCBenefits' type='combobox'></control>");
            sXml = sXml.Append("<control name='TransactionTypeBenefits' type='combobox'></control>");
            sXml = sXml.Append("<control name='IAIABCBenefitsList' type='radiolist'>");
            sXml = sXml.Append("<rowhead colname = 'BenefitsRowId'>Row Id</rowhead>");
            sXml = sXml.Append("<rowhead colname = 'IAIABCBenefitType'>IAIABC Benefit Type</rowhead>");
            sXml = sXml.Append("<rowhead colname = 'IAIABCTransactionType'>IAIABC Transaction Type</rowhead>");
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='IAIABCPaidToDate' type='combobox'></control>");
            sXml = sXml.Append("<control name='TransactionTypePaidToDate' type='combobox'></control>");
            sXml = sXml.Append("<control name='IAIABCPaidToDateList' type='radiolist'>");
            sXml = sXml.Append("<rowhead colname = 'PaidToDatRowId'>Row Id</rowhead>");
            sXml = sXml.Append("<rowhead colname = 'IAIABCPTDType'>IAIABC PTD Type</rowhead>");
            sXml = sXml.Append("<rowhead colname = 'IAIABCPaidToDatTransactionType'>IAIABC Transaction Type</rowhead>");
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("</displaycolumn></group></form>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get message template for save benifits.
        /// </summary>
        /// <param name="fundsBenifits">The funds benifits.</param>
        /// <returns>Message Template for save benifits.</returns>
        internal static XmlDocument TemplateforSaveBenifits(IaIabcFundsBenifits fundsBenifits)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml = sXml.Append("<FundsMapping>");
            sXml = sXml.Append("<control name='IAIABCBenefits'>");
            sXml = sXml.Append(fundsBenifits.IAIABCBenefitTypeId);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='TransactionTypeBenefits'>");
            sXml = sXml.Append(fundsBenifits.IAIABCTransactionTypeId);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='IAIABCPaidToDate'/>");
            sXml = sXml.Append("<control name='TransactionTypePaidToDate'/>");
            sXml = sXml.Append("<control name='IAIABCBenefitsList' rmxignoreset='true' rmxignoreget='true'/>");
            sXml = sXml.Append("<control name='IAIABCPaidToDateList' rmxignoreset='true' rmxignoreget='true'/>");
            sXml = sXml.Append("<control name='flagInputXML'>1</control>");
            sXml = sXml.Append("</FundsMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get message template for save transaction.
        /// </summary>
        /// <param name="fundsTransaction">The funds Transaction.</param>
        /// <returns>Message Template for save transaction.</returns>
        internal static XmlDocument TemplateforSaveTransaction(IaIabcFundsPtdType fundsTransaction)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml = sXml.Append("<FundsMapping>");
            sXml = sXml.Append("<control name='IAIABCBenefits'/>");
            sXml = sXml.Append("<control name='TransactionTypeBenefits'/>");
            sXml = sXml.Append("<control name='IAIABCPaidToDate'>");
            sXml = sXml.Append(fundsTransaction.IAIABCPTDTypeId);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='TransactionTypePaidToDate'>");
            sXml = sXml.Append(fundsTransaction.IAIABCPaidToDatTransactionTypeId);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='IAIABCBenefitsList' rmxignoreset='true' rmxignoreget='true'/>");
            sXml = sXml.Append("<control name='IAIABCPaidToDateList' rmxignoreset='true' rmxignoreget='true'/>");
            sXml = sXml.Append("<control name='flagInputXML'>1</control>");
            sXml = sXml.Append("</FundsMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Message template for delete funds transaction.
        /// </summary>
        /// <param name="selectedRowId">The SelectedRowid.</param>
        /// <returns>Message Template.</returns>
        internal static XmlDocument TemplateMessageforDeleteBenefitsMapping(int selectedRowId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml = sXml.Append("<FundsMapping>");
            sXml = sXml.Append("<control name='IAIABCBenefits'/>");
            sXml = sXml.Append("<control name='TransactionTypeBenefits'/>");
            sXml = sXml.Append("<control name='IAIABCPaidToDate'/>");
            sXml = sXml.Append("<control name='TransactionTypePaidToDate'/>");
            sXml = sXml.Append("<control name='IAIABCBenefitsList' rmxignoreset='true' rmxignoreget='true'>");
            sXml = sXml.Append(selectedRowId);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='IAIABCPaidToDateList' rmxignoreset='true' rmxignoreget='true'/>");
            sXml = sXml.Append("<control name='flagInputXML'>1</control>");
            sXml = sXml.Append("</FundsMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Message template for delete funds benefits.
        /// </summary>
        /// <param name="selectedRowId">The SelectedRowid.</param>
        /// <returns>Message Template.</returns>
        internal static XmlDocument TemplateMessageforDeletePaidToDateMapping(int selectedRowId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml = sXml.Append("<FundsMapping>");
            sXml = sXml.Append("<control name='IAIABCBenefits'/>");
            sXml = sXml.Append("<control name='TransactionTypeBenefits'/>");
            sXml = sXml.Append("<control name='IAIABCPaidToDate'/>");
            sXml = sXml.Append("<control name='TransactionTypePaidToDate'/>");
            sXml = sXml.Append("<control name='IAIABCBenefitsList' rmxignoreset='true' rmxignoreget='true'/>");
            sXml = sXml.Append("<control name='IAIABCPaidToDateList' rmxignoreset='true' rmxignoreget='true'>");
            sXml = sXml.Append(selectedRowId);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control name='flagInputXML'>1</control>");
            sXml = sXml.Append("</FundsMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }
    }
}
