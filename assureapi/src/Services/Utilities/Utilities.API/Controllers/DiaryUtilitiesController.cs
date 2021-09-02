// <copyright file="DiaryUtilitiesController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Logging;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;

    /// <summary>
    /// DiaryUtilities Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class DiaryUtilitiesController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DiaryUtilitiesController"/> class.
        /// </summary>
        /// <param name="configuration">AppSetting Configuration.</param>
        /// <param name="connectionStringProvider">ConnectionString List.</param>
        /// <param name="hostingEnv">Hosting Env.</param>
        /// <param name="actionDescriptorProvider">Action Descriptor Provider.</param>
        /// <param name="httpContextAccessor">Http Context Accessor.</param>
        /// <param name="commonService">The common service.</param>
        public DiaryUtilitiesController(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IWebHostEnvironment hostingEnv,
            IActionDescriptorCollectionProvider actionDescriptorProvider,
            IHttpContextAccessor httpContextAccessor,
            ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, null, commonService)
        {
        }

        /// <summary>
        /// Gets the diary utilities.
        /// </summary>
        /// <returns>The diary utilities.</returns>
        [Route("", Name = "diaryutilities_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetDiaryUtilities()
        {
            XElement xmlTemplate = null;
            TransferDiaryDto diaryUtilities = new TransferDiaryDto();
            this.CallCWS("WPAUtilAdaptor.Get", xmlTemplate, out _, true, true, diaryUtilities, "diaryutilities");
            return new OkObjectResult(diaryUtilities);
        }

        /// <summary>
        /// Saves the transfer diary.
        /// </summary>
        /// <param name="transferDiaryUtilities">Transfer Diary Utilities.</param>
        /// <returns>The diary utilities.</returns>
        [Route("transferdiary", Name = "diaryutilities_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveTransferDiary([FromBody] TransferDiaryDto transferDiaryUtilities)
        {
            string cwsOutput = string.Empty;
            XmlDocument diaryDoc = null;
            XmlNode inputDocNode = null;
            string serviceMethodToCall = string.Empty;
            DiaryUtilitiesHelper objDiaryUtilitiesHelper = new DiaryUtilitiesHelper();
            serviceMethodToCall = "WPAUtilAdaptor.SaveDiaryTransfer";
            inputDocNode = objDiaryUtilitiesHelper.GetInputDocToTransferDiary(transferDiaryUtilities);
            cwsOutput = this.CallCWSFunctionFromAppHelper(inputDocNode, serviceMethodToCall);
            diaryDoc = new XmlDocument();
            diaryDoc.LoadXml(cwsOutput);
            XmlNode oInstanceNode = diaryDoc.SelectSingleNode("/ResultMessage/Document");
            XElement oMessageRespElement = XElement.Parse(oInstanceNode.OuterXml);

            TransferDiaryDto transferDiary = new TransferDiaryDto();
            this.BindDataToControl(oMessageRespElement, transferDiary);
            return new OkObjectResult(transferDiary);
        }

        /// <summary>
        /// Saves the purge diary.
        /// </summary>
        /// <param name="purgeDiaryUtilities">Purge Diary Utilities.</param>
        /// <returns>The diary utilities.</returns>
        [Route("purgediary", Name = "purgediary_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SavePurgeDiary([FromBody] PurgeDiaryDto purgeDiaryUtilities)
        {
            string cwsOutput = string.Empty;
            XmlDocument diaryDoc = null;
            XmlNode inputDocNode = null;
            string serviceMethodToCall = string.Empty;
            DiaryUtilitiesHelper objDiaryUtilitiesHelper = new DiaryUtilitiesHelper();
            serviceMethodToCall = "WPAUtilAdaptor.SaveDiaryPurge";
            inputDocNode = objDiaryUtilitiesHelper.GetInputDocToPurgeDiary(purgeDiaryUtilities);
            cwsOutput = this.CallCWSFunctionFromAppHelper(inputDocNode, serviceMethodToCall);
            diaryDoc = new XmlDocument();
            diaryDoc.LoadXml(cwsOutput);
            XmlNode oInstanceNode = diaryDoc.SelectSingleNode("/ResultMessage/Document");
            XElement oMessageRespElement = XElement.Parse(oInstanceNode.OuterXml);

            PurgeDiaryDto purgeDiary = new PurgeDiaryDto();
            this.BindDataToControl(oMessageRespElement, purgeDiary);
            return new OkObjectResult(purgeDiary);
        }

        private string CallCWSFunctionFromAppHelper(XmlNode inputDocumentNode, string serviceMethodToCall)
        {
            XmlNode tempNode = null;
            string oMessageElement = string.Empty;
            string responseCWS = string.Empty;
            XmlDocument messageTemplateDoc = null;

            try
            {
                DiaryUtilitiesHelper objDiaryUtilitiesHelper = new DiaryUtilitiesHelper();
                oMessageElement = objDiaryUtilitiesHelper.GetMessageTemplate();
                messageTemplateDoc = new XmlDocument();
                messageTemplateDoc.LoadXml(oMessageElement);

                if (inputDocumentNode != null)
                {
                    tempNode = messageTemplateDoc.SelectSingleNode("Message/Document");
                    tempNode.InnerXml = inputDocumentNode.OuterXml;
                }

                if (!string.IsNullOrEmpty(serviceMethodToCall))
                {
                    tempNode = messageTemplateDoc.SelectSingleNode("Message/Call/Function");
                    tempNode.InnerText = serviceMethodToCall;
                }

                responseCWS = this.CallCWSService(messageTemplateDoc.InnerXml);

                return responseCWS;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
