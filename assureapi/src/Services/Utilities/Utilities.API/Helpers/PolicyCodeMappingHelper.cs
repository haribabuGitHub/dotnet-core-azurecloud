// <copyright file="PolicyCodeMappingHelper.cs" company="DXC">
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
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.PolicyCodeMapping;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// PolicyCodeMappingHelper class.
    /// </summary>
    public static class PolicyCodeMappingHelper
    {
        /// <summary>
        /// Gets the code details.
        /// </summary>
        /// <param name="policyCodeMappingAdaptor">The policy code mapping adaptor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="selectedPolicySystem">The selected policy system.</param>
        /// <param name="selectedCodeType">Type of the selected code.</param>
        /// <returns>codeDetails.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">codeDetails Error.</exception>
        internal static CodeDetailsMapping GetCodeDetails(IPolicyCodeMappingAdaptor policyCodeMappingAdaptor, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, string selectedPolicySystem, string selectedCodeType)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            policyCodeMappingAdaptor.GetCodeDetails(GetMessageTemplateForCodeDetails(selectedPolicySystem, selectedCodeType), ref p_objXmlOut, ref businessAdaptorErrors, userLogin, configJson, connectionStringKeys);
            CodeDetailsMapping codeDetails = FormatCodeDetails(p_objXmlOut, selectedCodeType);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return codeDetails;
        }

        /// <summary>
        /// Gets the policy system list.
        /// </summary>
        /// <param name="policyCodeMappingAdaptor">The policy code mapping adaptor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>policySystemList.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">policySystemList Error.</exception>
        internal static PolicySystem GetPolicySystemList(IPolicyCodeMappingAdaptor policyCodeMappingAdaptor, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            int defaultPolicyId = 0;
            policyCodeMappingAdaptor.GetPolicySystemList(ref defaultPolicyId, ref p_objXmlOut, ref businessAdaptorErrors, userLogin, configJson, connectionStringKeys);
            PolicySystem policySystemList = FormatPolicySystemList(p_objXmlOut, defaultPolicyId);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return policySystemList;
        }

        /// <summary>
        /// Deletes the policy code mapping.
        /// </summary>
        /// <param name="policyCodeMappingAdaptor">The policy code mapping adaptor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="rowId">The row identifier.</param>
        /// <returns>returnStatus.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">DeleteCodeMapping Error.</exception>
        internal static bool DeletePolicyCodeMapping(IPolicyCodeMappingAdaptor policyCodeMappingAdaptor, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, int rowId)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            bool returnStatus = policyCodeMappingAdaptor.DeleteCodeMapping(GetMessageTemplateForDeletion(rowId), ref p_objXmlOut, ref businessAdaptorErrors, userLogin, configJson, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return returnStatus;
        }

        /// <summary>
        /// Saves the policy code mapping.
        /// </summary>
        /// <param name="policyCodeMappingAdaptor">The policy code mapping adaptor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="policyCodeMapping">The policy code mapping.</param>
        /// <returns>returnStatus.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">SavePolicyCodeInfo Error.</exception>
        internal static bool SavePolicyCodeMapping(IPolicyCodeMappingAdaptor policyCodeMappingAdaptor, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, PolicyCodeMapping policyCodeMapping)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            bool returnStatus = policyCodeMappingAdaptor.SavePolicyCodeInfo(GetMessageTemplateForSave(policyCodeMapping), ref p_objXmlOut, ref businessAdaptorErrors, userLogin, configJson, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].ErrorDescription);
            }

            return returnStatus;
        }

        /// <summary>
        /// Gets the codes types.
        /// </summary>
        /// <param name="policyCodeMappingAdaptor">The policy code mapping adaptor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="policySystemSelectedValue">The policy system selected value.</param>
        /// <returns>codeTypeList.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">codeTypeList error.</exception>
        internal static List<ComboItems> GetCodesTypes(IPolicyCodeMappingAdaptor policyCodeMappingAdaptor, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, string policySystemSelectedValue)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            policyCodeMappingAdaptor.Get(GetMessageTemplateForCodeTypes(policySystemSelectedValue), ref p_objXmlOut, ref businessAdaptorErrors, userLogin, configJson, connectionStringKeys);
            List<ComboItems> codeTypeList = FormatCodeTypeList(p_objXmlOut);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return codeTypeList;
        }

        /// <summary>
        /// Gets the claim types.
        /// </summary>
        /// <param name="policyCodeMappingAdaptor">The policy code mapping adaptor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="policySystemSelectedValue">The policy system selected value.</param>
        /// <returns>claimTypeList.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">claimTypeList Error.</exception>
        internal static List<ComboItems> GetClaimTypes(IPolicyCodeMappingAdaptor policyCodeMappingAdaptor, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, string policySystemSelectedValue)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            policyCodeMappingAdaptor.GetClaimTypes(GetMessageTemplateForClaimTypes(policySystemSelectedValue), ref p_objXmlOut, ref businessAdaptorErrors, userLogin, configJson, connectionStringKeys);
            List<ComboItems> claimTypeList = FormatClaimTypeList(p_objXmlOut);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return claimTypeList;
        }

        /// <summary>
        /// Gets the message template for code types.
        /// </summary>
        /// <param name="selectedPolicySystem">The selected policy system.</param>
        /// <returns>GetMessageTemplateForCodeTypes.</returns>
        private static XmlDocument GetMessageTemplateForCodeTypes(string selectedPolicySystem)
        {
            StringBuilder sXML = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            sXML.Append("<PolicySystemTypeCode>");
            sXML.Append(!string.IsNullOrEmpty(selectedPolicySystem) && selectedPolicySystem.Split('_').Length == 2 ? selectedPolicySystem.Split('_')[1] : string.Empty);
            sXML.Append("</PolicySystemTypeCode>");
            XElement oTemplate = XElement.Parse(sXML.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Gets the message template for code details.
        /// </summary>
        /// <param name="selectedPolicySystem">The selected policy system.</param>
        /// <param name="selectedCodeType">Type of the selected code.</param>
        /// <returns>GetMessageTemplateForCodeDetails.</returns>
        private static XmlDocument GetMessageTemplateForCodeDetails(string selectedPolicySystem, string selectedCodeType)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXML = new StringBuilder();
            string sCodeType = "0";
            if (!string.IsNullOrEmpty(selectedCodeType))
            {
                sCodeType = selectedCodeType.Split('_')[0];
            }

            sXML.Append("<PolicyCodeMapping>");
            sXML.Append("<SelectedCodeType>" + sCodeType + "</SelectedCodeType>");
            sXML.Append("<PolicySystemTypeCode>");
            sXML.Append(!string.IsNullOrEmpty(selectedPolicySystem) && selectedPolicySystem.Split('_').Length == 2 ? selectedPolicySystem.Split('_')[1] : string.Empty);
            sXML.Append("</PolicySystemTypeCode>");
            sXML.Append("<PolicySystemID>");
            sXML.Append(!string.IsNullOrEmpty(selectedPolicySystem) && selectedPolicySystem.Split('_').Length == 2 ? selectedPolicySystem.Split('_')[0] : string.Empty);
            sXML.Append("</PolicySystemID>");
            sXML.Append("</PolicyCodeMapping>");
            XElement oTemplate = XElement.Parse(sXML.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Gets the message template for deletion.
        /// </summary>
        /// <param name="rowId">The row identifier.</param>
        /// <returns>GetMessageTemplateForDeletion.</returns>
        private static XmlDocument GetMessageTemplateForDeletion(int rowId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml = sXml.Append("<PolicyCodeMapping><DeleteCode>");
            sXml = sXml.Append("<DeletedCode>" + rowId + "</DeletedCode>");
            sXml = sXml.Append("</DeleteCode></PolicyCodeMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Gets the message template for save.
        /// </summary>
        /// <param name="policyCodeMapping">The policy code mapping.</param>
        /// <returns>GetMessageTemplateForSave.</returns>
        private static XmlDocument GetMessageTemplateForSave(PolicyCodeMapping policyCodeMapping)
        {
            StringBuilder sXml = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            sXml = sXml.Append("<PolicyCodeMapping><AddCode>");
            sXml = sXml.Append("<RMCode>" + policyCodeMapping.AssureClaimsCodes + "</RMCode>");
            sXml = sXml.Append("<PolSysCode>" + policyCodeMapping.PolicySystemInterfaceCodes + "</PolSysCode>");
            sXml = sXml.Append("<CodeType>" + policyCodeMapping.CodeType.Split('_')[0] + "</CodeType>");
            sXml = sXml.Append("<PolicySystemId>");
            sXml = sXml.Append(policyCodeMapping.PolicySystem.Split('_').Length == 2 ? policyCodeMapping.PolicySystem.Split('_')[0] : string.Empty);
            sXml = sXml.Append("</PolicySystemId>");
            if (policyCodeMapping.CodeType.Split('_').Length == 2 && policyCodeMapping.CodeType.Split('_')[1] == "1")
            {
                sXml = sXml.Append("<ClaimTypeCd>" + policyCodeMapping.ClaimTypes + "</ClaimTypeCd>");
            }
            else
            {
                sXml = sXml.Append("<ClaimTypeCd>0</ClaimTypeCd>");
            }

            sXml = sXml.Append("</AddCode></PolicyCodeMapping>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Gets the message template for claim types.
        /// </summary>
        /// <param name="selectedPolicySystem">The selected policy system.</param>
        /// <returns>GetMessageTemplateForClaimTypes.</returns>
        private static XmlDocument GetMessageTemplateForClaimTypes(string selectedPolicySystem)
        {
            StringBuilder sXML = new StringBuilder();
            XmlDocument xmlNodeDoc = new XmlDocument();
            sXML.Append("<ClaimTypes><PolicySystemTypeCode>");
            sXML.Append(!string.IsNullOrEmpty(selectedPolicySystem) && selectedPolicySystem.Split('_').Length == 2 ? selectedPolicySystem.Split('_')[1] : string.Empty);
            sXML.Append("</PolicySystemTypeCode></ClaimTypes>");
            XElement oTemplate = XElement.Parse(sXML.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Formats the policy system list.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="defautPolicyId">The defaut policy identifier.</param>
        /// <returns>PolicySystem List.</returns>
        private static PolicySystem FormatPolicySystemList(XmlDocument xmlDocument, int defautPolicyId)
        {
            PolicySystem policySystemList = new PolicySystem();
            if (!string.IsNullOrEmpty(xmlDocument.OuterXml))
            {
                PolicySystemList policySystemListData = xmlDocument.OuterXml.DeserializeXML<PolicySystemList>();
                policySystemList.PolicySystemList = policySystemListData.Option.Select(p => new ComboItems() { Label = p.Text, Value = p.Value.ToString() + "_" + p.PolicySystemType.ToString() }).ToList();
                if (defautPolicyId > 0)
                {
                    policySystemList.DefaultPolicySystem = policySystemList.PolicySystemList.FirstOrDefault(p => p.Value.Split('_')[0].Equals(defautPolicyId.ToString()))?.Value;
                }
                else
                {
                    policySystemList.DefaultPolicySystem = policySystemList.PolicySystemList[0].Value;
                }
            }

            return policySystemList;
        }

        /// <summary>
        /// Formats the code type list.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <returns>codeTypeList.</returns>
        private static List<ComboItems> FormatCodeTypeList(XmlDocument xmlDocument)
        {
            List<ComboItems> codeTypeList = new List<ComboItems>();
            if (!string.IsNullOrEmpty(xmlDocument.OuterXml))
            {
                PolicyCodeTypeList policyCOdeTypeListData = xmlDocument.OuterXml.DeserializeXML<PolicyCodeTypeList>();
                codeTypeList = policyCOdeTypeListData.CodeTypes.Option.Select(p => new ComboItems() { Label = p.Text, Value = p.Value.Replace('|', '_') }).ToList();
            }

            return codeTypeList;
        }

        /// <summary>
        /// Formats the claim type list.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <returns>claimTypeList.</returns>
        private static List<ComboItems> FormatClaimTypeList(XmlDocument xmlDocument)
        {
            List<ComboItems> claimTypeList = new List<ComboItems>();
            if (!string.IsNullOrEmpty(xmlDocument.OuterXml))
            {
                PolicyClaimTypeList policyCOdeTypeListData = xmlDocument.OuterXml.DeserializeXML<PolicyClaimTypeList>();
                claimTypeList = policyCOdeTypeListData.RMClaimTypes.Option.Select(p => new ComboItems() { Label = p.Text, Value = p.Value }).ToList();
            }

            return claimTypeList;
        }

        /// <summary>
        /// Formats the code details.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="selectedCodeType">Type of the selected code.</param>
        /// <returns>codeDetailsMapping.</returns>
        private static CodeDetailsMapping FormatCodeDetails(XmlDocument xmlDocument, string selectedCodeType)
        {
            CodeDetailsMapping codeDetailsMapping = new CodeDetailsMapping();
            if (!string.IsNullOrEmpty(xmlDocument.OuterXml))
            {
                PolicyCodeDetailsMapping policyCodeDetailsMappingData = xmlDocument.OuterXml.DeserializeXML<PolicyCodeDetailsMapping>();
                codeDetailsMapping.PolicySysCodes = policyCodeDetailsMappingData.PolSysCodes.Option.Select(p => new ComboItems() { Label = p.Text, Value = p.Value }).ToList();
                codeDetailsMapping.RMCodes = policyCodeDetailsMappingData.RMCodes.Option.Select(p => new ComboItems() { Label = p.Text, Value = p.Value }).ToList();
                codeDetailsMapping.Embedded.MappedCodes = policyCodeDetailsMappingData.MappedCodes.Select(p => new MappedCodes() { Key = p.Key, ClaimCd = p.ClaimCd, PolSysCode = p.PolSysCode, RowId = p.RowId, RMCode = p.RMCode }).ToList();
                if (!string.IsNullOrEmpty(selectedCodeType))
                {
                    codeDetailsMapping.IsClaimType = selectedCodeType.Split('_')[1].Equals("1");
                }
            }

            return codeDetailsMapping;
        }
    }
}