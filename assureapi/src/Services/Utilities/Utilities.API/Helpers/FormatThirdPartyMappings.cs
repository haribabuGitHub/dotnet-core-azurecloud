// <copyright file="FormatThirdPartyMappings.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using Claims.Common;
    using Claims.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.ThirdPartySetup;

    /// <summary>
    /// FormatThirdPartyMappings.
    /// </summary>
    public class FormatThirdPartyMappings
    {
        /// <summary>
        /// FormatProcessMappings.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="tPAProcessCodeMapping">tPAProcessCodeMapping.</param>
        internal void FormatProcessMappings(XmlDocument xmlDocumentOut, ref TPAProcessCodeMapping tPAProcessCodeMapping, HttpRequest request, IHttpContextAccessor contextAccessor, IConfiguration configuration)
        {
            string sRowId = string.Empty;
            ProcessMappings mappings = null;
            string sRMATable = string.Empty;
            string sProcessTable = string.Empty;
            tPAProcessCodeMapping.ProcessMappings = new ProcessMappingsList();
            List<ProcessMappings> processMappings = new List<ProcessMappings>();
            XmlNodeList xmlNodeList = xmlDocumentOut.SelectNodes("//AvailableTableList/TableMapping");
            if (xmlNodeList.Count > 0)
            {
                foreach (XmlNode objNodes in xmlNodeList)
                {
                    mappings = new ProcessMappings();
                    mappings.MapRowId = Conversion.ConvertStrToInteger(objNodes.Attributes["MapRowId"].Value);
                    mappings.RMXTable = objNodes.Attributes["RMXTable"].Value.ToString();
                    mappings.ThirdPartyTable = objNodes.Attributes["ThirdPartyTable"].Value.ToString();

                    processMappings.Add(mappings);
                }
            }

            tPAProcessCodeMapping.ProcessMappings.ProcessMappings = new List<ProcessMappings>();
            tPAProcessCodeMapping.ProcessMappings.ProcessMappings = processMappings;
            tPAProcessCodeMapping.Links = new NavigationLinks();
            tPAProcessCodeMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(request), 0, processMappings.Count, contextAccessor, processMappings.Count, configuration);
        }

        /// <summary>
        /// FormatTablesDetails.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="tPAProcessCodeMapping">tPAProcessCodeMapping.</param>
        internal void FormatTablesDetails(XmlDocument xmlDocumentOut, ref TPAProcessCodeMapping tPAProcessCodeMapping)
        {
            TableCodeMapping tpaInterfaces = xmlDocumentOut.OuterXml.DeserializeXML<TableCodeMapping>();
            ComboItems item = null;
            tPAProcessCodeMapping.RMTables = new List<ComboItems>();
            tPAProcessCodeMapping.ProcessTables = new List<ComboItems>();
            if (tpaInterfaces != null && tpaInterfaces.SystemName != null && tpaInterfaces.SystemName.Option.Count > 0)
            {
                for (int i = 0; i < tpaInterfaces.SystemName.Option.Count; i++)
                {
                    item = new ComboItems();
                    item.Label = tpaInterfaces.SystemName.Option[i].Label;
                    item.Value = tpaInterfaces.SystemName.Option[i].Value;
                    tPAProcessCodeMapping.ProcessTables.Add(item);
                    tPAProcessCodeMapping.RMTables.Add(item);
                }

                tPAProcessCodeMapping.ProcessTableValue = tPAProcessCodeMapping.ProcessTableValue > 0 ? tPAProcessCodeMapping.ProcessTableValue : Conversion.ConvertStrToInteger(tpaInterfaces.SystemName.Option.FirstOrDefault().Value);
                tPAProcessCodeMapping.RMATableNameValue = tPAProcessCodeMapping.RMATableNameValue > 0 ? tPAProcessCodeMapping.RMATableNameValue : tPAProcessCodeMapping.ProcessTableValue;
            }

            tPAProcessCodeMapping.TPApageText = "Third Party Interface Table Mapping";
        }

        /// <summary>
        /// SetProcessTableName.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="tPAProcessCodeMapping">tPAProcessCodeMapping.</param>
        internal void SetProcessTableName(XmlDocument xmlDocumentOut, ref TPAProcessCodeMapping tPAProcessCodeMapping)
        {
            XmlNodeList xmlNodeList = xmlDocumentOut.SelectNodes("//AvailableProcessList/ProcessType");
            if (xmlNodeList.Count > 0)
            {
                foreach (XmlNode objNodes in xmlNodeList)
                {
                    tPAProcessCodeMapping.ProcessTableName = objNodes.Attributes["ProcessName"].Value.ToString() + " Table Name";
                }
            }
        }

        /// <summary>
        /// FormatProcessTypes.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="thirdPartyProcess">thirdPartyProcess.</param>
        internal void FormatProcessTypes(XmlDocument xmlDocumentOut, ref MappedCodesDetails thirdPartyProcess)
        {
            AvailableProcess tpaInterfaces = xmlDocumentOut.OuterXml.DeserializeXML<AvailableProcess>();
            ComboItems item = null;
            thirdPartyProcess.ProcessNames = new List<ComboItems>();
            if (tpaInterfaces != null && tpaInterfaces.SystemName != null && tpaInterfaces.SystemName.Option.Count > 0)
            {
                for (int i = 0; i < tpaInterfaces.SystemName.Option.Count; i++)
                {
                    item = new ComboItems();
                    item.Label = tpaInterfaces.SystemName.Option[i].Label;
                    item.Value = tpaInterfaces.SystemName.Option[i].Value;
                    thirdPartyProcess.ProcessNames.Add(item);
                }
            }
        }

        /// <summary>
        /// SetProcessTableName.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="thirdPartyProcess">thirdPartyProcess.</param>
        internal void FormatProcessList(XmlDocument xmlDocumentOut, ref MappedCodesDetails thirdPartyProcess)
        {
            thirdPartyProcess.AvailableProcess = new List<ProcessItems>();
            ProcessItems processItems = null;
            XmlNodeList xmlNodeList = xmlDocumentOut.SelectNodes("//AvailableProcessList/ProcessType");
            if (xmlNodeList.Count > 0)
            {
                foreach (XmlNode objNodes in xmlNodeList)
                {
                    processItems = new ProcessItems();
                    processItems.Value = Conversion.ConvertStrToInteger(objNodes.Attributes["ProcessRowID"].Value.ToString());
                    processItems.Label = objNodes.Attributes["ProcessName"].Value.ToString();
                    thirdPartyProcess.AvailableProcess.Add(processItems);
                }
            }
        }

        /// <summary>
        /// FormatCodeDetails.
        /// </summary>
        /// <param name="xmldoc">xmldoc.</param>
        /// <param name="thirdPartyProcess">thirdPartyProcess.</param>
        internal void FormatCodeDetails(XmlDocument xmldoc, ThirdPartyProcess thirdPartyProcess)
        {
            XmlNodeList xmlNodeList = xmldoc.SelectNodes("//MappedCodes");
            thirdPartyProcess.MappedCodes = new List<MappedCode>();
            MappedCode mappedCode = null;
            if (xmlNodeList.Count > 0)
            {
                foreach (XmlNode objNodes in xmlNodeList)
                {
                    mappedCode.CBId = Conversion.ConvertStrToInteger(objNodes.Attributes["RowId"].Value.ToString());
                    mappedCode.TpaSysCode = Conversion.ConvertStrToInteger(objNodes.Attributes["TPASysCode"].Value.ToString());
                    mappedCode.RmCode = Conversion.ConvertStrToInteger(objNodes.Attributes["RMCode"].Value.ToString());
                    thirdPartyProcess.ValidateKeyValue = thirdPartyProcess.ValidateKeyValue + "," + objNodes.Attributes["Key"].Value.ToString();
                    thirdPartyProcess.MappedCodes.Add(mappedCode);
                }
            }
        }

        /// <summary>
        /// FormatTPASystemCodesDetails.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="mappedCodesDetails">mappedCodesDetails.</param>
        internal void FormatTPASystemCodesDetails(XmlDocument xmlDocumentOut, ref MappedCodesDetails mappedCodesDetails)
        {
            TPACodeMappings tPACodesDetails = xmlDocumentOut.OuterXml.DeserializeXML<TPACodeMappings>();
            mappedCodesDetails.CodeType = new List<ComboItems>();
            if (tPACodesDetails.CodeTypes != null && tPACodesDetails.CodeTypes.Option.Count > 0)
            {
                foreach (var item in tPACodesDetails.CodeTypes.Option)
                {
                    mappedCodesDetails.CodeType.Add(new ComboItems() { Label = item.Text, Value = item.Value });
                }
            }
        }

        /// <summary>
        /// FormatMappedCodesDetails.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="isTpaProcess">isTpaProcess.</param>
        /// <param name="mappedCodesDetails">mappedCodesDetails.</param>
        internal void FormatMappedCodesDetails(XmlDocument xmlDocumentOut, bool isTpaProcess, ref MappedCodesDetails mappedCodesDetails)
        {
            var codeTypes = mappedCodesDetails.CodeType;
            var rmacodeType = mappedCodesDetails.RMCodeType;
            var process = mappedCodesDetails.ProcessNames;
            var tpaimport = mappedCodesDetails.TPAImportNames;
            mappedCodesDetails = xmlDocumentOut.OuterXml.DeserializeXML<MappedCodesDetails>();
            mappedCodesDetails.CodeType = codeTypes;
            mappedCodesDetails.RMCodeType = rmacodeType;
            mappedCodesDetails.ProcessNames = process;
            mappedCodesDetails.IsTpaProcess = isTpaProcess;
            mappedCodesDetails.TPAImportNames = tpaimport;
            if (mappedCodesDetails.RMCodes != null && mappedCodesDetails.RMCodes.Option != null && mappedCodesDetails.RMCodes.Option.Count > 0)
            {
                mappedCodesDetails.RMSelectedCodeId = mappedCodesDetails.RMCodes.Option.First().Value;
            }
            if (mappedCodesDetails.TPASysCodes != null && mappedCodesDetails.TPASysCodes.Option != null && mappedCodesDetails.TPASysCodes.Option.Count > 0)
            {
                mappedCodesDetails.TPASysSelectedCodeId = mappedCodesDetails.TPASysCodes.Option.First().Value;
            }
        }

        /// <summary>
        /// FormatTPASystem.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="thirdPartyProcess">thirdPartyProcess.</param>
        internal void FormatTPASystem(XmlDocument xmlDocumentOut, ref MappedCodesDetails thirdPartyProcess)
        {
            DataSet oDS = null;
            oDS = new DataSet();
            oDS.ReadXml(new StringReader(xmlDocumentOut.InnerXml));
            ComboItems item = null;
            thirdPartyProcess.TPAImportNames = new List<ComboItems>();
            if (oDS != null)
            {
                if (oDS.Tables["option"] != null)
                {
                    for (int i = 0; i < oDS.Tables["option"].Rows.Count; i++)
                    {
                        item = new ComboItems();
                        item.Label = oDS.Tables["option"].Rows[i]["option_text"].ToString();
                        item.Value = oDS.Tables["option"].Rows[i]["value"].ToString();
                        thirdPartyProcess.TPAImportNames.Add(item);
                    }
                }
            }
        }

        /// <summary>
        /// FormatCodeTypes.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="thirdPartyProcess">thirdPartyProcess.</param>
        internal void FormatCodeTypes(XmlDocument xmlDocumentOut, ref MappedCodesDetails thirdPartyProcess)
        {
            ListTPACodeMapping tpaInterfaces = xmlDocumentOut.OuterXml.DeserializeXML<ListTPACodeMapping>();
            ComboItems item = null;
            thirdPartyProcess.CodeType = new List<ComboItems>();
            if (tpaInterfaces != null && tpaInterfaces.CodeTypes != null && tpaInterfaces.CodeTypes.Option.Count > 0)
            {
                for (int i = 0; i < tpaInterfaces.CodeTypes.Option.Count; i++)
                {
                    item = new ComboItems();
                    item.Label = tpaInterfaces.CodeTypes.Option[i].Label;
                    item.Value = tpaInterfaces.CodeTypes.Option[i].Value;
                    thirdPartyProcess.CodeType.Add(item);
                }
            }
        }

        /// <summary>
        /// FormatRMCodeTypes.
        /// </summary>
        /// <param name="xmlDocumentOut">xmlDocumentOut.</param>
        /// <param name="mappedCodesDetails">mappedCodesDetails.</param>
        internal void FormatRMCodeTypes(XmlDocument xmlDocumentOut, ref MappedCodesDetails mappedCodesDetails)
        {
            TPACodeMappingList tpaInterfaces = xmlDocumentOut.OuterXml.DeserializeXML<TPACodeMappingList>();
            ComboItems item = null;
            mappedCodesDetails.RMCodeType = new List<ComboItems>();
            if (tpaInterfaces != null && tpaInterfaces.RMCodeTypes != null && tpaInterfaces.RMCodeTypes.Option.Count > 0)
            {
                for (int i = 0; i < tpaInterfaces.RMCodeTypes.Option.Count; i++)
                {
                    item = new ComboItems();
                    item.Label = tpaInterfaces.RMCodeTypes.Option[i].Label;
                    item.Value = tpaInterfaces.RMCodeTypes.Option[i].Value;
                    mappedCodesDetails.RMCodeType.Add(item);
                }
            }
        }

        /// <summary>
        /// mappedCodesDetails.
        /// </summary>
        /// <param name="mappedCodesDetails">The mappedCodesDetails.</param>
        /// <param name="request">The request.</param>
        /// <param name="contextAccessor">contextAccessor.</param>
        /// <param name="configuration">configuration.</param>
        internal void AssignSelectedValues(ref MappedCodesDetails mappedCodesDetails, HttpRequest request, IHttpContextAccessor contextAccessor, IConfiguration configuration)
        {
            mappedCodesDetails.MappedCode = new MappedCodesList();
            mappedCodesDetails.MappedCode.MappedCode = new List<MappedCodes>();
            mappedCodesDetails.MappedCode.MappedCode = mappedCodesDetails.MappedCodes;
            mappedCodesDetails.Links = new NavigationLinks();
            mappedCodesDetails.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(request), 0, mappedCodesDetails.MappedCodes.Count, contextAccessor, mappedCodesDetails.MappedCodes.Count, configuration);
        }

        /// <summary>
        /// processList.
        /// </summary>
        /// <param name="tpaInterfaces">tpaInterfaces.</param>
        /// <returns>AvailableProcessList.</returns>
        internal AvailableProcessList ProcessList(TpaInterfaces tpaInterfaces)
        {
            AvailableProcessList availableProcessList = new AvailableProcessList();
            availableProcessList.ProcessType = new List<ProcessType>();
            if (tpaInterfaces != null && tpaInterfaces.AvailableProcessList != null && tpaInterfaces.AvailableProcessList.ProcessType.Count > 0)
            {
                availableProcessList.ProcessType = tpaInterfaces.AvailableProcessList.ProcessType.OrderBy(x => x.ProcessName).ToList();
            }

            return availableProcessList;
        }
    }
}