// <copyright file="TransactionTypeChangeHelper.cs" company="DXC">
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
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.TransactionTypeChange;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// TransactionTypeChangeHelper.
    /// </summary>
    public static class TransactionTypeChangeHelper
    {
        /// <summary>
        /// Get the TransTypeChangeList.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="transactionTypeChangeAdaptor">The transactionTypeChangeAdaptor.</param>
        /// <param name="controlNo">Payment Control No.</param>
        /// <returns>The TransTypeChange List.</returns>
        internal static TransactionTypeChangeMapping GetTransTypeChangeList(UserLogin objUserLogin, ITransactionTypeChangeAdaptor transactionTypeChangeAdaptor, string controlNo)
        {
            TransactionTypeChangeMapping transactionTypeChangeMapping = new TransactionTypeChangeMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate(controlNo);
            transactionTypeChangeAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            transactionTypeChangeMapping.TransactionTypeChangeModel = new List<TransactionTypeChangeModel>();
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                TransactionTypeChangeModel transactiontypechange;
                XmlNode paymentControlNumber = xmlServiceDoc.SelectSingleNode("//PaymentCtlNum");
                transactionTypeChangeMapping.PaymentControlNo = paymentControlNumber.InnerText;
                if (!string.IsNullOrEmpty(transactionTypeChangeMapping.PaymentControlNo) && !transactionTypeChangeMapping.PaymentControlNo.Equals("0"))
                {
                    foreach (XmlNode objListDetail in xmlServiceDoc.SelectNodes("//TransDetail"))
                    {
                        transactiontypechange = new TransactionTypeChangeModel();
                        XmlNode transactionType = objListDetail.SelectSingleNode("@title");
                        transactiontypechange.TransactionType = transactionType.InnerText;
                        XmlNode reserveData = objListDetail.SelectSingleNode("@reservedesc");
                        transactiontypechange.ReserveData = reserveData.InnerText;
                        XmlNode fromDate = objListDetail.SelectSingleNode("@fromdt");
                        transactiontypechange.FromDate = fromDate.InnerText.ToString();
                        transactiontypechange.FromDateDis = GetFormattedUIDate(transactiontypechange.FromDate, objUserLogin);
                        XmlNode toDate = objListDetail.SelectSingleNode("@todt");
                        transactiontypechange.ToDate = toDate.InnerText.ToString();
                        transactiontypechange.ToDateDis = GetFormattedUIDate(transactiontypechange.ToDate, objUserLogin);
                        XmlNode transdetailid = objListDetail.SelectSingleNode("@id");
                        transactiontypechange.TransDetailId = transdetailid.InnerText;
                        XmlNode transcode = objListDetail.SelectSingleNode("@transcode");
                        transactiontypechange.Transcode = transcode.InnerText;
                        transactionTypeChangeMapping.TransactionTypeChangeModel.Add(transactiontypechange);
                    }

                    transactionTypeChangeMapping.TransactionType = new List<ComboItems>();
                    transactionTypeChangeMapping.PaymentControlNumber = new Claims.Models.Lookups()
                    {
                        Id = 0,
                        desc = transactionTypeChangeMapping.PaymentControlNo,
                    };

                    foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//TransDetail/Code"))
                    {
                        XmlNode code = objListHead.SelectSingleNode("@id");
                        XmlNode title = objListHead.SelectSingleNode("@title");
                        ComboItems combolist = new ComboItems()
                        {
                            Value = code.InnerText,
                            Label = title.InnerText,
                        };
                        transactionTypeChangeMapping.TransactionType.Add(combolist);
                        transactionTypeChangeMapping.TransactionType.RemoveAll(item => item.Value == string.Empty);
                    }

                    XmlNode payee = xmlServiceDoc.SelectSingleNode("//FundsTransSplit/@payee");
                    transactionTypeChangeMapping.Payee = payee.InnerText;
                }
            }

            return transactionTypeChangeMapping;
        }

        /// <summary>
        /// Get message template.
        /// </summary>
        /// <param name="txtSearch">TransDetailId.</param>
        /// <returns>Message Template.</returns>
        internal static XmlDocument GetMessageTemplate(string txtSearch)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Document><TransTypeChange>");
            sXml.Append("<FundsTransSplit>");
            sXml.Append("</FundsTransSplit>");
            sXml.Append("<PaymentCtlNum>");
            sXml.Append(txtSearch);
            sXml.Append("</PaymentCtlNum>");
            sXml.Append("</TransTypeChange></Document>");
            sXml.Append("</Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Updates the TransactionTypeChange.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="transactionTypeChangeAdaptor">The transactionTypeChangeAdaptor.</param>
        /// <param name="transactionTypeChange">The Transaction Details</param>
        /// <returns>Updates FundsDormancy.</returns>
        internal static TransactionTypeChangeModel UpdateTransTypeChangeList(UserLogin objUserLogin, ITransactionTypeChangeAdaptor transactionTypeChangeAdaptor, List<TransactionTypeChangeModel> transactionTypeChange)
        {
            TransactionTypeChangeModel transTypeChangeResponse = new TransactionTypeChangeModel();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = TemplateforUpdate(transactionTypeChange);
            transactionTypeChangeAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return transTypeChangeResponse;
        }

        private static XmlDocument TemplateforUpdate(List<TransactionTypeChangeModel> transactionTypeChange)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml.Append($"<TransTypeChange>");
            foreach (TransactionTypeChangeModel splitDetail in transactionTypeChange)
            {
                sXml.Append($"<TransDetail title='' todt=\"{splitDetail.ToDate}\" fromdt=\"{splitDetail.FromDate}\" reservedesc=\"{splitDetail.ReserveData}\" reservecode='' transcode=\"{splitDetail.Transcode}\" id=\"{splitDetail.TransDetailId}\" />");
            }

            sXml.Append($"</TransTypeChange>");
            XElement ooTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = ooTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        private static string GetFormattedUIDate(string date, UserLogin objUserLogin)
        {
            return Conversion.GetUIDate(Conversion.GetDate(Conversion.ToDate(date).ToString()), objUserLogin.objUser.NlsCode.ToString(), objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings);
        }
    }
}
