using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ElasticSearchAPI.Helper;
using ElasticSearchAPI.Models;
using ElasticSearchAPI.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace ElasticSearchAPI.Controllers
{    
    public abstract class BaseElasticController : ControllerBase
    {
        protected readonly IElasticSearchService _service;
        protected readonly IConfiguration _configuration;
        protected readonly IHttpContextAccessor _httpContextAccessor;
        public BaseElasticController(IElasticSearchService service, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _service = service;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            ConfigModel.JsonPath= Directory.GetCurrentDirectory() + "\\JSON\\";
            _service.InputRequest = _httpContextAccessor.HttpContext.Items["InputRequest"] as InputRequest;

        }

        protected HalOptions GetOptions<T>(string resourceId, string resourceTitle)
        {
            IDictionary<object, object> routeDataValues = this.Request.HttpContext.Items;
            //IDictionary<string, object> routeDataValues = this.Request.GetRouteData().Values;
            //var schema = JsonSchema4.FromTypeAsync<T>().Result;
            //List<Link> links = this.GetResourceSpecificLinks(routeDataValues, resourceId);
            //if (this.UserLogin.IsAllowedEx(this.SystemSecurityId, FormBase.RMO_VIEW))
            //{
            //    Link link = new Link();
            //    link.Method = HttpMethod.Get.Method;
            //    link.Rel = "fetch";
            //    link.Href = this.Request.RequestUri.AbsoluteUri;
            //    links.Add(link);
            //}

            //links.Where(x => x.Method.Equals(HttpMethod.Post.Method, StringComparison.InvariantCultureIgnoreCase) || x.Method.Equals(HttpMethod.Put.Method, StringComparison.InvariantCultureIgnoreCase)).ToList().ForEach(
            //    x =>
            //    {
            //        x.Schema = new { properties = schema.ActualProperties };
            //    });

            //HalOptions halOptions = new HalOptions(links);
            //halOptions.properties = schema.ActualProperties;
            //halOptions.Title = resourceTitle;
            //return halOptions;

            return new HalOptions(null);
        }
    }
}