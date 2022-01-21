// <copyright file="DateValidationController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers.Taskmanager
{
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers.TaskManager;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// DateValidation Controller class.
    /// </summary>
    /// <seealso cref="Claims.UtilitiesAPI.Controllers.NonFdmBaseController" />
    [Route("datevalidation")]
    [ApiController]
    [Authorize]
    public class DateValidationController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DateValidationController"/> class.
        /// </summary>
        /// <param name="sharedServices">The sharedServices.</param>
        /// <param name="commonService">The commonService.</param>
        public DateValidationController(ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
        }

        /// <summary>
        /// Date Validation Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>object of DateValidation.</returns>
        [Route("{optionsetId:int}", Name = "datevalidationdata")]
        [HttpGet]
        public IActionResult DateValidationData(int optionsetId)
        {
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            string xml = taskManagerHelper.GetSettingXML(optionsetId, "DVSettings", this.UserLogin.objRiskmasterDatabase.ConnectionString, out string optionSetName);
            DateValidation objDateValidation = (DateValidation)taskManagerHelper.ObjectToXML(xml, typeof(DateValidation));
            objDateValidation.OptionSetName = optionSetName;
            objDateValidation.DateFormat = taskManagerHelper.GetDateFormat(this.UserLogin, this.ConnectionStrings.RMXSecurity);
            return this.Ok(objDateValidation);
        }

        /// <summary>
        /// Save DateValidation data.
        /// </summary>
        /// <param name="dateValidation">dateValidation.</param>
        /// <returns>object of ApiMessage.</returns>
        [Route("", Name = "datevalidation_save")]
        [HttpPost]
        public IActionResult DateValidation(DateValidation dateValidation)
        {
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            TMModel objTMModel = new TMModel
            {
                XmlSettingsName = "DVSettings",
                OptionSetXml = taskManagerHelper.GetXMLFromObject(dateValidation).Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", string.Empty),
               //// TaskManagerXml = dateValidation.TaskManagerXml,
                OptionSetName = dateValidation.OptionSetName,
            };
            List<ApiMessage> lstMessages = taskManagerHelper.ProcessRequest(ref objTMModel, "DateValidation", dateValidation.TaskManager.CronExpression, this.UserLogin, this.Configuration, this.ConnectionStrings);

            if (lstMessages.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = lstMessages.FirstOrDefault().Message, Type = MessageType.ERROR });
            }

            return this.Ok(new ApiMessage() { Message = Globalization.GetString("save", this.ClientId), Type = MessageType.SUCCESS });
        }
    }
}