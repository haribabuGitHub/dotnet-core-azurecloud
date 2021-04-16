// <copyright file="CodeRelationshipsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Primitives;
    using Microsoft.Extensions.FileProviders;

    /// <summary>
        /// CodeRelationships Controller.
        /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class CodeRelationshipsController : NonFDMBaseController
    {
        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<CodeRelationshipsController> logger;

        /// <summary>
        /// AppSetting Keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// The file provider.
        /// </summary>
        private readonly IFileProvider fileProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="CodeRelationshipsController"/> class.
        /// </summary>
        /// <param name="configuration">AppSetting Configuration.</param>
        /// <param name="connectionStringProvider">ConnectionString List.</param>
        /// <param name="hostingEnv">Hosting Env.</param>
        /// <param name="actionDescriptorProvider">Action Descriptor Provider.</param>
        /// <param name="httpContextAccessor">Http Context Accessor.</param>
        public CodeRelationshipsController(
          IConfiguration configuration,
          IConnectionStringProvider connectionStringProvider,
          IWebHostEnvironment hostingEnv,
          IActionDescriptorCollectionProvider actionDescriptorProvider,
          IHttpContextAccessor httpContextAccessor,
          IFileProvider fileProvider)
          : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider)
        {
            this.configKeys = configuration;
            this.fileProvider = fileProvider;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.logger = logger;
        }

        /// <summary>
        /// Gets the Relationship SubType items.
        /// </summary>
        /// <returns>The Default Relationship SubType items.</returns>
        [Route("", Name = "coderelationships_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetRelationshipSubType()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            CodeRelationships objCodeRelationships = new CodeRelationships();
            CodeRelationshipsHelper objCodeRelationshipsHelper = new CodeRelationshipsHelper();
            this.CallCWS("CodeRelationshipsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, objCodeRelationships);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
            {
                objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
            }

            return new OkObjectResult(objCodeRelationships);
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
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            CodeRelationships objCodeRelationships = new CodeRelationships();
            CodeRelationshipsHelper objCodeRelationshipsHelper = new CodeRelationshipsHelper();
            objCodeRelationships.RelationshipType = relatioshiptypeid;
            this.CallCWS("CodeRelationshipsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, objCodeRelationships);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
            {
                objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
            }

            return new OkObjectResult(objCodeRelationships);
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
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            CodeRelationships objCodeRelationships = new CodeRelationships();
            CodeRelationshipsHelper objCodeRelationshipsHelper = new CodeRelationshipsHelper();
            objCodeRelationships.RelationshipType = relatioshiptypeid;
            objCodeRelationships.RelationshipSubType = relatioshipsubtypeid;
            this.CallCWS("CodeRelationshipsAdaptor.GetSubData", xmlTemplate, out sreturnValue, true, true, objCodeRelationships);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
            {
                objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
            }

            return new OkObjectResult(objCodeRelationships);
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
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
            {
                objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
            }

            return new OkObjectResult(objCodeRelationships);
        }

        /// <summary>
        /// Save the CodeRelationships.
        /// </summary>
        /// <param name="objCodeRelationships">CodeRelationships Instance.</param>
        /// <returns>Saved CodeRelationships Instance.</returns>
        [Route("", Name = "coderelationships_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveCodeRelationships(CodeRelationships objCodeRelationships)
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            CodeRelationshipsHelper objCodeRelationshipsHelper = new CodeRelationshipsHelper();
            objCodeRelationshipsHelper.PreSaveCodeRelationships(objCodeRelationships);
            this.CallCWS("CodeRelationshipsAdaptor.Save", xmlTemplate, out sreturnValue, true, true, objCodeRelationships);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            objCodeRelationshipsHelper.ClearPICache(sreturnValue, this.ClientId, this.configKeys, this.Request, this.logger);

            sreturnValue = string.Empty;
            var codeRelInput = objCodeRelationshipsHelper.SetCodeRelationInput(objCodeRelationships);
            this.CallCWS("CodeRelationshipsAdaptor.GetRelatedLossComponents", xmlTemplate, out sreturnValue, true, true, codeRelInput);
            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
            {
                objCodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
            }

            return new OkObjectResult(objCodeRelationships);
        }
    }
}