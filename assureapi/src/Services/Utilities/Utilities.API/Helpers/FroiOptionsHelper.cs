// <copyright file="FroiOptionsHelper.cs" company="PlaceholderCompany">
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
    using Claims.Security;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.FroiOptions;

    /// <summary>
    /// FROIOptionsHelper.
    /// </summary>
    public static class FroiOptionsHelper
    {
        /// <summary>
        /// Gets the Message Template .
        /// </summary>
        /// <returns>Get the message template.</returns>
        internal static XElement GetMessageTemplate()
        {
            StringBuilder sXml = new StringBuilder("<Message><Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization><Call><Function></Function></Call><Document>");
            sXml.Append("<FROI><GetValueForKey></GetValueForKey>");
            sXml.Append("<RecordCount></RecordCount>");
            sXml.Append("<SelOrgHier codeid =''></SelOrgHier>");
            sXml.Append("<JurisState codeid =''></JurisState>");
            sXml.Append("<OptionsList><listhead>");
            sXml.Append("<Jurisdiction>Jurisdictions</Jurisdiction>");
            sXml.Append("<Entity>Entity</Entity>");
            sXml.Append("<Org-Level>Org-Level</Org-Level>");
            sXml.Append("<Key>key</Key>");
            sXml.Append("</listhead>");
            sXml.Append("</OptionsList>");
            sXml.Append("<FROIFormsList>");
            sXml.Append("<listhead>");
            sXml.Append("<FormName>formname</FormName>");
            sXml.Append("<FormID>id</FormID>");
            sXml.Append("</listhead>");
            sXml.Append("</FROIFormsList>");
            sXml.Append("<Form/>");
            sXml.Append("<FROIOptionsRowList></FROIOptionsRowList>");
            sXml.Append("</FROI></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Gets the Message Template for FROI History .
        /// </summary>
        /// <param name="formid"> Formid.</param>
        /// <returns>Get the message template for Froi History.</returns>
        internal static XElement GetMessageTemplateForFroiHistory(string formid)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            sXml.Append("<Call><Function>FROIOptionsAdaptor.GetFROIHistory</Function></Call><Document><FROIHistory><List><listhead><ClaimNumber>Claim Number</ClaimNumber>");
            sXml.Append("<DatePrinted>Date Printed</DatePrinted><TimePrinted>Time Printed</TimePrinted>");
            sXml.Append("<UserID>User ID</UserID></listhead></List><FormID>");
            sXml.Append(formid);
            sXml.Append("</FormID></FROIHistory></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Gets the Message Template for FROI Options Edit .
        /// </summary>
        /// <param name="froiOption"> froiOption.</param>
        /// <returns>Get the message template for Froi Options Edit.</returns>
        internal static XElement GetMessageTemplateForEdit(FroiOption froiOption)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            sXml.Append("<Call><Function></Function></Call><Document>");
            sXml.Append("<FROI>");
            sXml.Append("<FROIOptionsRowList>");
            sXml.Append("<listrow>");
            if (froiOption.ClAdmTPAEID != null)
            {
                sXml.AppendFormat("<ClAdmTPAEID codeid='{0}'>", froiOption.ClAdmTPAEID.Id);
                sXml.Append(froiOption.ClAdmTPAEID.Desc);
                sXml.Append("</ClAdmTPAEID>");
            }

            if (froiOption.ClAdmDefEID != null)
            {
                sXml.AppendFormat("<ClAdmDefEID codeid='{0}'>", froiOption.ClAdmDefEID.Id);
                sXml.Append(froiOption.ClAdmDefEID.Desc);
                sXml.Append("</ClAdmDefEID>");
            }

            if (froiOption.CarrierDefEID != null)
            {
                sXml.AppendFormat("<CarrierDefEID codeid='{0}'>", froiOption.CarrierDefEID.Id);
                sXml.Append(froiOption.CarrierDefEID.Desc);
                sXml.Append("</CarrierDefEID>");
            }

            if (froiOption.FROITPAEID != null)
            {
                sXml.AppendFormat("<FROITPAEID codeid='{0}'>", froiOption.FROITPAEID.Id);
                sXml.Append(froiOption.FROITPAEID.Desc);
                sXml.Append("</FROITPAEID>");
            }

            if (froiOption.NEDefID != null)
            {
                sXml.AppendFormat("<NEDefID codeid='{0}'>", froiOption.NEDefID.Id);
                sXml.Append(froiOption.NEDefID.Desc);
                sXml.Append("</NEDefID>");
            }

            if (froiOption.TNDefID != null)
            {
                sXml.AppendFormat("<TNDefID codeid='{0}'>", froiOption.TNDefID.Id);
                sXml.Append(froiOption.TNDefID.Desc);
                sXml.Append("</TNDefID>");
            }

            if (froiOption.VADefID != null)
            {
                sXml.AppendFormat("<VADefID codeid='{0}'>", froiOption.VADefID.Id);
                sXml.Append(froiOption.VADefID.Desc);
                sXml.Append("</VADefID>");
            }

            if (froiOption.TPAEID != null)
            {
                sXml.AppendFormat("<TPAEID codeid='{0}'>", froiOption.TPAEID.Id);
                sXml.Append(froiOption.TPAEID.Desc);
                sXml.Append("</TPAEID>");
            }

            sXml.Append("</listrow>");
            sXml.Append("</FROIOptionsRowList></FROI>");
            sXml.Append("</Document>");
            sXml.Append("</Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Gets the Message Template for New Froi .
        /// </summary>
        /// <param name="froiOption">Froi Option.</param>
        /// <returns>Get the message template for new Froi.</returns>
        internal static XElement GetMessageTemplateForNew(FroiOption froiOption)
        {
            int jurisStateId = -1;
            string jurisStateDesc = string.Empty;
            int selOrgHier = -1;
            string selOrgHierDesc = string.Empty;
            if (froiOption.JurisState != null)
            {
                jurisStateId = froiOption.JurisState.Id;
                jurisStateDesc = froiOption.JurisState.Desc;
            }

            if (froiOption.SelOrgHier != null)
            {
                selOrgHier = froiOption.SelOrgHier.Id;
                selOrgHierDesc = froiOption.SelOrgHier.Desc;
            }

            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Authorization>");
            sXml.Append("27551b50-b2f4-4381-a669-d514e21ce3cf");
            sXml.Append("</Authorization>");
            sXml.Append("<Call>");
            sXml.Append("<Function></Function>");
            sXml.Append("</Call>");
            sXml.Append("<Document>");
            sXml.Append("<FROI>");
            sXml.Append("<FROIOptionsRowList>");
            sXml.Append("<listrow>");
            sXml.Append("<OrgHierEntity>");
            sXml.Append(froiOption.OrgHierEntity);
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
            sXml.Append("FROI");
            sXml.Append("</FormName>");
            if (froiOption.ClAdmTPAEID != null)
            {
                sXml.AppendFormat("<ClAdmTPAEID codeid='{0}'>", froiOption.ClAdmTPAEID.Id);
                sXml.Append(froiOption.ClAdmTPAEID.Desc);
                sXml.Append("</ClAdmTPAEID>");
            }

            if (froiOption.ClAdmDefEID != null)
            {
                sXml.AppendFormat("<ClAdmDefEID codeid='{0}'>", froiOption.ClAdmDefEID.Id);
                sXml.Append(froiOption.ClAdmDefEID.Desc);
                sXml.Append("</ClAdmDefEID>");
            }

            if (froiOption.CarrierDefEID != null)
            {
                sXml.AppendFormat("<CarrierDefEID codeid='{0}'>", froiOption.CarrierDefEID.Id);
                sXml.Append(froiOption.CarrierDefEID.Desc);
                sXml.Append("</CarrierDefEID>");
            }

            if (froiOption.FROITPAEID != null)
            {
                sXml.AppendFormat("<FROITPAEID codeid='{0}'>", froiOption.FROITPAEID.Id);
                sXml.Append(froiOption.FROITPAEID.Desc);
                sXml.Append("</FROITPAEID>");
            }

            if (froiOption.NEDefID != null)
            {
                sXml.AppendFormat("<NEDefID codeid='{0}'>", froiOption.NEDefID.Id);
                sXml.Append(froiOption.NEDefID.Desc);
                sXml.Append("</NEDefID>");
            }

            if (froiOption.TNDefID != null)
            {
                sXml.AppendFormat("<TNDefID codeid='{0}'>", froiOption.TNDefID.Id);
                sXml.Append(froiOption.TNDefID.Desc);
                sXml.Append("</TNDefID>");
            }

            if (froiOption.VADefID != null)
            {
                sXml.AppendFormat("<VADefID codeid='{0}'>", froiOption.VADefID.Id);
                sXml.Append(froiOption.VADefID.Desc);
                sXml.Append("</VADefID>");
            }

            if (froiOption.TPAEID != null)
            {
                sXml.AppendFormat("<TPAEID codeid='{0}'>", froiOption.TPAEID.Id);
                sXml.Append(froiOption.TPAEID.Desc);
                sXml.Append("</TPAEID>");
            }

            sXml.Append("</listrow>");
            sXml.Append("</FROIOptionsRowList>");
            sXml.Append("</FROI>");
            sXml.Append("</Document>");
            sXml.Append("</Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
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
        /// Gets the Message Template for Filter .
        /// </summary>
        /// <param name="orgId"> Organization Id.</param>
        /// <param name="jurisId"> Jurisdication Id.</param>
        /// <returns>Get the message template for filter.</returns>
        internal static XElement GetMessageTemplateForFilter(int orgId, int jurisId)
        {
            XElement xmlTemplate = GetMessageTemplate();
            XElement orgHier = xmlTemplate.Descendants("SelOrgHier").FirstOrDefault();
            XElement jurisState = xmlTemplate.Descendants("JurisState").FirstOrDefault();
            if (orgHier != null)
            {
                orgHier.SetAttributeValue("codeid", orgId.ToString());
            }

            if (jurisState != null)
            {
                jurisState.SetAttributeValue("codeid", jurisId.ToString());
            }

            return xmlTemplate;
        }

        /// <summary>
        /// Fill the list of .
        /// </summary>
        /// <param name="froiOptions">Froi Options.</param>
        /// <param name="xmlString">xml String.</param>
        /// <param name="objUserLogin">User Login.</param>
        internal static void FillFroiOptionModel(FroiOptionsModel froiOptions, string xmlString, UserLogin objUserLogin)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlString);
            XmlNodeList froiOptionsGridList = doc.SelectNodes("//OptionsList/listrow");
            XmlNodeList froiFormsList = doc.SelectNodes("//FROIFormsList/listrow");
            XmlNodeList froiOptionList = doc.SelectNodes("//FROIOptionsRowList/listrow");
            froiOptions.FroiOptionsGridList = PopulateOptionsGridList(froiOptionsGridList);
            PopulateFroiOptionGridList(froiOptionList, froiOptions, objUserLogin);
            froiOptions.Embedded.FroiFormsList = PopulateFormList(froiFormsList);
        }

        /// <summary>
        /// Fill the list of Froi History .
        /// </summary>
        /// <param name="xmlString">xml String.</param>
        /// <param name="userlogin">User Login.</param>
        /// <returns>Populated Froi history.</returns>
        internal static List<FroiHistory> FillFroiHistoryModel(string xmlString, UserLogin userlogin)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlString);
            XmlNodeList froiOptionsGridList = doc.SelectNodes("//List/listrow");
            return PopulateFroiHistoryList(froiOptionsGridList, userlogin);
        }

        /// <summary>
        /// Populate the Froi Options Grid list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Froi Options Grid List.</returns>
        internal static List<FroiOptionsGridList> PopulateOptionsGridList(XmlNodeList objList)
        {
            FroiOptionsGridList froiOptionsGrid;
            List<FroiOptionsGridList> fillList = new List<FroiOptionsGridList>();
            foreach (XmlElement objElement in objList)
            {
                if (objElement != null)
                {
                    froiOptionsGrid = new FroiOptionsGridList()
                    {
                        Jurisdiction = objElement.SelectSingleNode("Jurisdiction").InnerText,
                        Entity = objElement.SelectSingleNode("Entity").InnerText,
                        OrgLevel = objElement.SelectSingleNode("Org-Level").InnerText,
                        Key = objElement.SelectSingleNode("Key").InnerText,
                    };
                    fillList.Add(froiOptionsGrid);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the Froi Forms list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Froi Forms List.</returns>
        internal static List<FroiFormsList> PopulateFormList(XmlNodeList objList)
        {
            FroiFormsList froiFormsList;
            List<FroiFormsList> fillList = new List<FroiFormsList>();
            foreach (XmlElement objElement in objList)
            {
                if (objElement != null)
                {
                    froiFormsList = new FroiFormsList()
                    {
                        FormName = objElement.SelectSingleNode("FormName").InnerText,
                        FormID = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("FormID").InnerText),
                    };
                    fillList.Add(froiFormsList);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Set the Froi option properties.
        /// </summary>
        /// <param name="froiOption">Froi Option.</param>
        internal static void SetALLJurisOrg(FroiOption froiOption)
        {
            if (froiOption.SelOrgHier != null && froiOption.SelOrgHier.Id < 1)
            {
                froiOption.AllOrg = true;
            }

            if (froiOption.JurisState != null && froiOption.JurisState.Id < 1)
            {
                froiOption.AllJuris = true;
            }
        }

        /// <summary>
        /// Set the Froi option properties.
        /// </summary>
        /// <param name="froiOption">Froi Option.</param>
        /// <param name="xmlString"> XMl String.</param>
        internal static void SetSearchItem(FroiOption froiOption, string xmlString)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlString);
            XmlNode objElement = doc.SelectSingleNode("//ClAdmTPAEID");
            if (objElement != null)
            {
                froiOption.ClAdmTPAEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//ClAdmDefEID");
            if (objElement != null)
            {
                froiOption.ClAdmDefEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//CarrierDefEID");
            if (objElement != null)
            {
                froiOption.CarrierDefEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//FROITPAEID");
            if (objElement != null)
            {
                froiOption.FROITPAEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//NEDefID");
            if (objElement != null)
            {
                froiOption.NEDefID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//TNDefID");
            if (objElement != null)
            {
                froiOption.TNDefID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//VADefID");
            if (objElement != null)
            {
                froiOption.VADefID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }

            objElement = doc.SelectSingleNode("//TPAEID");
            if (objElement != null)
            {
                froiOption.TPAEID = new SearchControlItem()
                {
                    Id = Conversion.ConvertStrToInteger(objElement.Attributes["codeid"].Value),
                    Desc = objElement.InnerText,
                };
            }
        }

        /// <summary>
        /// Set the Default Form Values.
        /// </summary>
        /// <returns>Default form Values</returns>
        internal static FroiOption SetDefaultOptionValues()
        {
            FroiOption froiOption = new FroiOption();
            froiOption.Description = 1;
            froiOption.ClaimAdministrator = 1;
            froiOption.Carrier = 3;
            froiOption.CheckStatusOpt = 1;
            froiOption.ContactInfo = 1;
            froiOption.UseTitle = 0;
            froiOption.PreparerInfo = 3;
            froiOption.AttachToClaim = 0;
            froiOption.PrintClaimNum = 1;
            froiOption.CarrClmNumOpt = 1;
            froiOption.PrintNCCI = 1;
            froiOption.EmployerLevel = 1005;
            froiOption.TpaUseOpt = 0;
            froiOption.WorkLoss = 1;
            froiOption.NEParentOption = 3;
            froiOption.TNParentOption = 3;
            froiOption.VAParentOption = 1;
            froiOption.VAOrgHier = 1012;
            return froiOption;
        }

        /// <summary>
        /// Populate the Froi History list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <returns>Populated Froi History List.</returns>
        private static List<FroiHistory> PopulateFroiHistoryList(XmlNodeList objList, UserLogin userLogin)
        {
            FroiHistory froiOptionsGrid;
            List<FroiHistory> fillList = new List<FroiHistory>();
            foreach (XmlElement objElement in objList)
            {
                if (objElement != null)
                {
                    froiOptionsGrid = new FroiHistory()
                    {
                        ClaimNumber = objElement.SelectSingleNode("ClaimNumber").InnerText,
                        DatePrinted = Conversion.GetUIDate(objElement.SelectSingleNode("DatePrinted").InnerText, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings),
                        TimePrinted = Conversion.GetUITime(objElement.SelectSingleNode("TimePrinted").InnerText, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings),
                        UserID = objElement.SelectSingleNode("UserID").InnerText,
                    };
                    fillList.Add(froiOptionsGrid);
                }
            }

            return fillList;
        }

        /// <summary>
        /// Populate the Froi Option Grid list.
        /// </summary>
        /// <param name="objList">The XML List.</param>
        /// <param name="froiOptionsModel"> Froi Options Model.</param>
        private static void PopulateFroiOptionGridList(XmlNodeList objList, FroiOptionsModel froiOptionsModel, UserLogin userLogin)
        {
            FroiOption froiOption;
            froiOptionsModel.Embedded.FroiOptionsList = new List<FroiOption>();
            foreach (XmlElement objElement in objList)
            {
                if (objElement != null)
                {
                    froiOption = new FroiOption()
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
                        ContactInfo = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("ContactInfo").InnerText),
                        UseTitle = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("UseTitle").InnerText),
                        PreparerInfo = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("PreparerInfo").InnerText),
                        AttachToClaim = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("AttachToClaim").InnerText),
                        PrintClaimNum = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("PrintClaimNum").InnerText),
                        CarrClmNumOpt = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("CarrClmNumOpt").InnerText),
                        PrintNCCI = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("PrintNCCI").InnerText),
                        EmployerLevel = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("EmployerLevel").InnerText),
                        TpaUseOpt = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("TpaUseOpt").InnerText),
                        FROITPAEID = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("FROITPAEID").Attributes["codeid"].Value),
                            Desc = objElement.SelectSingleNode("FROITPAEID").InnerText,
                        },
                        WorkLoss = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("WorkLoss").InnerText),
                        NEParentOption = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("NEParentOption").InnerText),
                        NEOrgHier = objElement.SelectSingleNode("NEOrgHier").InnerText,
                        NEDefID = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("NEDefID").Attributes["codeid"].Value),
                            Desc = objElement.SelectSingleNode("NEDefID").InnerText,
                        },
                        TNParentOption = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("TNParentOption").InnerText),
                        TNOrgHier = objElement.SelectSingleNode("TNOrgHier").InnerText,
                        TNDefID = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("TNDefID").Attributes["codeid"].Value),
                            Desc = objElement.SelectSingleNode("TNDefID").InnerText,
                        },
                        VAParentOption = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("VAParentOption").InnerText),
                        VAOrgHier = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("VAOrgHier").InnerText),
                        VADefID = new SearchControlItem()
                        {
                            Id = Conversion.ConvertStrToInteger(objElement.SelectSingleNode("VADefID").Attributes["codeid"].Value),
                            Desc = objElement.SelectSingleNode("VADefID").InnerText,
                        },
                    };
                    froiOption.EmployerLevelText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.OrgLevelList, froiOption.EmployerLevel, userLogin);
                    froiOption.DescriptionText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.ReportDescriptionOptionsList, froiOption.Description, userLogin);
                    froiOption.ClaimAdministratorText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.ClaimsAdministratorOptionsList, froiOption.ClaimAdministrator, userLogin);
                    froiOption.CarrierText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.CarrierOptionsList, froiOption.Carrier, userLogin);
                    froiOption.ContactInfoText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.ContactInformationOptionsList, froiOption.ContactInfo, userLogin);
                    froiOption.UseTitleText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.TitlePositionOptionsList, froiOption.UseTitle, userLogin);
                    froiOption.PreparerInfoText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.SourcePreparerOptionsList, froiOption.PreparerInfo, userLogin);
                    froiOption.AttachToClaimText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.AttachToClaimOptionsList, froiOption.AttachToClaim, userLogin);
                    froiOption.CarrClmNumOptText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.ClaimNumberOptionsList, froiOption.CarrClmNumOpt, userLogin);
                    froiOption.PrintClaimNumText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.PrintClaimNumberOptionsList, froiOption.PrintClaimNum, userLogin);
                    froiOption.PrintNCCIText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.PrintNCCIOptionsList, froiOption.PrintNCCI, userLogin);
                    froiOption.TpaUseOptText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.SelectTPAOptionsList, froiOption.TpaUseOpt, userLogin);
                    froiOption.WorkLossText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.WorkLossOptionsList, froiOption.WorkLoss, userLogin);
                    froiOption.NEParentOptionText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.JurisdictionNebraskaOptionsList, froiOption.NEParentOption, userLogin);
                    froiOption.TNParentOptionText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.JurisdictionTennessesseOptionsList, froiOption.TNParentOption, userLogin);
                    froiOption.VAParentOptionText = FroiJursiOptionsHelper.GetDescription(froiOptionsModel.JurisdictionVirginiaOptionsList, froiOption.VAParentOption, userLogin);
                    FroiOptionsGridList filteredData = froiOptionsModel.FroiOptionsGridList.FirstOrDefault(gridRow => gridRow.Key == froiOption.Key);
                    if (filteredData != null)
                    {
                        froiOption.OrgLevel = filteredData.OrgLevel;
                        froiOption.Entity = filteredData.Entity;
                        froiOption.Jurisdiction = filteredData.Jurisdiction;
                    }

                    froiOptionsModel.Embedded.FroiOptionsList.Add(froiOption);
                }
            }
        }
    }
}
