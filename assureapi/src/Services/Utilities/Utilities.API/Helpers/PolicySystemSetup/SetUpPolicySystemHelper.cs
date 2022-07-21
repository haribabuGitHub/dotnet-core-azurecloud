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
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Claims.Security.Encryption;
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
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <param name="pageSize">The pageSize.</param>
        /// <param name="pageNumber">The pageNumber.</param>
        /// <returns>Policy System Setup List.</returns>
        internal static PolicySystemList GetPolicySystemList(int policySystemId, UserLogin objUserLogin, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor, int pageSize, int pageNumber)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            PolicySystemList policySystemListResponse = setUpPolicySystemAdaptor.GetPolicySystemList(policySystemId, ref businessAdaptorErrors, objUserLogin, pageSize, pageNumber);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (policySystemListResponse != null && policySystemListResponse.PolicySystemSetupList != null)
            {
                foreach (PolicySystemModel objPolicySystemModel in policySystemListResponse.PolicySystemSetupList)
                {
                    using LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings);
                    UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
                    objUtilitiesHelper.SetCodeInfo(objPolicySystemModel.PolicySystemTypeCode, objCache);
                    objUtilitiesHelper.SetCodeInfo(objPolicySystemModel.CSAValueType, objCache);
                }
            }

            return policySystemListResponse;
        }

        /// <summary>
        /// RefreshPolicySystems.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool RefreshPolicySystems(UserLogin objUserLogin, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            bool bResult;

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            bResult = setUpPolicySystemAdaptor.RefreshPolicySystems(ref businessAdaptorErrors, objUserLogin);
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
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool Delete(int policySysId, UserLogin objUserLogin, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            setUpPolicySystemAdaptor.Delete(policySysId, ref businessAdaptorErrors, objUserLogin);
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
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool Save(ref int policySystemId, PolicySystemModel policySystemModel, UserLogin objUserLogin, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            bool returnStatus;
            XmlDocument xmlTemplate;
            policySystemId = 0;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetMessageTemplateForSave(policySystemModel);
            returnStatus = setUpPolicySystemAdaptor.Save(ref policySystemId, xmlTemplate, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (returnStatus)
            {
                policySystemModel.SelectedRowID = policySystemModel.PolicySystemId;

                if (policySystemModel.RealTimeUpload == "-1")
                {
                    xmlTemplate = SetUpPolicySystemHelper.GetMessageTemplateForScheduling(policySystemModel.SelectedRowID);
                    setUpPolicySystemAdaptor.ScheduleTask(xmlTemplate, ref businessAdaptorErrors, objUserLogin);
                }
                else if (!policySystemModel.FinancialUpdate || policySystemModel.BatchFinancial == "0")
                {
                    xmlTemplate = SetUpPolicySystemHelper.GetMessageTemplateForDeleting(policySystemModel.SelectedRowID);
                    setUpPolicySystemAdaptor.DeleteTask(xmlTemplate, ref businessAdaptorErrors, objUserLogin);
                }
            }

            return returnStatus;
        }

        /// <summary>
        /// UpdatePassword.
        /// </summary>
        /// <param name="policySystemModel">The policySystemModel.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool UpdatePassword(PolicySystemModel policySystemModel, UserLogin objUserLogin, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            XmlDocument xmlTemplate;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetXMLForPasswordUpdate(policySystemModel.PolicySystemId, policySystemModel.NewPassword);
            setUpPolicySystemAdaptor.UpdatePassword(xmlTemplate, ref businessAdaptorErrors, objUserLogin);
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
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>bool.</returns>
        internal static ValidationTemplateModel ValidatePolicyDsn(ValidationTemplateModel validationTemplateModel, UserLogin objUserLogin, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            XmlDocument xmlTemplate;
            XmlDocument p_objXmlOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetDataSourceValidationTemplate(validationTemplateModel);

            setUpPolicySystemAdaptor.ValidatePolicyDSN(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (p_objXmlOut != null && p_objXmlOut.SelectSingleNode("//dsnmessage") != null && p_objXmlOut.SelectSingleNode("//connkey") != null)
            {
                validationTemplateModel.DsnMessage = ((System.Xml.XmlElement)p_objXmlOut.SelectSingleNode("//dsnmessage")).GetAttribute("message");
                validationTemplateModel.ConnectionString = RMCryptography.EncryptString(p_objXmlOut.SelectSingleNode("//connkey").InnerText);
                validationTemplateModel.IsError = ((System.Xml.XmlElement)p_objXmlOut.SelectSingleNode("//dsnmessage")).GetAttribute("iserror");
            }

            return validationTemplateModel;
        }

        /// <summary>
        /// GetDsnDetailById.
        /// </summary>
        /// <param name="policySystemId">The policySystemId.</param>
        /// <param name="dsnType">The dsnType.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>PolicyInterface.</returns>
        internal static PolicyInterface GetDsnDetailById(string policySystemId, string dsnType, UserLogin objUserLogin, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            XmlDocument xmlTemplate;
            XmlDocument p_objXmlOut = new XmlDocument();
            PolicyInterface policyInterfaceResponse = new PolicyInterface();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetMessageTemplate(policySystemId, dsnType);
            setUpPolicySystemAdaptor.GetDsnDetailById(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (p_objXmlOut != null && p_objXmlOut.SelectSingleNode("//PolicyInterface") != null)
            {
                policyInterfaceResponse = p_objXmlOut.SelectSingleNode("//PolicyInterface").OuterXml.DeserializeXML<PolicyInterface>();
            }

            return policyInterfaceResponse;
        }

        /// <summary>
        /// GetVersionInfo.
        /// </summary>
        /// <param name="policySystemTypeCode">The policySystemTypeCode.</param>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="setUpPolicySystemAdaptor">The setUpPolicySystemAdaptor.</param>
        /// <returns>Versions.</returns>
        internal static List<VersionMappingModel> GetVersionInfo(string policySystemTypeCode, UserLogin objUserLogin, ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor)
        {
            XmlDocument xmlTemplate;
            Versions versionModel;
            XmlDocument p_objXmlOut = new XmlDocument();
            List<VersionMappingModel> versionslList = new List<VersionMappingModel>();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetVersionTemplate(policySystemTypeCode);
            setUpPolicySystemAdaptor.GetVersionInfo(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (p_objXmlOut != null && p_objXmlOut.SelectSingleNode("//Versions") != null)
            {
                versionModel = p_objXmlOut.SelectSingleNode("//Versions").OuterXml.DeserializeXML<Versions>();

                foreach (string versionMappingModel in versionModel.Version)
                {
                    versionslList.Add(new VersionMappingModel { Label = versionMappingModel, Value = versionMappingModel });
                }
            }

            return versionslList;
        }

        /// <summary>
        /// GetDriverList.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="securityAdaptor">The securityAdaptor.</param>
        /// <returns>PolicySystemAddDsnList.</returns>
        internal static DbDriverList GetDriverList(UserLogin objUserLogin, ISecurityAdaptor securityAdaptor)
        {
            XmlDocument xmlTemplate;
            XmlDocument p_objXmlOut = new XmlDocument();
            DbDriverList dbDriverList = new DbDriverList();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            xmlTemplate = SetUpPolicySystemHelper.GetDataSourceTemplate();
            securityAdaptor.GetDriverList(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (p_objXmlOut != null && p_objXmlOut.SelectSingleNode("//displaycolumn") != null)
            {
                dbDriverList = p_objXmlOut.SelectSingleNode("//displaycolumn").OuterXml.DeserializeXML<DbDriverList>();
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
            XmlDocument xmlNodeDoc;
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Call><Function>");
            sXml.Append("</Function></Call><Document><PolicyInterface><FunctionToCall/><PolicySys>");
            sXml.Append("<PolicySysName>" + System.Web.HttpUtility.HtmlEncode(policySystemModel.PolicySysName) + "</PolicySysName>");
            sXml.Append("<MappingTablePrefix>" + policySystemModel.MappingTablePrefix + "</MappingTablePrefix>");
            sXml.Append("<Domain>" + policySystemModel.Domain + "</Domain>");
            sXml.Append("<License>" + policySystemModel.License + "</License>");
            sXml.Append("<Proxy>" + policySystemModel.Proxy + "</Proxy>");
            sXml.Append("<UserName>" + policySystemModel.UserName + "</UserName>");
            sXml.Append("<Password>" + policySystemModel.Password + "</Password>");
            sXml.Append("<URLParam>" + policySystemModel.URLParam + "</URLParam>");
            sXml.Append("<FinancialUpdate>" + policySystemModel.FinancialUpdate + "</FinancialUpdate>");
            sXml.Append("<UsePointAPI>" + policySystemModel.UsePointAPI + "</UsePointAPI>");
            sXml.Append("<UsePointAPIURL>" + policySystemModel.PointAPIURL + "</UsePointAPIURL>");
            sXml.Append("<DefaultPolicy>" + policySystemModel.DefaultPolicy + "</DefaultPolicy>");
            sXml.Append("<SetResBalToZero>" + policySystemModel.SetResBalToZero + "</SetResBalToZero>");
            sXml.Append("<DefaultUploadFlag>" + policySystemModel.DefaultUploadFlag + "</DefaultUploadFlag>");
            sXml.Append("<DefaultAdd>" + policySystemModel.DefaultAdd + "</DefaultAdd>");
            sXml.Append("<DefaultState>" + policySystemModel.DefaultState + "</DefaultState>");
            sXml.Append("<DownloadCovgDefault>" + policySystemModel.DownloadCovgDefault + "</DownloadCovgDefault>");
            sXml.Append("<policysystemid>" + policySystemModel.PolicySystemId + "</policysystemid>");
            sXml.Append("<PolicySystemType codeid='" + policySystemModel.PolicySystemTypeCode.Id + "' >" + policySystemModel.PolicySystemType + "</PolicySystemType>");
            sXml.Append("<TargetDatabase>" + policySystemModel.TargetDatabase + "</TargetDatabase>");
            sXml.Append("<ClientFileFlag>" + policySystemModel.ClientFileFlag + " </ClientFileFlag>");
            sXml.Append("<Version>" + policySystemModel.Version + "</Version>");
            sXml.Append("<Versions Type='" + policySystemModel.PolicySystemType + "'></Versions>");
            sXml.Append("<UseRMAUserForCFW>" + policySystemModel.UseRMAUserForCFW + "</UseRMAUserForCFW>");
            sXml.Append("<CFWUserName>" + policySystemModel.CFWUserName + "</CFWUserName>");
            sXml.Append("<CFWUserPassword>" + policySystemModel.CFWUserPassword + "</CFWUserPassword>");
            sXml.Append("<PointURL>" + policySystemModel.PointURL + "</PointURL>");
            sXml.Append("<LocCompny>" + policySystemModel.LocCompny + "</LocCompny>");
            sXml.Append("<MasterCompany>" + policySystemModel.MasterCompany + "</MasterCompany>");
            sXml.Append("<BusinessEntities>" + policySystemModel.BusinessEntity + "</BusinessEntities>");
            sXml.Append("<MajorPerils>" + policySystemModel.MajorPeril + "</MajorPerils>");
            sXml.Append("<IntertestList>" + policySystemModel.InterestList + "</IntertestList>");
            sXml.Append("<DataDSNConnStr>" + policySystemModel.DataDSNConnStr + "</DataDSNConnStr>");
            sXml.Append("<ClientDSNConnStr>" + policySystemModel.ClientDSNConnStr + "</ClientDSNConnStr>");
            sXml.Append("<StagingConn>" + policySystemModel.StagingConn + "</StagingConn>");
            sXml.Append("<DataDriverNm></DataDriverNm>");
            sXml.Append("<DataServerNm></DataServerNm>");
            sXml.Append("<DataLibraryList></DataLibraryList>");
            sXml.Append("<DataDSN></DataDSN>");
            sXml.Append("<DataDSNUser></DataDSNUser>");
            sXml.Append("<DataDSNPwd></DataDSNPwd>");
            sXml.Append("<WSSearchURL>" + policySystemModel.WSSearchURL + "</WSSearchURL>");
            sXml.Append("<WSInquiryURL>" + policySystemModel.WSInquiryURL + "</WSInquiryURL>");
            sXml.Append("<CASServerURL>" + policySystemModel.CASServerURL + "</CASServerURL>");
            sXml.Append("<CASServiceURL>" + policySystemModel.CASServiceURL + "</CASServiceURL>");
            sXml.Append("<CyberRegion>" + policySystemModel.Region + "</CyberRegion>");
            sXml.Append("<CyberMasterCompany>" + policySystemModel.CyberMasterCompany + "</CyberMasterCompany>");
            sXml.Append("<SearchUserName>" + policySystemModel.SearchUserName + "</SearchUserName>");
            sXml.Append("<SearchPassword>" + policySystemModel.SearchPassword + "</SearchPassword>");
            sXml.Append("<SearchUserDomain>" + policySystemModel.SearchUserDomain + "</SearchUserDomain>");
            sXml.Append("<SearchInstance>" + policySystemModel.SearchInstance + "</SearchInstance>");
            sXml.Append("<InquiryUserName>" + policySystemModel.InquiryUserName + "</InquiryUserName>");
            sXml.Append("<InquiryPassword>" + policySystemModel.InquiryPassword + "</InquiryPassword>");
            if (policySystemModel.CSAValueType != null)
            {
                 sXml.Append("<CSAValueType codeid='" + policySystemModel.CSAValueType.Id + "' >" + policySystemModel.CSAValueType.Desc + "</CSAValueType>");
            }
            else
            {
                 sXml.Append("<CSAValueType codeid='' ></CSAValueType>");
            }

            sXml.Append("<UpdatePolicyEntities>" + policySystemModel.UpdatePolicyEntities + "</UpdatePolicyEntities>");
            if (!string.IsNullOrEmpty(policySystemModel.AddConfig) && policySystemModel.AddConfig.Equals("true"))
            {
                sXml = AddUploadConfigData(policySystemModel, sXml);

                if (string.IsNullOrEmpty(policySystemModel.Payee2inPMSPAP00))
                {
                    sXml.Append("<Payee2inPMSPAP00>0</Payee2inPMSPAP00>");
                }
                else
                {
                    sXml.Append("<Payee2inPMSPAP00>" + policySystemModel.Payee2inPMSPAP00 + "</Payee2inPMSPAP00>");
                }
            }
            else
            {
                sXml.Append("<DefaultClmOffice></DefaultClmOffice>");
                sXml.Append("<DefaultExaminer></DefaultExaminer>");
                sXml.Append("<DefaultExaminerCD></DefaultExaminerCD>");
                sXml.Append("<DefaultAdjustor></DefaultAdjustor>");
                sXml.Append("<EntryInPMSP0000For></EntryInPMSP0000For>");
                sXml.Append("<Adjustor></Adjustor>");
                sXml.Append("<ClmOffice></ClmOffice>");
                sXml.Append("<Examiner></Examiner>");
                sXml.Append("<ExaminerCD></ExaminerCD>");
                sXml.Append("<ExemptClaimId></ExemptClaimId>");
                sXml.Append("<UploadVoucher></UploadVoucher>");
                sXml.Append("<Payee2inPMSPAP00></Payee2inPMSPAP00>");
            }

            sXml.Append("<RealTimeUpload> " + policySystemModel.RealTimeUpload + "</RealTimeUpload>");
            sXml.Append("<UploadServiceUrl>" + policySystemModel.UploadServiceUrl + "</UploadServiceUrl>");
            sXml.Append("</PolicySys></PolicyInterface></Document></Message>");
            xmlNodeDoc = ReturnXmlDocument(sXml.ToString());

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
            XmlDocument xmlNodeDoc;
            string str = @"            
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
            ";

            xmlNodeDoc = ReturnXmlDocument(str);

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
            XmlDocument xmlNodeDoc;
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Call><Function>");
            sXml.Append("</Function></Call><Document><PolicyInterface><FunctionToCall/><PolicySys><ChangePassword>");
            sXml.Append("<NewPassword>" + newPassword + "</NewPassword>");
            sXml.Append("<policysystemid>" + selectedRowId + "</policysystemid>");
            sXml.Append("</ChangePassword></PolicySys></PolicyInterface></Document></Message>");

            xmlNodeDoc = ReturnXmlDocument(sXml.ToString());

            return xmlNodeDoc;
        }

        /// <summary>
        /// GetDataSourceValidationTemplate.
        /// </summary>
        /// <param name="validationTemplateModel">The validationTemplateModel. </param>
        /// <returns> XElement. </returns>
        internal static XmlDocument GetDataSourceValidationTemplate(ValidationTemplateModel validationTemplateModel)
        {
            XmlDocument xmlNodeDoc;
            string strXml = @"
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
                                  <control name='hdnPolicySystemId' type='hidden' value='" + validationTemplateModel.PolicySystemId + @"' /> 
                          </displaycolumn>
                        </DBkey>
                        <loginkey /> 
                        <loginscreenkeys>
                              <inputdrivername>" + validationTemplateModel.DataDriverNm + @"</inputdrivername>
                              <inputservername>" + validationTemplateModel.DataServerNm + @"</inputservername> 
                              <inputdatabasename>" + validationTemplateModel.DataDSN + @"</inputdatabasename> 
                              <inputlibrarylist>" + validationTemplateModel.DataLibraryList + @"</inputlibrarylist>
                              <inputloginuser>" + validationTemplateModel.DataDSNUser + @"</inputloginuser> 
                              <inputpassword>" + validationTemplateModel.DataDSNPwd + @"</inputpassword> 
                              <dsntype>" + validationTemplateModel.DsnType + @"</dsntype>
                        </loginscreenkeys>
                        <resultkeys>
                            <connkey /> 
                        </resultkeys>
                    </keys>
                </form>
            </Document>
        </Message>";

            xmlNodeDoc = ReturnXmlDocument(strXml);

            return xmlNodeDoc;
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
                sXml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
                sXml.Append("<Call><Function>");
                sXml.Append("SetUpPolicySystemAdaptor.GetById");
                sXml.Append("</Function></Call><Document><PolicyInterface><FunctionToCall/><PolicySys>");
                sXml.Append("<PolicySysName></PolicySysName>");
                sXml.Append("<MappingTablePrefix></MappingTablePrefix>");
                sXml.Append("<Domain></Domain>");
                sXml.Append("<License></License>");
                sXml.Append("<Proxy></Proxy>");
                sXml.Append("<UserName></UserName>");
                sXml.Append("<Password></Password>");
                sXml.Append("<URLParam></URLParam>");
                sXml.Append("<FinancialUpdate></FinancialUpdate>");
                sXml.Append("<RealTimeUpload></RealTimeUpload>");
                sXml.Append("<DefaultPolicy></DefaultPolicy>");
                sXml.Append("<SetResBalToZero></SetResBalToZero>");
                sXml.Append("<DefaultUploadFlag></DefaultUploadFlag>");
                sXml.Append("<DefaultAdd></DefaultAdd>");
                sXml.Append("<DefaultState></DefaultState>");
                sXml.Append("<DownloadCovgDefault></DownloadCovgDefault>");
                sXml.Append("<policysystemid>" + policySystemId + "</policysystemid>");
                sXml.Append("<PolicySystemType codeid='' ></PolicySystemType>");
                sXml.Append("<TargetDatabase></TargetDatabase>");
                sXml.Append("<ClientFileFlag></ClientFileFlag>");
                sXml.Append("<Version> </Version>");
                sXml.Append("<Versions Type=''></Versions>");
                sXml.Append("<UseRMAUserForCFW></UseRMAUserForCFW>");
                sXml.Append("<CFWUserName></CFWUserName>");
                sXml.Append("<CFWUserPassword></CFWUserPassword>");
                sXml.Append("<PointURL></PointURL>");
                sXml.Append("<UsePointAPI></UsePointAPI>");
                sXml.Append("<UsePointAPIURL></UsePointAPIURL>");
                sXml.Append("<LocCompny></LocCompny>");
                sXml.Append("<MasterCompany></MasterCompany>");
                sXml.Append("<BusinessEntities></BusinessEntities>");
                sXml.Append("<MajorPerils></MajorPerils>");
                sXml.Append("<IntertestList></IntertestList>");
                sXml.Append("<DataDSNConnStr></DataDSNConnStr>");
                sXml.Append("<ClientDSNConnStr></ClientDSNConnStr>");
                sXml.Append("<StagingConn></StagingConn>");
                sXml.Append("<DSNType>" + dsnType + "</DSNType>");
                sXml.Append("<DataDriverNm></DataDriverNm>");
                sXml.Append("<DataServerNm></DataServerNm>");
                sXml.Append("<DataLibraryList></DataLibraryList>");
                sXml.Append("<DataDSN></DataDSN>");
                sXml.Append("<DataDSNUser></DataDSNUser>");
                sXml.Append("<DataDSNPwd></DataDSNPwd>");
                sXml.Append("</PolicySys></PolicyInterface></Document></Message>");

                xmlNodeDoc = ReturnXmlDocument(sXml.ToString());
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
            XmlDocument xmlNodeDoc;
            if (!string.IsNullOrEmpty(policySystemTypeCode))
            {
                sPolSysTypeCode = policySystemTypeCode;
            }

            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            sXml.Append("<Call><Function>");
            sXml.Append("SetUpPolicySystemAdaptor.GetVersionInfo");
            sXml.Append("</Function></Call><Document><PolicyInterface><FunctionToCall/><PolicySys>");
            sXml.Append("<Versions Type='" + sPolSysTypeCode + "'></Versions>");
            sXml.Append("</PolicySys></PolicyInterface></Document></Message>");

            xmlNodeDoc = ReturnXmlDocument(sXml.ToString());

            return xmlNodeDoc;
        }

        /// <summary>
        /// CWS request for fetching database driver's information.
        /// </summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument GetDataSourceTemplate()
        {
            XmlDocument xmlNodeDoc;
            string strXml = @"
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
             </Message>";

            xmlNodeDoc = ReturnXmlDocument(strXml);

            return xmlNodeDoc;
        }

        private static StringBuilder AddUploadConfigData(PolicySystemModel policySystemModel, StringBuilder sXml)
        {
            if (string.IsNullOrEmpty(policySystemModel.DefaultClmOffice))
            {
                sXml.Append("<DefaultClmOffice>0</DefaultClmOffice>");
            }
            else
            {
                sXml.Append("<DefaultClmOffice>" + policySystemModel.DefaultClmOffice + "</DefaultClmOffice>");
            }

            if (string.IsNullOrEmpty(policySystemModel.DefaultExaminer))
            {
                sXml.Append("<DefaultExaminer>0</DefaultExaminer>");
            }
            else
            {
                sXml.Append("<DefaultExaminer>" + policySystemModel.DefaultExaminer + "</DefaultExaminer>");
            }

            if (string.IsNullOrEmpty(policySystemModel.DefaultExaminerCD))
            {
                sXml.Append("<DefaultExaminerCD>0</DefaultExaminerCD>");
            }
            else
            {
                sXml.Append("<DefaultExaminerCD>" + policySystemModel.DefaultExaminerCD + "</DefaultExaminerCD>");
            }

            if (string.IsNullOrEmpty(policySystemModel.DefaultAdjustor))
            {
                sXml.Append("<DefaultAdjustor>0</DefaultAdjustor>");
            }
            else
            {
                sXml.Append("<DefaultAdjustor>" + policySystemModel.DefaultAdjustor + "</DefaultAdjustor>");
            }

            if (string.IsNullOrEmpty(policySystemModel.EntryInPMSP0000For))
            {
                sXml.Append("<EntryInPMSP0000For>0</EntryInPMSP0000For>");
            }
            else
            {
                sXml.Append("<EntryInPMSP0000For>" + policySystemModel.EntryInPMSP0000For + "</EntryInPMSP0000For>");
            }

            sXml.Append("<Adjustor>" + policySystemModel.Adjustor + "</Adjustor>");
            sXml.Append("<ClmOffice>" + policySystemModel.ClmOffice + "</ClmOffice>");
            sXml.Append("<Examiner>" + policySystemModel.Examiner + "</Examiner>");
            sXml.Append("<ExaminerCD>" + policySystemModel.ExaminerCD + "</ExaminerCD>");
            if (string.IsNullOrEmpty(policySystemModel.ExemptClaimId))
            {
                sXml.Append("<ExemptClaimId>0</ExemptClaimId>");
            }
            else
            {
                sXml.Append("<ExemptClaimId>" + policySystemModel.ExemptClaimId + "</ExemptClaimId>");
            }

            if (string.IsNullOrEmpty(policySystemModel.UploadVoucher))
            {
                sXml.Append("<UploadVoucher>0</UploadVoucher>");
            }
            else
            {
                sXml.Append("<UploadVoucher>" + policySystemModel.UploadVoucher + "</UploadVoucher>");
            }

            return sXml;
        }

        private static XmlDocument ReturnXmlDocument(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return null;
            }

            XmlDocument document = new XmlDocument();
            document.LoadXml(data);
            return document;
        }
    }
}
