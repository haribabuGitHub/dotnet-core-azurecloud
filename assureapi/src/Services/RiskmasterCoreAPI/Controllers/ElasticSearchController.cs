using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ElasticSearchAPI.Helper;
using ElasticSearchAPI.Models;
using ElasticSearchAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace ElasticSearchAPI.Controllers
{    
    // [Authorize]
    [Route("search-management/")]
    [ApiController]
    public class ElasticSearchController : BaseElasticController
    {
        public ElasticSearchController(IElasticSearchService service, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(service, configuration, httpContextAccessor)
        {
        }

        [HttpPost]
       [ProducesResponseType(typeof(SearchResultModel), StatusCodes.Status200OK)]
        [Route("complete-search")]
        public async Task<IActionResult> CompleteSearch(ElasticSearchInputRequest searchRequest)
        {
            try
            {
                var objSearchResultModel = _service.CompleteSearch(searchRequest);
                if (objSearchResultModel == null)
                {
                    return NotFound();
                }
                return await Task.Run(() => this.Ok(objSearchResultModel));
            }
            catch (Exception ex)
            {
                return this.Ok(new APIMessageModel() { Message = ex.Message, Type = "Error" });
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(SearchResultModel), StatusCodes.Status200OK)]
        [Route("content-search")]
        public async Task<IActionResult> ContentSearch(ElasticSearchInputRequest searchRequest)
        {
            try
            {
                var objSearchResultModel = _service.ContentSearch(searchRequest);
                if (objSearchResultModel == null)
                {
                    return NotFound();
                }
                return await Task.Run(() => this.Ok(objSearchResultModel));
            }
            catch (Exception ex)
            {
                return this.Ok(new APIMessageModel() { Message = ex.Message, Type = "Error" });
            }
        }                
    }
}