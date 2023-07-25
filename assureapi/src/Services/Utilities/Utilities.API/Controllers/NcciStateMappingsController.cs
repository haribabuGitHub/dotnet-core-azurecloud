// <copyright file="NcciStateMappingsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Claims.Settings;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.NcciStates;
    using Utilities.Infrastructure;

    /// <summary>
    /// The NcciStateMappingsController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class NcciStateMappingsController : NonFdmBaseController
    {
        /// <summary>
        /// ncciStateManagersAdaptor.
        /// </summary>
        private readonly INcciStateManagersAdaptor ncciStateManagersAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="NcciStateMappingsController"/> class.
        /// </summary>
        /// <param name="ncciStateManagerAdaptor">ncciStateManagerAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public NcciStateMappingsController(INcciStateManagersAdaptor ncciStateManagerAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.ncciStateManagersAdaptor = ncciStateManagerAdaptor ?? throw new ArgumentNullException(nameof(ncciStateManagerAdaptor));
        }

        /// <summary>
        /// CodesOptions.
        /// </summary>
        /// <returns>AnonymousType.</returns>
        [Route("", Name = "nccistatemappingsOptions")]
        [HttpOptions]
        public IActionResult NcciOptions()
        {
            Dictionary<string, string> requestParams = NcciStateHelper.GetQueryStrings(this.Request);
            bool isCount = requestParams.ContainsKey("_count");
            if (isCount)
            {
                requestParams.Remove("_count");
            }

            SysSettings sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings);
            Link link = new Link();
            List<Link> links = new List<Link>();
            var schema = NJsonSchema.JsonSchema.FromType<NcciStateRequestParam>();
            int start = NcciStateHelper.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(NcciStateHelper.GetQueryString(this.Request, "_start")) : 0;
            PageLinkBuilder paging = new PageLinkBuilder();
            int pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, this.ClientId);
            if (!string.IsNullOrEmpty(NcciStateHelper.GetQueryString(this.Request, "_num")))
            {
                pageSize = Convert.ToInt32(NcciStateHelper.GetQueryString(this.Request, "_num"));
            }

            start = start == 0 ? 0 : start / pageSize;
            string qs = PageLinkBuilder.PagingFromQueryStringNoCount(requestParams, start, pageSize);
            link.Href = CommonFunctions.FormatHref(this.Url.Link("nccistatemappings", null), this.Configuration, this.IsHttps) + qs;

            link.Schema = schema;
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            links.Add(link);

            var nccistateOptions = new { links, properties = schema.ActualProperties, title = "nccistatemappings" };
            return this.Ok(nccistateOptions);
        }

        /// <summary>
        /// Get the relationshiptype and subrelationshiptype dropdowns data.
        /// </summary>
        /// <returns>relationshiptype.</returns>
        [Route("relationshiptypes")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetRelationshipType()
        {
            MappingLists relTypeList = NcciStateHelper.RelationshipTypes(this.UserLogin, this.Configuration, this.ConnectionStrings, this.Request, this.ncciStateManagersAdaptor);
            return this.Ok(relTypeList);
        }

        /// <summary>
        /// Get the  Mappping data.
        /// </summary>
        /// <param name="objHttpMesg">The object HTTP mesg.</param>
        /// <returns>GetCodeRelationship.</returns>
        [Route("", Name = "nccistatemappings_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetNCCIStateMappings()
        {
            HalResponse<CodeRelationship> objCodeRelationship = NcciStateHelper.GetNCCIStateMappings(this.UserLogin, this.Configuration, this.ConnectionStrings, this.HttpContextAccessor, this.Request, this.ncciStateManagersAdaptor);
            objCodeRelationship.Embedded.Options = this.CreateAccessLinks("nccistatemappings");
            return this.Ok(objCodeRelationship);
        }

        /// <summary>
        /// Add Code Relationship.
        /// </summary>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel.</param>
        /// <returns>CodeRelationshipModel.</returns>
        [Route("", Name = "nccistatemappings_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult AddCodeRelationship(CodeRelationshipModel objCodeRelationshipModel)
        {
            CodeRelationshipModel ncciAddCodeRelationship = NcciStateHelper.AddCodeRelationship(this.UserLogin, this.Configuration, this.ConnectionStrings, this.ncciStateManagersAdaptor, objCodeRelationshipModel, this.Request);
            return this.Ok(ncciAddCodeRelationship);
        }

        /// <summary>
        /// Update  mapping.
        /// </summary>
        /// <param name="objCodeRelationshipModel">objCodeRelationshipModel.</param>
        /// <returns>True/False.</returns>
        [Route("", Name = "nccistatemappings_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateCodeRelationship(CodeRelationshipModel objCodeRelationshipModel)
        {
            CodeRelationshipModel ncciAddCodeRelationship = NcciStateHelper.UpdateCodeRelationship(this.UserLogin, this.Configuration, this.ConnectionStrings, this.ncciStateManagersAdaptor, objCodeRelationshipModel);
            return this.Ok(ncciAddCodeRelationship);
        }

        /// <summary>
        /// delete  mapping.
        /// </summary>
        /// <param name="rowId">rowID.</param>
        /// <returns>True/False.</returns>
        [Route("{rowId}", Name = "nccistatemappings_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteCodeRelationship(int rowId)
        {
            bool success;
            success = NcciStateHelper.DeleteNcciMapping(this.UserLogin, this.Configuration, this.ConnectionStrings, this.ncciStateManagersAdaptor, rowId);
            return this.Ok(success);
        }
    }
}