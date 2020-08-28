// <copyright file="PaymentParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Xml.Linq;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Payment Parameter Setup Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class PaymentParameterController : NonFDMBaseController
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
        /// Initializes a new instance of the <see cref="PaymentParameterController"/> class.
        /// </summary>
        /// <param name="configuration">AppSetting Configuration.</param>
        /// <param name="connectionStringProvider">ConnectionString List.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="hostingEnv">Hosting Env.</param>
        /// <param name="actionDescriptorProvider">Action Descriptor Provider.</param>
        /// <param name="httpContextAccessor">Http Context Accessor.</param>
        public PaymentParameterController(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            ILogger<PaymentParameterController> logger,
            IWebHostEnvironment hostingEnv,
            IActionDescriptorCollectionProvider actionDescriptorProvider,
            IHttpContextAccessor httpContextAccessor)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.logger = logger;
        }

        /// <summary>
        /// Gets the Payment Parameter Setup.
        /// </summary>
        /// <returns>The Payment Parameter Setup.</returns>
        [Route("")]
        [HttpGet]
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
        [Route("")]
        [HttpPost]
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

            return new OkObjectResult(objPaymentParameter);
        }

        /// <summary>
        /// Saves the Schedule Date.
        /// </summary>
        /// <param name="objScheduleDate">The Schedule Date instance.</param>
        /// <returns>The saved Schedule Date.</returns>
        [Route("scheduleDate")]
        [HttpPost]
        public IActionResult AddScheduleDate([FromBody]ScheduleDate objScheduleDate)
        {
            PaymentParameterHelper objHelper = new PaymentParameterHelper();
            return new OkObjectResult(objHelper.AddScheduleDate(objScheduleDate, this.UserLogin, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// Deletes the Schedule Date.
        /// </summary>
        /// <param name="scheduleDateId">The Schedule Date Id.</param>
        /// <returns>True if deleted.</returns>
        [Route("scheduleDate/{scheduleDateId:int}")]
        [HttpDelete]
        public IActionResult AddScheduleDate([FromRoute]int scheduleDateId)
        {
            PaymentParameterHelper objHelper = new PaymentParameterHelper();
            return new OkObjectResult(objHelper.DeleteScheduleDate(scheduleDateId, this.UserLogin));
        }
    }
}