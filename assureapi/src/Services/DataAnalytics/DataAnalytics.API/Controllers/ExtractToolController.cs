// <copyright file="ExtractToolController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace DataAnalytics.API.Controllers
{
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Mvc;    
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Configuration;
    using Claims.ExtractTool;
    using Newtonsoft.Json;    
    using DataAnalytics.Application.Models;
    using NJsonSchema;
    using NJsonSchema.Generation;
    using Claims.Models;
    using System.Linq;
    using Microsoft.AspNetCore.Routing;
    using Claims.Common;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// ExtractToolController.
    /// </summary>
    [Route("extracttools")]
    [ApiController]
    public class ExtractToolController : ControllerBase
    {
        private readonly ILogger<ExtractToolController> logger;
        private readonly IConfiguration configKeys;
        private readonly LinkGenerator linkGenerator;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly ConnectionStrings ConnectionStringKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractToolController"/> class.
        /// </summary>
        /// <param name="logger">logger.</param>
        /// <param name="configuration">configuration.</param>
        public ExtractToolController(ILogger<ExtractToolController> logger, IConfiguration configuration, LinkGenerator generator, IHttpContextAccessor httpContextAccessor, ConnectionStrings connectionStrings)
        {
            this.logger = logger;
            this.configKeys = configuration;
            this.linkGenerator = generator;
            this.httpContextAccessor = httpContextAccessor;
            this.ConnectionStringKeys = connectionStrings;
        }

        /// <summary>
        /// Call Extract Tool.
        /// </summary>
        /// <param name="model">Extract Tool Model.</param>
        /// <returns>none</returns>
        [Route("extract", Name = "GenerateExtract")]
        [HttpPost]
        public IActionResult GenerateExtract(ExtractToolModel model)
        {
            string sRiskmasterAPI = configKeys.GetValue<string>("RiskmasterAPI");
            string sSearchAPI = configKeys.GetValue<string>("SearchAPI");
            string sdataAnalytsApi = configKeys.GetValue<string>("DataAnalyticsAPI");

            Dictionary<string, string> dict = new Dictionary<string, string> {
                { "clientid", model.ClientId },
                { "silentmode", "true" },
                { "languageCode", "1033" },
                { "RiskmasterAPI", sRiskmasterAPI},
                { "SearchAPI", sSearchAPI },
                { "DataAnalyticsAPI", sdataAnalytsApi },
                { "module", model.Module },
                { "submodule", model.Submodule },
                { "HTTPClientTimeOut", configKeys.GetValue<string>("HttpClientTimeOut") },
                { "token", model.Token },
                { "optionset", JsonConvert.SerializeObject(model.OptionSet) }
            };
            ExtractToolConsumer Consumer = new ExtractToolConsumer();
            return new OkObjectResult(Consumer.InitiateExtractProcess(dict, this.logger, this.ConnectionStringKeys, this.configKeys));
        }

        /// <summary>
        /// Get Extract Tool Options.
        /// </summary>
        /// <param name="model">Extract Tool Model.</param>
        /// <returns>none</returns>
        [Route("", Name = "GetExtractOptions")]
        [HttpOptions]
        public IActionResult GetExtractOptions()
        {
            JsonSchemaGeneratorSettings setting = new JsonSchemaGeneratorSettings
            {
                FlattenInheritanceHierarchy = true,
            };
            List<Link> linkoptions = new List<Link>();
            var schema = JsonSchema.FromType<ExtractToolModel>(setting);
            linkoptions.Add(this.GenerateLink("POST", "POST", "GenerateExtract", null, null, "generate extract", string.Empty));
            var requiredFields = schema.ActualProperties.Where(x => x.Value.IsRequired).Select(x => char.ToLowerInvariant(x.Key[0]) + x.Key.Substring(1));
            var myAnonymousType = new { links = linkoptions, properties = schema.ActualProperties, required = requiredFields, title = "Extract Options" };
            return new OkObjectResult(myAnonymousType);
        }

        private Link GenerateLink(string method, string rel, string routeName, object routeValue = null, JsonSchema schema = null, string title = "", string queryString = "")
        {
            var route = this.linkGenerator.GetUriByRouteValues(this.httpContextAccessor.HttpContext, routeName, routeValue);
            var href = CommonFunctions.FormatHref(route, this.configKeys, this.httpContextAccessor.HttpContext.Request.IsHttps) + queryString;
            Link link = new Link
            {
                Href = href,
                Method = method,
                Rel = rel,
                Title = title,
            };
            if (schema != null)
            {
                var requiredFields = schema.ActualProperties.Where(x => x.Value.IsRequired).Select(x => char.ToLowerInvariant(x.Key[0]) + x.Key.Substring(1));
                link.Schema = new { properties = schema.ActualProperties, required = requiredFields };
            }

            return link;
        }
    }
}
