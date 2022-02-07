// <copyright file="TenMiscController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers.Taskmanager
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers.TaskManager;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// DateValidation Controller class.
    /// </summary>
    /// <seealso cref="Claims.UtilitiesAPI.Controllers.NonFdmBaseController" />
    [Route("")]
    [ApiController]
    [Authorize]
    public class TenMiscController : NonFdmBaseController
    {
        /// <summary>
        /// UX Job name of 1099 job.
        /// </summary>
        private const string MiscAndNecUxJobName = "1099-MISC_UX";

        /// <summary>
        /// Initializes a new instance of the <see cref="TenMiscController"/> class.
        /// </summary>
        /// <param name="sharedServices">The sharedServices.</param>
        /// <param name="commonService">The commonService.</param>
        public TenMiscController(ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
        }

        /// <summary>
        /// rM1099 Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>model of RM1099 class.</returns>
        [Route("1099-MISCAndNEC/{optionsetId:int}", Name = "tenmiscdata")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult TenMiscData(int optionsetId)
        {
            XmlDocument doc = new XmlDocument();
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            string xml = taskManagerHelper.GetSettingXML(optionsetId, MiscAndNecUxJobName, this.UserLogin.objRiskmasterDatabase.ConnectionString, out string optionSetName);
            doc.LoadXml(xml);
            RM1099 rM1099 = (RM1099)taskManagerHelper.ObjectToXML(xml, typeof(RM1099));
            new Ten99Helper().GetXMLData(ref rM1099, doc, this.UserLogin, this.Url, this.Configuration, this.IsHttps);
            rM1099.OptionSetName = optionSetName;
            return this.Ok(rM1099);
        }

        /// <summary>
        /// Save rM1099 data.
        /// </summary>
        /// <param name="rM1099">rM1099.</param>
        /// <returns>model of RM1099 class.</returns>
        [Route("1099-MISCAndNEC", Name = "tenmisc_save")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult TenMisc(RM1099 rM1099)
        {
            List<int> entityIDLst = new List<int>();
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            string message = string.Empty;

            if (rM1099.PayersToExportA != null)
            {
                int count = 0;

                foreach (var items in rM1099.PayersToExportA)
                {
                    entityIDLst.Add(items.Id);
                    count++;
                }

                message = taskManagerHelper.TaxIDExists(this.UserLogin, entityIDLst);
            }

            List<ApiMessage> lstMessages;
            if (!string.IsNullOrEmpty(message))
            {
                throw new RMAppException(message);
            }
            else
            {
                new Ten99Helper().ProcessSavedata(ref rM1099);
                TMModel objTMModel = new TMModel
                {
                    XmlSettingsName = MiscAndNecUxJobName,
                    OptionSetXml = taskManagerHelper.Get1099XML(rM1099),
                    TaskManagerXml = new MessageTemplateHelper().MessageTemplateForOptionSet(rM1099.TaskManager, this.UserLogin),
                    OptionSetName = rM1099.OptionSetName,
                };
                lstMessages = taskManagerHelper.ProcessRequest(ref objTMModel, "RM1099", rM1099.TaskManager.CronExpression, this.UserLogin, this.Configuration, this.ConnectionStrings);
            }

            if (lstMessages.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = lstMessages.FirstOrDefault().Message, Type = MessageType.ERROR });
            }

            return this.Ok(rM1099);
        }

        /// <summary>
        /// Get Bank Accounts.
        /// </summary>
        /// <param name="payersToExportA">the payersToExportA.</param>
        /// <returns>list of bank accounts records.</returns>
        [Route("bankaccounts", Name = "tenmisc_bankaccounts")]
        [HttpPost]
        public IActionResult BankAccounts(List<Codes> payersToExportA)
        {
            List<int> entityIDLst = new List<int>();
            if (payersToExportA != null)
            {
                foreach (var items in payersToExportA)
                {
                    entityIDLst.Add(items.Id);
                }
            }

            return this.Ok(new Ten99Helper().GetBankAccounts(this.UserLogin, entityIDLst).Select(x => x.Desc).ToList());
        }
    }
}