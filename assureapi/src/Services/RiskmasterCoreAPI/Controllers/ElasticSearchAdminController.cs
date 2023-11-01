using System;
using System.Collections.Generic;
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
    [Route("admin-management/")]
    [ApiController]
    public class ElasticSearchAdminController : BaseElasticController
    {
        public ElasticSearchAdminController(IElasticSearchService service, IConfiguration configuration, IHostingEnvironment env) : base(service, configuration, env)
        {
        }

        //[HttpOptions]
        //[Route("indexoptions/{indexname}")]
        //public ActionResult<APIMessageModel> IndexOptions(string indexName)
        //{
        //    HalOptions halOptions = this.GetOptions<APIMessageModel>(indexName, "Index");
        //    return new APIMessageModel();
        //}

        [HttpPost]
        [ProducesResponseType(typeof(List<APIMessageModel>), StatusCodes.Status200OK)]
        [Route("indexes")]
        private async Task<IActionResult> CreateIndex(InputRequest inputRequest)
        {
            try
            {
                var lstAPIMessageModel = _service.CreateIndex(inputRequest);
                if (lstAPIMessageModel == null)
                {
                    return NotFound();
                }
                return await Task.Run(() => this.Ok(lstAPIMessageModel));
            }
            catch (Exception ex)
            {
                return this.Ok(new APIMessageModel() { Message = ex.Message });
            }
        }

        [HttpDelete]
        [ProducesResponseType(typeof(APIMessageModel), StatusCodes.Status200OK)]
        [Route("indexes")]
        private async Task<IActionResult> DeleteIndex(InputRequest inputRequest)
        {
            try
            {
                var objAPIMessageModel = _service.DeleteIndex(inputRequest);
                if (objAPIMessageModel == null)
                {
                    return NotFound();
                }
                return await Task.Run(() => this.Ok(objAPIMessageModel));
            }
            catch (Exception ex)
            {
                return this.Ok(new APIMessageModel() { Message = ex.Message });
            }
        }
    }
}