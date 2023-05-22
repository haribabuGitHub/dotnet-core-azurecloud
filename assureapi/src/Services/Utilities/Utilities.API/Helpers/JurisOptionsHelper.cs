// <copyright file="JurisOptionsHelper.cs" company="PlaceholderCompany">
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
    using Claims.Security;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.FroiOptions;
    using Utilities.Application.Models.JurisOptions;

    /// <summary>
    /// JurisOptionsHelper.
    /// </summary>
    public static class JurisOptionsHelper
    {
        /// <summary>
        /// Gets the Message Template Juris.
        /// </summary>
        /// <returns>Get the message template Juris.</returns>
        internal static XElement GetMessageTemplate()
        {
            StringBuilder sXml = new StringBuilder("<Message><Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization><Call><Function></Function></Call><Document>");
            sXml.Append("<Juris><GetValueForKey></GetValueForKey>");
            sXml.Append("<Form>JURIS</Form>");
            sXml.Append("<SelOrgHier codeid =''></SelOrgHier>");
            sXml.Append("<JurisState codeid =''></JurisState>");
            sXml.Append("<RecordCount/>");
            sXml.Append("<OptionsList><listhead>");
            sXml.Append("<Jurisdiction>Jurisdictions</Jurisdiction>");
            sXml.Append("<Entity>Entity</Entity>");
            sXml.Append("<Org-Level>Org-Level</Org-Level>");
            sXml.Append("<Key>key</Key>");
            sXml.Append("</listhead>");
            sXml.Append("</OptionsList>");
            sXml.Append("<JURISOptionsRowList></JURISOptionsRowList>");
            sXml.Append("</Juris></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Gets the Message Template for New Juris .
        /// </summary>
        /// <param name="jurisOptions">Juris Option.</param>
        /// <returns>Get the message template for new Juris.</returns>
        internal static XElement GetMessageTemplateForNew(JurisOption jurisOptions)
        {
            int jurisStateId = -1;
            string jurisStateDesc = string.Empty;
            int selOrgHier = -1;
            string selOrgHierDesc = string.Empty;
            if (jurisOptions.JurisState != null)
            {
                jurisStateId = jurisOptions.JurisState.Id;
                jurisStateDesc = jurisOptions.JurisState.Desc;
            }

            if (jurisOptions.SelOrgHier != null)
            {
                selOrgHier = jurisOptions.SelOrgHier.Id;
                selOrgHierDesc = jurisOptions.SelOrgHier.Desc;
            }

            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Authorization>");
            sXml.Append("27551b50-b2f4-4381-a669-d514e21ce3cf");
            sXml.Append("</Authorization>");
            sXml.Append("<Call>");
            sXml.Append("<Function></Function>");
            sXml.Append("</Call>");
            sXml.Append("<Document>");
            sXml.Append("<Juris>");
            sXml.Append("<JURISOptionsRowList>");
            sXml.Append("<listrow>");
            sXml.Append("<form>");
            sXml.Append("<OrgHierEntity>");
            sXml.Append(jurisOptions.OrgHierEntity);
            sXml.Append("</OrgHierEntity>");
            sXml.AppendFormat("<SelOrgHier codeid='{0}'>", selOrgHier);
            sXml.Append(selOrgHierDesc);
            sXml.Append("</SelOrgHier>");
            sXml.Append("<Jurisdictions/>");
            sXml.AppendFormat("<JurisState codeid='{0}'>", jurisStateId);
            sXml.Append(jurisStateDesc);
            sXml.Append("</JurisState>");
            sXml.Append("<FormMode>");
            sXml.Append("Close");
            sXml.Append("</FormMode>");
            sXml.Append("<FormName>");
            sXml.Append("Juris");
            sXml.Append("</FormName>");
            if (jurisOptions.ClAdmTPAEID != null)
            {
                sXml.AppendFormat("<ClAdmTPAEID codeid='{0}'>", jurisOptions.ClAdmTPAEID.Id);
                sXml.Append(jurisOptions.ClAdmTPAEID.Desc);
                sXml.Append("</ClAdmTPAEID>");
            }

            if (jurisOptions.ClAdmDefEID != null)
            {
                sXml.AppendFormat("<ClAdmDefEID codeid='{0}'>", jurisOptions.ClAdmDefEID.Id);
                sXml.Append(jurisOptions.ClAdmDefEID.Desc);
                sXml.Append("</ClAdmDefEID>");
            }

            if (jurisOptions.CarrierDefEID != null)
            {
                sXml.AppendFormat("<CarrierDefEID codeid='{0}'>", jurisOptions.CarrierDefEID.Id);
                sXml.Append(jurisOptions.CarrierDefEID.Desc);
                sXml.Append("</CarrierDefEID>");
            }

            if (jurisOptions.FROITPAEID != null)
            {
                sXml.AppendFormat("<FROITPAEID codeid='{0}'>", jurisOptions.FROITPAEID.Id);
                sXml.Append(jurisOptions.FROITPAEID.Desc);
                sXml.Append("</FROITPAEID>");
            }

            if (jurisOptions.NEDefID != null)
            {
                sXml.AppendFormat("<NEDefID codeid='{0}'>", jurisOptions.NEDefID.Id);
                sXml.Append(jurisOptions.NEDefID.Desc);
                sXml.Append("</NEDefID>");
            }

            if (jurisOptions.TNDefID != null)
            {
                sXml.AppendFormat("<TNDefID codeid='{0}'>", jurisOptions.TNDefID.Id);
                sXml.Append(jurisOptions.TNDefID.Desc);
                sXml.Append("</TNDefID>");
            }

            if (jurisOptions.VADefID != null)
            {
                sXml.AppendFormat("<VADefID codeid='{0}'>", jurisOptions.VADefID.Id);
                sXml.Append(jurisOptions.VADefID.Desc);
                sXml.Append("</VADefID>");
            }

            if (jurisOptions.TPAEID != null)
            {
                sXml.AppendFormat("<TPAEID codeid='{0}'>", jurisOptions.TPAEID.Id);
                sXml.Append(jurisOptions.TPAEID.Desc);
                sXml.Append("</TPAEID>");
            }

            sXml.Append("</form>");
            sXml.Append("</listrow>");
            sXml.Append("</JURISOptionsRowList>");
            sXml.Append("</Juris>");
            sXml.Append("</Document>");
            sXml.Append("</Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Gets the Message Template for JURIS Options Edit .
        /// </summary>
        /// <param name="jurisOption"> jurisOption.</param>
        /// <returns>Get the message template for Juris Options Edit.</returns>
        internal static XElement GetMessageTemplateForEdit(JurisOption jurisOption)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            sXml.Append("<Call><Function></Function></Call><Document>");
            sXml.Append("<Juris><JURISOptionsRowList>");
            sXml.Append("<listrow>");
            if (jurisOption.ClAdmTPAEID != null)
            {
                sXml.AppendFormat("<ClAdmTPAEID codeid='{0}'>", jurisOption.ClAdmTPAEID.Id);
                sXml.Append(jurisOption.ClAdmTPAEID.Desc);
                sXml.Append("</ClAdmTPAEID>");
            }

            if (jurisOption.ClAdmDefEID != null)
            {
                sXml.AppendFormat("<ClAdmDefEID codeid='{0}'>", jurisOption.ClAdmDefEID.Id);
                sXml.Append(jurisOption.ClAdmDefEID.Desc);
                sXml.Append("</ClAdmDefEID>");
            }

            if (jurisOption.CarrierDefEID != null)
            {
                sXml.AppendFormat("<CarrierDefEID codeid='{0}'>", jurisOption.CarrierDefEID.Id);
                sXml.Append(jurisOption.CarrierDefEID.Desc);
                sXml.Append("</CarrierDefEID>");
            }

            if (jurisOption.FROITPAEID != null)
            {
                sXml.AppendFormat("<FROITPAEID codeid='{0}'>", jurisOption.FROITPAEID.Id);
                sXml.Append(jurisOption.FROITPAEID.Desc);
                sXml.Append("</FROITPAEID>");
            }

            if (jurisOption.NEDefID != null)
            {
                sXml.AppendFormat("<NEDefID codeid='{0}'>", jurisOption.NEDefID.Id);
                sXml.Append(jurisOption.NEDefID.Desc);
                sXml.Append("</NEDefID>");
            }

            if (jurisOption.TNDefID != null)
            {
                sXml.AppendFormat("<TNDefID codeid='{0}'>", jurisOption.TNDefID.Id);
                sXml.Append(jurisOption.TNDefID.Desc);
                sXml.Append("</TNDefID>");
            }

            if (jurisOption.VADefID != null)
            {
                sXml.AppendFormat("<VADefID codeid='{0}'>", jurisOption.VADefID.Id);
                sXml.Append(jurisOption.VADefID.Desc);
                sXml.Append("</VADefID>");
            }

            if (jurisOption.TPAEID != null)
            {
                sXml.AppendFormat("<TPAEID codeid='{0}'>", jurisOption.TPAEID.Id);
                sXml.Append(jurisOption.TPAEID.Desc);
                sXml.Append("</TPAEID>");
            }

            sXml.Append("</listrow>");
            sXml.Append("</JURISOptionsRowList></Juris>");
            sXml.Append("</Document>");
            sXml.Append("</Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Set the Default.
        /// </summary>
        /// <returns>Default form Values</returns>
        internal static JurisOption SetDefaultOptionValues()
        {
            JurisOption jurisOption = new JurisOption();
            jurisOption.Description = 1;
            jurisOption.ClaimAdministrator = 1;
            jurisOption.Carrier = 3;
            jurisOption.CheckStatusOpt = 0;
            jurisOption.ContactInfo = 1;
            jurisOption.UseTitle = 0;
            jurisOption.PreparerInfo = 3;
            jurisOption.AttachToClaim = 0;
            jurisOption.PrintClaimNum = 1;
            jurisOption.CarrClmNumOpt = 1;
            jurisOption.PrintNCCI = 1;
            jurisOption.EmployerLevel = 1005;
            jurisOption.TpaUseOpt = 0;
            jurisOption.WorkLoss = 1;
            jurisOption.NEParentOption = 3;
            jurisOption.TNParentOption = 3;
            jurisOption.VAParentOption = 1;
            jurisOption.VAOrgHier = 1012;
            return jurisOption;
        }

        /// <summary>
        /// Gets the Message Template for Delete .
        /// </summary>
        /// <param name="rowKey"> Row Key.</param>
        /// <returns>Get the message template for Delete.</returns>
        internal static XElement GetMessageTemplateWithKey(string rowKey)
        {
            XElement xmlTemplate = GetMessageTemplate();
            XElement keyNode = xmlTemplate.Descendants("GetValueForKey").FirstOrDefault();
            if (keyNode != null)
            {
                keyNode.Value = rowKey;
            }

            return xmlTemplate;
        }

        /// <summary>
        /// Fill the list of Juris.
        /// </summary>
        /// <param name="jurisOptions">Juris Options.</param>
        /// <param name="xmlString">xml String.</param>
        /// <param name="userLogin"> User Login.</param>
        internal static void FillJurisOptionModel(JurisOptionsModel jurisOptions, string xmlString, UserLogin userLogin)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlString);
            XmlNodeList froiOptionsGridList = doc.SelectNodes("//OptionsList/listrow");
            XmlNodeList froiOptionsList = doc.SelectNodes("//JURISOptionsRowList/listrow");
            jurisOptions.JurisOptionsGridList = FroiOptionsHelper.PopulateOptionsGridList(froiOptionsGridList);
            PopulateJursOptionList(froiOptionsList, jurisOptions, userLogin);
        }

        /// <summary>
        /// Set the Juris option properties.
        /// </summary>
        /// <param name="jurisOption">Juris Option.</param>
        internal static void SetALLJurisOrg(JurisOption jurisOption)
        {
            if (jurisOption.SelOrgHier != null && jurisOption.SelOrgHier.Id < 1)
            {
                jurisOption.AllOrg = true;
            }

            if (jurisOption.JurisState != null && jurisOption.JurisState.Id < 1)
            {
                jurisOption.AllJuris = true;
            }
        }

        /// <summary>
        /// Set the Juris option properties.
        /// </summary>
        /// <param name="jurisOption">Juris Option.</param>
        /// <param name="xmlString"> XMl String.</param>
        internal static void SetSearchItem(JurisOption jurisOption, string xmlString)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlString);
            XmlNode objElement = doc.SelectSingleNode("//ClAdmTPAEID");
            if (objElement != null)
            {
                jurisOption.ClAdmTPAEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//ClAdmDefEID");
            if (objElement != null)
            {
                jurisOption.ClAdmDefEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//CarrierDefEID");
            if (objElement != null)
            {
                jurisOption.CarrierDefEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//FROITPAEID");
            if (objElement != null)
            {
                jurisOption.FROITPAEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//NEDefID");
            if (objElement != null)
            {
                jurisOption.NEDefID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//TNDefID");
            if (objElement != null)
            {
                jurisOption.TNDefID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//VADefID");
            if (objElement != null)
            {
                jurisOption.VADefID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//TPAEID");
            if (objElement != null)
            {
                jurisOption.TPAEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }
        }

        /// <summary>
        /// Populate the Juris Option Grid list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <param name="jurisOptionsModel"> Juris Options Model.</param>
        private static void PopulateJursOptionList(XmlNodeList objList, JurisOptionsModel jurisOptionsModel, UserLogin userLogin)
        {
            JurisOption jurisOption;
            jurisOptionsModel.Embedded.JurisOptionsList = new List<JurisOption>();
            foreach (XmlElement objElement in objList)
            {
                if (objElement != null)
                {
                    jurisOption = new JurisOption()
                    {
                        Description = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("Description").InnerText),
                        ClaimAdministrator = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("ClaimAdministrator").InnerText),
                        ClAdmOrgLvl = objElement.SelectSingleNode("ClAdmOrgLvl").InnerText,
                        Key = objElement.SelectSingleNode("Key").InnerText,
                        ClAdmTPAEID = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("ClAdmTPAEID").Attributes["codeid"].Value),
                            Desc = objElement.SelectSingleNode("ClAdmTPAEID").InnerText,
                        },
                        ClAdmDefEID = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("ClAdmDefEID").Attributes["codeid"].Value),
                            Desc = objElement.SelectSingleNode("ClAdmDefEID").InnerText,
                        },
                        Carrier = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("Carrier").InnerText),
                        CarrierOrgLevel = objElement.SelectSingleNode("CarrierOrgLevel").InnerText,
                        CarrierDefEID = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("CarrierDefEID").Attributes["codeid"].Value),
                            Desc = objElement.SelectSingleNode("CarrierDefEID").InnerText,
                        },
                        CheckStatusOpt = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("CheckStatusOpt").InnerText),
                        PreparerInfo = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("PreparerInfo").InnerText),
                        AttachToClaim = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("AttachToClaim").InnerText),
                        CarrClmNumOpt = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("CarrClmNumOpt").InnerText),
                        EmployerLevel = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("EmployerLevel").InnerText),
                        TpaUseOpt = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("TpaUseOpt").InnerText),
                        TPAEID = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("TPAEID ").Attributes["codeid"].Value),
                            Desc = objElement.SelectSingleNode("TPAEID ").InnerText,
                        },
                    };
                    jurisOption.EmployerLevelText = FroiJursiOptionsHelper.GetDescription(jurisOptionsModel.OrgLevelList, jurisOption.EmployerLevel, userLogin);
                    jurisOption.DescriptionText = FroiJursiOptionsHelper.GetDescription(jurisOptionsModel.ReportDescriptionOptionsList, jurisOption.Description, userLogin);
                    jurisOption.ClaimAdministratorText = FroiJursiOptionsHelper.GetDescription(jurisOptionsModel.ClaimsAdministratorOptionsList, jurisOption.ClaimAdministrator, userLogin);
                    jurisOption.CarrierText = FroiJursiOptionsHelper.GetDescription(jurisOptionsModel.CarrierOptionsList, jurisOption.Carrier, userLogin);
                    jurisOption.CheckStatusOptText = FroiJursiOptionsHelper.GetDescription(jurisOptionsModel.FinancialReportingOptionsList, jurisOption.CheckStatusOpt, userLogin);
                    jurisOption.PreparerInfoText = FroiJursiOptionsHelper.GetDescription(jurisOptionsModel.SourcePreparerOptionsList, jurisOption.PreparerInfo, userLogin);
                    jurisOption.AttachToClaimText = FroiJursiOptionsHelper.GetDescription(jurisOptionsModel.AttachToClaimOptionsList, jurisOption.AttachToClaim, userLogin);
                    jurisOption.TpaUseOptText = FroiJursiOptionsHelper.GetDescription(jurisOptionsModel.SelectTPAOptionsList, jurisOption.TpaUseOpt, userLogin);
                    jurisOption.CarrClmNumOptText = FroiJursiOptionsHelper.GetDescription(jurisOptionsModel.ClaimNumberOptionsList, jurisOption.CarrClmNumOpt, userLogin);
                    FroiOptionsGridList filteredData = jurisOptionsModel.JurisOptionsGridList.FirstOrDefault(gridRow => gridRow.Key == jurisOption.Key);
                    if (filteredData != null)
                    {
                        jurisOption.OrgLevel = filteredData.OrgLevel;
                        jurisOption.Entity = filteredData.Entity;
                        jurisOption.Jurisdiction = filteredData.Jurisdiction;
                    }

                    jurisOptionsModel.Embedded.JurisOptionsList.Add(jurisOption);
                }
            }
        }
    }
}
