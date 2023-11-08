// <copyright file="ThirdPartySetupHelper.cs" company="PlaceholderCompany">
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
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.ThirdPartySetup;

    /// <summary>
    /// ThirdPartySetupHelper.
    /// </summary>
    internal static class ThirdPartySetupHelper
    {
        /// <summary>
        /// GetMessageTemplateForAllMappings.
        /// </summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForAllMappings()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Call><Function>");
            sXml = sXml.Append("TPACodeMappingAdaptor.GetAvailableProcess");
            sXml = sXml.Append("</Function></Call><Document><TPACodeMappingAdaptor>");
            sXml = sXml.Append("<AddCode></AddCode>");
            sXml = sXml.Append("</TPACodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForAdd.
        /// </summary>
        /// <param name="tpaInterface">object tpaInterface.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForAdd(TpaInterface tpaInterface)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Call><Function>");
            sXml = sXml.Append("TPACodeMappingAdaptor.AddNewProcess");
            sXml = sXml.Append("</Function></Call><Document><TPACodeMappingAdaptor><AddCode>");
            sXml = sXml.Append("<ProcessName>" + tpaInterface.Name.Trim() + "</ProcessName>");
            sXml = sXml.Append("</AddCode></TPACodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForDeletion.
        /// </summary>
        /// <param name="interfaceid">interfaceid.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForDeletion(int interfaceid)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder xml = new StringBuilder("<Message>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("TPACodeMappingAdaptor.DeleteProcessMapping");
            xml = xml.Append("</Function></Call><Document><ProcessMapping><DeleteCode>");
            xml = xml.Append("<DeletedCode>" + interfaceid.ToString() + "</DeletedCode>");
            xml = xml.Append("</DeleteCode></ProcessMapping></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForProcessName.
        /// </summary>
        /// <param name="processId">processId.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForProcessName(int processId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder xml = new StringBuilder("<Message>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("TPACodeMappingAdaptor.GetProcessName");
            xml = xml.Append("</Function></Call><Document><TPACodeMappingAdaptor>");
            xml = xml.Append("<ProcessId>" + processId + "</ProcessId>");
            xml = xml.Append("</TPACodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForTableTypes.
        /// </summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForTableTypes()
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<Message><Authorization></Authorization>");
            xml.Append("<Call><Function>TPACodeMappingAdaptor.GetTableDetails</Function></Call>");
            xml.Append("<Document><RMTables></RMTables></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForTableMappings.
        /// </summary>
        /// <param name="processId">processId.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForTableMappings(int processId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder xml = new StringBuilder("<Message>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("TPACodeMappingAdaptor.GetTableMapping");
            xml = xml.Append("</Function></Call><Document><TPACodeMappingAdaptor>");
            xml = xml.Append("<AddCode></AddCode>");
            xml = xml.Append("<ProcessId>" + processId + "</ProcessId>");
            xml = xml.Append("</TPACodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForDeletion.
        /// </summary>
        /// <param name="processId">processId.</param>
        /// <param name="processCodes">process Code list.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForDeletion(int processId, int processCodes)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder xml = new StringBuilder("<Message>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("TPACodeMappingAdaptor.DeleteTableMapping");
            xml = xml.Append("</Function></Call><Document><TPAMapping><DeleteCode>");
            xml = xml.Append("<DeletedCode>" + processCodes + "</DeletedCode>");
            xml = xml.Append("<ProcessId>" + processId + "</ProcessId>");
            xml = xml.Append("</DeleteCode></TPAMapping></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForAdd.
        /// </summary>
        /// <param name="processId">processId.</param>
        /// <param name="progessMappings">progessMappings.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForAdd(int processId, TPAProcessCodeMapping progessMappings)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder xml = new StringBuilder("<Message>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("TPACodeMappingAdaptor.AddNewTableMapping");
            xml = xml.Append("</Function></Call><Document><TPACodeMappingAdaptor><AddCode>");
            xml = xml.Append("<ProcessTable>" + progessMappings.ProcessTableValue + "</ProcessTable>");
            xml = xml.Append("<RMTable>" + progessMappings.RMATableNameValue + "</RMTable>");
            xml = xml.Append("<ProcessID>" + processId + "</ProcessID>");
            xml = xml.Append("</AddCode></TPACodeMappingAdaptor></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForMappingDeletion.
        /// </summary>
        /// <param name="processId">TpaMapping processId.</param>
        /// <param name="recordId">TpaMapping recordId.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForMappingDeletion(int processId, int recordId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder xml = new StringBuilder("<Message>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("TPACodeMappingAdaptor.DeleteTPACodeMapping");
            xml = xml.Append("</Function></Call><Document><TPACodeMapping><DeleteCode>");
            xml = xml.Append("<DeletedCode>" + recordId + "</DeletedCode>");
            xml = xml.Append("<ProcessType>" + processId + "</ProcessType>");
            xml = xml.Append("</DeleteCode></TPACodeMapping></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForProcessTypes.
        /// </summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForProcessTypes()
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<Message>");
            xml.Append("<Call><Function>TPACodeMappingAdaptor.GetProcessTypes</Function></Call>");
            xml.Append("<Document><ProcessType></ProcessType></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// .
        /// </summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForTPATypes()
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<Message>");
            xml.Append("<Call><Function>TPACodeMappingAdaptor.GetTPASystem</Function></Call>");
            xml.Append("<Document><TPASystem></TPASystem></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForCodeTypes.
        /// </summary>
        /// <param name="thirdPartyProcess">thirdPartyProcess.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForCodeTypes(ThirdPartyProcess thirdPartyProcess)
        {
            StringBuilder xml = new StringBuilder();
            string tpaType = string.Empty;
            tpaType = !string.IsNullOrEmpty(thirdPartyProcess.TPAImportNamesValue) ? thirdPartyProcess.TPAImportNamesValue : string.Empty;
            string processType = thirdPartyProcess.ProcessNamesText;
            XmlDocument xmlNodeDoc = new XmlDocument();
            xml.Append("<Message>");
            xml.Append("<Call><Function>TPACodeMappingAdaptor.Get</Function></Call>");
            xml.Append("<Document><TPATypeCode>");
            xml.Append("<SelectedProcessType>" + processType + "</SelectedProcessType>");
            xml.Append("<SelectedTPAType>" + tpaType + "</SelectedTPAType>");
            xml.Append("</TPATypeCode></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForRMCodeTypes.
        /// </summary>
        /// <param name="thirdPartyProcess">thirdPartyProcess.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForRMCodeTypes(ThirdPartyProcess thirdPartyProcess)
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            string codeType = "0";
            string selTPAType = string.Empty;
            string selProcessType = string.Empty;
            if (!string.IsNullOrEmpty(thirdPartyProcess.CodeTypeValue))
            {
                codeType = Convert.ToString(thirdPartyProcess.CodeTypeValue);
            }

            if ((thirdPartyProcess.ProcessNames != null && thirdPartyProcess.ProcessNames.Count > 0) || !string.IsNullOrEmpty(thirdPartyProcess.ProcessNamesValue))
            {
                selProcessType = Convert.ToString(thirdPartyProcess.ProcessNamesValue);
            }

            xml.Append("<Message><Authorization>acc6ce9f-a22e-49a6-b1bf-33e1f6510901</Authorization>");
            xml.Append("<Call><Function>TPACodeMappingAdaptor.GetRMCodeTypes</Function></Call>");
            xml.Append("<Document><TPATypeCode>");
            xml.Append("<SelectedCodeType>" + codeType + "</SelectedCodeType>");
            xml.Append("<SelectedProcessType>" + selProcessType + "</SelectedProcessType>");
            xml.Append("</TPATypeCode></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForCodeDetails.
        /// </summary>
        /// <param name="thirdPartyProcess">thirdPartyProcess.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForCodeDetails(ThirdPartyProcess thirdPartyProcess)
        {
            StringBuilder xml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            string codeType = "0";
            string selCodeType = string.Empty;
            string selTPAType = string.Empty;
            string selProcessType = string.Empty;
            string rmCodeType = "0";
            if (!string.IsNullOrEmpty(thirdPartyProcess.CodeTypeValue))
            {
                selCodeType = Convert.ToString(thirdPartyProcess.CodeTypeValue);
                codeType = selCodeType;
            }

            if (!string.IsNullOrEmpty(thirdPartyProcess.RMCodeTypeValue))
            {
                rmCodeType = Convert.ToString(thirdPartyProcess.RMCodeTypeValue);
            }

            if (!string.IsNullOrEmpty(thirdPartyProcess.TPAImportNamesValue))
            {
                selTPAType = Convert.ToString(thirdPartyProcess.TPAImportNamesValue);
            }

            if (!string.IsNullOrEmpty(thirdPartyProcess.ProcessNamesValue))
            {
                selProcessType = Convert.ToString(thirdPartyProcess.ProcessNamesValue);
            }

            xml.Append("<Message><Authorization>acc6ce9f-a22e-49a6-b1bf-33e1f6510901</Authorization>");
            xml.Append("<Call><Function>TPACodeMappingAdaptor.GetCodeDetails</Function></Call>");
            xml.Append("<Document><TPACodeMapping>");
            xml.Append("<SelectedCodeType>" + codeType + "</SelectedCodeType>");
            xml.Append("<SelectedRMCodeType>" + rmCodeType + "</SelectedRMCodeType>");
            xml.Append("<SelectedTPAType>" + selTPAType + "</SelectedTPAType>");
            xml.Append("<SelectedProcessType>" + selProcessType + "</SelectedProcessType>");
            xml.Append("</TPACodeMapping></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForSave.
        /// </summary>
        /// <param name="mappedCodesDetails">mappedCodesDetails.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForSave(MappedCodesDetails mappedCodesDetails)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder xml = new StringBuilder("<Message>");
            xml = xml.Append("<Call><Function>");
            xml = xml.Append("TPACodeMappingAdaptor.SaveTPACodeInfo");
            xml = xml.Append("</Function></Call><Document><TPACodeMapping><AddCode>");
            xml = xml.Append("<ProcessType>" + mappedCodesDetails.Document.TPACodeMapping.SelectedProcessType + "</ProcessType>");
            xml = xml.Append("<TPASystemName>" + mappedCodesDetails.Document.TPACodeMapping.SelectedTPAType + "</TPASystemName>");
            xml = xml.Append("<RMCode>" + mappedCodesDetails.RMSelectedCodeId + "</RMCode>");
            xml = xml.Append("<TPASysCode>" + mappedCodesDetails.TPASysSelectedCodeId + "</TPASysCode>");
            xml = xml.Append("<CodeType>" + mappedCodesDetails.Document.TPACodeMapping.SelectedCodeType + "</CodeType>");
            xml = xml.Append("<RMCodeType>" + mappedCodesDetails.Document.TPACodeMapping.SelectedRMCodeType + "</RMCodeType>");
            xml = xml.Append("</AddCode></TPACodeMapping></Document></Message>");
            XElement oTemplate = XElement.Parse(xml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetSpecificListValue.
        /// </summary>
        /// <param name="listComboItems">listComboItems.</param>
        /// <returns>string.</returns>
        internal static string GetSpecificListValue(List<ComboItems> listComboItems)
        {
            var comoboItem = listComboItems.FirstOrDefault();
            return comoboItem != null ? comoboItem.Value : string.Empty;
        }
    }
}