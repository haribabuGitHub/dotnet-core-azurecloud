// <copyright file="ClaimTypeVsAcordFormHelper.cs" company="PlaceholderCompany">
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
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.ClaimTypeVsAcordForm;
    using Utilities.Application.Models.Common;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    ///   ClaimTypeVsAcordFormHelper Class.
    /// </summary>
    public static class ClaimTypeVsAcordFormHelper
    {
        /// <summary>Formats the trans reserve mapping.</summary>
        /// <param name="xmlDocumentOut">The XML document out.</param>
        /// <returns>
        ///   ClaimTypeVsAcordFormMapping.
        /// </returns>
        internal static ClaimTypeVsAcordFormMapping FormatClaimTypeVsAcordForm(XmlDocument xmlDocumentOut)
        {
            ClaimTypeVsAcordFormMapping claimTypeVsAcordFormMapping = new ClaimTypeVsAcordFormMapping();
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                ClaimTypeVsAcordFormSetup claimTypeVsAcordFormSetup = xmlDocumentOut.OuterXml.DeserializeXML<ClaimTypeVsAcordFormSetup>();
                claimTypeVsAcordFormMapping.AcordForm = new List<ComboItems>();
                if (claimTypeVsAcordFormSetup.Control != null && claimTypeVsAcordFormSetup.Control.Count > 0)
                {
                    foreach (var item in claimTypeVsAcordFormSetup.Control)
                    {
                        switch (item.Name)
                        {
                            case "ACORDForm":
                                claimTypeVsAcordFormMapping.AcordForm = InitialiseList(item.Option);
                                break;
                            case "ClaimType":
                                claimTypeVsAcordFormMapping.ClaimType = InitialiseList(item.Option);
                                break;
                            case "AcordClaimTypeList":
                                claimTypeVsAcordFormMapping.Embedded = InitialiseAcordClaimTypeList(item.Listrow);
                                break;
                        }
                    }
                }
            }

            return claimTypeVsAcordFormMapping;
        }

        /// <summary>
        /// Gets MessageTemplateForSave.
        /// </summary>
        /// <param name="claimTypeVsAcordForm">claimTypeVsAcordForm.</param>
        /// <returns>Save Template.</returns>
        internal static XmlDocument GetMessageTemplateForSave(ClaimTypeVsAcordForm claimTypeVsAcordForm)
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<ClaimTypeVsAcordFormSetup>");
            xml.Append("<ACORDFormSel>" + claimTypeVsAcordForm.AcordFormCode + "</ACORDFormSel>");
            xml.Append(" <ClaimTypeSel>" + claimTypeVsAcordForm.ClaimTypeCode + "</ClaimTypeSel>");
            xml.Append("</ClaimTypeVsAcordFormSetup>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Gets MessageTemplateForReserveMappingDeletion.
        /// </summary>
        /// <param name="acordFromCode">acordFromCode.</param>
        /// <param name="claimTypeCode">claimTypeCode.</param>
        /// <returns>Delete template.</returns>
        internal static XmlDocument GetMessageTemplateForReserveMappingDeletion(string acordFromCode, string claimTypeCode)
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<ClaimTypeVsAcordFormSetup>");
            xml.Append("<ACORDFormSel>" + acordFromCode + "_" + claimTypeCode + "</ACORDFormSel>");
            xml.Append("</ClaimTypeVsAcordFormSetup>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Gets ClaimTypeVsAcordForms.
        /// </summary>
        /// <param name="claimTypeVsAcordFormSetupAdaptor">claimTypeVsAcordFormSetupAdaptor.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns>ClaimTypeVsAcordFormMapping.</returns>
        internal static ClaimTypeVsAcordFormMapping GetClaimTypeVsAcordForms(IClaimTypeVsAcordFormSetupAdaptor claimTypeVsAcordFormSetupAdaptor, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            XmlDocument xmlIn = new XmlDocument();
            ClaimTypeVsAcordFormMapping claimTypeVsAcordForm;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            claimTypeVsAcordFormSetupAdaptor.Get(xmlIn, ref p_objXmlOut, ref businessAdaptorErrors, userLogin, configJson, connectionStringKeys);
            claimTypeVsAcordForm = FormatClaimTypeVsAcordForm(p_objXmlOut);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return claimTypeVsAcordForm;
        }

        /// <summary>
        /// Saves ClaimTypeVsAcordForms.
        /// </summary>
        /// <param name="claimTypeVsAcordFormSetupAdaptor">claimTypeVsAcordFormSetupAdaptor.</param>
        /// <param name="claimTypeVsAcord">claimTypeVsAcord.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns>Empty ClaimTypeVsAcordForm object.</returns>
        internal static ClaimTypeVsAcordForm SaveClaimTypeVsAcordForms(IClaimTypeVsAcordFormSetupAdaptor claimTypeVsAcordFormSetupAdaptor, ClaimTypeVsAcordForm claimTypeVsAcord, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            ClaimTypeVsAcordForm claimTypeVsAcordOut = new ClaimTypeVsAcordForm();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            XmlDocument xmlTemplate = GetMessageTemplateForSave(claimTypeVsAcord);
            claimTypeVsAcordFormSetupAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, userLogin, configJson, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return claimTypeVsAcordOut;
        }

        /// <summary>
        /// Deletes ClaimTypeVsAcordForms.
        /// </summary>
        /// <param name="claimTypeVsAcordFormSetupAdaptor">claimTypeVsAcordFormSetupAdaptor.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="acordFromCode">acordFromCode.</param>
        /// <param name="claimTypeCode">claimTypeCode.</param>
        /// <returns>Sucess response.</returns>
        internal static bool DeleteClaimTypeVsAcordForms(IClaimTypeVsAcordFormSetupAdaptor claimTypeVsAcordFormSetupAdaptor, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string acordFromCode, string claimTypeCode)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForReserveMappingDeletion(acordFromCode, claimTypeCode);
            success = claimTypeVsAcordFormSetupAdaptor.DeleteMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return success;
        }

        /// <summary>
        /// initialises Dropdown list.
        /// </summary>
        /// <param name="option">Option.</param>
        /// <returns>Dropdown list.</returns>
        private static List<ComboItems> InitialiseList(List<Option> option)
        {
            List<ComboItems> comboItems = new List<ComboItems>();
            if (option != null && option.Count > 0)
            {
                foreach (var item in option)
                {
                    comboItems.Add(new ComboItems() { Label = item.Text, Value = item.Value });
                }
            }

            comboItems.RemoveAll(item => item.Value == string.Empty);
            return comboItems;
        }

        /// <summary>
        /// Initialises AcordClaim type list.
        /// </summary>
        /// <param name="listrow">listrow.</param>
        /// <returns>ClaimTypeVsAcorxFormList.</returns>
        private static ClaimTypeVsAcordFormList InitialiseAcordClaimTypeList(List<Listrow> listrow)
        {
            ClaimTypeVsAcordFormList claimTypeVsAcordFormList = new ClaimTypeVsAcordFormList
            {
                ClaimTypeVsAcordForms = new List<ClaimTypeVsAcordForm>(),
            };
            if (listrow != null && listrow.Count > 0)
            {
                int count = 0;
                foreach (var item in listrow)
                {
                    string[] codes = item.Value.Split("_");
                    claimTypeVsAcordFormList.ClaimTypeVsAcordForms.Add(new ClaimTypeVsAcordForm()
                    {
                        RowId = ++count,
                        AcordForm = item.Rowtextaccord.Title,
                        AcordFormCode = Convert.ToInt32(codes[0]),
                        ClaimType = item.Rowtextclaim.Title,
                        ClaimTypeCode = Convert.ToInt32(codes[1]),
                    });
                }
            }

            return claimTypeVsAcordFormList;
        }
    }
}