// <copyright file="SetUpPolicySystemHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers.PolicySystemSetup
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models;
    using Utilities.Application.Models.PolicySystemSetup;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.PolicySystemSetup;

    /// <summary>
    /// SetUpPolicySystemHelper.
    /// </summary>
    public static class SetUpPolicySystemHelper
    {
        /// <summary>
        /// Get Policy System Setup List.
        /// </summary>
        /// <param name="policySystemId">The policySystemId.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configJson">The configJson.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <param name="pageSize">The pageSize.</param>
        /// <param name="pageNumber">The pageNumber.</param>
        /// <returns>Policy System Setup List.</returns>
        internal static PolicySystemList GetPolicySystemList(int policySystemId, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor, int pageSize, int pageNumber)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            PolicySystemList policySystemListResponse = setUpPolicySystemAdaptor.GetPolicySystemList(policySystemId, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys, pageSize, pageNumber);

            if (policySystemListResponse != null && policySystemListResponse.PolicySystemSetupList != null)
            {
                foreach (PolicySystemModel objPolicySystemModel in policySystemListResponse.PolicySystemSetupList)
                {
                    using LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configJson, connectionStringKeys);
                    UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
                    objUtilitiesHelper.SetCodeInfo(objPolicySystemModel.PolicySystemTypeCode, objCache);
                    objUtilitiesHelper.SetCodeInfo(objPolicySystemModel.CSAValueType, objCache);
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return policySystemListResponse;
        }

        /// <summary>
        /// RefreshPolicySystems.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configJson">The configJson.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool RefreshPolicySystems(UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            bool bResult;

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            bResult = setUpPolicySystemAdaptor.RefreshPolicySystems(ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return bResult;
        }

        /// <summary>
        /// Delete.
        /// </summary>
        /// <param name="policySysId">The policySysId.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configJson">The configJson.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool Delete(int policySysId, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            setUpPolicySystemAdaptor.Delete(policySysId, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return true;
        }

        /// <summary>
        /// Save.
        /// </summary>
        /// <param name="policySystemId">The policySystemId.</param>
        /// <param name="policySystemModel">The policySystemModel.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configJson">The configJson.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool Save(ref int policySystemId, PolicySystemModel policySystemModel, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            bool returnStatus;
            XmlDocument xmlTemplate;
            policySystemId = 0;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetMessageTemplateForSave(policySystemModel);
            returnStatus = setUpPolicySystemAdaptor.Save(ref policySystemId, xmlTemplate, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);

            if (returnStatus)
            {
                policySystemModel.SelectedRowID = policySystemModel.PolicySystemId;

                if (policySystemModel.RealTimeUpload == "-1")
                {
                    xmlTemplate = SetUpPolicySystemHelper.GetMessageTemplateForScheduling(policySystemModel.SelectedRowID);
                    setUpPolicySystemAdaptor.ScheduleTask(xmlTemplate, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);
                }
                else if (!policySystemModel.FinancialUpdate || policySystemModel.BatchFinancial == "0")
                {
                    xmlTemplate = SetUpPolicySystemHelper.GetMessageTemplateForDeleting(policySystemModel.SelectedRowID);
                    setUpPolicySystemAdaptor.DeleteTask(xmlTemplate, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return returnStatus;
        }

        /// <summary>
        /// UpdatePassword.
        /// </summary>
        /// <param name="policySystemModel">The policySystemModel.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configJson">The configJson.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool UpdatePassword(PolicySystemModel policySystemModel, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            XmlDocument xmlTemplate;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetXMLForPasswordUpdate(policySystemModel.PolicySystemId, policySystemModel.NewPassword);
            setUpPolicySystemAdaptor.UpdatePassword(xmlTemplate, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return true;
        }

        /// <summary>
        /// ValidatePolicyDsn.
        /// </summary>
        /// <param name="validationTemplateModel">The validationTemplateModel.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configJson">The configJson.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static ValidationTemplateModel ValidatePolicyDsn(ValidationTemplateModel validationTemplateModel, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            XmlDocument xmlTemplate;
            XmlDocument p_objXmlOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XElement xElement = SetUpPolicySystemHelper.GetDataSourceValidationTemplate();

            SetUpPolicySystemHelper.FillDataSourceValidationTemplate(xElement, validationTemplateModel);
            xmlTemplate = new XmlDocument();
            using (XmlReader reader = xElement.CreateReader())
            {
                xmlTemplate.Load(reader);
            }

            setUpPolicySystemAdaptor.ValidatePolicyDSN(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);

            if (p_objXmlOut != null && p_objXmlOut.SelectSingleNode("//dsnmessage") != null && p_objXmlOut.SelectSingleNode("//connkey") != null)
            {
                validationTemplateModel.DsnMessage = ((System.Xml.XmlElement)p_objXmlOut.SelectSingleNode("//dsnmessage")).GetAttribute("message");
                validationTemplateModel.ConnectionString = RMCryptography.EncryptString(p_objXmlOut.SelectSingleNode("//connkey").InnerText);
                validationTemplateModel.IsError = ((System.Xml.XmlElement)p_objXmlOut.SelectSingleNode("//dsnmessage")).GetAttribute("iserror");
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return validationTemplateModel;
        }

        /// <summary>
        /// GetDsnDetailById.
        /// </summary>
        /// <param name="policySystemId">The policySystemId.</param>
        /// <param name="dsnType">The dsnType.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configJson">The configJson.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>PolicyInterface.</returns>
        internal static PolicyInterface GetDsnDetailById(string policySystemId, string dsnType, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            XmlDocument xmlTemplate;
            XmlDocument p_objXmlOut = new XmlDocument();
            PolicyInterface policyInterfaceResponse = new PolicyInterface();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetMessageTemplate(policySystemId, dsnType);
            setUpPolicySystemAdaptor.GetDsnDetailById(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);
            if (p_objXmlOut != null && p_objXmlOut.SelectSingleNode("//PolicyInterface") != null)
            {
                policyInterfaceResponse = p_objXmlOut.SelectSingleNode("//PolicyInterface").OuterXml.DeserializeXML<PolicyInterface>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return policyInterfaceResponse;
        }

        /// <summary>
        /// GetVersionInfo.
        /// </summary>
        /// <param name="policySystemTypeCode">The policySystemTypeCode.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configJson">The configJson.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>Versions.</returns>
        internal static List<VersionMappingModel> GetVersionInfo(string policySystemTypeCode, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            XmlDocument xmlTemplate;
            Versions versionModel;
            XmlDocument p_objXmlOut = new XmlDocument();
            List<VersionMappingModel> versionslList = new List<VersionMappingModel>();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetVersionTemplate(policySystemTypeCode);
            setUpPolicySystemAdaptor.GetVersionInfo(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);
            if (p_objXmlOut != null && p_objXmlOut.SelectSingleNode("//Versions") != null)
            {
                versionModel = p_objXmlOut.SelectSingleNode("//Versions").OuterXml.DeserializeXML<Versions>();

                foreach (string versionMappingModel in versionModel.Version)
                {
                    versionslList.Add(new VersionMappingModel { Label = versionMappingModel, Value = versionMappingModel });
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return versionslList;
        }

        /// <summary>
        /// GetDriverList.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configJson">The configJson.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="securityAdaptor">The securityAdaptor.</param>
        /// <returns>PolicySystemAddDsnList.</returns>
        internal static DbDriverList GetDriverList(UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, ISecurityAdaptor securityAdaptor)
        {
            XmlDocument xmlTemplate;
            XmlDocument p_objXmlOut = new XmlDocument();
            DbDriverList dbDriverList = new DbDriverList();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetDataSourceTemplate();
            securityAdaptor.GetDriverList(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin, configJson, connectionStringKeys);
            if (p_objXmlOut != null && p_objXmlOut.SelectSingleNode("//displaycolumn") != null)
            {
                dbDriverList = p_objXmlOut.SelectSingleNode("//displaycolumn").OuterXml.DeserializeXML<DbDriverList>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return dbDriverList;
        }

        /// <summary>
        /// GetMessageTemplateForSave.
        /// </summary>
        /// <param name="policySystemModel">The policySystemModel.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForSave(PolicySystemModel policySystemModel)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Call><Function>");
            sXml = sXml.Append("</Function></Call><Document><PolicyInterface><FunctionToCall/><PolicySys>");
            sXml = sXml.Append("<PolicySysName>" + System.Web.HttpUtility.HtmlEncode(policySystemModel.PolicySysName) + "</PolicySysName>");
            sXml = sXml.Append("<MappingTablePrefix>" + policySystemModel.MappingTablePrefix + "</MappingTablePrefix>");
            sXml = sXml.Append("<Domain>" + policySystemModel.Domain + "</Domain>");
            sXml = sXml.Append("<License>" + policySystemModel.License + "</License>");
            sXml = sXml.Append("<Proxy>" + policySystemModel.Proxy + "</Proxy>");
            sXml = sXml.Append("<UserName>" + policySystemModel.UserName + "</UserName>");
            sXml = sXml.Append("<Password>" + policySystemModel.Password + "</Password>");
            sXml = sXml.Append("<URLParam>" + policySystemModel.URLParam + "</URLParam>");
            sXml = sXml.Append("<FinancialUpdate>" + policySystemModel.FinancialUpdate + "</FinancialUpdate>");
            sXml = sXml.Append("<UsePointAPI>" + policySystemModel.UsePointAPI + "</UsePointAPI>");
            sXml = sXml.Append("<UsePointAPIURL>" + policySystemModel.PointAPIURL + "</UsePointAPIURL>");
            sXml = sXml.Append("<DefaultPolicy>" + policySystemModel.DefaultPolicy + "</DefaultPolicy>");
            sXml = sXml.Append("<SetResBalToZero>" + policySystemModel.SetResBalToZero + "</SetResBalToZero>");
            sXml = sXml.Append("<DefaultUploadFlag>" + policySystemModel.DefaultUploadFlag + "</DefaultUploadFlag>");
            sXml = sXml.Append("<DefaultAdd>" + policySystemModel.DefaultAdd + "</DefaultAdd>");
            sXml = sXml.Append("<DefaultState>" + policySystemModel.DefaultState + "</DefaultState>");
            sXml = sXml.Append("<DownloadCovgDefault>" + policySystemModel.DownloadCovgDefault + "</DownloadCovgDefault>");
            sXml = sXml.Append("<policysystemid>" + policySystemModel.PolicySystemId + "</policysystemid>");
            sXml = sXml.Append("<PolicySystemType codeid='" + policySystemModel.PolicySystemTypeCode.Id + "' >" + policySystemModel.PolicySystemType + "</PolicySystemType>");
            sXml = sXml.Append("<TargetDatabase>" + policySystemModel.TargetDatabase + "</TargetDatabase>");
            sXml = sXml.Append("<ClientFileFlag>" + policySystemModel.ClientFileFlag + " </ClientFileFlag>");
            sXml = sXml.Append("<Version>" + policySystemModel.Version + "</Version>");
            sXml = sXml.Append("<Versions Type='" + policySystemModel.PolicySystemType + "'></Versions>");
            sXml = sXml.Append("<UseRMAUserForCFW>" + policySystemModel.UseRMAUserForCFW + "</UseRMAUserForCFW>");
            sXml = sXml.Append("<CFWUserName>" + policySystemModel.CFWUserName + "</CFWUserName>");
            sXml = sXml.Append("<CFWUserPassword>" + policySystemModel.CFWUserPassword + "</CFWUserPassword>");
            sXml = sXml.Append("<PointURL>" + policySystemModel.PointURL + "</PointURL>");
            sXml = sXml.Append("<LocCompny>" + policySystemModel.LocCompny + "</LocCompny>");
            sXml = sXml.Append("<MasterCompany>" + policySystemModel.MasterCompany + "</MasterCompany>");
            sXml = sXml.Append("<BusinessEntities>" + policySystemModel.BusinessEntity + "</BusinessEntities>");
            sXml = sXml.Append("<MajorPerils>" + policySystemModel.MajorPeril + "</MajorPerils>");
            sXml = sXml.Append("<IntertestList>" + policySystemModel.InterestList + "</IntertestList>");
            sXml = sXml.Append("<DataDSNConnStr>" + policySystemModel.DataDSNConnStr + "</DataDSNConnStr>");
            sXml = sXml.Append("<ClientDSNConnStr>" + policySystemModel.ClientDSNConnStr + "</ClientDSNConnStr>");
            sXml = sXml.Append("<StagingConn>" + policySystemModel.StagingConn + "</StagingConn>");
            sXml = sXml.Append("<DataDriverNm></DataDriverNm>");
            sXml = sXml.Append("<DataServerNm></DataServerNm>");
            sXml = sXml.Append("<DataLibraryList></DataLibraryList>");
            sXml = sXml.Append("<DataDSN></DataDSN>");
            sXml = sXml.Append("<DataDSNUser></DataDSNUser>");
            sXml = sXml.Append("<DataDSNPwd></DataDSNPwd>");
            sXml = sXml.Append("<WSSearchURL>" + policySystemModel.WSSearchURL + "</WSSearchURL>");
            sXml = sXml.Append("<WSInquiryURL>" + policySystemModel.WSInquiryURL + "</WSInquiryURL>");
            sXml = sXml.Append("<CASServerURL>" + policySystemModel.CASServerURL + "</CASServerURL>");
            sXml = sXml.Append("<CASServiceURL>" + policySystemModel.CASServiceURL + "</CASServiceURL>");
            sXml = sXml.Append("<CyberRegion>" + policySystemModel.Region + "</CyberRegion>");
            sXml = sXml.Append("<CyberMasterCompany>" + policySystemModel.CyberMasterCompany + "</CyberMasterCompany>");
            sXml = sXml.Append("<SearchUserName>" + policySystemModel.SearchUserName + "</SearchUserName>");
            sXml = sXml.Append("<SearchPassword>" + policySystemModel.SearchPassword + "</SearchPassword>");
            sXml = sXml.Append("<SearchUserDomain>" + policySystemModel.SearchUserDomain + "</SearchUserDomain>");
            sXml = sXml.Append("<SearchInstance>" + policySystemModel.SearchInstance + "</SearchInstance>");
            sXml = sXml.Append("<InquiryUserName>" + policySystemModel.InquiryUserName + "</InquiryUserName>");
            sXml = sXml.Append("<InquiryPassword>" + policySystemModel.InquiryPassword + "</InquiryPassword>");
            if (policySystemModel.CSAValueType != null)
            {
                sXml = sXml.Append("<CSAValueType codeid='" + policySystemModel.CSAValueType.Id + "' >" + policySystemModel.CSAValueType.Desc + "</CSAValueType>");
            }
            else
            {
                sXml = sXml.Append("<CSAValueType codeid='' ></CSAValueType>");
            }

            sXml = sXml.Append("<UpdatePolicyEntities>" + policySystemModel.UpdatePolicyEntities + "</UpdatePolicyEntities>");
            if (!string.IsNullOrEmpty(policySystemModel.AddConfig) && policySystemModel.AddConfig.Equals("true"))
            {
                sXml = AddUploadConfigData(policySystemModel, sXml);

                if (string.IsNullOrEmpty(policySystemModel.Payee2inPMSPAP00))
                {
                    sXml = sXml.Append("<Payee2inPMSPAP00>0</Payee2inPMSPAP00>");
                }
                else
                {
                    sXml = sXml.Append("<Payee2inPMSPAP00>" + policySystemModel.Payee2inPMSPAP00 + "</Payee2inPMSPAP00>");
                }
            }
            else
            {
                sXml = sXml.Append("<DefaultClmOffice></DefaultClmOffice>");
                sXml = sXml.Append("<DefaultExaminer></DefaultExaminer>");
                sXml = sXml.Append("<DefaultExaminerCD></DefaultExaminerCD>");
                sXml = sXml.Append("<DefaultAdjustor></DefaultAdjustor>");
                sXml = sXml.Append("<EntryInPMSP0000For></EntryInPMSP0000For>");
                sXml = sXml.Append("<Adjustor></Adjustor>");
                sXml = sXml.Append("<ClmOffice></ClmOffice>");
                sXml = sXml.Append("<Examiner></Examiner>");
                sXml = sXml.Append("<ExaminerCD></ExaminerCD>");
                sXml = sXml.Append("<ExemptClaimId></ExemptClaimId>");
                sXml = sXml.Append("<UploadVoucher></UploadVoucher>");
                sXml = sXml.Append("<Payee2inPMSPAP00></Payee2inPMSPAP00>");
            }

            sXml = sXml.Append("<RealTimeUpload> " + policySystemModel.RealTimeUpload + "</RealTimeUpload>");
            sXml = sXml.Append("<UploadServiceUrl>" + policySystemModel.UploadServiceUrl + "</UploadServiceUrl>");
            sXml = sXml.Append("</PolicySys></PolicyInterface></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());

            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForScheduling.
        /// </summary>
        /// <param name="selectedRowId">The selectedRowId.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForScheduling(string selectedRowId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XElement oTemplate = XElement.Parse(@"            
                <Message>           
                <Call>
                    <Function></Function>
                </Call>
                <Document>
                    <Details>
					    <IntervalType>1</IntervalType> 
                        <IntervalTypeId>1</IntervalTypeId>
                        <Interval>1</Interval> 
                        <TaskTypeText>Policy System Update</TaskTypeText> 
                        <ScheduleTypeText>Periodically</ScheduleTypeText> 
                        <TaskType>9</TaskType> 
                        <TaskNameLabel>Policy System Update</TaskNameLabel>
                        <TaskName>Policy System Update</TaskName>
                        <ScheduleType></ScheduleType> 
                        <Time>" + DateTime.Now.Add(TimeSpan.FromMinutes(5.0)).ToString("HH: mm") + @" </Time> 
                        <Date>" + DateTime.Now.ToShortDateString() + @" </Date>
                        <bParams /> 
                        <Arguments /> 
                        <UserArguments /> 
                        <ZeroBasedFinHist /> 
                        <ClaimBasedFinHist /> 
                        <EventBasedFinHist /> 
                        <RecreateFinHist /> 
                        <BillingOption /> 
                        <PolicySystems>" + selectedRowId + @"</PolicySystems>
                        <IsDataIntegratorTask>-1</IsDataIntegratorTask>
                        <SystemModuleName>PolicySystemUpdate</SystemModuleName>
                        <dtActivity/>
                    </Details>
                </Document>
            </Message>        
            ");
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetMessageTemplateForDeleting.
        /// </summary>
        /// <param name="selectedRowId">The selectedRowId.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplateForDeleting(string selectedRowId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XElement oTemplate = XElement.Parse(@"            
                <Message>               
                <Call>
                    <Function></Function>
                </Call>
                <Document>
                    <Details>					     
                        <PolicySystems>" + selectedRowId + @"</PolicySystems>                        
                    </Details>
                </Document>
            </Message>        
            ");
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetXMLForPasswordUpdate.
        /// </summary>
        /// <param name="selectedRowId">The selectedRowId. </param>
        /// <param name="newPassword"> The newPassword.</param>
        /// <returns> XmlDocument. </returns>
        internal static XmlDocument GetXMLForPasswordUpdate(string selectedRowId, string newPassword)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Call><Function>");
            sXml = sXml.Append("</Function></Call><Document><PolicyInterface><FunctionToCall/><PolicySys><ChangePassword>");
            sXml = sXml.Append("<NewPassword>" + newPassword + "</NewPassword>");
            sXml = sXml.Append("<policysystemid>" + selectedRowId + "</policysystemid>");
            sXml = sXml.Append("</ChangePassword></PolicySys></PolicyInterface></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetDataSourceValidationTemplate.
        /// </summary>
        /// <returns> XElement. </returns>
        internal static XElement GetDataSourceValidationTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
            <Message>
                <Authorization>45990435-011c-4789-ad28-8a2c95bae261</Authorization> 
                <Call>
                    <Function>SetUpPolicySystemAdaptor.ValidatePolicyDSN</Function> 
                </Call>
                <Document>
                    <form class='10pt' name='dsnwizardprocesslogin' title='DSN Wizard'>
                    <dsnmessage iserror='' message='' mode=''>
                        <group name='UserSettings' title='Please Enter Necessary Data to Connect to Database'>
                        </group>
                    </dsnmessage>
                    <keys>
                        <DBkey>
                            <displaycolumn>
                                  <control name='hdnPolicySystemId' type='hidden' value='' /> 
                          </displaycolumn>
                        </DBkey>
                        <loginkey /> 
                        <loginscreenkeys>
                              <inputdrivername></inputdrivername>
                              <inputservername></inputservername> 
                              <inputdatabasename></inputdatabasename> 
                              <inputlibrarylist></inputlibrarylist>
                              <inputloginuser></inputloginuser> 
                              <inputpassword></inputpassword> 
                              <dsntype></dsntype>
                        </loginscreenkeys>
                        <resultkeys>
                            <connkey /> 
                        </resultkeys>
                    </keys>
                </form>
            </Document>
        </Message>

        
            ");
            return oTemplate;
        }

        /// <summary>
        /// FillDataSourceValidationTemplate.
        /// </summary>
        /// <param name="oMessageElement">The oMessageElement. </param>
        /// <param name="validationTemplateModel"> The validationTemplateModel.</param>
        internal static void FillDataSourceValidationTemplate(XElement oMessageElement, ValidationTemplateModel validationTemplateModel)
        {
            XElement oElement;
            oElement = oMessageElement.XPathSelectElement("./Document/form/keys/loginscreenkeys/inputservername");
            if (oElement != null)
            {
                oElement.Value = validationTemplateModel.DataServerNm;
            }

            oElement = oMessageElement.XPathSelectElement("./Document/form/keys/loginscreenkeys/dsntype");
            if (oElement != null)
            {
                oElement.Value = validationTemplateModel.DsnType;
            }

            oElement = oMessageElement.XPathSelectElement("./Document/form/keys/loginscreenkeys/inputdatabasename");
            if (oElement != null)
            {
                oElement.Value = validationTemplateModel.DataDSN;
            }

            oElement = oMessageElement.XPathSelectElement("./Document/form/keys/loginscreenkeys/inputlibrarylist");
            if (oElement != null)
            {
                oElement.Value = validationTemplateModel.DataLibraryList;
            }

            oElement = oMessageElement.XPathSelectElement("./Document/form/keys/loginscreenkeys/inputloginuser");
            if (oElement != null)
            {
                oElement.Value = validationTemplateModel.DataDSNUser;
            }

            oElement = oMessageElement.XPathSelectElement("./Document/form/keys/loginscreenkeys/inputpassword");
            if (oElement != null)
            {
                oElement.Value = validationTemplateModel.DataDSNPwd;
            }

            oElement = oMessageElement.XPathSelectElement("./Document/form/keys/loginscreenkeys/inputdrivername");
            if (oElement != null)
            {
                oElement.Value = validationTemplateModel.DataDriverNm;
            }

            oElement = oMessageElement.XPathSelectElement("./Document/form/keys/DBkey/displaycolumn/control[@name='hdnPolicySystemId']");
            if (oElement != null)
            {
                oElement.Attribute("value").Value = validationTemplateModel.PolicySystemId;
            }
        }

        /// <summary>
        /// GetMessageTemplate.
        /// </summary>
        /// <param name="policySystemId">The policySystemId.</param>
        /// <param name="dsnType">The dsnType.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetMessageTemplate(string policySystemId, string dsnType)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            if (!string.IsNullOrEmpty(policySystemId))
            {
                StringBuilder sXml = new StringBuilder("<Message>");
                sXml = sXml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
                sXml = sXml.Append("<Call><Function>");
                sXml = sXml.Append("SetUpPolicySystemAdaptor.GetById");
                sXml = sXml.Append("</Function></Call><Document><PolicyInterface><FunctionToCall/><PolicySys>");
                sXml = sXml.Append("<PolicySysName></PolicySysName>");
                sXml = sXml.Append("<MappingTablePrefix></MappingTablePrefix>");
                sXml = sXml.Append("<Domain></Domain>");
                sXml = sXml.Append("<License></License>");
                sXml = sXml.Append("<Proxy></Proxy>");
                sXml = sXml.Append("<UserName></UserName>");
                sXml = sXml.Append("<Password></Password>");
                sXml = sXml.Append("<URLParam></URLParam>");
                sXml = sXml.Append("<FinancialUpdate></FinancialUpdate>");
                sXml = sXml.Append("<RealTimeUpload></RealTimeUpload>");
                sXml = sXml.Append("<DefaultPolicy></DefaultPolicy>");
                sXml = sXml.Append("<SetResBalToZero></SetResBalToZero>");
                sXml = sXml.Append("<DefaultUploadFlag></DefaultUploadFlag>");
                sXml = sXml.Append("<DefaultAdd></DefaultAdd>");
                sXml = sXml.Append("<DefaultState></DefaultState>");
                sXml = sXml.Append("<DownloadCovgDefault></DownloadCovgDefault>");
                sXml = sXml.Append("<policysystemid>" + policySystemId + "</policysystemid>");
                sXml = sXml.Append("<PolicySystemType codeid='' ></PolicySystemType>");
                sXml = sXml.Append("<TargetDatabase></TargetDatabase>");
                sXml = sXml.Append("<ClientFileFlag></ClientFileFlag>");
                sXml = sXml.Append("<Version> </Version>");
                sXml = sXml.Append("<Versions Type=''></Versions>");
                sXml = sXml.Append("<UseRMAUserForCFW></UseRMAUserForCFW>");
                sXml = sXml.Append("<CFWUserName></CFWUserName>");
                sXml = sXml.Append("<CFWUserPassword></CFWUserPassword>");
                sXml = sXml.Append("<PointURL></PointURL>");
                sXml = sXml.Append("<UsePointAPI></UsePointAPI>");
                sXml = sXml.Append("<UsePointAPIURL></UsePointAPIURL>");
                sXml = sXml.Append("<LocCompny></LocCompny>");
                sXml = sXml.Append("<MasterCompany></MasterCompany>");
                sXml = sXml.Append("<BusinessEntities></BusinessEntities>");
                sXml = sXml.Append("<MajorPerils></MajorPerils>");
                sXml = sXml.Append("<IntertestList></IntertestList>");
                sXml = sXml.Append("<DataDSNConnStr></DataDSNConnStr>");
                sXml = sXml.Append("<ClientDSNConnStr></ClientDSNConnStr>");
                sXml = sXml.Append("<StagingConn></StagingConn>");
                sXml = sXml.Append("<DSNType>" + dsnType + "</DSNType>");
                sXml = sXml.Append("<DataDriverNm></DataDriverNm>");
                sXml = sXml.Append("<DataServerNm></DataServerNm>");
                sXml = sXml.Append("<DataLibraryList></DataLibraryList>");
                sXml = sXml.Append("<DataDSN></DataDSN>");
                sXml = sXml.Append("<DataDSNUser></DataDSNUser>");
                sXml = sXml.Append("<DataDSNPwd></DataDSNPwd>");
                sXml = sXml.Append("</PolicySys></PolicyInterface></Document></Message>");
                XElement oTemplate = XElement.Parse(sXml.ToString());
                using (XmlReader reader = oTemplate.CreateReader())
                {
                    xmlNodeDoc.Load(reader);
                }

                return xmlNodeDoc;
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetVersionTemplate.
        /// </summary>
        /// <param name="policySystemTypeCode">The policySystemTypeCode.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetVersionTemplate(string policySystemTypeCode)
        {
            string sPolSysTypeCode = "0";
            XmlDocument xmlNodeDoc = new XmlDocument();
            if (!string.IsNullOrEmpty(policySystemTypeCode))
            {
                sPolSysTypeCode = policySystemTypeCode;
            }

            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            sXml = sXml.Append("<Call><Function>");
            sXml = sXml.Append("SetUpPolicySystemAdaptor.GetVersionInfo");
            sXml = sXml.Append("</Function></Call><Document><PolicyInterface><FunctionToCall/><PolicySys>");
            sXml = sXml.Append("<Versions Type='" + sPolSysTypeCode + "'></Versions>");
            sXml = sXml.Append("</PolicySys></PolicyInterface></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// CWS request for fetching database driver's information.
        /// </summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetDataSourceTemplate()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XElement oTemplate = XElement.Parse(@"
            <Message>
              <Authorization>1f5c22e4-6909-49bb-b541-061e650a5d79</Authorization> 
              <Call>
                  <Function>SecurityAdaptor.GetXMLData</Function> 
              </Call>
              <Document>
                  <form class='10pt' name='ODBCDrivers' title='ODBCDrivers'>
                      <groupDB name='dsnwizard' title='Select the ODBC Driver for the Database you want to connect to: For Microsoft Access clients, you need to use predefined ODBC Datasources.'>
                          <displaycolumn>
                              <control checked='' name='optservers' title='' type='radioDB' value='' page='PolicySystemAddDSN' /> 
                              <control checked='' name='optDSNs' type='radioDB' value='' />
                              <control name='chkDSN' onclick='chkDSNWizard()' title='' type='checkbox' /> 
                              <control name='txtLabel' title='Use Secure DSN Login' type='textlabel'>Use Predefined ODBC Datasource to Connect to Database</control> 
                              <control name='hdAction' type='hidden' value='' /> 
                              <control name='hdView' type='hidden' value='' /> 
                              <control name='hdInvokedFrom' type='hidden' value='' /> 
                              <control name='hdEditDsnId' type='hidden' value='' /> 
                          </displaycolumn>
                      </groupDB>
                      <EditDsnKeys>
                          <control name='inputServerName' title='Server Name' type='text' /> 
                          <control name='inputDatabaseName' title='Database Name' type='text' /> 
                          <control name='inputLogin' title='Login User Name' type='text' /> 
                          <control name='inputPassword' title='Login Password' type='text' /> 
                          <control name='inputDatasourcename' title='Login Password' type='text' /> 
                          <control name='chkAddParams' title='Login Password' type='text' /> 
                          <control name='txtAreaAddParams' title='Login Password' type='text' value='' /> 
                      </EditDsnKeys>
                 </form>
              </Document>
             </Message>
        
            ");
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        private static StringBuilder AddUploadConfigData(PolicySystemModel policySystemModel, StringBuilder sXml)
        {
            if (string.IsNullOrEmpty(policySystemModel.DefaultClmOffice))
            {
                sXml = sXml.Append("<DefaultClmOffice>0</DefaultClmOffice>");
            }
            else
            {
                sXml = sXml.Append("<DefaultClmOffice>" + policySystemModel.DefaultClmOffice + "</DefaultClmOffice>");
            }

            if (string.IsNullOrEmpty(policySystemModel.DefaultExaminer))
            {
                sXml = sXml.Append("<DefaultExaminer>0</DefaultExaminer>");
            }
            else
            {
                sXml = sXml.Append("<DefaultExaminer>" + policySystemModel.DefaultExaminer + "</DefaultExaminer>");
            }

            if (string.IsNullOrEmpty(policySystemModel.DefaultExaminerCD))
            {
                sXml = sXml.Append("<DefaultExaminerCD>0</DefaultExaminerCD>");
            }
            else
            {
                sXml = sXml.Append("<DefaultExaminerCD>" + policySystemModel.DefaultExaminerCD + "</DefaultExaminerCD>");
            }

            if (string.IsNullOrEmpty(policySystemModel.DefaultAdjustor))
            {
                sXml = sXml.Append("<DefaultAdjustor>0</DefaultAdjustor>");
            }
            else
            {
                sXml = sXml.Append("<DefaultAdjustor>" + policySystemModel.DefaultAdjustor + "</DefaultAdjustor>");
            }

            if (string.IsNullOrEmpty(policySystemModel.EntryInPMSP0000For))
            {
                sXml = sXml.Append("<EntryInPMSP0000For>0</EntryInPMSP0000For>");
            }
            else
            {
                sXml = sXml.Append("<EntryInPMSP0000For>" + policySystemModel.EntryInPMSP0000For + "</EntryInPMSP0000For>");
            }

            sXml = sXml.Append("<Adjustor>" + policySystemModel.Adjustor + "</Adjustor>");
            sXml = sXml.Append("<ClmOffice>" + policySystemModel.ClmOffice + "</ClmOffice>");
            sXml = sXml.Append("<Examiner>" + policySystemModel.Examiner + "</Examiner>");
            sXml = sXml.Append("<ExaminerCD>" + policySystemModel.ExaminerCD + "</ExaminerCD>");
            if (string.IsNullOrEmpty(policySystemModel.ExemptClaimId))
            {
                sXml = sXml.Append("<ExemptClaimId>0</ExemptClaimId>");
            }
            else
            {
                sXml = sXml.Append("<ExemptClaimId>" + policySystemModel.ExemptClaimId + "</ExemptClaimId>");
            }

            if (string.IsNullOrEmpty(policySystemModel.UploadVoucher))
            {
                sXml = sXml.Append("<UploadVoucher>0</UploadVoucher>");
            }
            else
            {
                sXml = sXml.Append("<UploadVoucher>" + policySystemModel.UploadVoucher + "</UploadVoucher>");
            }

            return sXml;
        }
    }
}
