// <copyright file="PaymentParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Payment Parameter Setup Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class PaymentParameterController : NonFdmBaseController
    {
        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<PaymentParameterController> logger;

        /// <summary>
        /// AppSetting Keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentParameterController"/> class.
        /// </summary>
        /// <param name="configuration">AppSetting Configuration.</param>
        /// <param name="connectionStringProvider">ConnectionString List.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="hostingEnv">Hosting Env.</param>
        /// <param name="actionDescriptorProvider">Action Descriptor Provider.</param>
        /// <param name="httpContextAccessor">Http Context Accessor.</param>
        /// <param name="fileProvider">File provider.</param>
        /// <param name="commonService">The commonService.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 8 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public PaymentParameterController(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            ILogger<PaymentParameterController> logger,
            IWebHostEnvironment hostingEnv,
            IActionDescriptorCollectionProvider actionDescriptorProvider,
            IHttpContextAccessor httpContextAccessor,
            IFileProvider fileProvider,
            ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.logger = logger;
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Gets the Payment Parameter Setup.
        /// </summary>
        /// <returns>The Payment Parameter Setup.</returns>
        [Route("", Name = "paymentparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPaymentParameter()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            PaymentParameter objPaymentParameter = new PaymentParameter();
            PaymentParameterHelper objHelper = new PaymentParameterHelper();
            this.CallCWS("CheckOptionsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, objPaymentParameter);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            objHelper.LoadPaymentParameter(objPaymentParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);

            return new OkObjectResult(objPaymentParameter);
        }

        /// <summary>
        /// Saves the Payment Parameter Setup.
        /// </summary>
        /// <param name="objPaymentParameter">The Payment Parameter instance.</param>
        /// <returns>The saved Payment Parameter Setup.</returns>
        [Route("", Name = "paymentparameter_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SavePaymentParameter([FromBody]PaymentParameter objPaymentParameter)
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            PaymentParameterHelper objHelper = new PaymentParameterHelper();
            objHelper.PreSavePaymentParameter(objPaymentParameter, this.UserLogin);
            this.CallCWS("CheckOptionsAdaptor.Save", xmlTemplate, out sreturnValue, true, true, objPaymentParameter);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            objHelper.LoadPaymentParameter(objPaymentParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            new UtilitiesHelper().ClearSysSettings(this.UserLogin.ClientId, this.configKeys, this.AuthenticationToken, "riskmasterapi/syssettings/clear");
            return new OkObjectResult(objPaymentParameter);
        }

        /// <summary>
        /// Get the Financial Key.
        /// </summary>
        /// <returns>True if deleted.</returns>
        [Route("scheduledates")]
        [HttpGet]
        public IActionResult GetScheduleDatesList()
        {
            XElement xmlTemplate = null;
            ScheduleDateDataModel objScheduleDateDataModel = new ScheduleDateDataModel();
            objScheduleDateDataModel.ScheduleDateId = 0;
            this.CallCWS("CheckOptionsAdaptor.GetScheduleDateList", xmlTemplate, out string sreturnValue, true, true, objScheduleDateDataModel);
            new PaymentParameterHelper().ParseFinancialKeys(objScheduleDateDataModel.ScheduleDays);
            string format = "all";
            ScheduleDateList scheduleDateList = new ScheduleDateList();
            scheduleDateList.ScheduleDates = objScheduleDateDataModel.ScheduleDays;
            ScheduleDates scheduleDates = new ScheduleDates
            {
                Embedded = scheduleDateList,
            };
            short start = 0;
            scheduleDates.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, objScheduleDateDataModel.ScheduleDays.Count, this.httpContextAccessor, objScheduleDateDataModel.ScheduleDays.Count, this.configKeys, format);
            return new OkObjectResult(scheduleDates);
        }

        /// <summary>
        /// Get the Financial Key.
        /// </summary>
        /// <param name="scheduleDateId">Schedule Date Id.</param>
        /// <returns>True if deleted.</returns>
        [Route("scheduledates/{scheduleDateId}")]
        [HttpGet]
        public IActionResult GetScheduleDates(int scheduleDateId)
        {
            XElement xmlTemplate = null;
            ScheduleDateDataModel objScheduleDateDataModel = new ScheduleDateDataModel();
            objScheduleDateDataModel.ScheduleDateId = scheduleDateId;
            this.CallCWS("CheckOptionsAdaptor.GetScheduleDateList", xmlTemplate, out string sreturnValue, true, true, objScheduleDateDataModel);
            new PaymentParameterHelper().ParseFinancialKeys(objScheduleDateDataModel.ScheduleDays);
            Dictionary<string, object> scheduleDate = objScheduleDateDataModel.ScheduleDays.Count > 0 ? objScheduleDateDataModel.ScheduleDays[0] : new Dictionary<string, object>();
            return new OkObjectResult(scheduleDate);
        }

        /// <summary>
        /// Saves the Schedule Date.
        /// </summary>
        /// <param name="objScheduleDate">The Schedule Date instance.</param>
        /// <returns>The saved Schedule Date.</returns>
        [Route("scheduledates")]
        [HttpPost]
        public IActionResult AddScheduleDate([FromBody]ScheduleDate objScheduleDate)
        {
            XElement xmlTemplate = PaymentMessageTemplate.GetMessageTemplate(objScheduleDate);
            this.CallCWSService(xmlTemplate.ToString());
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }
            else
            {
                return new OkObjectResult(true);
            }
        }

        /// <summary>
        /// Saves the Schedule Date.
        /// </summary>
        /// <param name="objScheduleDate">The Schedule Date instance.</param>
        /// <param name="scheduleDateId">Schedule Date Id.</param>
        /// <returns>The saved Schedule Date.</returns>
        [Route("scheduledates/{scheduleDateId}")]
        [HttpPut]
        public IActionResult UpdateScheduleDate([FromBody]ScheduleDate objScheduleDate, [FromRoute] int scheduleDateId)
        {
            objScheduleDate.ScheduleId = scheduleDateId;
            XElement xmlTemplate = PaymentMessageTemplate.GetMessageTemplate(objScheduleDate);
            this.CallCWSService(xmlTemplate.ToString());
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }
            else
            {
                return new OkObjectResult(true);
            }
        }

        /// <summary>
        /// Deletes the Schedule Date.
        /// </summary>
        /// <param name="scheduleDateId">The Schedule Date Id.</param>
        /// <returns>True if deleted.</returns>
        [Route("scheduledates/{scheduleDateId:int}")]
        [HttpDelete]
        public IActionResult DeleteScheduleDate([FromRoute]int scheduleDateId)
        {
            XElement xmlTemplate = PaymentMessageTemplate.GetMessageTemplateForScheduleDelete(scheduleDateId);
            this.CallCWS("CheckOptionsAdaptor.DeleteSchedule", xmlTemplate, out string sreturnValue, false, false, new PaymentParameter());
            return new OkObjectResult(true);
        }

        /// <summary>
        /// Get the Financial Key.
        /// </summary>
        /// <returns>True if deleted.</returns>
        [Route("financialkeys")]
        [HttpGet]
        public IActionResult GetFinancialKeyList()
        {
            XElement xmlTemplate = null;
            FinancialKeyDataModel objFinancialKeyDataModel = new FinancialKeyDataModel();
            this.CallCWS("CheckOptionsAdaptor.GetFinancialKeys", xmlTemplate, out string sreturnValue, true, true, objFinancialKeyDataModel);
            new PaymentParameterHelper().ParseFinancialKeys(objFinancialKeyDataModel.FinancialKeys);
            string format = "all";
            FinancialKeyList financialKeyList = new FinancialKeyList();
            financialKeyList.FinancialKeys = objFinancialKeyDataModel.FinancialKeys;
            FinancialKeys financialKeys = new FinancialKeys
            {
                Embedded = financialKeyList,
            };
            short start = 0;
            financialKeys.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, objFinancialKeyDataModel.FinancialKeys.Count, this.httpContextAccessor, objFinancialKeyDataModel.FinancialKeys.Count, this.configKeys, format);
            return new OkObjectResult(financialKeys);
        }

        /// <summary>
        /// Get the Financial Key.
        /// </summary>
        /// <param name="keyId">The Financial Id.</param>
        /// <returns>True if deleted.</returns>
        [Route("financialkeys/{keyId}")]
        [HttpGet]
        public IActionResult GetFinancialKey(int keyId)
        {
            XmlDocument oFDMPageDom = new XmlDocument();

            oFDMPageDom.LoadXml(this.CallCWSService(PaymentMessageTemplate.GetMessageTemplateForLoad(keyId, 0)));
            XmlNode oInstanceNode = oFDMPageDom.SelectSingleNode("/ResultMessage/Document");
            XElement oMessageRespElement = XElement.Parse(oInstanceNode.OuterXml);

            FinancialKeyModel financialKey = new FinancialKeyModel();
            this.BindDataToControl(oMessageRespElement, financialKey);

            return new OkObjectResult(financialKey);
        }

        /// <summary>
        /// Get Data for Financial Lob Change.
        /// </summary>
        /// <param name="lobId">The lob id.</param>
        /// <returns>The The Financial key data.</returns>
        [Route("lineofbusiness/{lobId:int}/financialcriterias")]
        [HttpGet]
        public IActionResult GetFinancialData(int lobId)
        {
            PaymentParameterHelper objHelper = new PaymentParameterHelper();
            FinancialControlModel financialControlsData = new FinancialControlModel();
            XmlDocument oFDMPageDom = new XmlDocument();
            oFDMPageDom.LoadXml(this.CallCWSService(objHelper.GetFinancialDataMessageTemplate(lobId)));
            XmlNode oInstanceNode = oFDMPageDom.SelectSingleNode("/ResultMessage/Document");
            XElement oMessageRespElement = XElement.Parse(oInstanceNode.OuterXml);
            this.BindDataToControl(oMessageRespElement, financialControlsData);
            return new OkObjectResult(financialControlsData);
        }

        /// <summary>
        /// Saves the Financial Key.
        /// </summary>
        /// <param name="objFinancialKeySetup">The Financial key setup instance.</param>
        /// <returns>The The Financial key setup.</returns>
        [Route("financialkeys")]
        [HttpPost]
        public IActionResult AddFinancialKey([FromBody]FinancialKeySetup objFinancialKeySetup)
        {
            PaymentParameterHelper objHelper = new PaymentParameterHelper();
            this.CallCWSService(objHelper.GetMessageTemplateForSave(objFinancialKeySetup));
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }
            else
            {
                return new OkObjectResult(true);
            }
        }

        /// <summary>
        /// Saves the Financial Key.
        /// </summary>
        /// <param name="objFinancialKeySetup">The Financial key setup instance.</param>
        /// <param name="financialKeyId">The Financial Id.</param>
        /// <returns>The The Financial key setup.</returns>
        [Route("financialkeys/{financialKeyId:int}")]
        [HttpPut]
        public IActionResult UpdateFinancialKey([FromBody]FinancialKeySetup objFinancialKeySetup, [FromRoute] int financialKeyId)
        {
            objFinancialKeySetup.RowId = financialKeyId;
            PaymentParameterHelper objHelper = new PaymentParameterHelper();
            this.CallCWSService(objHelper.GetMessageTemplateForSave(objFinancialKeySetup));
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }
            else
            {
                return new OkObjectResult(true);
            }
        }

        /// <summary>
        /// Deletes the Financial Key.
        /// </summary>
        /// <param name="keyId">The Financial Id.</param>
        /// <returns>True if deleted.</returns>
        [Route("financialkeys/{keyId:int}")]
        [HttpDelete]
        public IActionResult DeleteFinancialKey([FromRoute]int keyId)
        {
            PaymentParameter objPaymentParameter = new PaymentParameter();
            PaymentParameterHelper objHelper = new PaymentParameterHelper();
            XElement xmlMessageTemplate = objHelper.GetMessageTemplateForDeletion(keyId);
            this.CallCWS("FinancialKeyAdaptor.Delete", xmlMessageTemplate, out string returnValue, false, false, objPaymentParameter);

            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }
            else
            {
                return new OkObjectResult(true);
            }
        }

        /// <summary>
        /// Saves the Financial criteria.
        /// </summary>
        /// <param name="financialkeytypeId">The setting id.</param>
        /// <returns>The The Financial key setup.</returns>
        [Route("financialkeytypes/{financialKeyTypeId}")]
        [HttpPut]
        public IActionResult SaveFinancialSetting(int financialkeytypeId)
        {
            if (financialkeytypeId < 1)
            {
                PaymentParameterHelper objHelper = new PaymentParameterHelper();
                this.CallCWSService(PaymentMessageTemplate.GetMessageTemplateForSaveSetting(financialkeytypeId));
            }

            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }
            else
            {
                XElement xmlTemplate = null;
                FinancialKeyDataModel objFinancialKeyDataModel = new FinancialKeyDataModel();
                this.CallCWS("CheckOptionsAdaptor.GetFinancialKeys", xmlTemplate, out string sreturnValue, true, true, objFinancialKeyDataModel);
                return new OkObjectResult(objFinancialKeyDataModel.FinancialKeyHeadList);
            }
        }
    }
}