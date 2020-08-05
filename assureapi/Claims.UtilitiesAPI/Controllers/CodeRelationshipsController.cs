// <copyright file="CodeRelationshipsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Models;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// CodeRelationships Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class CodeRelationshipsController : NonFDMBaseController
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
        /// Initializes a new instance of the <see cref="CodeRelationshipsController"/> class.
        /// </summary>
        /// <param name="configuration">AppSetting Configuration.</param>
        /// <param name="connectionStringProvider">ConnectionString List.</param>
        public CodeRelationshipsController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
            : base(configuration, connectionStringProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Gets the Relationship SubType items.
        /// </summary>
        /// <returns>The Default Relationship SubType items.</returns>
        [Route("")]
        [HttpGet]
        public IActionResult GetRelationshipSubType()
        {
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                CodeRelationships objCodeRelationships = new CodeRelationships();
                CodeRelationshipsHelper objCodeRelationshipsHelper = new CodeRelationshipsHelper();
                this.CallCWS("CodeRelationshipsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, objCodeRelationships);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
                {
                    objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache);
                }

                return new OkObjectResult(objCodeRelationships);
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
        /// Gets the Relationship SubType items based on Relatioship type identifier.
        /// </summary>
        /// <param name="relatioshiptypeid">Relatioship type identifier.</param>
        /// <returns>The Relationship SubType items.</returns>
        [Route("{relatioshiptypeid:int}")]
        [HttpGet]
        public IActionResult GetRelationshipSubType([FromRoute]int relatioshiptypeid)
        {
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                CodeRelationships objCodeRelationships = new CodeRelationships();
                CodeRelationshipsHelper objCodeRelationshipsHelper = new CodeRelationshipsHelper();
                objCodeRelationships.RelationshipType = relatioshiptypeid;
                this.CallCWS("CodeRelationshipsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, objCodeRelationships);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
                {
                    objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache);
                }

                return new OkObjectResult(objCodeRelationships);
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
        /// Gets the List of Code Types.
        /// </summary>
        /// <param name="relatioshiptypeid">Relatioship type identifier.</param>
        /// <param name="relatioshipsubtypeid">RelatioshipSub type identifier.</param>
        /// <returns>The List of Code Types.</returns>
        [Route("{relatioshiptypeid:int}/relatioshipsubtype/{relatioshipsubtypeid:int}")]
        [HttpGet]
        public IActionResult GetCodeListTypes([FromRoute]int relatioshiptypeid, [FromRoute]int relatioshipsubtypeid)
        {
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                CodeRelationships objCodeRelationships = new CodeRelationships();
                CodeRelationshipsHelper objCodeRelationshipsHelper = new CodeRelationshipsHelper();
                objCodeRelationships.RelationshipType = relatioshiptypeid;
                objCodeRelationships.RelationshipSubType = relatioshipsubtypeid;
                this.CallCWS("CodeRelationshipsAdaptor.GetSubData", xmlTemplate, out sreturnValue, true, true, objCodeRelationships);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
                {
                    objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache);
                }

                return new OkObjectResult(objCodeRelationships);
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
        /// Gets the AvailableComponents.
        /// </summary>
        /// <param name="relatioshiptypeid">Relatioship type identifier.</param>
        /// <param name="relatioshipsubtypeid">RelatioshipSub type identifier.</param>
        /// <param name="codeid">Selected CodeId.</param>
        /// <returns>The AvailableComponents.</returns>
        [Route("{relatioshiptypeid:int}/relatioshipsubtype/{relatioshipsubtypeid:int}/Codetype/{codeid:int}")]
        [HttpGet]
        public IActionResult GetAvailableComponents([FromRoute]int relatioshiptypeid, [FromRoute]int relatioshipsubtypeid, [FromRoute]int codeid)
        {
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                CodeRelationships objCodeRelationships = new CodeRelationships();
                CodeRelationshipsHelper objCodeRelationshipsHelper = new CodeRelationshipsHelper();
                objCodeRelationships.RelationshipType = relatioshiptypeid;
                objCodeRelationships.RelationshipSubType = relatioshipsubtypeid;
                objCodeRelationships.SelectedClaimTypeCode = codeid;
                this.CallCWS("CodeRelationshipsAdaptor.GetRelatedLossComponents", xmlTemplate, out sreturnValue, true, true, objCodeRelationships);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
                {
                    objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache);
                }

                return new OkObjectResult(objCodeRelationships);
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
        /// Save the CodeRelationships.
        /// </summary>
        /// <param name="objCodeRelationships">CodeRelationships Instance.</param>
        /// <returns>Saved CodeRelationships Instance.</returns>
        [Route("")]
        [HttpPost]
        public IActionResult SaveCodeRelationships(CodeRelationships objCodeRelationships)
        {
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                CodeRelationshipsHelper objCodeRelationshipsHelper = new CodeRelationshipsHelper();
                objCodeRelationshipsHelper.PreSaveCodeRelationships(objCodeRelationships);
                this.CallCWS("CodeRelationshipsAdaptor.Save", xmlTemplate, out sreturnValue, true, true, objCodeRelationships);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
                {
                    objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache);
                }

                return new OkObjectResult(objCodeRelationships);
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