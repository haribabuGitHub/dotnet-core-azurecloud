// <copyright file="ImportFeeScheduleController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.ImportFeeSchedule;
    using Utilities.Infrastructure;

    /// <summary>
    /// ImportFeeScheduleController.
    /// </summary>
    [Route("[controller]")]
    [Authorize]
    public class ImportFeeScheduleController : NonFdmBaseController
    {
        ///// <summary>
        ///// The brsFeeTableAdaptor Interface.
        ///// </summary>
        private readonly IBrsImportScheduleAdaptor brsImportScheduleAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportFeeScheduleController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared service.</param>
        /// <param name="commonService">The commonService.</param>
        /// <param name="brsImportScheduleAdaptor">The brsImportScheduleAdaptor.</param>
        public ImportFeeScheduleController(ISharedServices sharedServices, ICommonService commonService, IBrsImportScheduleAdaptor brsImportScheduleAdaptor)
            : base(sharedServices, commonService)
        {
            this.brsImportScheduleAdaptor = brsImportScheduleAdaptor ?? throw new ArgumentNullException(nameof(brsImportScheduleAdaptor));
        }

        /// <summary>
        /// Deletes the ImportFeeSchedule.
        /// </summary>
        /// <returns>Returns the status code.</returns>
        [Route("", Name = "importfeeschedule_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult DeleteImportFeeSchedule()
        {
            bool returnStatus = ImportFeeScheduleHelper.DeleteImportFeeSchedule(this.UserLogin, this.brsImportScheduleAdaptor);
            return this.Ok(returnStatus);
        }

        /// <summary>
        /// Import fee schedule File.
        /// </summary>
        /// <param name="importFeeScheduleModel">The importFeeScheduleModel.</param>
        /// <returns>Returns the status code.</returns>
        [Route("importfeeschedulefile", Name = "importfeeschedule_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public IActionResult ImportFeeScheduleFile([FromBody] ImportFeeScheduleModel importFeeScheduleModel)
        {
            XElement xmlTemplate = ImportFeeScheduleHelper.GetMessageTemplate();
            this.CallCWS("BrsImportScheduleAdaptor.UploadFeeScheduleFile", xmlTemplate, out string data, true, true, importFeeScheduleModel);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            XmlDocument oResponse = FeeScheduleHelper.ReturnXmlDocument(data);
            return this.Ok(oResponse);
        }

        /// <summary>
        /// Import fee schedule File.
        /// </summary>
        /// <param name="importFileModel">The importFeeScheduleModel.</param>
        /// <returns>Returns the status code.</returns>
        [Route("importfiles")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "feeschedule")]
        public async Task<IActionResult> ImportFiles([FromBody] ImportFilesModel importFileModel)
        {
            ImportFeeScheduleHelper.ImportFiles(importFileModel, this.UserLogin, this.brsImportScheduleAdaptor);
            return await Task.Run(() => this.Ok(importFileModel));
        }
    }
}
