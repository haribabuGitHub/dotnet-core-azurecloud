// <copyright file="ThirdPartySetupController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml;
    using Claims.BusinessAdaptor.RMUtilities.Intefaces.ThirdPartySetup;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.ThirdPartySetup;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// ThirdPartySetupController.
    /// </summary>
    [Route("thirdpartysetup")]
    [ApiController]
    public class ThirdPartySetupController : NonFdmBaseController
    {
        /// <summary>
        /// ITPACodeMappingAdaptor.
        /// </summary>
#pragma warning disable S1450 // Private fields only used as local variables in methods should become local variables
        private ITPACodeMappingAdaptor tPACodeMapping;
#pragma warning restore S1450 // Private fields only used as local variables in methods should become local variables

        /// <summary>
        /// ProcessCodeMappingAdaptor.
        /// </summary>
#pragma warning disable S1450 // Private fields only used as local variables in methods should become local variables
        private ITPSProcessCodeMappingAdaptor processCodeMappingAdaptor;
#pragma warning restore S1450 // Private fields only used as local variables in methods should become local variables

        /// <summary>
        /// Initializes a new instance of the <see cref="ThirdPartySetupController"/> class.
        /// </summary>
        /// <param name="tPACodeMapping">tPACodeMapping.</param>
        /// <param name="processCodeMapping">processCodeMapping.</param>
        /// <param name="sharedServices">The shared Services.</param>
        /// <param name="logger">logger.</param>
        /// <param name="commonService">The commonService.</param>
        public ThirdPartySetupController(
            ITPACodeMappingAdaptor tPACodeMapping,
            ITPSProcessCodeMappingAdaptor processCodeMapping,
            ISharedServices sharedServices,
            ILogger<ThirdPartySetupController> logger,
            ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.tPACodeMapping = tPACodeMapping;
            this.processCodeMappingAdaptor = processCodeMapping;
        }

        /// <summary>
        /// ThirdPartyInterfaces.
        /// </summary>
        /// <returns>List of Available interfaces.</returns>
        [HttpGet]
        [Route("", Name = "thirdpartysetup_view")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult ThirdPartyInterfaces()
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForAllMappings();
                bool returnStatus = this.tPACodeMapping.GetAvailableProcess(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                TpaInterfaces tpaInterfaces = xmlDocumentOut.OuterXml.DeserializeXML<TpaInterfaces>();
                ListResponse<AvailableProcessList> listResponse = new ListResponse<AvailableProcessList>
                {
                    Links = new NavigationLinks(),
                };
                FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
                listResponse.Embedded = formatThirdPartyMappings.ProcessList(tpaInterfaces);
                listResponse.Options = this.CreateAccessLinks(string.Empty);
                return this.Ok(listResponse);
            }
            catch
            {
                return this.Ok(businessAdaptorErrors);
            }
        }

        /// <summary>
        /// ThirdPartyInterfaces.
        /// </summary>
        /// <param name="tpaInterface">Object tpaInterface.</param>
        /// <returns>List of Available interfaces.</returns>
        [HttpPost]
        [Route("", Name = "thirdpartysetup_update")]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult ThirdPartyInterfaces(TpaInterface tpaInterface)
        {
            XmlDocument xmlTemplate;
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForAdd(tpaInterface);
                bool returnStatus = this.tPACodeMapping.AddNewProcess(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (returnStatus)
                {
                    SuccessResponse successResponse = new SuccessResponse()
                    {
                        MsgStatus = new MsgStatus() { MsgStatusCd = "success" },
                    };
                    return this.Ok(successResponse);
                }
                else
                {
                    throw new RMAppException(this.Errors[0].ErrorDescription);
                }
            }
            catch
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }
        }

        /// <summary>
        /// ThirdPartyInterfaces.
        /// </summary>
        /// <param name="interfaceid">number interfaceid.</param>
        /// <returns>List of Available interfaces.</returns>
        [HttpDelete]
        [Route("{interfaceid:int}", Name = "removeinterfaces")]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult ThirdPartyInterfaces([FromRoute] int interfaceid)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForDeletion(interfaceid);
                bool returnStatus = this.tPACodeMapping.DeleteProcessMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (returnStatus)
                {
                    SuccessResponse successResponse = new SuccessResponse()
                    {
                        MsgStatus = new MsgStatus() { MsgStatusCd = "success" },
                    };
                    return this.Ok(successResponse);
                }
                else
                {
                    return this.Ok(businessAdaptorErrors);
                }
            }
            catch
            {
                return this.Ok(businessAdaptorErrors);
            }
        }

        /// <summary>
        /// ThirdPartyInterfaces.
        /// </summary>
        /// <param name="processId">number interfaceid.</param>
        /// <returns>List of Available interfaces.</returns>
        [HttpGet]
        [Route("processcodemapping/processid/{processId:int}", Name = "ProcessCodeMapping")]
        public IActionResult ProcessCodeMapping([FromRoute] int processId)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            try
            {
                TPAProcessCodeMapping tPAProcessCodeMapping = new TPAProcessCodeMapping();
                FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPSProcessCodeMappingAdaptor tPACodeMappingAdaptor = new TPSProcessCodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.processCodeMappingAdaptor = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForProcessName(processId);
                bool bReturnStatus = false;
                bool returnStatus = this.processCodeMappingAdaptor.GetProcessName(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (returnStatus)
                {
                    formatThirdPartyMappings.SetProcessTableName(xmlDocumentOut, ref tPAProcessCodeMapping);
                    xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForTableTypes();
                    xmlDocumentOut = new XmlDocument();
                    this.processCodeMappingAdaptor.GetTableDetails(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    formatThirdPartyMappings.FormatTablesDetails(xmlDocumentOut, ref tPAProcessCodeMapping);
                    xmlDocumentOut = new XmlDocument();
                    xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForTableMappings(processId);
                    bReturnStatus = this.processCodeMappingAdaptor.GetTableMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    if (bReturnStatus)
                    {
                        formatThirdPartyMappings.FormatProcessMappings(xmlDocumentOut, ref tPAProcessCodeMapping, this.Request, this.HttpContextAccessor, this.Configuration);
                    }
                }

                return this.Ok(tPAProcessCodeMapping);
            }
            catch
            {
                return this.Ok(businessAdaptorErrors);
            }
        }

        /// <summary>
        /// ThirdPartyInterfaces.
        /// </summary>
        /// <param name="processId">number interfaceid.</param>
        /// <param name="processcode">nprocesscode.</param>
        /// <returns>List of Available interfaces.</returns>
        [HttpDelete]
        [Route("processcodemapping/{processId:int}/processcode/{processcode:int}", Name = "RemoveCodeMapping")]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult RemoveCodeMapping([FromRoute] int processId, [FromRoute] int processcode)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            try
            {
                TPAProcessCodeMapping tPAProcessCodeMapping = new TPAProcessCodeMapping();
                FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPSProcessCodeMappingAdaptor tPACodeMappingAdaptor = new TPSProcessCodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.processCodeMappingAdaptor = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForDeletion(processId, processcode);
                bool returnStatus = this.processCodeMappingAdaptor.DeleteTableMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (returnStatus && businessAdaptorErrors.Count <= 0)
                {
                    return this.Ok(true);
                }
                else
                {
                    return this.Ok(false);
                }
            }
            catch
            {
                return this.Ok(businessAdaptorErrors);
            }
        }

        /// <summary>
        /// ThirdPartyInterfaces.
        /// </summary>
        /// <param name="processId">number interfaceid.</param>
        /// <param name="progessMappings">progessMappings.</param>
        /// <returns>List of Available interfaces.</returns>
        [HttpPost]
        [Route("processcodemapping/processid/{processId:int}", Name = "SaveTableCodeMapping")]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult AddTableCodeMapping([FromRoute] int processId, [FromBody] TPAProcessCodeMapping progessMappings)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            TPAProcessCodeMapping tPAProcessCodeMapping = new TPAProcessCodeMapping()
            {
                RMATableNameValue = progessMappings.RMATableNameValue,
                ProcessTableValue = progessMappings.ProcessTableValue,
            };
            try
            {
                FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPSProcessCodeMappingAdaptor tPACodeMappingAdaptor = new TPSProcessCodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.processCodeMappingAdaptor = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForAdd(processId, progessMappings);
                bool returnStatus = this.processCodeMappingAdaptor.AddNewTableMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (returnStatus)
                {
                    xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForProcessName(processId);
                    bool bReturnStatus = false;
                    returnStatus = this.processCodeMappingAdaptor.GetProcessName(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    if (returnStatus)
                    {
                        formatThirdPartyMappings.SetProcessTableName(xmlDocumentOut, ref tPAProcessCodeMapping);
                        xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForTableTypes();
                        xmlDocumentOut = new XmlDocument();
                        this.processCodeMappingAdaptor.GetTableDetails(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                        formatThirdPartyMappings.FormatTablesDetails(xmlDocumentOut, ref tPAProcessCodeMapping);
                        xmlDocumentOut = new XmlDocument();
                        xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForTableMappings(processId);
                        bReturnStatus = this.processCodeMappingAdaptor.GetTableMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                        if (bReturnStatus)
                        {
                            formatThirdPartyMappings.FormatProcessMappings(xmlDocumentOut, ref tPAProcessCodeMapping, this.Request, this.HttpContextAccessor, this.Configuration);
                        }
                    }

                    return this.Ok(tPAProcessCodeMapping);
                }
                else
                {
                    throw new RMAppException(this.Errors[0].ErrorDescription);
                }
            }
            catch
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }
        }

        /// <summary>
        /// ThirdPartyInterfaces.
        /// </summary>
        /// <returns>List of Available interfaces.</returns>
        [HttpGet]
        [Route("tpa", Name = "ThirdPartyCodeMapping")]
        public IActionResult ThirdPartyCodeMapping()
        {
            XmlDocument xmlTemplate;
            XmlDocument xmlDocumentOut = new XmlDocument();
            FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            ThirdPartyProcess thirdPartyProcess = new ThirdPartyProcess();
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                MappedCodesDetails mappedCodesDetails = new MappedCodesDetails();
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForProcessTypes();
                bool bReturnStatus = false;
                string sSelProcessType = string.Empty;
                this.tPACodeMapping.GetProcessTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatProcessTypes(xmlDocumentOut, ref mappedCodesDetails);
                thirdPartyProcess.ProcessNamesValue = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.ProcessNames);
                mappedCodesDetails.TPAImportNames = new List<ComboItems>();
                if (string.Compare(thirdPartyProcess.ProcessNamesText, "TPA", true) == 0)
                {
                    mappedCodesDetails.IsTpaProcess = true;
                    xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForTPATypes();
                    string sSelTPAType = string.Empty;
                    this.tPACodeMapping.GetTPASystem(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    formatThirdPartyMappings.FormatTPASystem(xmlDocumentOut, ref mappedCodesDetails);
                    if (mappedCodesDetails.TPAImportNames != null && mappedCodesDetails.TPAImportNames.Count > 0)
                    {
                        thirdPartyProcess.TPAImportNamesValue = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.TPAImportNames);
                    }
                    else
                    {
                        thirdPartyProcess.TPAImportNamesValue = string.Empty;
                    }
                }

                thirdPartyProcess.ProcessNamesText = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.ProcessNames);
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeTypes(thirdPartyProcess);
                this.tPACodeMapping.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatCodeTypes(xmlDocumentOut, ref mappedCodesDetails);
                if (mappedCodesDetails.CodeType != null && mappedCodesDetails.CodeType.Count > 0)
                {
                    thirdPartyProcess.CodeTypeValue = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.CodeType);
                }
                else
                {
                    thirdPartyProcess.CodeTypeValue = string.Empty;
                }

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForRMCodeTypes(thirdPartyProcess);
                this.tPACodeMapping.GetRMCodeTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatRMCodeTypes(xmlDocumentOut, ref mappedCodesDetails);
                if (mappedCodesDetails.RMCodeType != null && mappedCodesDetails.RMCodeType.Count > 0)
                {
                    thirdPartyProcess.RMCodeTypeValue = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.RMCodeType);
                }
                else
                {
                    thirdPartyProcess.RMCodeTypeValue = string.Empty;
                }

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeDetails(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.GetCodeDetails(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (bReturnStatus)
                {
                    formatThirdPartyMappings.FormatMappedCodesDetails(xmlDocumentOut, mappedCodesDetails.IsTpaProcess, ref mappedCodesDetails);
                }

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForAllMappings();
                this.tPACodeMapping.GetAvailableProcess(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatProcessList(xmlDocumentOut, ref mappedCodesDetails);
                formatThirdPartyMappings.AssignSelectedValues(ref mappedCodesDetails, this.Request, this.HttpContextAccessor, this.Configuration);
                return this.Ok(mappedCodesDetails);
            }
            catch
            {
                return this.Ok(businessAdaptorErrors);
            }
        }

        /// <summary>
        /// GetProgessTypesData.
        /// </summary>
        /// <param name="processid">processid.</param>
        /// <returns>MappedCodesDetails Object.</returns>
        [Route("{processid:int}")]
        [HttpGet]
        public IActionResult GetProgessTypesData([FromRoute]int processid)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            ThirdPartyProcess thirdPartyProcess = new ThirdPartyProcess();
            TPACodeMappings tPACodesDetails = new TPACodeMappings();
            bool bReturnStatus = false;
            MappedCodesDetails mappedCodesDetails = new MappedCodesDetails();
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForProcessTypes();

                this.tPACodeMapping.GetProcessTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatProcessTypes(xmlDocumentOut, ref mappedCodesDetails);
                thirdPartyProcess.ProcessNamesText = mappedCodesDetails.ProcessNames.Find(x => x.Value == processid.ToString()).Label;
                mappedCodesDetails.TPAImportNames = new List<ComboItems>();
                if (string.Compare(thirdPartyProcess.ProcessNamesText, "TPA", true) == 0)
                {
                    mappedCodesDetails.IsTpaProcess = true;
                    xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForTPATypes();
                    string sSelTPAType = string.Empty;
                    bReturnStatus = this.tPACodeMapping.GetTPASystem(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    formatThirdPartyMappings.FormatTPASystem(xmlDocumentOut, ref mappedCodesDetails);
                    if (mappedCodesDetails.TPAImportNames != null && mappedCodesDetails.TPAImportNames.Count > 0)
                    {
                        thirdPartyProcess.TPAImportNamesValue = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.TPAImportNames);
                    }
                    else
                    {
                        thirdPartyProcess.TPAImportNamesValue = string.Empty;
                    }
                }

                thirdPartyProcess.ProcessNamesValue = processid.ToString();
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeTypes(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatTPASystemCodesDetails(xmlDocumentOut, ref mappedCodesDetails);
                if (mappedCodesDetails.CodeType != null && mappedCodesDetails.CodeType.Count > 0)
                {
                    thirdPartyProcess.CodeTypeValue = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.CodeType);
                }
                else
                {
                    thirdPartyProcess.CodeTypeValue = string.Empty;
                }

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForRMCodeTypes(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.GetRMCodeTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatRMCodeTypes(xmlDocumentOut, ref mappedCodesDetails);
                if (mappedCodesDetails.RMCodeType != null && mappedCodesDetails.RMCodeType.Count > 0)
                {
                    thirdPartyProcess.RMCodeTypeValue = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.RMCodeType);
                }
                else
                {
                    thirdPartyProcess.RMCodeTypeValue = string.Empty;
                }

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeDetails(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.GetCodeDetails(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (bReturnStatus)
                {
                    formatThirdPartyMappings.FormatMappedCodesDetails(xmlDocumentOut, mappedCodesDetails.IsTpaProcess, ref mappedCodesDetails);
                }

                formatThirdPartyMappings.AssignSelectedValues(ref mappedCodesDetails, this.Request, this.HttpContextAccessor, this.Configuration);
            }
            catch
            {
                return this.Ok(businessAdaptorErrors);
            }

            return this.Ok(mappedCodesDetails);
        }

        /// <summary>
        /// GetCodeListTypeData.
        /// </summary>
        /// <param name="processid">processid.</param>
        /// <param name="tpavalue">tpavalue.</param>
        /// <returns>MappedCodesDetails Object.</returns>
        [Route("{processid:int}/tpaimport/{tpavalue:int}")]
        [HttpGet]
        public IActionResult GetTpaImportTypeData([FromRoute]int processid, [FromRoute]int tpavalue)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            ThirdPartyProcess thirdPartyProcess = new ThirdPartyProcess();
            TPACodeMappings tPACodesDetails = new TPACodeMappings();
            bool bReturnStatus = false;
            MappedCodesDetails mappedCodesDetails = new MappedCodesDetails();
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForProcessTypes();
                this.tPACodeMapping.GetProcessTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatProcessTypes(xmlDocumentOut, ref mappedCodesDetails);

                mappedCodesDetails.IsTpaProcess = true;
                thirdPartyProcess.ProcessNamesText = mappedCodesDetails.ProcessNames.Find(x => x.Value == processid.ToString()).Label;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForTPATypes();
                string sSelTPAType = string.Empty;
                bReturnStatus = this.tPACodeMapping.GetTPASystem(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatTPASystem(xmlDocumentOut, ref mappedCodesDetails);
                thirdPartyProcess.TPAImportNamesValue = tpavalue.ToString();

                thirdPartyProcess.ProcessNamesValue = processid.ToString();
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeTypes(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatTPASystemCodesDetails(xmlDocumentOut, ref mappedCodesDetails);
                if (mappedCodesDetails.CodeType != null && mappedCodesDetails.CodeType.Count > 0)
                {
                    thirdPartyProcess.CodeTypeValue = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.CodeType);
                }
                else
                {
                    thirdPartyProcess.CodeTypeValue = string.Empty;
                }

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForRMCodeTypes(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.GetRMCodeTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatRMCodeTypes(xmlDocumentOut, ref mappedCodesDetails);
                if (mappedCodesDetails.RMCodeType != null && mappedCodesDetails.RMCodeType.Count > 0)
                {
                    thirdPartyProcess.RMCodeTypeValue = ThirdPartySetupHelper.GetSpecificListValue(mappedCodesDetails.RMCodeType);
                }
                else
                {
                    thirdPartyProcess.RMCodeTypeValue = string.Empty;
                }

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeDetails(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.GetCodeDetails(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (bReturnStatus)
                {
                    formatThirdPartyMappings.FormatMappedCodesDetails(xmlDocumentOut, mappedCodesDetails.IsTpaProcess, ref mappedCodesDetails);
                }

                formatThirdPartyMappings.AssignSelectedValues(ref mappedCodesDetails, this.Request, this.HttpContextAccessor, this.Configuration);
            }
            catch
            {
                return this.Ok(businessAdaptorErrors);
            }

            return this.Ok(mappedCodesDetails);
        }

        /// <summary>
        /// GetCodeListTypeData.
        /// </summary>
        /// <param name="processid">processid.</param>
        /// <param name="codelistid">codelistid.</param>
        /// <param name="tpavalue">tpavalue.</param>
        /// <returns>MappedCodesDetails Object.</returns>
        [Route("{processid:int}/codelist/{codelistid:int}/{tpavalue?}")]
        [HttpGet]
        public IActionResult GetCodeListTypeData([FromRoute]int processid, [FromRoute]int codelistid, [FromRoute]int tpavalue)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            ThirdPartyProcess thirdPartyProcess = new ThirdPartyProcess();
            TPACodeMappings tPACodesDetails = new TPACodeMappings();
            bool bReturnStatus = false;
            MappedCodesDetails mappedCodesDetails = new MappedCodesDetails();
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForProcessTypes();
                this.tPACodeMapping.GetProcessTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatProcessTypes(xmlDocumentOut, ref mappedCodesDetails);
                thirdPartyProcess.ProcessNamesText = mappedCodesDetails.ProcessNames.Find(x => x.Value == processid.ToString()).Label;
                mappedCodesDetails.TPAImportNames = new List<ComboItems>();
                if (string.Compare(thirdPartyProcess.ProcessNamesText, "TPA", true) == 0)
                {
                    mappedCodesDetails.IsTpaProcess = true;
                    xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForTPATypes();
                    string sSelTPAType = string.Empty;
                    bReturnStatus = this.tPACodeMapping.GetTPASystem(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    formatThirdPartyMappings.FormatTPASystem(xmlDocumentOut, ref mappedCodesDetails);
                    thirdPartyProcess.TPAImportNamesValue = tpavalue > 0 ? Convert.ToString(tpavalue) : string.Empty;
                }

                thirdPartyProcess.ProcessNamesValue = processid.ToString();
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeTypes(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatTPASystemCodesDetails(xmlDocumentOut, ref mappedCodesDetails);
                thirdPartyProcess.CodeTypeValue = Convert.ToString(codelistid);

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForRMCodeTypes(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.GetRMCodeTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatRMCodeTypes(xmlDocumentOut, ref mappedCodesDetails);
                if (mappedCodesDetails.RMCodeType != null && mappedCodesDetails.RMCodeType.Count > 0)
                {
                    var rMCodeType = mappedCodesDetails.RMCodeType.FirstOrDefault();
                    thirdPartyProcess.RMCodeTypeValue = rMCodeType != null ? rMCodeType.Value : string.Empty;
                }
                else
                {
                    thirdPartyProcess.RMCodeTypeValue = string.Empty;
                }

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeDetails(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.GetCodeDetails(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (bReturnStatus)
                {
                    formatThirdPartyMappings.FormatMappedCodesDetails(xmlDocumentOut, mappedCodesDetails.IsTpaProcess, ref mappedCodesDetails);
                }

                formatThirdPartyMappings.AssignSelectedValues(ref mappedCodesDetails, this.Request, this.HttpContextAccessor, this.Configuration);
            }
            catch
            {
                return this.Ok(businessAdaptorErrors);
            }

            return this.Ok(mappedCodesDetails);
        }

        /// <summary>
        /// GetRMCodeTypeData.
        /// </summary>
        /// <param name="processid">processid.</param>
        /// <param name="codelistid">codelistid.</param>
        /// <param name="rmcodeid">rmcodeid.</param>
        /// <param name="tpavalue">tpavalue.</param>
        /// <returns>MappedCodesDetails Object.</returns>
        [Route("{processid:int}/codelist/{codelistid:int}/rmcode/{rmcodeid}/{tpavalue?}")]
        [HttpGet]
        public IActionResult GetRMCodeTypeData([FromRoute]int processid, [FromRoute]int codelistid, [FromRoute]int rmcodeid, [FromRoute]int? tpavalue = 0)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            ThirdPartyProcess thirdPartyProcess = new ThirdPartyProcess();
            TPACodeMappings tPACodesDetails = new TPACodeMappings();
            bool bReturnStatus = false;
            MappedCodesDetails mappedCodesDetails = new MappedCodesDetails();
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForProcessTypes();
                this.tPACodeMapping.GetProcessTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatProcessTypes(xmlDocumentOut, ref mappedCodesDetails);
                thirdPartyProcess.ProcessNamesText = mappedCodesDetails.ProcessNames.Find(x => x.Value == processid.ToString()).Label;
                mappedCodesDetails.TPAImportNames = new List<ComboItems>();
                if (string.Compare(thirdPartyProcess.ProcessNamesText, "TPA", true) == 0)
                {
                    mappedCodesDetails.IsTpaProcess = true;
                    xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForTPATypes();
                    string sSelTPAType = string.Empty;
                    bReturnStatus = this.tPACodeMapping.GetTPASystem(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    formatThirdPartyMappings.FormatTPASystem(xmlDocumentOut, ref mappedCodesDetails);
                    thirdPartyProcess.TPAImportNamesValue = tpavalue > 0 ? Convert.ToString(tpavalue) : string.Empty;
                }

                thirdPartyProcess.ProcessNamesValue = processid.ToString();
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeTypes(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatTPASystemCodesDetails(xmlDocumentOut, ref mappedCodesDetails);
                thirdPartyProcess.CodeTypeValue = Convert.ToString(codelistid);

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForRMCodeTypes(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.GetRMCodeTypes(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                formatThirdPartyMappings.FormatRMCodeTypes(xmlDocumentOut, ref mappedCodesDetails);
                thirdPartyProcess.RMCodeTypeValue = rmcodeid.ToString();

                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForCodeDetails(thirdPartyProcess);
                bReturnStatus = this.tPACodeMapping.GetCodeDetails(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (bReturnStatus)
                {
                    formatThirdPartyMappings.FormatMappedCodesDetails(xmlDocumentOut, mappedCodesDetails.IsTpaProcess, ref mappedCodesDetails);
                }

                formatThirdPartyMappings.AssignSelectedValues(ref mappedCodesDetails, this.Request, this.HttpContextAccessor, this.Configuration);
            }
            catch
            {
                return this.Ok(businessAdaptorErrors);
            }

            return this.Ok(mappedCodesDetails);
        }

        /// <summary>
        /// TPACodeMapping.
        /// </summary>
        /// <param name="mappedCodes">mappedCodes.</param>
        /// <returns>ThirdPartyProcess.</returns>
        [HttpPost]
        [Route("tpa", Name = "SaveThirdPartyCodeMapping")]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult TPACodeMapping(MappedCodesDetails mappedCodes)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForSave(mappedCodes);
                bool returnStatus = this.tPACodeMapping.SaveTPACodeInfo(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (returnStatus)
                {
                    SuccessResponse successResponse = new SuccessResponse()
                    {
                        MsgStatus = new MsgStatus() { MsgStatusCd = "success" },
                    };
                    return this.Ok(successResponse);
                }
                else
                {
                    throw new RMAppException(this.Errors[0].ErrorDescription);
                }
            }
            catch
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }
        }

        /// <summary>
        /// ThirdPartyInterfaces.
        /// </summary>
        /// <param name="processid">number tpaMapping.</param>
        /// <param name="recordid">number recordid.</param>
        /// <returns>List of Available interfaces.</returns>
        [HttpDelete]
        [Route("tpa/{processid:int}/recordid/{recordid:int}", Name = "RemoveTPACodeMapping")]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult TPACodeMapping([FromRoute]int processid, [FromRoute]int recordid)
        {
            XmlDocument xmlTemplate = new XmlDocument();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            try
            {
                bool returnStatus = false;
                FormatThirdPartyMappings formatThirdPartyMappings = new FormatThirdPartyMappings();
                UserLogin objUserLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.Configuration, this.ConnectionStrings, this.HostEnvironment);
                TPACodeMappingAdaptor tPACodeMappingAdaptor = new TPACodeMappingAdaptor();
                tPACodeMappingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.Configuration, this.ConnectionStrings);
                this.tPACodeMapping = tPACodeMappingAdaptor;
                xmlTemplate = ThirdPartySetupHelper.GetMessageTemplateForMappingDeletion(processid, recordid);
                returnStatus = this.tPACodeMapping.DeleteTPACodeMapping(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (returnStatus && businessAdaptorErrors.Count <= 0)
                {
                    return this.Ok(returnStatus);
                }
                else
                {
                    return this.Ok(false);
                }
            }
            catch
            {
                return this.Ok(false);
            }
        }
    }
}