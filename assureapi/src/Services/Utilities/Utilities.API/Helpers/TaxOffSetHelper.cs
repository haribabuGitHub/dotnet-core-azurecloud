// <copyright file="TaxOffSetHelper.cs" company="PlaceholderCompany">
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
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.TaxoffsetMapping;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// TaxOffsetHelper.
    /// </summary>
    public static class TaxOffSetHelper
    {
        /// <summary>InputTemplate For Get .</summary>
        /// <param name="countryId">The countryId.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplate(int? countryId = null)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<TaxandOffsetMapping>");
            if (countryId != null)
            {
                sXml.Append("<CountryCode>");
                sXml.Append(countryId);
                sXml.Append("</CountryCode>");
            }

            sXml.Append("</TaxandOffsetMapping>");

            XElement oTemplate = XElement.Parse(sXml.ToString());

            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>Save State Tax Template .</summary>
        /// <param name="stateTax">The StateTaxList.</param>
        /// <param name="country">The Country.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument SaveStateTaxTemplate(StateTax stateTax, string country)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<TaxMapping>");
            sXml.Append("<Country>");
            sXml.Append(country.Split("_")[1]);
            sXml.Append("</Country>");
            sXml.Append("<TaxMapValues>");
            sXml.AppendFormat("<StateTax taxPercent='{0}' transTypeid='{1}' payeeid='{2}' value='{3}' type='{4}' name='{5}' payee='{6}' stateId='{7}' state='{8}'/>", stateTax.TaxPercent, stateTax.TransId, stateTax.PayeeId.Id, "STATE", "combobox", "STATE", stateTax.PayeeId.Desc, stateTax.State, stateTax.State);
            sXml.Append("</TaxMapValues>");
            sXml.Append("</TaxMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());

            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>Delete State Tax Template .</summary>
        /// <param name="rowIds">The RowIds.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument DeleteStateTaxTemplate(string rowIds)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<TaxMapping>");
            sXml.Append("<DeleteMapping>");
            sXml.Append(rowIds);
            sXml.Append("</DeleteMapping>");
            sXml.Append("</TaxMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());

            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>Save Template for Federal Tax.</summary>
        /// <param name="taxoffsetList">The TaxoffsetList.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument SaveTemplate(TaxoffsetList taxoffsetList)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<TaxMapping>");
            sXml.Append("<Country>");
            sXml.Append(taxoffsetList.Country.Split("_")[1]);
            sXml.Append("</Country>");
            sXml.Append("<TaxMapValues>");
            for (int i = 0; i < taxoffsetList.FederalsTaxList.Count; i++)
            {
                sXml.AppendFormat("<FederalTaxes taxPercent='{0}' transTypeid='{1}' transType='{2}' payeeid='{3}' payee='{4}' value='{5}' type='{6}' name='{7}'/>", taxoffsetList.FederalsTaxList[i].TaxPercent, taxoffsetList.FederalsTaxList[i].TransId, taxoffsetList.FederalsTaxList[i].TransId, taxoffsetList.FederalsTaxList[i].PayeeId.Id, taxoffsetList.FederalsTaxList[i].PayeeId.Desc, taxoffsetList.FederalsTaxList[i].Value, "text", taxoffsetList.FederalsTaxList[i].Value);
            }

            sXml.Append("</TaxMapValues>");
            sXml.Append("<Offsets>");
            for (int i = 0; i < taxoffsetList.Offsets.Count; i++)
            {
                sXml.AppendFormat("<Offset type='{0}' name='{1}'>", "combobox", taxoffsetList.Offsets[i].Name);
                sXml.Append(taxoffsetList.Offsets[i].TransId);
                sXml.Append("</Offset>");
            }

            sXml.Append("</Offsets>");
            sXml.Append("</TaxMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());

            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>GetTaxOffSet list .</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="taxmappingAdaptor">The supplementalgridAdaptor.</param>
        /// <param name="countryId">The CountryId.</param>
        /// <returns>GetTaxOffSet list.</returns>
        internal static TaxoffsetMapping GetTaxOffSet(UserLogin objUserLogin, ITaxMappingAdaptor taxmappingAdaptor, int countryId)
        {
            TaxoffsetMapping objTaxoffsetMapping = new TaxoffsetMapping();
            XmlNodeList xmlOffsets = null;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate(countryId);
            taxmappingAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                TaxoffsetList taxOffsetLists = new TaxoffsetList();

                XmlNodeList xmlFederalTaxesList = xmlServiceDoc.SelectNodes("//TaxMapValues/FederalTaxes");

                if (xmlServiceDoc.SelectNodes("//Offsets/Offset") != null)
                {
                    xmlOffsets = xmlServiceDoc.SelectNodes("//Offsets/Offset");
                }

                taxOffsetLists.FederalsTaxList = PopulateFederalTaxesList(xmlFederalTaxesList);
                taxOffsetLists.Offsets = PopulateOffsetsList(xmlOffsets);
                objTaxoffsetMapping.Embedded = taxOffsetLists;
            }

            return objTaxoffsetMapping;
        }

        /// <summary>GetTaxOffSet list .</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="taxmappingAdaptor">The taxmappingAdaptor.</param>
        /// <returns>GetTaxOffSet list.</returns>
        internal static TaxoffsetListMapping GetTaxOffSetList(UserLogin objUserLogin, ITaxMappingAdaptor taxmappingAdaptor)
        {
            TaxoffsetListMapping objTaxoffsetListMapping = new TaxoffsetListMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate();
            taxmappingAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                Taxoffset taxOffset = new Taxoffset();

                if (xmlServiceDoc.SelectNodes("//CountryList/Country") != null)
                {
                    XmlNodeList xmlCountryList = xmlServiceDoc.SelectNodes("//CountryList/Country");
                    taxOffset.CountryList = PopulateCountryList(xmlCountryList);
                }

                if (xmlServiceDoc.SelectNodes("//Transactions/Transaction") != null)
                {
                    XmlNodeList xmlTransactions = xmlServiceDoc.SelectNodes("//Transactions/Transaction");
                    taxOffset.Transactions = PopulateTaxoffsetList(xmlTransactions);
                }

                objTaxoffsetListMapping.Embedded = taxOffset;
            }

            return objTaxoffsetListMapping;
        }

        /// <summary>GetStateTaxList list .</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="taxmappingAdaptor">The taxmappingAdaptor.</param>
        /// <returns>GetStateTaxList list.</returns>
        internal static StateTaxMapping GetStateTaxList(UserLogin objUserLogin, ITaxMappingAdaptor taxmappingAdaptor)
        {
            StateTaxMapping objStateTaxOffsetMapping = new StateTaxMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate();
            taxmappingAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                StateTaxLists stateTaxOffset = new StateTaxLists();

                if (xmlServiceDoc.SelectNodes("//TaxMapValues/StateTax") != null)
                {
                    XmlNodeList xmlStateTaxesList = xmlServiceDoc.SelectNodes("//TaxMapValues/StateTax");
                    stateTaxOffset.StateTaxList = PopulateStateTaxList(xmlStateTaxesList);
                }

                if (xmlServiceDoc.SelectNodes("//States/State") != null)
                {
                    XmlNodeList xmlStates = xmlServiceDoc.SelectNodes("//States/State");
                    stateTaxOffset.States = PopulateTaxoffsetList(xmlStates);
                }

                if (xmlServiceDoc.SelectNodes("//Transactions/Transaction") != null)
                {
                    XmlNodeList xmlTransactions = xmlServiceDoc.SelectNodes("//Transactions/Transaction");
                    stateTaxOffset.Transactions = PopulateTaxoffsetList(xmlTransactions);
                }

                objStateTaxOffsetMapping.Embedded = stateTaxOffset;
            }

            return objStateTaxOffsetMapping;
        }

        /// <summary>
        /// Save StateTax.
        /// </summary>
        /// <param name="objUserLogin">The ObjUserLogin.</param>
        /// <param name="taxmappingAdaptor">The TaxmappingAdaptor.</param>
        /// <param name="stateTax">The StateTaxList.</param>
        /// <param name="country">The country.</param>
        /// <returns>Save the StateTax.</returns>
        internal static bool SaveStateTax(UserLogin objUserLogin, ITaxMappingAdaptor taxmappingAdaptor, StateTax stateTax, string country)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            ValidateStateTax(stateTax, objUserLogin, country);
            XmlDocument xmlTemplate = SaveStateTaxTemplate(stateTax, country);
            bool success = taxmappingAdaptor.SaveStateTaxInfo(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return success;
        }

        /// <summary>
        /// Save StateTax.
        /// </summary>
        /// <param name="objUserLogin">The ObjUserLogin.</param>
        /// <param name="taxmappingAdaptor">The TaxmappingAdaptor.</param>
        /// <param name="viewId">The ViewId.</param>
        /// <returns>Save the StateTax.</returns>
        internal static bool DeleteStateTaxInfo(UserLogin objUserLogin, ITaxMappingAdaptor taxmappingAdaptor, string viewId)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = DeleteStateTaxTemplate(viewId);
            bool success = taxmappingAdaptor.DeleteStateTaxInfo(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return success;
        }

        /// <summary>
        /// Save FederalTaxInfo.
        /// </summary>
        /// <param name="objUserLogin">The ObjUserLogin.</param>
        /// <param name="taxmappingAdaptor">The TaxmappingAdaptor.</param>
        /// <param name="taxoffsetList">The taxoffsetList.</param>
        /// <returns>Save the FederalTaxInfo.</returns>
        internal static bool SaveFederalTaxInfo(UserLogin objUserLogin, ITaxMappingAdaptor taxmappingAdaptor, TaxoffsetList taxoffsetList)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            ValidateBeforeSave(taxoffsetList, objUserLogin);
            XmlDocument xmlTemplate = SaveTemplate(taxoffsetList);
            bool success = taxmappingAdaptor.SaveFederalTaxInfo(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return success;
        }

        /// <summary>
        /// Save SaveOffsets.
        /// </summary>
        /// <param name="objUserLogin">The ObjUserLogin.</param>
        /// <param name="taxmappingAdaptor">The TaxmappingAdaptor.</param>
        /// <param name="taxoffsetList">The TaxoffsetList.</param>
        /// <returns>Save the SaveOffsets.</returns>
        internal static bool SaveOffsets(UserLogin objUserLogin, ITaxMappingAdaptor taxmappingAdaptor, TaxoffsetList taxoffsetList)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = SaveTemplate(taxoffsetList);
            ValidateBeforeSave(taxoffsetList, objUserLogin);
            bool success = taxmappingAdaptor.SaveOffsets(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return success;
        }

        /// <summary>
        /// Populate the drop down list for Country.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Drop Down List.</returns>
        internal static List<ComboItems> PopulateCountryList(XmlNodeList objList)
        {
            ComboItems comboItemsList;
            List<ComboItems> fillList = new List<ComboItems>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("value")))
                {
                    comboItemsList = new ComboItems()
                    {
                        Value = objElement.GetAttribute("countryid"),
                        Label = objElement.GetAttribute("value"),
                    };
                    fillList.Add(comboItemsList);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the drop down list for Taxoffset.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Drop Down List.</returns>
        internal static List<ComboItems> PopulateTaxoffsetList(XmlNodeList objList)
        {
            ComboItems comboItemsList;
            List<ComboItems> fillList = new List<ComboItems>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("value")))
                {
                    comboItemsList = new ComboItems()
                    {
                        Value = objElement.GetAttribute("value"),
                        Label = objElement.InnerText,
                    };
                    fillList.Add(comboItemsList);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the Grid list for StateTax.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Grid List.</returns>
        internal static List<StateTax> PopulateStateTaxList(XmlNodeList objList)
        {
            StateTax stateTaxList;
            List<StateTax> fillList = new List<StateTax>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("value")))
                {
                    stateTaxList = new StateTax()
                    {
                        StateValue = objElement.GetAttribute("value"),
                        StateId = Conversion.ConvertStrToInteger(objElement.InnerText.Split("-")[0]),
                        State = objElement.GetAttribute("stateId"),
                        TaxPercent = Conversion.ConvertStrToDouble(objElement.GetAttribute("taxPercent")),
                        TransId = Conversion.ConvertStrToInteger(objElement.GetAttribute("transTypeid")),
                        TransType = objElement.GetAttribute("transType"),
                        PayeeId = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.GetAttribute("payeeid")),
                            Desc = objElement.GetAttribute("payee"),
                        },
                        Payee = objElement.GetAttribute("payee"),
                        StateLabel = objElement.InnerText,
                    };
                    fillList.Add(stateTaxList);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the FederalTax list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Federal List.</returns>
        internal static List<Federal> PopulateFederalTaxesList(XmlNodeList objList)
        {
            Federal federalList;
            List<Federal> fillList = new List<Federal>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("payeeid")))
                {
                    federalList = new Federal()
                    {
                        Value = objElement.GetAttribute("value"),
                        TaxPercent = Conversion.ConvertStrToDouble(objElement.GetAttribute("taxPercent")),
                        TransId = Conversion.ConvertStrToInteger(objElement.GetAttribute("transType")),
                        PayeeId = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.GetAttribute("payeeid")),
                            Desc = objElement.GetAttribute("payee"),
                        },
                    };
                    fillList.Add(federalList);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the drop down list for Offsets.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Drop Down List.</returns>
        internal static List<Offset> PopulateOffsetsList(XmlNodeList objList)
        {
            Offset offSetList;
            List<Offset> fillList = new List<Offset>();
            foreach (XmlElement objElement in objList)
            {
                if (!string.IsNullOrEmpty(objElement.GetAttribute("name")))
                {
                    offSetList = new Offset()
                    {
                        Name = objElement.GetAttribute("name"),
                        TransId = Conversion.ConvertStrToInteger(objElement.InnerText),
                    };
                    fillList.Add(offSetList);
                }
            }

            return fillList;
        }

        private static void ValidateBeforeSave(TaxoffsetList taxoffsetList, UserLogin objUserLogin)
        {
            double taxsum = 0;
            for (int i = 0; i < taxoffsetList.FederalsTaxList.Count; i++)
            {
                if (taxoffsetList.FederalsTaxList[i].TaxPercent < 0)
                {
                    throw new RMAppException(Globalization.GetString("Validation.FederalTaxPercentage.Error", objUserLogin.ClientId));
                }

                if (taxoffsetList.FederalsTaxList[i].TransId == 0)
                {
                    throw new RMAppException(Globalization.GetString("Validation.SelectTransType.Error", objUserLogin.ClientId));
                }

                if (taxoffsetList.FederalsTaxList[i].PayeeId.Id == 0)
                {
                    throw new RMAppException(Globalization.GetString("Validation.FederalTaxEntityPayee.Error", objUserLogin.ClientId));
                }

                taxsum += taxoffsetList.FederalsTaxList[i].TaxPercent;

                if (taxsum >= 100)
                {
                    throw new RMAppException(Globalization.GetString("Validation.SumTaxes.Error", objUserLogin.ClientId));
                }
            }

            var hasOffsetsduplicates = taxoffsetList.Offsets.GroupBy(x => x.TransId).Where(g => g.Count() > 1).Select(y => y.Key).ToList();

            if (hasOffsetsduplicates.Any())
            {
                throw new RMAppException(Globalization.GetString("Validation.lbloffsetsValidForm.Error", objUserLogin.ClientId));
            }

            if (taxoffsetList.Country.Split("_")[0].Equals("usa", StringComparison.InvariantCultureIgnoreCase))
            {
                ValidFederalTax(taxoffsetList, objUserLogin);
            }
        }

        private static void ValidFederalTax(TaxoffsetList taxoffsetList, UserLogin objUserLogin)
        {
            foreach (int transtypeId in taxoffsetList.Offsets.Select(x => x.TransId))
            {
                var data = taxoffsetList.FederalsTaxList.FirstOrDefault(fed => fed.TransId == transtypeId);

                if (data != null)
                {
                    throw new RMAppException(Globalization.GetString("Validation.CheckingMapping.Error", objUserLogin.ClientId));
                }
            }

            var duplicates = taxoffsetList.FederalsTaxList.GroupBy(x => x.TransId).Where(g => g.Count() > 1).Select(y => y.Key).ToList();

            if (duplicates.Any())
            {
                throw new RMAppException(Globalization.GetString("Validation.lblfederalsTaxListValidForm.Error", objUserLogin.ClientId));
            }
        }

        private static void ValidateStateTax(StateTax stateTax, UserLogin objUserLogin, string country)
        {
            if (stateTax.PayeeId == null || stateTax.PayeeId.Id == 0)
            {
                throw new RMAppException(Globalization.GetString("Validation.FederalTaxEntityPayee.Error", objUserLogin.ClientId));
            }

            if (stateTax.TaxPercent == 0)
            {
                throw new RMAppException(Globalization.GetString("Validation.StateTaxPercentage.Error", objUserLogin.ClientId));
            }

            if (!country.Split("_")[0].Equals("usa", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new RMAppException(Globalization.GetString("Validation.lblStateTaxValidForm.Error", objUserLogin.ClientId));
            }
            else if (stateTax.TaxPercent > 100)
            {
                stateTax.TaxPercent = 0;
            }
        }
    }
}