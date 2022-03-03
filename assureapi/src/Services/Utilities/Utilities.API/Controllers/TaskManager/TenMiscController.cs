// <copyright file="TenMiscController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers.Taskmanager
{
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers.TaskManager;
    using Utilities.Application;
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
        /// The ten misc.
        /// </summary>
        private readonly ITenMisc tenMisc;

        /// <summary>
        /// Initializes a new instance of the <see cref="TenMiscController"/> class.
        /// </summary>
        /// <param name="tenMisc">The tenMisc.</param>
        /// <param name="sharedServices">The sharedServices.</param>
        /// <param name="commonService">The commonService.</param>
        public TenMiscController(ITenMisc tenMisc, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.tenMisc = tenMisc;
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
            RM1099 rM1099 = new TaskManagerHelper().Get1099Data(optionsetId, this.UserLogin, this.Configuration, this.Url, this.IsHttps, MiscAndNecUxJobName);
            return this.Ok(rM1099);
        }

        /// <summary>
        /// Create rM1099 data.
        /// </summary>
        /// <param name="rM1099">rM1099.</param>
        /// <returns>model of RM1099 class.</returns>
        [Route("1099-MISCAndNEC", Name = "tenmisc_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateTenMisc(RM1099 rM1099)
        {
            _ = new TaskManagerHelper().SaveMiscData(ref rM1099, this.UserLogin, this.tenMisc, this.Configuration, this.ConnectionStrings, MiscAndNecUxJobName);
            return this.Ok(rM1099);
        }

        /// <summary>
        /// Save rM1099 data.
        /// </summary>
        /// <param name="rM1099">rM1099.</param>
        /// <returns>model of RM1099 class.</returns>
        [Route("1099-MISCAndNEC", Name = "tenmisc_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult TenMiscUpdate(RM1099 rM1099)
        {
            new TaskManagerHelper().SaveMiscData(ref rM1099, this.UserLogin, this.tenMisc, this.Configuration, this.ConnectionStrings, MiscAndNecUxJobName);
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