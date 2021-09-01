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
            TransferDiaryUtilitiesDto diaryUtilities = new TransferDiaryUtilitiesDto();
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
        public IActionResult SaveTransferDiary([FromBody] TransferDiaryUtilitiesDto transferDiaryUtilities)
        {
            string cwsOutput = string.Empty;
            XmlDocument diaryDoc = null;
            XmlNode inputDocNode = null;
            string serviceMethodToCall = string.Empty;

            try
            {
                serviceMethodToCall = "WPAUtilAdaptor.SaveDiaryTransfer";
                inputDocNode = this.GetInputDocToTransferDiary(transferDiaryUtilities);
                cwsOutput = this.CallCWSFunctionFromAppHelper(inputDocNode, serviceMethodToCall);
                diaryDoc = new XmlDocument();
                diaryDoc.LoadXml(cwsOutput);
                return new OkObjectResult(diaryDoc);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Saves the purge diary.
        /// </summary>
        /// <param name="purgeDiaryUtilities">Purge Diary Utilities.</param>
        /// <returns>The diary utilities.</returns>
        [Route("purgediary", Name = "purgediary_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SavePurgeDiary([FromBody] PurgeDiaryUtilitiesDto purgeDiaryUtilities)
        {
            string cwsOutput = string.Empty;
            XmlDocument diaryDoc = null;
            XmlNode inputDocNode = null;
            string serviceMethodToCall = string.Empty;

            try
            {
                serviceMethodToCall = "WPAUtilAdaptor.SaveDiaryPurge";
                inputDocNode = this.GetInputDocToPurgeDiary(purgeDiaryUtilities);
                cwsOutput = this.CallCWSFunctionFromAppHelper(inputDocNode, serviceMethodToCall);
                diaryDoc = new XmlDocument();
                diaryDoc.LoadXml(cwsOutput);
                return new OkObjectResult(diaryDoc);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string CallCWSFunctionFromAppHelper(XmlNode inputDocumentNode, string serviceMethodToCall)
        {
            XmlNode tempNode = null;
            string oMessageElement = string.Empty;
            string responseCWS = string.Empty;
            XmlDocument messageTemplateDoc = null;

            try
            {
                oMessageElement = this.GetMessageTemplate();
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

        private string GetMessageTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
                        <Message>
                          <Authorization></Authorization>
                          <Call>
                            <Function></Function>
                          </Call>
                          <Document>
                          </Document>
                        </Message>
                    ");

            return oTemplate.ToString();
        }

        private XmlNode GetInputDocToTransferDiary(TransferDiaryUtilitiesDto transferDiaryUtilities)
        {
            XmlDocument messageDoc = null;
            string messageTemplageString = string.Empty;

            messageTemplageString = this.GetTransferDiaryTemplate();
            messageDoc = new XmlDocument();
            messageDoc.LoadXml(messageTemplageString);

            if (transferDiaryUtilities.FromUser != null)
            {
                messageDoc.SelectSingleNode("//FromUser").InnerText = transferDiaryUtilities.FromUser;
            }

            if (transferDiaryUtilities.ToUser != null)
            {
                messageDoc.SelectSingleNode("//ToUser").InnerText = transferDiaryUtilities.ToUser;
            }

            if (transferDiaryUtilities.Open)
            {
                messageDoc.SelectSingleNode("//DiaryStatus//Open").InnerText = "True";
            }

            if (transferDiaryUtilities.Close)
            {
                messageDoc.SelectSingleNode("//DiaryStatus//Close").InnerText = "True";
            }

            messageDoc.SelectSingleNode("//Dates//From").InnerText = transferDiaryUtilities.From;

            messageDoc.SelectSingleNode("//Dates//To").InnerText = transferDiaryUtilities.To;

            return messageDoc.SelectSingleNode("/");
        }

        private string GetTransferDiaryTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
                   <WPAUtil>
                      <Transfer>
                        <FromUser></FromUser>
                        <ToUser></ToUser>
                        <DiaryStatus>
                          <Open></Open>
                          <Close></Close>
                        </DiaryStatus>
                         <Dates>
                          <From></From>
                          <To></To>
                        </Dates>
                      </Transfer>   
                    </WPAUtil>
                 ");
            return oTemplate.ToString();
        }

        private XmlNode GetInputDocToPurgeDiary(PurgeDiaryUtilitiesDto purgeDiaryUtilities)
        {
            XmlDocument messageDoc = null;
            string messageTemplageString = string.Empty;

            messageTemplageString = this.GetPurgeDiaryTemplate();

            messageDoc = new XmlDocument();
            messageDoc.LoadXml(messageTemplageString);

            messageDoc.SelectSingleNode("//User").InnerText = purgeDiaryUtilities.purgediary.ToString().Trim();

            if (purgeDiaryUtilities.purgeOpenDiary)
            {
                messageDoc.SelectSingleNode("//DiaryStatus//Open").InnerText = "True";
            }

            if (purgeDiaryUtilities.purgeCloseDiary)
            {
                messageDoc.SelectSingleNode("//DiaryStatus//Close").InnerText = "True";
            }

            messageDoc.SelectSingleNode("//Dates//From").InnerText = purgeDiaryUtilities.purgeFromDate;

            messageDoc.SelectSingleNode("//Dates//To").InnerText = purgeDiaryUtilities.purgeToDate;

            return messageDoc.SelectSingleNode("/");
        }

        private string GetPurgeDiaryTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
                    <WPAUtil>
                        <Purge>
                            <User />
                            <DiaryStatus>
                                <Open></Open>
                                <Close />
                            </DiaryStatus>
                            <Dates>
                                <From />
                                <To />
                            </Dates>
                        </Purge>
                    </WPAUtil>
                 ");

            return oTemplate.ToString();
        }
}
}
