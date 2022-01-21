// <copyright file="WordMergeDocToDocxController.cs" company="PlaceholderCompany">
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
    /// TaskManager Controller class.
    /// </summary>
    /// <seealso cref="Claims.UtilitiesAPI.Controllers.NonFdmBaseController" />
    [Route("wordmergedoctodocx")]
    [ApiController]
    [Authorize]
    public class WordMergeDocToDocxController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WordMergeDocToDocxController"/> class.
        /// </summary>
        /// <param name="sharedServices">The sharedServices.</param>
        /// <param name="commonService">The commonService.</param>
        public WordMergeDocToDocxController(ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
        }

        /// <summary>
        /// Word Merge Doc To Docx Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>object of wordMergeDocToDocx model class.</returns>
        [Route("{optionsetId:int}", Name = "wordmergedoctodocxdata")]
        [HttpGet]
        public IActionResult WordMergeDocToDocxData(int optionsetId)
        {
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            string xml = taskManagerHelper.GetSettingXML(optionsetId, "WMSettings", this.UserLogin.objRiskmasterDatabase.ConnectionString, out string optionSetName);
            WordMergeDocToDocx wordMergeDocToDocx = (WordMergeDocToDocx)taskManagerHelper.ObjectToXML(xml, typeof(WordMergeDocToDocx));
            wordMergeDocToDocx.OptionSetName = optionSetName;
            wordMergeDocToDocx.DateFormat = taskManagerHelper.GetDateFormat(this.UserLogin, this.ConnectionStrings.RMXSecurity);
            return this.Ok(wordMergeDocToDocx);
        }

        /// <summary>
        /// Save WordMergeDocToDocx data.
        /// </summary>
        /// <param name="wordMergeDocToDocx">wordMergeDocToDocx.</param>
        /// <returns>object of ApiMessage model class.</returns>
        [Route("", Name = "wordmergedoctodocx_save")]
        [HttpPost]
        public IActionResult WordMergeDocToDocx(WordMergeDocToDocx wordMergeDocToDocx)
        {
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            TMModel objTMModel = new TMModel
            {
                XmlSettingsName = "WMSettings",
                OptionSetXml = taskManagerHelper.GetXMLFromObject(wordMergeDocToDocx).Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", string.Empty),
                ////TaskManagerXml = wordMergeDocToDocx.TaskManagerXml,
                OptionSetName = wordMergeDocToDocx.OptionSetName,
            };
            List<ApiMessage> lstMessages = taskManagerHelper.ProcessRequest(ref objTMModel, "WordMergeDocToDocx", wordMergeDocToDocx.TaskManager.CronExpression, this.UserLogin, this.Configuration, this.ConnectionStrings);

            if (lstMessages.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = lstMessages.FirstOrDefault().Message, Type = MessageType.ERROR });
            }

            return this.Ok(new ApiMessage() { Message = Globalization.GetString("save", this.ClientId), Type = MessageType.SUCCESS });
        }
    }
}
