// <copyright file="CodeRelationshipsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;

    /// <summary>
    /// CodeRelationships Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class CodeRelationshipsController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CodeRelationshipsController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public CodeRelationshipsController(ISharedServices sharedServices, ICommonService commonService)
          : base(sharedServices, commonService)
        {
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
            CodeRelationships objCodeRelationships = new ();
            this.CallCWS("CodeRelationshipsAdaptor.Get", xmlTemplate, out string sreturnValue, true, true, objCodeRelationships);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            using (LocalCache objCache = new (this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                CodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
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
        public IActionResult GetRelationshipSubType([FromRoute] int relatioshiptypeid)
        {
            XElement xmlTemplate = null;
            CodeRelationships objCodeRelationships = new ()
            {
                RelationshipType = relatioshiptypeid,
            };
            this.CallCWS("CodeRelationshipsAdaptor.Get", xmlTemplate, out string sreturnValue, true, true, objCodeRelationships);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            using (LocalCache objCache = new (this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                CodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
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
        public IActionResult GetCodeListTypes([FromRoute] int relatioshiptypeid, [FromRoute] int relatioshipsubtypeid)
        {
            XElement xmlTemplate = null;
            CodeRelationships objCodeRelationships = new ()
            {
                RelationshipType = relatioshiptypeid,
                RelationshipSubType = relatioshipsubtypeid,
            };
            this.CallCWS("CodeRelationshipsAdaptor.GetSubData", xmlTemplate, out string sreturnValue, true, true, objCodeRelationships);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            using (LocalCache objCache = new (this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                CodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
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
        public IActionResult GetAvailableComponents([FromRoute] int relatioshiptypeid, [FromRoute] int relatioshipsubtypeid, [FromRoute] int codeid)
        {
            XElement xmlTemplate = null;
            CodeRelationships objCodeRelationships = new ()
            {
                RelationshipType = relatioshiptypeid,
                RelationshipSubType = relatioshipsubtypeid,
                SelectedClaimTypeCode = codeid,
            };
            this.CallCWS("CodeRelationshipsAdaptor.GetRelatedLossComponents", xmlTemplate, out string sreturnValue, true, true, objCodeRelationships);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            using (LocalCache objCache = new (this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                CodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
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
        public async Task<IActionResult> SaveCodeRelationships(CodeRelationships objCodeRelationships)
        {
            XElement xmlTemplate = null;
            CodeRelationshipsHelper.PreSaveCodeRelationships(objCodeRelationships);
            this.CallCWS("CodeRelationshipsAdaptor.Save", xmlTemplate, out string sreturnValue, true, true, objCodeRelationships);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            await CodeRelationshipsHelper.ClearPICache(sreturnValue, this.ClientId, this.Configuration, this.Request);
            var codeRelInput = CodeRelationshipsHelper.SetCodeRelationInput(objCodeRelationships);
            this.CallCWS("CodeRelationshipsAdaptor.GetRelatedLossComponents", xmlTemplate, out sreturnValue, true, true, codeRelInput);
            using (LocalCache objCache = new (this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                CodeRelationshipsHelper.LoadCodeRelationships(objCodeRelationships, objCache, sreturnValue);
            }

            return this.Ok(objCodeRelationships);
        }
    }
}