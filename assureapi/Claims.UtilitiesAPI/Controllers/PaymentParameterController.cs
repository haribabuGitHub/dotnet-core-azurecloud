// <copyright file="PaymentParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Xml.Linq;
    using Claims.Models;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Payment Parameter Setup Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class PaymentParameterController : NonFDMBaseController
    {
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
        public PaymentParameterController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
            : base(configuration, connectionStringProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Gets the Payment Parameter Setup.
        /// </summary>
        /// <returns>The Payment Parameter Setup.</returns>
        [Route("")]
        [HttpGet]
        public IActionResult GetPaymentParameter()
        {
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                PaymentParameter objPaymentParameter = new PaymentParameter();
                PaymentParameterHelper objHelper = new PaymentParameterHelper();
                this.CallCWS("CheckOptionsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, objPaymentParameter);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                objHelper.LoadPaymentParameter(objPaymentParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);

                return new OkObjectResult(objPaymentParameter);
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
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
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                PaymentParameterHelper objHelper = new PaymentParameterHelper();
                objHelper.PreSavePaymentParameter(objPaymentParameter, this.UserLogin);
                this.CallCWS("CheckOptionsAdaptor.Save", xmlTemplate, out sreturnValue, true, true, objPaymentParameter);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                objHelper.LoadPaymentParameter(objPaymentParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);

                return new OkObjectResult(objPaymentParameter);
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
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
            try
            {
                PaymentParameterHelper objHelper = new PaymentParameterHelper();
                return new OkObjectResult(objHelper.AddScheduleDate(objScheduleDate, this.UserLogin, this.configKeys, this.connectionStringKeys));
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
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
            try
            {
                PaymentParameterHelper objHelper = new PaymentParameterHelper();
                return new OkObjectResult(objHelper.DeleteScheduleDate(scheduleDateId, this.UserLogin));
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }
    }
}