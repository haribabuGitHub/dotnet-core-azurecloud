// <copyright file="AutoMailMerge.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.MailMerge
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Security;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.AutoMailMerge;

    /// <summary>
    /// AutoMailMerge Class.
    /// </summary>
    public class AutoMailMerge
    {
        private static Dictionary<string, Dictionary<string, string>> xFilters = null;

        private static Dictionary<string, Dictionary<string, string>> Filters
        {
            get
            {
                xFilters ??= new Dictionary<string, Dictionary<string, string>>();

                return xFilters;
            }
        }

        ///// <summary>
        ///// Info setting Object
        ///// </summary>
        private readonly InfoSetting objInfoSet;

        /// <summary>
        /// Database type
        /// </summary>
        private readonly int m_iDbType = 0;

        /// <summary>
        /// Info definition Object
        /// </summary>
        private readonly InfoDefinition objInfoDef;

        /// <summary>
        /// Private variable for connection string
        /// </summary>
        readonly string m_sConnStr;

        /// <summary>
        /// The client identifier
        /// </summary>
        private readonly int m_iClientId = 0;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>Initializes a new instance of the <see cref="AutoMailMerge" /> class.</summary>
        /// <param name="userLogin">The user login.</param>
        public AutoMailMerge( UserLogin userLogin)
        {
            objInfoSet = new InfoSetting();
            objInfoDef = new InfoDefinition();
            m_iClientId = userLogin.ClientId;
            m_sConnStr = userLogin.objRiskmasterDatabase.ConnectionString;
            m_iDbType = (int)userLogin.objRiskmasterDatabase.DbType;
            configKeys = userLogin.Configuration;
            connectionStrings = userLogin.ConnectionStrings;
        }



        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="p_sConStr">Connection String</param>
        public AutoMailMerge(string p_sConStr, int p_iClientId)
        {
            m_sConnStr = p_sConStr;
            m_iClientId = p_iClientId;
        }

        /// <summary>
        /// Gets the xml structure with data for the first step of the wizard
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml document structure</param>
        /// <param name="hosting">The hosting environment.</param>
        /// <returns>Xml document with data and its structure for UI</returns>
        public XmlDocument GetMergeDefList(XmlDocument p_objXmlDoc, IWebHostEnvironment hosting)
        {
            int iDefId = 0;
            XmlElement objDefElm;

            try
            {
                objDefElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DefId");
                if (objDefElm != null)
                    iDefId = Conversion.ConvertStrToInteger(objDefElm.InnerText);

                if (iDefId > 0)
                    LoadInfoSet(p_objXmlDoc, iDefId, hosting);

                if (objInfoSet.Index <= 0)
                    LoadInfoDef(p_objXmlDoc, -1, hosting);

                LoadAutoMailMergeDetails(ref p_objXmlDoc);

                LoadTemplateData(ref p_objXmlDoc, iDefId);

                LoadFilters(ref p_objXmlDoc, iDefId);

                LoadFollowUpData(ref p_objXmlDoc);

                LoadAdditionalFilters(ref p_objXmlDoc);


                return p_objXmlDoc;
            }

            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.Get.Error", m_iClientId), p_objEx);
            }
        }

        private static void LoadAdditionalFilters(ref XmlDocument p_objXmlDoc )
        {
            XmlElement objElm;
            XmlNodeList xmlNodeList = p_objXmlDoc.SelectNodes("//Filters/*/level");
            Dictionary<string, string> temp = new Dictionary<string, string>();
            string sPrevious = string.Empty;
            bool bLastItemRequired = false;

            foreach (XmlNode node in xmlNodeList)
            {
                if (!Filters.ContainsKey(node.Attributes["templateid"].Value))
                {
                    if (!temp.ContainsKey(node.Attributes["id"].Value))
                    {
                        temp.Add(node.Attributes["id"].Value, node.Attributes["SQLFill"].Value);
                        bLastItemRequired = true;
                    }
                    else
                    {
                        PerformTask(node, ref bLastItemRequired, ref temp,ref sPrevious);
                    }
                    sPrevious = node.Attributes["templateid"].Value;
                    node.Attributes["SQLFill"].Value = string.Empty;
                }
            }

            objElm = p_objXmlDoc.SelectSingleNode("//Filters/*/level") as XmlElement;

            if (objElm != null && objElm.HasAttribute("templateid") && bLastItemRequired)
            {
                Dictionary<string, string> temp4 = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kv in temp)
                {
                    temp4.Add(kv.Key, kv.Value);
                }
                Filters.Add(sPrevious, temp4);
            }
        }

        private static void PerformTask(XmlNode node, ref bool bLastItemRequired, ref Dictionary<string, string> temp, ref string sPrevious)
        {
            if (node.NextSibling != null)
            {
                bLastItemRequired = false;
                Dictionary<string, string> temp2 = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kv in temp)
                {
                    temp2.Add(kv.Key, kv.Value);
                }
                Filters.Add(sPrevious, temp2);
                temp.Clear();
                temp.Add(node.Attributes["id"].Value, node.Attributes["SQLFill"].Value);
            }
            else
            {
                bLastItemRequired = false;
                Dictionary<string, string> temp2 = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kv in temp)
                {
                    temp2.Add(kv.Key, kv.Value);
                }
                Filters.Add(sPrevious, temp2);
            }
        }

        private void LoadFollowUpData(ref XmlDocument p_objXmlDoc )
        {
            XmlElement objElm;
            XmlElement objNewElm;
            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FollowUpId");
            if (objElm != null && objInfoSet.FollowUpId > 0)
            {
                objElm.InnerText = Conversion.ConvertObjToStr(objInfoSet.FollowUpId);
            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FollowUpCriteria/SendFollowupLetters");
            if (objElm != null)
            {
                objElm.InnerText = Conversion.ConvertObjToStr(objInfoSet.SendFollowupLetters);
            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FollowUpCriteria/DefaultUser");
            if (objElm != null)
            {
                objElm.Attributes["selectedname"].Value = objInfoSet.DefaultUserName;
                objElm.Attributes["selectedid"].Value = Conversion.ConvertObjToStr(objInfoSet.DefaultUserId);
            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FollowUpCriteria/SendDefaultFollowup");
            if (objElm != null)
            {
                objElm.InnerText = Conversion.ConvertObjToStr(objInfoSet.SendDefaultFollowup);
            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FollowUpCriteria/DefaultXdays");
            if (objElm != null)
            {
                objElm.InnerText = Conversion.ConvertObjToStr(objInfoSet.DefaultXdays);
            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FollowUpCriteria/AutoMailMergeSelFollowupTemplate");
            for (int iCtr = 0; iCtr <= objInfoSet.IFollowUpCount - 1; iCtr++)
            {
                if (objElm != null)
                {
                    objNewElm = p_objXmlDoc.CreateElement("level");
                    objNewElm.SetAttribute("selectedid", Conversion.ConvertObjToStr(objInfoSet.FollowUpList[iCtr].Id));
                    objNewElm.SetAttribute("selectedname", objInfoSet.FollowUpList[iCtr].Name);
                    objNewElm.SetAttribute("followupdays", Conversion.ConvertObjToStr(objInfoSet.FollowUpList[iCtr].FollowUpXDays));
                    objElm.AppendChild(objNewElm);
                }
            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FollowUpCriteria/DefaultTemplateForFollowup");
            if (objElm != null)
            {
                objElm.Attributes["selectedname"].Value = objInfoSet.DefaultTemplateNameForFollowup;
                objElm.Attributes["selectedid"].Value = Conversion.ConvertObjToStr(objInfoSet.DefaultTemplateIdForFollowup);
            }
        }

        private void LoadFilters(ref XmlDocument p_objXmlDoc, int iDefId)
        {
            XmlElement objAvlFltrs;
            XmlElement objSelFltrs;
            XmlElement objNewElm;
            objAvlFltrs = (XmlElement)p_objXmlDoc.SelectSingleNode("//Filters/AvlFilters");

            for (int iCtr = 0; iCtr <= objInfoDef.NumFilters - 1; iCtr++)
            {
                objNewElm = p_objXmlDoc.CreateElement("level");
                objNewElm.SetAttribute("templateid", objInfoDef.FilterDef[iCtr].TemplateId.ToString());
                objNewElm.SetAttribute("id", objInfoDef.FilterDef[iCtr].ID.ToString());
                objNewElm.SetAttribute("name", objInfoDef.FilterDef[iCtr].Name);
                objNewElm.SetAttribute("SQLFill", objInfoDef.FilterDef[iCtr].SQLFill);
                objNewElm.SetAttribute("FilterType", objInfoDef.FilterDef[iCtr].FilterType.ToString());
                objNewElm.SetAttribute("DefValue", objInfoDef.FilterDef[iCtr].DefValue != null? objInfoDef.FilterDef[iCtr].DefValue.ToString(): string.Empty);
                objNewElm.SetAttribute("Database", !string.IsNullOrEmpty(objInfoDef.FilterDef[iCtr].Database)? objInfoDef.FilterDef[iCtr].Database.ToString(): string.Empty);
                objAvlFltrs.AppendChild(objNewElm);
            }

            if (iDefId > 0)
            {
                objSelFltrs = (XmlElement)p_objXmlDoc.SelectSingleNode("//Filters/SelectedFilters");
                for (int iCtr = 0; iCtr <= objInfoSet.NumFilters - 1; iCtr++)
                {
                    XmlElement objFltrElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//Filters/AvlFilters/level[@id='" + objInfoSet.FilterSet[iCtr].Number + "']");
                    if (objFltrElm != null)
                    {
                        objNewElm = p_objXmlDoc.CreateElement("level");
                        objNewElm.SetAttribute("id", objFltrElm.GetAttribute("id"));
                        objNewElm.SetAttribute("templateid", objInfoSet.Index.ToString());
                        objNewElm.SetAttribute("name", objFltrElm.GetAttribute("name"));
                        objNewElm.SetAttribute("number", objInfoSet.FilterSet[iCtr].Number.ToString());
                        objNewElm.SetAttribute("data", objInfoSet.FilterSet[iCtr].Data.ToString());
                        objNewElm.SetAttribute("SQLFill", objFltrElm.GetAttribute("SQLFill"));
                        objNewElm.SetAttribute("FilterType", objFltrElm.GetAttribute("FilterType"));
                        objNewElm.SetAttribute("DefValue", objFltrElm.GetAttribute("DefValue"));
                        objNewElm.SetAttribute("Database", objFltrElm.HasAttribute("Database")? objFltrElm.GetAttribute("Database"): string.Empty);
                        objSelFltrs.AppendChild(objNewElm);
                    }
                }
            }
        }

        private void LoadAutoMailMergeDetails(ref XmlDocument p_objXmlDoc)
        {
            XmlElement objElm;
            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AutoMailMergeName");
            if (objElm != null)
                objElm.InnerText = objInfoSet.Name;

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SendCalendarInvite");
            if (objElm != null)
                objElm.InnerText = objInfoSet.SendCalendarInvite.ToString();

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AutoMailMergeDate");
            if (objElm != null)
                objElm.InnerText = objInfoSet.ProcessDate != null ? Infrastructure.UtilitiesAdaptor.UTILITY.FormatDate(objInfoSet.ProcessDate, false) : string.Empty;

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//PrinterName");
            if (objElm != null)
                objElm.InnerText = objInfoSet.PrinterName;

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//PaperBin");
            if (objElm != null)
                objElm.InnerText = objInfoSet.PaperBin;

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//PersonInvolvedValues");
            if (objElm != null)
                objElm.InnerText = objInfoSet.PersonInvolvedValue?.Trim(',');

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ExpertWitnessValues");
            if (objElm != null)
                objElm.InnerText = objInfoSet.ExpertWitnessValue?.Trim(',');

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//ClaimantValues");
            if (objElm != null)
                objElm.InnerText = objInfoSet.ClaimantValue?.Trim(',');

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DefendantValues");
            if (objElm != null)
                objElm.InnerText = objInfoSet.DefendantValue?.Trim(',');

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AdjusterValue");
            if (objElm != null)
                objElm.InnerText = objInfoSet.AdjusterValue;

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//CaseManagerValue");
            if (objElm != null)
                objElm.InnerText = objInfoSet.CasemanagerValue;

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//createpdf");
            if (objElm != null)
            {
                objElm.InnerText = Conversion.ConvertObjToStr(objInfoSet.CreatePDF);
            }
        }

        private void LoadTemplateData(ref XmlDocument p_objXmlDoc, int iDefId)
        {
            XmlElement objElm;
            int iCatId=0;
            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AutoMailMergeTemplate/level[@value='" + objInfoSet.Index + "']");

            if (objElm != null)
            {
                XmlElement objElementTemp = (XmlElement)p_objXmlDoc.SelectSingleNode("//AutoMailMergeTemplate");
                objElementTemp.SetAttribute("selectedid", objElm.GetAttribute("value"));
                objElm.SetAttribute("selected", "1");
            }

            objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AutoMailMergeSelFormTemplate");
            if (objElm != null)
            {
                objElm.SetAttribute("selectedid", Conversion.ConvertObjToStr(objInfoSet.TemplateID));
                objElm.SetAttribute("selectedname", Conversion.ConvertObjToStr(objInfoSet.TemplateName));
            }

            XmlElement objTemplateElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//TemplateTypeID");
            if (objTemplateElm != null)
                iCatId = Conversion.ConvertStrToInteger(objTemplateElm.InnerText);
            if (iCatId > 0 || iDefId > 0)
            {
                GetAvailableTemplateList(p_objXmlDoc, iCatId);
            }

            if (iDefId > 0)
            {
                XmlElement objSelTempFltrs = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelectedTemplateList");
                for (int iCtr = 0; iCtr <= objInfoSet.TempNumFilters - 1; iCtr++)
                {
                    XmlElement objTempFltrElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AvailableTemplateList/Template[@TemplateId='" + objInfoSet.TemplateID + "']");
                    if (objTempFltrElm != null)
                    {
                        XmlElement objNewTempElm = p_objXmlDoc.CreateElement("Template");
                        objNewTempElm.SetAttribute("Category", objTempFltrElm.GetAttribute("Category"));
                        objNewTempElm.SetAttribute("TemplateDesc", SecurityElement.Escape(objInfoSet.TemplateName));
                        objNewTempElm.SetAttribute("TemplateId", objInfoSet.TemplateID.ToString());
                        objNewTempElm.SetAttribute("TableQualify", objTempFltrElm.GetAttribute("TableQualify"));
                        objNewTempElm.SetAttribute("SendMailFlag", objTempFltrElm.GetAttribute("SendMailFlag"));
                        objNewTempElm.SetAttribute("MailRecipient", objTempFltrElm.GetAttribute("MailRecipient"));
                        objNewTempElm.SetAttribute("DisplayCategory", objTempFltrElm.GetAttribute("DisplayCategory"));
                        objNewTempElm.SetAttribute("SelectedFilterID", objInfoSet.TemplateFilterSet[iCtr].Number.ToString());
                        objNewTempElm.SetAttribute("data", objInfoSet.TemplateFilterSet[iCtr].Data.ToString());
                        objSelTempFltrs.AppendChild(objNewTempElm);
                    }
                }
            }
        }

        /// <summary>
        /// Load the Info Definition data
        /// </summary>
        /// <param name="p_objXml">Input xml document with data</param>
        /// <param name="p_ID">row id</param>
        /// <param name="hosting">The hosting environment.</param>
        /// <returns>xml document with data</returns>
        public XmlDocument LoadInfoDef(XmlDocument p_objXml, int p_ID, IWebHostEnvironment hosting)
        {
            try
            {
                objInfoDef.NumFilters = 0;
                LoadInfoDefParams defParams = new LoadInfoDefParams();
                string sFileName = Path.Combine(hosting.ContentRootPath, Path.Combine("App_Data", "MailMerge","mailmergeinfo.def"));
                objInfoDef.FilterDef = new FilterDefinition[182];
                defParams.Template = (XmlElement)p_objXml.SelectSingleNode("//AutoMailMergeTemplate");
                defParams.AvlFltrs = (XmlElement)p_objXml.SelectSingleNode("//Filters/AvlFilters");
                defParams.MailTemp = p_objXml.CreateElement("MailMergeTemplate");
                p_objXml.DocumentElement.AppendChild(defParams.MailTemp);
                if (File.Exists(sFileName))
                {
                    StreamReader objSRdr;
                    using (objSRdr = new StreamReader(sFileName))
                    {
                        string sLine = "";
                        while ((sLine = objSRdr.ReadLine()) != null)
                        {
                            sLine = sLine.Trim();
                            if (!HandleLine(sLine, ref p_objXml, ref p_ID, ref defParams))
                                break;

                        }
                    }
                    if (p_ID > objInfoDef.ID)
                        objInfoDef.Name = "";
                }
                return p_objXml;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.LoadInfoDef.Err", m_iClientId), p_objEx);
            }
        }

        private bool HandleLine(string sLine, ref XmlDocument p_objXml, ref int p_ID, ref LoadInfoDefParams defParams)
        {
            if (sLine != "")
            {
                if (sLine.Substring(0, 1) == "[")
                {
                    if (!HandleCase1(ref sLine, ref p_objXml, ref p_ID, ref defParams))
                        return false;
                }
                else
                {
                    HandleCase2(ref sLine, ref p_ID, ref defParams);
                }
            }
            return true;
        }

        private void HandleCase2(ref string sLine, ref int p_ID, ref LoadInfoDefParams defParams)
        {
            defParams.Pointer = sLine.IndexOf("=");
            if (sLine.Substring(0, 2) == "//" || defParams.Pointer == 0)
                defParams.Pointer = 1;
            defParams.KeyWord = sLine.Substring(0, defParams.Pointer);
            defParams.Value = sLine.Substring(defParams.Pointer + 1, sLine.Length - defParams.Pointer - 1).Trim();
            switch (defParams.KeyWord.ToUpper())
            {
                case "DATABASE":
                    objInfoDef.FilterDef[defParams.FilterNumber].Database = defParams.Value;
                    break;
                case "NAME":
                    objInfoDef.FilterDef[defParams.FilterNumber].Name = defParams.Value;
                    break;
                case "ID":
                    HandleIDCase(ref p_ID, ref defParams);
                    break;
                case "ATTACH_TABLE":
                    objInfoDef.AttachTable = defParams.KeyWord;
                    break;
                case "ATTACH_COLUMN":
                    objInfoDef.AttachCol = defParams.KeyWord;
                    break;
                case "ATTACH_DESC":
                    objInfoDef.AttachDesc = defParams.KeyWord;
                    break;
                case "SQLFILL":
                    objInfoDef.FilterDef[defParams.FilterNumber].SQLFill = defParams.Value;
                    objInfoDef.TmpSQL = defParams.Value;
                    break;
                case "SQLFROM":
                    objInfoDef.FilterDef[defParams.FilterNumber].SQLFrom = defParams.Value;
                    objInfoDef.TmpSQL = defParams.Value;
                    break;
                case "SQLWHERE":
                case "TMPSQL":
                //TMPSQL SQLFILL and SQL have the same code
                case "SQL":
                    HandleSQLCase(ref defParams);
                    break;
                case "TYPE":
                    HandleTYPECase(ref defParams);
                    break;
                case "MIN":
                // MIN and DEFAULT have the same logic
                objInfoDef.FilterDef[defParams.FilterNumber].FilterMin = defParams.Value switch
                {
                    "CURRENT_YEAR" => Conversion.GetOverRideDate(m_iClientId, configKeys, connectionStrings).Year,
                    _ => Conversion.ConvertStrToLong(defParams.Value),
                };
                break;
                case "DEFAULT":
                    objInfoDef.FilterDef[defParams.FilterNumber].DefValue = defParams.Value;
                    break;
                case "MAX":
                    objInfoDef.FilterDef[defParams.FilterNumber].FilterMax = Conversion.ConvertStrToLong(defParams.Value);
                    break;
                case "TABLE":
                    objInfoDef.FilterDef[defParams.FilterNumber].Table = defParams.Value;
                    break;
            }
        }

        private void HandleTYPECase(ref LoadInfoDefParams defParams)
        {
            objInfoDef.FilterDef[defParams.FilterNumber].FilterType = defParams.Value.ToUpper() switch
            {
                "CHECKBOX" => 1,
                "LIST" => 2,
                "TOPX" => 3,
                "COMBO" => 4,
                "DURATION" => 5,
                "NO_OPTION" => 6,
                _ => 0,
            };
        }

        private void HandleSQLCase(ref LoadInfoDefParams defParams)
        {
            if (defParams.Value.Substring(0, 1) == "[")
            {
                defParams.Pointer = defParams.Value.IndexOf("]");
                defParams.TempValue = defParams.Value.Substring(2, defParams.Pointer - 2);
                defParams.Value = defParams.Value.Substring(0, defParams.Pointer + 1);
                defParams.DbType = defParams.TempValue.ToUpper() switch
                {
                    "SQLSERVER" => (int)eDatabaseType.DBMS_IS_SQLSRVR,
                    "SYBASE" => (int)eDatabaseType.DBMS_IS_SYBASE,
                    "INFORMIX" => (int)eDatabaseType.DBMS_IS_INFORMIX,
                    "ORACLE" => (int)eDatabaseType.DBMS_IS_ORACLE,
                    "DB2" => (int)eDatabaseType.DBMS_IS_DB2,
                    _ => (int)eDatabaseType.DBMS_IS_ACCESS,
                };
                if (defParams.DbType == m_iDbType)
                {
                    objInfoDef.TmpSQL = defParams.Value;
                    if (defParams.FilterNumber >= 0)
                        objInfoDef.FilterDef[defParams.FilterNumber].SQLWhere = defParams.Value;
                }
            }
            else
            {
                objInfoDef.TmpSQL = defParams.Value;
                if (defParams.FilterNumber >= 0)
                    objInfoDef.FilterDef[defParams.FilterNumber].SQLWhere = defParams.Value;
            }
        }

        private void HandleIDCase(ref int p_ID, ref LoadInfoDefParams defParams)
        {
            if (defParams.NumFilters == -1)
            {
                objInfoDef.ID = Conversion.ConvertStrToInteger(defParams.Value);
                if (p_ID == Conversion.ConvertStrToInteger(defParams.Value))
                    defParams.IsEnd = true;
                //adding child here solves two problem,
                //1. we will add correct def_index of the template
                //2.in cae of edit mode in auto diary setup, we will add only the template that was
                //selected for edit
                if (p_ID > 0)
                {
                    if (defParams.IsEnd)
                    {
                        defParams.NewTmplate.SetAttribute("value", defParams.Value);
                        defParams.Template.AppendChild(defParams.NewTmplate);
                    }
                }
                else
                {

                    defParams.NewTmplate.SetAttribute("value", defParams.Value);
                    defParams.Template.AppendChild(defParams.NewTmplate);
                }
            }
            else
            {
                objInfoDef.FilterDef[defParams.FilterNumber].ID = Conversion.ConvertStrToInteger(defParams.Value);
                objInfoDef.FilterDef[defParams.FilterNumber].TemplateId = objInfoDef.ID;
            }
        }

        private bool HandleCase1(ref string sLine, ref XmlDocument p_objXml, ref int p_ID, ref LoadInfoDefParams defParams)
        {
            defParams.KeyWord = sLine.Substring(1, sLine.Length - 2);
            if (defParams.KeyWord.ToUpper() == "FILTER")
            {
                defParams.FilterNumber += 1;
                defParams.NumFilters += 1;
                objInfoDef.NumFilters++;
            }
            else
            {
                if (defParams.IsEnd)
                    return false;
                if (p_ID > 0)
                {
                    defParams.FilterNumber = -1;
                    objInfoDef.NumFilters = 0;
                }
                defParams.NumFilters = -1;
                defParams.InfoNumber += 1;
                objInfoDef.Name = defParams.KeyWord;
                if (defParams.NumFilters == -1)
                {
                    defParams.NewTmplate = p_objXml.CreateElement("level");
                    defParams.NewTmplate.SetAttribute("name", defParams.KeyWord);
                }
            }
            return true;
        }

        /// Name			: LoadInfoSet
        /// Author			: Pankaj Chowdhury
        /// Date Created	: 16 May 2005		
        /// ************************************************************
        /// Amendment History
        /// ************************************************************
        /// Date Amended   *   Amendment   *    Author
        ///                *               *
        ///                *               *
        /// ************************************************************
        /// <summary>
        /// Gets the InfoSet data
        /// </summary>
        /// <param name="p_objXml">Input xml document with data.</param>
        /// <param name="hosting">The hosting environment.</param>
        /// <param name="p_ID">Auto Row Id</param>
        private void LoadInfoSet(XmlDocument p_objXml, int p_ID, IWebHostEnvironment hosting)
        {
            int iFilter = 0;
            int iTempFilter = 0;
            int iFollowUp = 0;
            try
            {
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT * FROM MERGE_AUTOSET WHERE AUTO_ROW_ID = " + p_ID))
                {
                    if (objRdr != null && objRdr.Read())
                    {
                        LoadInfoDef(p_objXml, objRdr.GetInt32("DEF_INDEX"), hosting);
                        objInfoSet.Name = objRdr.GetString("AUTO_NAME");
                        p_objXml.SelectSingleNode("//AutoMailMergeName").InnerText = objRdr.GetString("AUTO_NAME");
                        objInfoSet.Index = objRdr.GetInt32("DEF_INDEX");
                        objInfoSet.DefName = objRdr.GetString("DEF_NAME");
                        objInfoSet.ProcessDate = objRdr.GetString("PROCESS_DATE");
                        objInfoSet.TemplateID = objRdr.GetInt32("LETTER_ID");
                        objInfoSet.TemplateName = objRdr.GetString("LETTER_NAME");
                        objInfoSet.PrinterName = objRdr.GetString("PRINTER_NAME");
                        objInfoSet.PaperBin = objRdr.GetString("LETTER_PAPER_BIN");
                        objInfoSet.CreatePDF = objRdr.GetInt16("CREATE_PDF");
                        objInfoSet.SendCalendarInvite = Conversion.ConvertObjToInt(objRdr.GetValue("CALENDAR_INVITE"), m_iClientId);
                    }
                }

                //Get Filters
                objInfoSet.FilterSet = new FilterSetting[100];
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT * FROM MERGE_AUTO_FILTER WHERE AUTO_ID = " + p_ID))
                {
                    while (objRdr != null && objRdr.Read())
                    {
                        objInfoSet.FilterSet[iFilter].Number = objRdr.GetInt32("FILTER_INDEX");
                        objInfoSet.FilterSet[iFilter].Data = objRdr.GetString("FILTER_DATA");
                        iFilter += 1;
                    }
                }
                objInfoSet.NumFilters = iFilter;

                //Get Filters
                objInfoSet.TemplateFilterSet = new TemplateFilterSetting[100];
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT * FROM MERGE_TBR_FILTER WHERE AUTO_ID = " + p_ID))
                {
                    while (objRdr != null && objRdr.Read())
                    {
                        objInfoSet.TemplateFilterSet[iTempFilter].Number = objRdr.GetInt32("CATEGORY_ID");
                        objInfoSet.TemplateFilterSet[iTempFilter].Data = objRdr.GetString("TBR_FILTER_DATA");
                        iTempFilter += 1;
                    }
                }
                objInfoSet.TempNumFilters = iTempFilter;

                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT * FROM MERGE_ENTITY_ROLE WHERE AUTO_ID = " + p_ID))
                {
                    if (objRdr != null && objRdr.Read())
                    {
                        objInfoSet.PersonInvolvedValue = objRdr.GetString("PERSON_INV_ROLE");
                        objInfoSet.AdjusterValue = objRdr.GetString("ADJUSTER_ROLE");
                        objInfoSet.CasemanagerValue = objRdr.GetString("CASEMANAGER_ROLE");
                        objInfoSet.DefendantValue = objRdr.GetString("DEFENDANT_TYPE");
                        objInfoSet.ClaimantValue = objRdr.GetString("CLAIMANT_TYPE");
                        objInfoSet.ExpertWitnessValue = objRdr.GetString("EXPERTWITNESS_TYPE");
                    }
                }

                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT * FROM MERGE_AUTO_FOLLOW_UP WHERE AUTO_ID = " + p_ID))
                {
                    if (objRdr != null && objRdr.Read())
                    {
                        objInfoSet.FollowUpId = objRdr.GetInt32("FOLLOW_UP_ID");
                        objInfoSet.SendFollowupLetters = objRdr.GetInt32("SEND_FOLLOW_UP_LETTERS");
                        objInfoSet.SendDefaultFollowup = objRdr.GetInt32("SEND_DEFAULT_FOLLOW_UP");
                        objInfoSet.DefaultTemplateIdForFollowup = objRdr.GetInt32("DEFAULT_TEMPLATE_ID");
                        objInfoSet.DefaultXdays = objRdr.GetInt32("DEFAULT_INTERVAL");
                        objInfoSet.DefaultUserId = objRdr.GetInt32("DEFAULT_USER_ID");
                        objInfoSet.DefaultUserName = objRdr.GetString("DEFAULT_USER_NAME");
                        objInfoSet.DefaultTemplateNameForFollowup = objRdr.GetString("DEFAULT_TEMPLATE_NAME");
                    }
                }

                objInfoSet.FollowUpList = new FollowUpCriteria[100];
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT MAF.FOLLOW_UP_TEMPLATE_ID, MAF.FOLLOW_UP_DAYS, MF.FORM_NAME FROM MERGE_AUTO_FOLLOW_UP_CRITERIA MAF INNER JOIN MERGE_FORM MF ON FOLLOW_UP_TEMPLATE_ID = FORM_ID WHERE FOLLOW_UP_ID = " + objInfoSet.FollowUpId))
                {
                    while (objRdr != null && objRdr.Read())
                    {
                        objInfoSet.FollowUpList[iFollowUp].Id = objRdr.GetInt32("FOLLOW_UP_TEMPLATE_ID");
                        objInfoSet.FollowUpList[iFollowUp].Name = objRdr.GetString("FORM_NAME");
                        objInfoSet.FollowUpList[iFollowUp].FollowUpXDays = objRdr.GetInt32("FOLLOW_UP_DAYS");
                        iFollowUp += 1;
                    }
                }
                    
                objInfoSet.IFollowUpCount = iFollowUp;

            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.LoadInfoSet.Err", m_iClientId), p_objEx);
            }
        }

        public XmlDocument GetAvailableTemplateList(XmlDocument p_objXml, int iTemplateType = 0)
        {
            XmlElement objAvalMailTemplate = (XmlElement)p_objXml.SelectSingleNode("//AvailableTemplateList");
            try
            {


                string sSQL = "SELECT FORM_ID,FORM_NAME,FORM_DESC,CAT_ID,SEND_MAIL_FLAG,DESIGNATED_RECIPIENT,TABLE_QUALIFY FROM MERGE_FORM "
        + " WHERE";
                if ((iTemplateType == 60) || (iTemplateType == 61))//employee merge
                {
                    sSQL += " CAT_ID= 3";
                }
                else
                {
                    sSQL += " CAT_ID= 1";


                }
                sSQL += " ORDER BY FORM_NAME";
                DbReader objReader;
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    while (objReader.Read())
                    {
                        XmlElement objElemTemp = p_objXml.CreateElement("Template");
                        objElemTemp.SetAttribute("Category", Conversion.ConvertObjToStr(objReader.GetValue("CAT_ID")));
                        objElemTemp.SetAttribute("TemplateDesc", Conversion.ConvertObjToStr(objReader.GetValue("FORM_NAME")));
                        objElemTemp.SetAttribute("TemplateId", Conversion.ConvertObjToStr(objReader.GetValue("FORM_ID")));
                        objElemTemp.SetAttribute("TableQualify", Conversion.ConvertObjToStr(objReader.GetValue("TABLE_QUALIFY")));

                        objElemTemp.SetAttribute("SendMailFlag", Conversion.ConvertObjToStr(objReader.GetValue("SEND_MAIL_FLAG")));
                        objElemTemp.SetAttribute("MailRecipient", Conversion.ConvertObjToStr(objReader.GetValue("DESIGNATED_RECIPIENT")));

                        string FormID = string.Empty;
                        FormID = Conversion.ConvertObjToStr(objReader.GetValue("FORM_ID"));
                        string sMergeSQL = "SELECT FIELD_ID,FIELD_TABLE, DISPLAY_CAT from MERGE_DICTIONARY where FIELD_ID IN (select FIELD_ID from MERGE_FORM_DEF where FORM_ID =  " + FormID + ')';

                        string CommaSeparateField = string.Empty;
                        DbReader objmergeReader;
                        using (objmergeReader = DbFactory.GetDbReader(m_sConnStr, sMergeSQL))
                        {
                            while (objmergeReader.Read())
                            {
                                string DisplayCategory = Conversion.ConvertObjToStr(objmergeReader.GetValue("DISPLAY_CAT"));
                                if (CommaSeparateField == "")
                                {
                                    CommaSeparateField = DisplayCategory;
                                }
                                else
                                {
                                    CommaSeparateField = string.Join(",", CommaSeparateField, DisplayCategory);

                                }
                            }

                            objElemTemp.SetAttribute("DisplayCategory", CommaSeparateField);
                        }

                        objAvalMailTemplate.AppendChild(objElemTemp);
                    }
                }
                objReader.Close();
                return p_objXml;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.GetAvailableTemplateList.Error", m_iClientId), p_objException);
            }
        }

        /// Name			: GetFilterData
        /// Author			: Nitika Gupta
        /// Date Created	: 08/10/2012	
        /// <summary>
        /// Gets the xml structure with data for the first step of the wizard
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml document structure</param>
        /// <returns>Xml document with data and its structure for UI</returns>
        public XmlDocument GetFilterData(XmlDocument p_objXmlDoc)
        {
            string sId = "";
            string sSQL = "";
            string sData = "";
            var SelectedNodeSql = string.Empty;
            string templateId = string.Empty;
            int iReviewType = 0;
            try
            {
                XmlElement objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//id");
                if (objElm != null)
                    sId = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//templateid");
                if (objElm != null)
                    templateId = objElm.InnerText;

                //LINQ to find selected node from loaded XMl
                if (xFilters != null && xFilters.TryGetValue(templateId, out Dictionary<string, string> value) && value.TryGetValue(sId, out _))
                {
                    SelectedNodeSql = value[sId];
                }
                XmlElement objAvlLst = (XmlElement)p_objXmlDoc.SelectSingleNode("//AvlBodyParts");

                XmlElement objSelLst = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelBodyParts");

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SQLFill");
                if (objElm != null)
                {
                    sSQL = SelectedNodeSql;
                }
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//data");
                if (objElm != null)
                    sData = objElm.InnerText;
                if (!string.IsNullOrEmpty(sSQL))
                {
                    AddAvailableOrSelectedList(ref p_objXmlDoc, ref objSelLst,ref objAvlLst, sData, sSQL);
                }
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//reviewtype");
                if (objElm != null)
                    iReviewType = Conversion.ConvertStrToInteger(objElm.InnerText);

                GetAvailableTemplateList(p_objXmlDoc, iReviewType);
                return p_objXmlDoc;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.Get.Error", m_iClientId), p_objEx);
            }
        }

        private void AddAvailableOrSelectedList(ref XmlDocument p_objXmlDoc, ref XmlElement objSelLst, ref XmlElement objAvlLst, string sData, string sSQL)
        {
            using DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
            XmlElement objNewElm;
            while (objRdr.Read())
            {
                string sName = "";
                for (int iCtr = 0; iCtr < objRdr.FieldCount - 1; iCtr++)
                {
                    sName = string.Join(sName, objRdr.GetString(iCtr));
                }

                if (sData.IndexOf("," + objRdr[objRdr.FieldCount - 1].ToString() + ",") != -1)
                {
                    objNewElm = p_objXmlDoc.CreateElement("option");
                    objNewElm.SetAttribute("value", objRdr[objRdr.FieldCount - 1].ToString());

                    objNewElm.InnerText = sName;
                    objSelLst.AppendChild(objNewElm);
                }
                else
                {
                    objNewElm = p_objXmlDoc.CreateElement("option");
                    objNewElm.SetAttribute("value", objRdr[objRdr.FieldCount - 1].ToString());

                    objNewElm.InnerText = sName;
                    objAvlLst.AppendChild(objNewElm);
                }
            }
        }

        public XmlDocument GetPeopleInvolved(XmlDocument p_objXml)
        {
            int iMax_Codes_Per_Page = GetMaxRecordsonPage();
            XmlElement objPerInvList = (XmlElement)p_objXml.SelectSingleNode("//GetPersonInvolvedList");
            XmlElement objPagecount = (XmlElement)p_objXml.SelectSingleNode("//PageCount");
            try
            {
                string sSQL = "SELECT GT.TABLE_NAME, G.TABLE_ID FROM GLOSSARY_TEXT GT, GLOSSARY G WHERE GT.TABLE_ID=G.TABLE_ID AND G.GLOSSARY_TYPE_CODE=7  ORDER BY GT.TABLE_NAME";
                DbReader objReader;
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    while (objReader.Read())
                    {
                        XmlElement objElemTemp = p_objXml.CreateElement("PersonList");
                        objElemTemp.SetAttribute("ID", Conversion.ConvertObjToStr(objReader.GetValue("TABLE_ID")));
                        objElemTemp.SetAttribute("Name", Conversion.ConvertObjToStr(objReader.GetValue("TABLE_NAME")));
                        objPerInvList.AppendChild(objElemTemp);
                    }
                }

                using (DbReader objCount = DbFactory.GetDbReader(m_sConnStr, "SELECT COUNT(GT.TABLE_NAME) COUNTI FROM GLOSSARY_TEXT GT, GLOSSARY G WHERE GT.TABLE_ID=G.TABLE_ID AND G.GLOSSARY_TYPE_CODE=7"))
                {
                    while (objCount.Read())
                    {
                        int iCount = Conversion.ConvertObjToInt(objCount.GetValue("COUNTI"), m_iClientId);
                        int iPageCount = iCount / iMax_Codes_Per_Page;
                        if ((iCount % iMax_Codes_Per_Page) != 0)
                        {
                            iPageCount += 1;
                        }
                        string sPagecount = iPageCount.ToString();
                        objPagecount.SetAttribute("PageCount", sPagecount);
                    }
                }

                objReader.Close();
                return p_objXml;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.GetAvailableTemplateList.Error", m_iClientId), p_objException);
            }
        }

        private int GetMaxRecordsonPage()
        {
            int iReturn = 0;
            try
            {
                StringBuilder sbSQL = new StringBuilder();
                sbSQL.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE");
                sbSQL.Append(" WHERE PARM_NAME = 'CODES_USER_LIMIT' ");

                using DbReader objReader = DbFactory.GetDbReader(m_sConnStr, sbSQL.ToString());
                if (objReader.Read())
                {
                    iReturn = Conversion.CastToType<int>(Convert.ToString(objReader.GetValue("STR_PARM_VALUE")), out _);
                }
                else
                {
                    iReturn = 100;
                }
            }

            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.GetAvailableTemplateList.Error", m_iClientId), p_objException);
            }
            return iReturn;
        }

        public XmlDocument GetAdditionalFilterData(XmlDocument p_objXml)
        {
            string sFilterID = string.Empty;
            string sData = string.Empty;
            string sSQL = string.Empty;
            XmlElement objElm;
            try
            {
                XmlElement objAvlLst = (XmlElement)p_objXml.SelectSingleNode("//AvlBodyParts");

                XmlElement objSelLst = (XmlElement)p_objXml.SelectSingleNode("//SelBodyParts");

                objElm = (XmlElement)p_objXml.SelectSingleNode("//filterID");
                if (objElm != null)
                    sFilterID = objElm.InnerText;
                objElm = (XmlElement)p_objXml.SelectSingleNode("//data");
                if (objElm != null)
                    sData = objElm.InnerText;

                switch (sFilterID)
                {
                    case "1":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'LIT_TYPE'))";

                        break;
                    case "2":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'LITIGATION_STATUS'))";

                        break;
                    case "3":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'SUBRO_TYPE'))";

                        break;
                    case "4":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'SUBRO_STATUS'))";

                        break;
                    case "5":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'SUBRO_STATUS_DESC'))";

                        break;
                    case "6":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'LIABILITY_TYPE'))";

                        break;
                    case "7":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'TR_PLAN_STATUS'))";

                        break;
                    case "8":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'PROPERTY_TYPE'))";

                        break;
                    case "9":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'CLAIMANT_TYPE'))";

                        break;
                    case "10":
                        sSQL = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (select CODE_ID FROM CODES WHERE TABLE_ID = (select TABLE_ID from GLOSSARY where SYSTEM_TABLE_NAME = 'DEFENDANT_TYPE'))";

                        break;
                }

                DbReader objReader;
                using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    while (objReader.Read())
                    {
                        XmlElement objElemTemp = p_objXml.CreateElement("Option");
                        objElemTemp.SetAttribute("CategoryID", Conversion.ConvertObjToStr(objReader.GetValue("CODE_ID")));
                        objElemTemp.SetAttribute("Description", Conversion.ConvertObjToStr(objReader.GetValue("CODE_DESC")));
                        objElemTemp.SetAttribute("ShortCode", Conversion.ConvertObjToStr(objReader.GetValue("SHORT_CODE")));
                        objAvlLst.AppendChild(objElemTemp);
                    }
                }

                if (!string.IsNullOrEmpty(sData))
                {
                    PerformAddAdditionalFilterTask(ref p_objXml, ref objSelLst, sData);

                }

                objReader.Close();
                return p_objXml;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("GetAdditionalFilterData.Get.Error", m_iClientId), p_objEx);
            }
        }

        private void PerformAddAdditionalFilterTask(ref XmlDocument p_objXml, ref XmlElement objSelLst, string sData)
        {
            XmlElement objElemSelTemp;
            string[] sDisplayCategoryArray = sData.Split(',');

            string CommaSeparateField = string.Empty;
            foreach (string sDisplayCategory in sDisplayCategoryArray)
            {
                if (sDisplayCategory != "")
                {
                    if (CommaSeparateField == "")
                    {
                        CommaSeparateField = sDisplayCategory;
                    }
                    else
                    {
                        CommaSeparateField = string.Join(",", CommaSeparateField, sDisplayCategory);
                    }
                }
            }

            string sSQLCode = "select CODE_ID, SHORT_CODE, CODE_DESC from CODES_TEXT where CODE_ID IN (" + CommaSeparateField + ")";
            using DbReader objmgReader = DbFactory.GetDbReader(m_sConnStr, sSQLCode);
            while (objmgReader.Read())
            {
                objElemSelTemp = p_objXml.CreateElement("Option");
                objElemSelTemp.SetAttribute("CategoryID", Conversion.ConvertObjToStr(objmgReader.GetValue("CODE_ID")));
                objElemSelTemp.SetAttribute("Description", Conversion.ConvertObjToStr(objmgReader.GetValue("CODE_DESC")));
                objElemSelTemp.SetAttribute("ShortCode", Conversion.ConvertObjToStr(objmgReader.GetValue("SHORT_CODE")));
                objSelLst.AppendChild(objElemSelTemp);
            }
        }

        public XmlDocument GetEntityRoleList(XmlDocument p_objXml)
        {
            string sClaimantType = string.Empty;
            string sExpertType = string.Empty;
            string sDefendantType = string.Empty;
            XmlElement objClaimantList = null;
            XmlElement objExpertList = null;
            XmlElement objDefendantList = null;
            LocalCache ObjCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);

            try
            {
                XmlElement objXMLClaimant = (XmlElement)p_objXml.SelectSingleNode("//ClaimantList");

                if (objXMLClaimant == null)
                {
                    objClaimantList = p_objXml.CreateElement("ClaimantList");
                    p_objXml.DocumentElement.AppendChild(objClaimantList);
                }

                XmlElement objXMLExpert = (XmlElement)p_objXml.SelectSingleNode("//ExpertWitnessList");

                if (objXMLExpert == null)
                {
                    objExpertList = p_objXml.CreateElement("ExpertWitnessList");
                    p_objXml.DocumentElement.AppendChild(objExpertList);
                }

                XmlElement objXMLDefendant = (XmlElement)p_objXml.SelectSingleNode("//DefendantList");

                if (objXMLDefendant == null)
                {
                    objDefendantList = p_objXml.CreateElement("DefendantList");
                    p_objXml.DocumentElement.AppendChild(objDefendantList);
                }

                XmlElement objElm = (XmlElement)p_objXml.SelectSingleNode("//ClaimantValues");
                if (objElm != null)
                    sClaimantType = objElm.InnerText;

                objElm = (XmlElement)p_objXml.SelectSingleNode("//ExpertWitnessValues");
                if (objElm != null)
                    sExpertType = objElm.InnerText;

                objElm = (XmlElement)p_objXml.SelectSingleNode("//DefendantValues");
                if (objElm != null)
                    sDefendantType = objElm.InnerText;

                string[] ClaimantList = sClaimantType.Split(',').Where(x => !string.IsNullOrEmpty(x)).ToArray();

                LoadRoleList(ClaimantList, ObjCache, ref objClaimantList, ref p_objXml);

                string[] ExpertList = sExpertType.Split(',').Where(x => !string.IsNullOrEmpty(x)).ToArray();

                LoadRoleList(ExpertList, ObjCache, ref objExpertList, ref p_objXml);

                string[] DefendantList = sDefendantType.Split(',').Where(x => !string.IsNullOrEmpty(x)).ToArray();

                LoadRoleList(DefendantList, ObjCache, ref objDefendantList, ref p_objXml);

                return p_objXml;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("GetEntityRoleList.Get.Error", m_iClientId), p_objEx);
            }
        }

        private static void LoadRoleList(string[] roleList, LocalCache objCache, ref XmlElement objRoleList, ref XmlDocument p_objXml)
        {
            string sShortCode = string.Empty;
            string sCodeDesc = string.Empty;
            XmlElement objElemTemp;
            foreach (string sDisplayCategory in roleList)
            {
                if (!string.IsNullOrEmpty(sDisplayCategory))
                {
                    int iCodeID = Convert.ToInt32(sDisplayCategory);
                    objCache.GetCodeInfo(iCodeID, ref sShortCode, ref sCodeDesc);
                    objElemTemp = p_objXml.CreateElement("Option");
                    objElemTemp.SetAttribute("ID", sDisplayCategory);
                    objElemTemp.SetAttribute("Description", sCodeDesc);
                    objElemTemp.SetAttribute("ShortCode", sShortCode);
                    objRoleList.AppendChild(objElemTemp);
                }
            }
        }

        public XmlDocument GetPeopleInvolvedList(XmlDocument p_objXml)
        {
            XmlElement objPerInvList = (XmlElement)p_objXml.SelectSingleNode("//PersonInvolvedValues");
            XmlElement objSelPerInvList = (XmlElement)p_objXml.SelectSingleNode("//SelectedPersonInvoluedList");

            try
            {
                if (objPerInvList != null && !string.IsNullOrEmpty(objPerInvList.InnerText))
                {
                    string sPersonType = objPerInvList.InnerText;

                    string sSQL = "SELECT TABLE_NAME,TABLE_ID FROM GLOSSARY_TEXT WHERE TABLE_ID IN (" + sPersonType + ")";
                    DbReader objReader;
                    using (objReader = DbFactory.GetDbReader(m_sConnStr, sSQL))
                    {
                        while (objReader.Read())
                        {
                            XmlElement objElemTemp = p_objXml.CreateElement("PersonList");
                            objElemTemp.SetAttribute("ID", Conversion.ConvertObjToStr(objReader.GetValue("TABLE_ID")));
                            objElemTemp.SetAttribute("Name", Conversion.ConvertObjToStr(objReader.GetValue("TABLE_NAME")));
                            objSelPerInvList.AppendChild(objElemTemp);
                        }
                    }

                    objReader.Close();
                }

                return p_objXml;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.GetPeopleInvolvedList.Error", m_iClientId), p_objException);
            }
        }

        public bool Save(AutoMailMergeSetup autoMailMergeWizard)
        {
           
            MultiParamTemplate paramTemplate = new MultiParamTemplate();
            DbTransaction objTran = null;

            try
            {
                GetInputDataForSave(ref paramTemplate, autoMailMergeWizard);


                using DbConnection objConn = DbFactory.GetDbConnection(m_sConnStr);
                objConn.Open();
                using DbCommand objCommand = objConn.CreateCommand();
                objTran = objConn.BeginTransaction();
                objCommand.Transaction = objTran;

                objCommand.CommandText = "DELETE FROM MERGE_AUTOSET WHERE AUTO_ROW_ID = " + paramTemplate.RowId;
                objCommand.ExecuteNonQuery();

                objCommand.CommandText = "INSERT INTO MERGE_AUTOSET(AUTO_ROW_ID, PROCESS_DATE, AUTO_NAME, DEF_INDEX, DEF_NAME," +
                    "LETTER_ID, LETTER_NAME,PRINTER_NAME,LETTER_PAPER_BIN, CREATE_PDF,CALENDAR_INVITE) VALUES(" +
                    paramTemplate.RowId + ",'" + paramTemplate.ProcDate + "','" + paramTemplate.AutoName + "'," + paramTemplate.DefIndex + ",'" + paramTemplate.DefName + "'," + paramTemplate.TemplateID + ",'" + paramTemplate.TemplateName + "','" + paramTemplate.PrinterName + "'," +
                    paramTemplate.PaperBin + ", '" + paramTemplate.CreatePDF + "'," + paramTemplate.Calendarinvite + ")";

                objCommand.ExecuteNonQuery();

                objCommand.CommandText = "DELETE FROM MERGE_AUTO_FILTER WHERE AUTO_ID = " + paramTemplate.RowId;
                objCommand.ExecuteNonQuery();
                foreach (Level level in autoMailMergeWizard.Step2Details.SelectedFlters)
                {
                    objCommand.CommandText = "INSERT INTO MERGE_AUTO_FILTER(AUTO_ID,FILTER_INDEX,FILTER_DATA) VALUES(" +
                        paramTemplate.RowId + "," + level.Id + ",'" + level.Data + "')";
                    objCommand.ExecuteNonQuery();
                }

                objCommand.CommandText = "DELETE FROM MERGE_TBR_FILTER WHERE AUTO_ID = " + paramTemplate.RowId;
                objCommand.ExecuteNonQuery();
                foreach (Option1 option in autoMailMergeWizard.Step5Details.SelectedAutoMailMergeFormTemplate.SelTemplateFilterList)
                {
                    objCommand.CommandText = "INSERT INTO MERGE_TBR_FILTER(AUTO_ID,CATEGORY_ID,TBR_FILTER_DATA) VALUES(" +
                        paramTemplate.RowId + "," + option.Value + ",'" + option.Data + "')";
                    objCommand.ExecuteNonQuery();
                }


                objCommand.CommandText = "DELETE FROM MERGE_ENTITY_ROLE WHERE AUTO_ID = " + paramTemplate.RowId;
                objCommand.ExecuteNonQuery();

                objCommand.CommandText = "INSERT INTO MERGE_ENTITY_ROLE(AUTO_ID, PERSON_INV_ROLE, DEFENDANT_TYPE, CLAIMANT_TYPE, EXPERTWITNESS_TYPE, ADJUSTER_ROLE," +
                    "CASEMANAGER_ROLE) VALUES(" +
                    paramTemplate.RowId + ",'" + paramTemplate.PersonInvolved + "','" + paramTemplate.DefendantType + "','" + paramTemplate.ClaimaintType + "','" + paramTemplate.ExpertWitnessType + "','" + paramTemplate.AdjusterType + "','" + paramTemplate.CasemanagerType + "')";

                objCommand.ExecuteNonQuery();
                objCommand.CommandText = "DELETE FROM MERGE_AUTO_FOLLOW_UP_CRITERIA WHERE FOLLOW_UP_ID = " + paramTemplate.FollowId;
                objCommand.ExecuteNonQuery();
                objCommand.CommandText = "DELETE FROM MERGE_AUTO_FOLLOW_UP WHERE FOLLOW_UP_ID = " + paramTemplate.FollowId;
                objCommand.ExecuteNonQuery();

                objCommand.CommandText = "INSERT INTO MERGE_AUTO_FOLLOW_UP(AUTO_ID, FOLLOW_UP_ID,  SEND_FOLLOW_UP_LETTERS,SEND_DEFAULT_FOLLOW_UP, " +
                    "DEFAULT_TEMPLATE_ID,DEFAULT_INTERVAL,DEFAULT_USER_ID,DEFAULT_USER_NAME,DEFAULT_TEMPLATE_NAME) VALUES(" +
                  paramTemplate.RowId + ",'" + paramTemplate.FollowId + "','" + paramTemplate.SendFollowupLetters + "','" + paramTemplate.SendDefaultFollowup + "','" + paramTemplate.DefaultTemplateId + "','" + paramTemplate.DefaultXdays + "','" + paramTemplate.DefaultUserId + "','" + paramTemplate.DefaultUserName + "','" + paramTemplate.DefaultTemplateName + "')";

                objCommand.ExecuteNonQuery();

                int iFlwrowId = Claims.Common.Utilities.GetNextUID(m_sConnStr, "MERGE_AUTO_FOLLOW_UP_CRITERIA", m_iClientId);

                foreach (GridLevel level1 in autoMailMergeWizard.Step3Details.Embedded.Level)
                {
                    objCommand.CommandText = "INSERT INTO MERGE_AUTO_FOLLOW_UP_CRITERIA(FOLLOW_UP_CRITERIA_ROW_ID,FOLLOW_UP_ID,FOLLOW_UP_TEMPLATE_ID,FOLLOW_UP_DAYS) VALUES(" + iFlwrowId + "," +
                        paramTemplate.FollowId + "," + level1.FollowUpTemplateValue + "," + level1.FollowUpTemplateDays + ")";
                    objCommand.ExecuteNonQuery();
                }


                objTran.Commit();

                return true;
            }
            catch (Exception p_objEx)
            {
                objTran?.Rollback();
                throw new RMAppException(Globalization.GetString("AutoMailMerge.Save.Err", m_iClientId), p_objEx);
            }
        }

        private void GetInputDataForSave(ref MultiParamTemplate paramTemplate, AutoMailMergeSetup autoMailMergeWizard)
        {
            paramTemplate.RowId = Conversion.ConvertStrToInteger(autoMailMergeWizard.AutoMailMergeId);
            paramTemplate.ProcDate = Conversion.GetDate(autoMailMergeWizard.Step1Details.AutoMailMergeDate);
            paramTemplate.AutoName = autoMailMergeWizard.AutoMailMergeName;
            paramTemplate.Calendarinvite = autoMailMergeWizard.Step5Details.SendCalendarInvite ? "-1" : "0";
            paramTemplate.DefName = autoMailMergeWizard.Step1Details.AutoMailMergeTemplate.FirstOrDefault(x => x.Value == autoMailMergeWizard.SelectedAutoMailMergeTemplateId).Label;
            paramTemplate.DefIndex = Conversion.ConvertStrToInteger(autoMailMergeWizard.Step1Details.AutoMailMergeTemplate.FirstOrDefault(x => x.Value == autoMailMergeWizard.SelectedAutoMailMergeTemplateId).Value);
            paramTemplate.TemplateName = autoMailMergeWizard.AvailableAutoMailMergeFormTemplateList.FirstOrDefault(x => x.Value == autoMailMergeWizard.Step5Details.SelectedAutoMailMergeFormTemplateId).Label;
            paramTemplate.TemplateID = Conversion.ConvertStrToInteger(autoMailMergeWizard.AvailableAutoMailMergeFormTemplateList.FirstOrDefault(x => x.Value == autoMailMergeWizard.Step5Details.SelectedAutoMailMergeFormTemplateId).Value);
            paramTemplate.DefendantType = string.Join(",", autoMailMergeWizard.Step6Details.DefendantList.Select(x => x.Id.ToString()).ToArray()) + ",";
            paramTemplate.ClaimaintType = string.Join(",", autoMailMergeWizard.Step6Details.ClaimaintList.Select(x => x.Id.ToString()).ToArray()) + ",";
            paramTemplate.ExpertWitnessType = string.Join(",", autoMailMergeWizard.Step6Details.ExpertWitnessList.Select(x => x.Id.ToString()).ToArray()) + ",";
            paramTemplate.PersonInvolved = string.Join(",", autoMailMergeWizard.Step6Details.PersonInvolvedList.Select(x => x.Id.ToString()).ToArray()) + ",";
            paramTemplate.AdjusterType = autoMailMergeWizard.AdjusterValue;
            paramTemplate.CasemanagerType = autoMailMergeWizard.CaseManagerValue;
            paramTemplate.FollowId = Conversion.ConvertStrToInteger(autoMailMergeWizard.FollowUpId);
            paramTemplate.SendFollowupLetters = autoMailMergeWizard.Step3Details.SendFollowUpLetters;
            paramTemplate.DefaultUserId = autoMailMergeWizard.Step3Details.DefaultUser.Id;
            paramTemplate.DefaultUserName = autoMailMergeWizard.Step3Details.DefaultUser.Name;
            paramTemplate.SendDefaultFollowup = Conversion.ConvertStrToInteger(autoMailMergeWizard.Step4Details.SendDefaultFollowUpLetters);
            paramTemplate.DefaultXdays = Conversion.ConvertStrToInteger(autoMailMergeWizard.Step4Details.DefaultDays);
            paramTemplate.DefaultTemplateId = Conversion.ConvertStrToInteger(autoMailMergeWizard.Step4Details.DefaultTemplateForFollowUpId);
            paramTemplate.DefaultTemplateName = autoMailMergeWizard.AvailableAutoMailMergeFormTemplateList.FirstOrDefault(x => x.Value == autoMailMergeWizard.Step4Details.DefaultTemplateForFollowUpId)?.Label;
            paramTemplate.CreatePDF = Conversion.ConvertStrToInteger("-1");

            if (paramTemplate.RowId == 0)
            {
                paramTemplate.RowId = Claims.Common.Utilities.GetNextUID(m_sConnStr, "MERGE_AUTOSET", m_iClientId);
                paramTemplate.FollowId = Claims.Common.Utilities.GetNextUID(m_sConnStr, "MERGE_AUTO_FOLLOW_UP", m_iClientId);
            }

        }


        public XmlDocument Get(XmlDocument p_objXml)
        {
            int pageSize;
            int start;
            string viewType = string.Empty;
            XmlElement objAutomailMergeList = (XmlElement)p_objXml.SelectSingleNode("//AutoMailMergeList");
            if (p_objXml.SelectSingleNode("//AutoMailMergeList//ViewType") != null)
            {  
                viewType = Conversion.ConvertObjToStr(p_objXml.SelectSingleNode("//AutoMailMergeList//ViewType").InnerText);
            }

            pageSize = GetNode(p_objXml.SelectSingleNode("//AutoMailMergeList//PageSize"));
            start = GetNode(p_objXml.SelectSingleNode("//AutoMailMergeList//PageNo"));
            try
            {
                string sSQL = "SELECT AUTO_ROW_ID,AUTO_NAME FROM MERGE_AUTOSET";
                if (pageSize > 0 && string.IsNullOrEmpty(viewType))
                {
                    using DataSet objDataset = DbFactory.GetDataSet(m_sConnStr, sSQL, m_iClientId);
                    int totalRecords = objDataset.Tables[0].Rows.Count;
                    int iTotalPages = ((totalRecords - 1) / pageSize) + 1;
                    int iRowStart = (start - 1) * pageSize;
                    int iRowEnd = iRowStart + pageSize;
                    if (iRowEnd > (totalRecords - 1))
                    {
                        iRowEnd = totalRecords;
                    }

                    for (int i = iRowStart; i < iRowEnd; i++)
                    {
                        XmlElement objElemTemp = p_objXml.CreateElement("List");
                        objElemTemp.SetAttribute("RowId", Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["AUTO_ROW_ID"]));
                        objElemTemp.SetAttribute("AutoName", Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["AUTO_NAME"]));
                        objAutomailMergeList.AppendChild(objElemTemp);
                    }
                    XmlElement objrow = p_objXml.CreateElement("RowStart");
                    objrow.InnerText = iRowStart.ToString();
                    objAutomailMergeList.AppendChild(objrow);
                    XmlElement RowEnd = p_objXml.CreateElement("RowEnd");
                    RowEnd.InnerText = iRowEnd.ToString();
                    objAutomailMergeList.AppendChild((XmlNode)RowEnd);
                    XmlElement objtotalRecord = p_objXml.CreateElement("TotalRecords");
                    objtotalRecord.InnerText = totalRecords.ToString();
                    objAutomailMergeList.AppendChild((XmlNode)objtotalRecord);
                    XmlElement objpageSize = p_objXml.CreateElement("PageSize");
                    objpageSize.InnerText = pageSize.ToString();
                    objAutomailMergeList.AppendChild((XmlNode)objpageSize);
                    XmlElement objstart = p_objXml.CreateElement("PageNumber");
                    objstart.InnerText = start.ToString();
                    objAutomailMergeList.AppendChild((XmlNode)objstart);
                    XmlElement TotalPages = p_objXml.CreateElement("TotalPages");
                    TotalPages.InnerText = iTotalPages.ToString();
                    objAutomailMergeList.AppendChild((XmlNode)TotalPages);

                }
                else
                {
                    using (DbReader objReader = DbFactory.GetDbReader(m_sConnStr, sSQL))
                    {
                        while (objReader.Read())
                        {
                            XmlElement objElemTemp = p_objXml.CreateElement("List");
                            objElemTemp.SetAttribute("RowId", Conversion.ConvertObjToStr(objReader.GetValue("AUTO_ROW_ID")));
                            objElemTemp.SetAttribute("AutoName", Conversion.ConvertObjToStr(objReader.GetValue("AUTO_NAME")));
                            objAutomailMergeList.AppendChild(objElemTemp);
                        }
                    }
                }
                return p_objXml;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.Get.Error", m_iClientId), p_objException);
            }
        }

        public int GetNode(XmlNode node)
        {
            int value = 0;
            if (node != null)
            {
                value = Conversion.ConvertObjToInt(node.InnerText, m_iClientId);
            }
            return value;
        }
        /// ************************************************************
        /// <summary>
        /// Deletes a particular Auto Mail Merge Definition
        /// </summary>
        /// <param name="p_objXml">Input xml document</param>
        /// <returns>Returns the list</returns>
        public void Delete(XmlDocument p_objXml)
        {
            int iAutoId = 0;
            DbConnection objConn = null;
            DbTransaction objTran = null;
            int iFollowUpId = 0;
            DbCommand objCommand;
            try
            {
                XmlElement objElm = (XmlElement)p_objXml.SelectSingleNode("//AutoMailMergeId");
                if (objElm != null)
                    iAutoId = Conversion.ConvertStrToInteger(objElm.InnerText);
                if (iAutoId > 0)
                {
                    objConn = DbFactory.GetDbConnection(m_sConnStr);
                    objConn.Open();
                    objCommand = objConn.CreateCommand();
                    objTran = objConn.BeginTransaction();
                    objCommand.Transaction = objTran;

                    objCommand.CommandText = "DELETE FROM MERGE_ENTITY_ROLE WHERE AUTO_ID = " + iAutoId;
                    objCommand.ExecuteNonQuery();

                    objCommand.CommandText = "DELETE FROM MERGE_TBR_FILTER WHERE AUTO_ID = " + iAutoId;
                    objCommand.ExecuteNonQuery();

                    objCommand.CommandText = "DELETE FROM MERGE_AUTO_FILTER WHERE AUTO_ID = " + iAutoId;
                    objCommand.ExecuteNonQuery();

                    objCommand.CommandText = "DELETE FROM MERGE_AUTOSET WHERE AUTO_ROW_ID = " + iAutoId;
                    objCommand.ExecuteNonQuery();

                    objTran.Commit();
                    objConn.Close();

                    DbReader objRdr;

                    using (objRdr = DbFactory.GetDbReader(m_sConnStr, "SELECT FOLLOW_UP_ID FROM MERGE_AUTO_FOLLOW_UP WHERE AUTO_ID = " + iAutoId))
                    {
                        if (objRdr != null && objRdr.Read())
                        {
                            iFollowUpId = objRdr.GetInt32("FOLLOW_UP_ID");
                        }
                    }

                    objConn = DbFactory.GetDbConnection(m_sConnStr);
                    objConn.Open();
                    objCommand = objConn.CreateCommand();
                    objTran = objConn.BeginTransaction();
                    objCommand.Transaction = objTran;

                    objCommand.CommandText = "DELETE FROM MERGE_AUTO_FOLLOW_UP_CRITERIA WHERE FOLLOW_UP_ID = " + iFollowUpId;
                    objCommand.ExecuteNonQuery();

                    objCommand.CommandText = "DELETE FROM MERGE_AUTO_FOLLOW_UP WHERE FOLLOW_UP_ID = " + iFollowUpId;
                    objCommand.ExecuteNonQuery();

                    objTran.Commit();
                }

            }
            catch (Exception p_objEx)
            {
                objTran?.Rollback();
                throw new RMAppException(Globalization.GetString("AutoMailMerge.Delete.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objConn?.Dispose();
                objTran?.Dispose();
            }
        }


        public XmlDocument GetDefinitionList(XmlDocument p_objXmlDoc, IWebHostEnvironment hosting)
        {
            try
            {

                if (objInfoSet.Index <= 0)
                    LoadInfoDef(p_objXmlDoc, -1, hosting);

                XmlElement objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//AutoMailMergeTemplate/level[@value='" + objInfoSet.Index + "']");

                if (objElm != null)
                {
                    XmlElement objElementTemp = (XmlElement)p_objXmlDoc.SelectSingleNode("//AutoMailMergeTemplate");
                    objElementTemp.SetAttribute("selectedid", objElm.GetAttribute("value"));
                    objElm.SetAttribute("selected", "1");
                }

                XmlElement objAvlFltrs = (XmlElement)p_objXmlDoc.SelectSingleNode("//Filters/AvlFilters");

                //Populate the available filters
                for (int iCtr = 0; iCtr <= objInfoDef.NumFilters - 1; iCtr++)
                {
                    XmlElement objNewElm = p_objXmlDoc.CreateElement("level");
                    objNewElm.SetAttribute("templateid", objInfoDef.FilterDef[iCtr].TemplateId.ToString());
                    objNewElm.SetAttribute("id", objInfoDef.FilterDef[iCtr].ID.ToString());
                    objNewElm.SetAttribute("name", objInfoDef.FilterDef[iCtr].Name);
                    objNewElm.SetAttribute("SQLFill", objInfoDef.FilterDef[iCtr].SQLFill);
                    objNewElm.SetAttribute("FilterType", objInfoDef.FilterDef[iCtr].FilterType.ToString());
                    if (objInfoDef.FilterDef[iCtr].DefValue != null)
                        objNewElm.SetAttribute("DefValue", objInfoDef.FilterDef[iCtr].DefValue.ToString());
                    else
                        objNewElm.SetAttribute("DefValue", string.Empty);
                    if (!string.IsNullOrEmpty(objInfoDef.FilterDef[iCtr].Database))
                        objNewElm.SetAttribute("Database", objInfoDef.FilterDef[iCtr].Database.ToString());
                    else
                        objNewElm.SetAttribute("Database", string.Empty);
                    objAvlFltrs.AppendChild(objNewElm);
                }
                return p_objXmlDoc;
            }

            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AutoMailMerge.Get.Error", m_iClientId), p_objEx);
            }
        }
    }
}
