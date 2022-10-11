// <copyright file="TimeandExpenseRateHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Utilities.Application.Models.TimeandExpenseRate;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// The Time and Expense Rate Helper.
    /// </summary>
    public static class TimeandExpenseRateHelper
    {
        /// <summary>
        /// Get the time and expense rate tables.
        /// </summary>
        /// <param name="objUserLogin">User login.</param>
        /// <param name="objCache">Local Cache.</param>
        /// <param name="timeandExpenseRate">interface timeandExpenseRate.</param>
        /// <returns>time and expense rate tables.</returns>
        internal static TimeandExpenseRateMapping GetTimeandExpense(UserLogin objUserLogin, LocalCache objCache, ITimeandExpenseRate timeandExpenseRate)
        {
            TimeandExpenseRateMapping objMapping = new TimeandExpenseRateMapping();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate();
            timeandExpenseRate.GetTimeandExpenseXmlData(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                List<TimeandExpenseRate> rateList = new List<TimeandExpenseRate>();
                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//rateTableData"))
                {
                    XmlNode ratetable = objListHead.SelectSingleNode("@name");
                    XmlNode custid = objListHead.SelectSingleNode("@id");
                    XmlNode clientid = objListHead.SelectSingleNode("@custid");
                    XmlNode client = objListHead.SelectSingleNode("@custname");
                    XmlNode expirationdate = objListHead.SelectSingleNode("@exdate");
                    XmlNode effectivedate = objListHead.SelectSingleNode("@efdate");
                    Codes codes = new Codes()
                    {
                        Id = Convert.ToInt32(Conversion.ConvertStrToInteger(clientid.InnerText)),
                        Desc = objCache.GetEntityLastName(Conversion.ConvertStrToInteger(clientid.InnerText)),
                        ShortCode = objCache.GetEntityAbbreviation(Conversion.ConvertStrToInteger(clientid.InnerText)),
                    };
                    TimeandExpenseRate listItem = new TimeandExpenseRate()
                    {
                        RateTable = ratetable.InnerText,
                        CustId = custid.InnerText,
                        Client = codes,
                        ClientName = client.InnerText,
                        ExpirationDateId = expirationdate.InnerText,
                        ExpirationDate = DateTime.ParseExact(expirationdate.InnerText, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture),
                        EffectiveDateId = effectivedate.InnerText,
                        EffectiveDate = DateTime.ParseExact(effectivedate.InnerText, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture),
                    };
                    rateList.Add(listItem);
                }

                objMapping.Embedded = new TimeandExpenseRateList() { TimeandExpenseRates = rateList };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return objMapping;
        }

        /// <summary>
        /// Get the rate details.
        /// </summary>
        /// <param name="objUserLogin">User login.</param>
        /// <param name="objCache">Local Cache.</param>
        /// <param name="timeandExpenseRate">interface timeandExpenseRate.</param>
        /// <param name="id">The rate ID.</param>
        /// <returns>rate details list.</returns>
        internal static RateTableDetailsMapping GetRateDetails(UserLogin objUserLogin, LocalCache objCache, ITimeandExpenseRate timeandExpenseRate, int id)
        {
            RateTableDetailsMapping objmapping = new RateTableDetailsMapping();
            List<RateTable> list = null;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetRateTemplate(id);
            timeandExpenseRate.GetRateDetailsXml(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                list = new List<RateTable>();
                if (xmlServiceDoc.SelectSingleNode("//option") != null)
                {
                    foreach (XmlNode objHead in xmlServiceDoc.SelectNodes("//option"))
                    {
                        XmlNode rowid = objHead.SelectSingleNode("@id");
                        XmlNode rate = objHead.SelectSingleNode("@rate");
                        XmlNode unit = objHead.SelectSingleNode("@unit");
                        XmlNode transcode = objHead.SelectSingleNode("@transcode");
                        XmlNode transtype = objHead.SelectSingleNode("@transType");
                        Codes trans = new Codes()
                        {
                            Id = Conversion.ConvertStrToInteger(transcode.InnerText),
                            Desc = objCache.GetCodeDesc(Conversion.ConvertStrToInteger(transcode.InnerText)),
                            ShortCode = objCache.GetShortCode(Conversion.ConvertStrToInteger(transcode.InnerText)),
                        };
                        var str = unit.InnerText.Split(' ');
                        Codes unitcode = new Codes()
                        {
                            ShortCode = str[0],
                            Desc = str[1],
                        };
                        RateTable listvalues = new RateTable()
                        {
                            Rate = Conversion.ConvertStrToInteger(rate.InnerText),
                            Unit = unitcode,
                            Id = rowid.InnerText,
                            Transaction = trans,
                            TransactionType = transtype.InnerText,
                            UnitType = unit.InnerText,
                        };
                        list.Add(listvalues);
                    }
                }

                objmapping.Embedded = new RateTableList() { RateDetails = list };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return objmapping;
        }

        /// <summary>
        /// Save the time and expense rates.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="timeandExpenseRate">The interface timeandExpenseRate.</param>
        /// <param name="timeandExpense">The timeandExpenseRate.</param>
        /// <returns>The time and expense rates List.</returns>
        internal static TimeandExpenseRate CreateTimeandExpense(UserLogin objUserLogin, ITimeandExpenseRate timeandExpenseRate, TimeandExpenseRate timeandExpense)
        {
            TimeandExpenseRate timeexpense = new TimeandExpenseRate();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = TemplateSaveTimeAndExpense(timeandExpense);

            timeandExpenseRate.SaveTimeandExpenseXml(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return timeexpense;
        }

        /// <summary>
        /// Save the rate details.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="timeandExpenseRate">The interface timeandExpenseRate.</param>
        /// <param name="id">rate Id.</param>
        /// <param name="rates">The rate details.</param>
        /// <returns>The rates details List.</returns>
        internal static RateTable CreateRateDetails(UserLogin objUserLogin, ITimeandExpenseRate timeandExpenseRate, int id, RateTable rates)
        {
            RateTable ratedetails = new RateTable();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = SaveRatedetail(rates, id);

            timeandExpenseRate.SaveRatedetailXml(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return ratedetails;
        }

        /// <summary>
        /// Save the rate details.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="timeandExpenseRate">The interface timeandExpenseRate.</param>
        /// <param name="custId">The cust Id.</param>
        /// <param name="id">rate Id.</param>
        /// <param name="rates">The rate details.</param>
        /// <returns>The rates details List.</returns>
        internal static RateTable UpdateRateDetails(UserLogin objUserLogin, ITimeandExpenseRate timeandExpenseRate, int custId, int id, RateTable rates)
        {
            RateTable ratedetails = new RateTable();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = UpdateRatedetail(custId, rates, id);

            timeandExpenseRate.SaveRatedetailXml(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return ratedetails;
        }

        /// <summary>
        /// Updates the time and expense rates.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="timeandExpenseRate">The interface timeandExpenseRate.</param>
        /// <param name="id">The timeandExpenseRate.</param>
        /// <param name="rates">The time and expense rate Id.</param>
        /// <returns>The time and expense rates List.</returns>
        /// <returns>Save time and expense rates.</returns>
        internal static TimeandExpenseRate UpdateTimeandExpense(UserLogin objUserLogin, ITimeandExpenseRate timeandExpenseRate, int id, TimeandExpenseRate rates)
        {
            TimeandExpenseRate rate_det = new TimeandExpenseRate();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = UpdateTimeandExpenseTemplate(rates, id);

            timeandExpenseRate.SaveTimeandExpenseXml(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return rate_det;
        }

        /// <summary>
        /// Deletes the time and expense rates.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="timeandExpenseRate">The interface timeandExpenseRate.</param>
        /// <param name="rateId">The rate Id.</param>
        /// <returns>Deletes the time and expense rate.</returns>
        internal static TimeandExpenseRate DeleteTimeandExpense(UserLogin objUserLogin, ITimeandExpenseRate timeandExpenseRate, int rateId)
        {
            TimeandExpenseRate timeexpense = new TimeandExpenseRate();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = TemplateDeleteTimeAndExpense(rateId);

            timeandExpenseRate.DeleteTimeandExpense(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return timeexpense;
        }

        /// <summary>
        /// Deletes the rates.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="timeandExpenseRate">The interface timeandExpenseRate.</param>
        /// <param name="rateId">The rate Id.</param>
        /// <returns>Deletes the rate.</returns>
        internal static RateTable DeleteRate(UserLogin objUserLogin, ITimeandExpenseRate timeandExpenseRate, int rateId)
        {
            RateTable timeexpense = new RateTable();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = TemplateDeleteRate(rateId);

            timeandExpenseRate.DeleteRate(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return timeexpense;
        }

        /// <summary>
        /// Gets the time and expense rates xml template.
        /// </summary>
        /// <returns>XML Template of time and expense rate.</returns>
        internal static XmlDocument GetMessageTemplate()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Document>");
            sXml = sXml.Append("<FunctionToCall/>");
            sXml = sXml.Append("<TimeExpense>");
            sXml = sXml.Append("<InputXml>");
            sXml = sXml.Append("<TandE/>");
            sXml = sXml.Append("</InputXml>");
            sXml = sXml.Append("</TimeExpense></Document>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Gets the rate details xml template.
        /// </summary>
        /// <param name="id">The rate Id.</param>
        /// <returns>XML Template of rate details.</returns>
        internal static XmlDocument GetRateTemplate(int id)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<rateTable id='");
            sXml = sXml.Append(id);
            sXml = sXml.Append("'>");
            sXml = sXml.Append("</rateTable>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Creates the time and expense rates xml template.
        /// </summary>
        /// <param name="timeandExpense">The timeandExpenseRate.</param>
        /// <returns>XML Template of time and expense rate.</returns>
        internal static XmlDocument TemplateSaveTimeAndExpense(TimeandExpenseRate timeandExpense)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Document>");
            sXml = sXml.Append("<FunctionToCall/>");
            sXml = sXml.Append("<TimeExpense>");
            sXml = sXml.Append("<FrmName>ratetable</FrmName>");
            sXml = sXml.Append("<TableId>");
            sXml = sXml.Append(timeandExpense.CustId);
            sXml = sXml.Append("</TableId>");
            sXml = sXml.Append("<InputXml>");
            sXml = sXml.Append("<form>");
            sXml = sXml.Append("<group name='ratetable'>");
            sXml = sXml.Append("<control name='rtname' value='" + timeandExpense.RateTable + "' type='text'/>");
            sXml = sXml.Append("<control name='customer' value='" + timeandExpense.Client.Id + "'/>");
            sXml = sXml.Append("<control name='efdate' value='" + timeandExpense.EffectiveDateId + "' type='date'/>");
            sXml = sXml.Append("<control name='exdate' value='" + timeandExpense.ExpirationDateId + "' type='date'/>");
            sXml = sXml.Append("</group></form></InputXml></TimeExpense></Document>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Updates the  time and expense rates xml template.
        /// </summary>
        /// <param name="rates">The Rate Details.</param>
        /// <param name="rateId">The rate Id.</param>
        /// <returns>XML Template of time and expense rates.</returns>
        internal static XmlDocument UpdateTimeandExpenseTemplate(TimeandExpenseRate rates, int rateId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Document>");
            sXml = sXml.Append("<FunctionToCall/>");
            sXml = sXml.Append("<TimeExpense>");
            sXml = sXml.Append("<FrmName>ratetable</FrmName>");
            sXml = sXml.Append("<TableId>");
            sXml = sXml.Append(rateId);
            sXml = sXml.Append("</TableId>");
            sXml = sXml.Append("<InputXml>");
            sXml = sXml.Append("<form>");
            sXml = sXml.Append("<group name='ratetable'>");
            sXml = sXml.Append("<control name='rtname' value='" + rates.RateTable + "' type='text'/>");
            sXml = sXml.Append("<control name='customer' value='" + rates.Client.Id + "'/>");
            sXml = sXml.Append("<control name='efdate' value='" + rates.EffectiveDateId + "' type='date'/>");
            sXml = sXml.Append("<control name='exdate' value='" + rates.ExpirationDateId + "' type='date'/>");
            sXml = sXml.Append("</group></form></InputXml>");
            sXml = sXml.Append("</TimeExpense></Document>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Deletes the time and expense rates xml template.
        /// </summary>
        /// <param name="rateid">rate Id.</param>
        /// <returns>XML Template of time and expense rate.</returns>
        internal static XmlDocument TemplateDeleteTimeAndExpense(int rateid)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Document>");
            sXml = sXml.Append("<FunctionToCall/>");
            sXml = sXml.Append("<TimeExpense>");
            sXml = sXml.Append("<TableId>");
            sXml = sXml.Append(rateid);
            sXml = sXml.Append("</TableId>");
            sXml = sXml.Append("</TimeExpense></Document>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Creates the rate details xml template.
        /// </summary>
        /// <param name="rates">rate details.</param>
        /// <param name="id">rate id.</param>
        /// <returns>XML Template of rate details.</returns>
        internal static XmlDocument SaveRatedetail(RateTable rates, int id)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Document>");
            sXml = sXml.Append("<FunctionToCall/>");
            sXml = sXml.Append("<TimeExpense>");
            sXml = sXml.Append("<TableId>");
            sXml = sXml.Append(id);
            sXml = sXml.Append("</TableId>");
            sXml = sXml.Append("<control name='ratetables'>");
            sXml = sXml.Append("<option id='" + rates.Id + "' transcode ='" + rates.Transaction.Id + "' unit='" + rates.Unit.ShortCode + " " + rates.Unit.Desc + "' rate='" + rates.Rate + "'/>");
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("</TimeExpense></Document>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Updates the rate details xml template.
        /// </summary>
        /// <param name="custId">The cust Id.</param>
        /// <param name="rates">rate details.</param>
        /// <param name="id">rate id.</param>
        /// <returns>XML Template of rate details.</returns>
        internal static XmlDocument UpdateRatedetail(int custId, RateTable rates, int id)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Document>");
            sXml = sXml.Append("<FunctionToCall/>");
            sXml = sXml.Append("<TimeExpense>");
            sXml = sXml.Append("<TableId>");
            sXml = sXml.Append(custId);
            sXml = sXml.Append("</TableId>");
            sXml = sXml.Append("<control name='ratetables'>");
            sXml = sXml.Append("<option id='" + id + "' transcode ='" + rates.Transaction.Id + "' unit='" + rates.Unit.ShortCode + " " + rates.Unit.Desc + "' rate='" + rates.Rate + "'/>");
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("</TimeExpense></Document>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Deletes the rate details xml template.
        /// </summary>
        /// <param name="rateid">rate Id.</param>
        /// <returns>XML Template of rate details.</returns>
        internal static XmlDocument TemplateDeleteRate(int rateid)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Document>");
            sXml = sXml.Append("<FunctionToCall/>");
            sXml = sXml.Append("<TimeExpense>");
            sXml = sXml.Append("<RateId>");
            sXml = sXml.Append(rateid);
            sXml = sXml.Append("</RateId>");
            sXml = sXml.Append("</TimeExpense></Document>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }
    }
}