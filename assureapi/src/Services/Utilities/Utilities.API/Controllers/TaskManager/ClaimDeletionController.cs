// <copyright file="ClaimDeletionController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers.Taskmanager
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml;
    using Claims.Common;
    using Claims.Core;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using Utilities.API.Helpers.TaskManager;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// ClaimDeletion Controller class.
    /// </summary>
    /// <seealso cref="Claims.UtilitiesAPI.Controllers.NonFdmBaseController" />
    [Route("claimdeletion")]
    [ApiController]
    [Authorize]
    public class ClaimDeletionController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimDeletionController"/> class.
        /// </summary>
        /// <param name="sharedServices">The configuration.</param>
        /// <param name="commonService">The commonService.</param>
        public ClaimDeletionController(ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
        }

        /// <summary>
        /// Claim Deletion Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>object of ClaimDeletionData model class.</returns>
        [Route("{optionsetId:int}", Name = "claimdeletiondata")]
        [HttpGet]
        public IActionResult ClaimDeletionData(int optionsetId)
        {
            XmlDocument doc = new XmlDocument();
            ClaimDeletionData claimDeletion = new ClaimDeletionData();
            string xml = new TaskManagerHelper().GetSettingXML(optionsetId, "CDSettings", this.UserLogin.objRiskmasterDatabase.ConnectionString, out _);
            if (!string.IsNullOrEmpty(xml))
            {
                doc.LoadXml(xml);
                var rows = doc.SelectNodes("//claimstatus");
                XmlNodeList nodes = doc.SelectNodes("//controlarray/result");
                foreach (XmlElement node in nodes)
                {
                    var element = node.ParentNode.SelectSingleNode("//controlarray/@type");
                    if (element.Value.Equals("codelookupmultitext"))
                    {
                        var attribute = doc.CreateAttribute("json", "Array", string.Empty);
                        attribute.InnerText = "true";
                        node.Attributes.Append(attribute);
                    }
                }

                if (rows.Count == 1)
                {
                    var attribute = doc.CreateAttribute("json", "Array", string.Empty);
                    attribute.InnerText = "true";
                    var node = rows.Item(0) as XmlElement;
                    node.Attributes.Append(attribute);
                }

                claimDeletion = doc.InnerXml.ToString().DeserializeXML<ClaimDeletionData>();
            }

            return this.Ok(claimDeletion);
        }

        /// <summary>
        /// Save ClaimDeletion data.
        /// </summary>
        /// <param name="claimDeletion">the claimDeletion.</param>
        /// <returns>object of apiMessage.</returns>
        [Route("", Name = "claimdeletion_save")]
        [HttpPost]
        public IActionResult ClaimDeletion(ClaimDeletionData claimDeletion)
        {
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            TMModel objTMModel = new TMModel
            {
                XmlSettingsName = "CDSettings",
                //// TaskManagerXml = claimDeletion.TaskManagerXml,
                OptionSetXml = JsonConvert.DeserializeXmlNode(JsonConvert.SerializeObject(claimDeletion), "ClaimDeletion").OuterXml,
                OptionSetName = claimDeletion.OptionSetName,
            };
            List<ApiMessage> lstMessages = taskManagerHelper.ProcessRequest(ref objTMModel, "ClaimDeletion", claimDeletion.TaskManager.CronExpression, this.UserLogin, this.Configuration, this.ConnectionStrings);

            if (lstMessages.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = lstMessages.FirstOrDefault().Message, Type = MessageType.ERROR });
            }

            return this.Ok(new ApiMessage() { Message = Globalization.GetString("save", this.ClientId), Type = MessageType.SUCCESS });
        }
    }
}