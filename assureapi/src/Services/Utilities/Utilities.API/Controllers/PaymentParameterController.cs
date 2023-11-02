// <copyright file="PaymentParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Utilities.API.Helpers;
    using Utilities.Application;
    using Utilities.Application.Models;

    /// <summary>
    /// Payment Parameter Setup Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class PaymentParameterController : NonFdmBaseController
    {
        /// <summary>
        /// brsSettingsHelper.
        /// </summary>
        private readonly IBrsSettingsHelper brsSettingsHelper;

        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<PaymentParameterController> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentParameterController"/> class.
        /// </summary>
        /// <param name="brsSettingsHelper">brsSettingsHelper.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="commonService">The commonService.</param>
        public PaymentParameterController(
            IBrsSettingsHelper brsSettingsHelper,
            ISharedServices sharedServices,
            ILogger<PaymentParameterController> logger,
            ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.brsSettingsHelper = brsSettingsHelper;
            this.logger = logger;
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
            PaymentParameter objPaymentParameter = new PaymentParameter();
            PaymentParameterHelper objHelper = new PaymentParameterHelper();
            BrsSettingsModel brsSettingsModel = new ();
            this.CallCWS("CheckOptionsAdaptor.Get", xmlTemplate, out _, true, true, objPaymentParameter);
            this.CallCWS("BrsSettingAdaptor.Get", null, out string sreturnvalue, true, true, brsSettingsModel, "brssettingssetup");
            PaymentParameterHelper.PaymentParamsBrsSettings(sreturnvalue, brsSettingsModel, this.brsSettingsHelper);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            objHelper.LoadPaymentParameter(objPaymentParameter, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken, this.logger);
            objPaymentParameter.BrsSettings = brsSettingsModel;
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
            PaymentParameterHelper objHelper = new ();
            objHelper.PreSavePaymentParameter(objPaymentParameter, this.UserLogin);
            if (objPaymentParameter.UseBrs)
            {
                BrsSettingsModel brsSettings = objPaymentParameter.BrsSettings;
                this.brsSettingsHelper.SaveAvailableBillPaymentFields(brsSettings, this.ClientId);
                this.CallCWS("BrsSettingAdaptor.Save", null, out _, true, true, brsSettings, "brssettingssetup");
                this.CallCWS("CheckOptionsAdaptor.Save", xmlTemplate, out _, true, true, objPaymentParameter);
            }
            else
            {
                this.CallCWS("CheckOptionsAdaptor.Save", xmlTemplate, out _, true, true, objPaymentParameter);
            }

            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            objHelper.LoadPaymentParameter(objPaymentParameter, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken, this.logger);
            new UtilitiesHelper().ClearSysSettings(this.UserLogin.ClientId, this.Configuration, this.AuthenticationToken, "riskmasterapi/syssettings/clear");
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
            scheduleDates.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, objScheduleDateDataModel.ScheduleDays.Count, this.HttpContextAccessor, objScheduleDateDataModel.ScheduleDays.Count, this.Configuration, format);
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
            financialKeys.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, objFinancialKeyDataModel.FinancialKeys.Count, this.HttpContextAccessor, objFinancialKeyDataModel.FinancialKeys.Count, this.Configuration, format);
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