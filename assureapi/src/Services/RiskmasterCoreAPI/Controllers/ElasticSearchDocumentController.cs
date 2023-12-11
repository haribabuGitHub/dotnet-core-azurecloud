using System;
using System.Threading.Tasks;
using ElasticSearchAPI.Models;
using ElasticSearchAPI.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace ElasticSearchAPI.Controllers
{
    [Route("document-management/")]
    [ApiController]
    public class ElasticSearchDocumentController : BaseElasticController
    {
        public ElasticSearchDocumentController(IElasticSearchService service, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(service, configuration, httpContextAccessor)
        {
        }

        [HttpPost]
        [ProducesResponseType(typeof(APIMessageModel), StatusCodes.Status200OK)]
        [Route("documents")]
        public async Task<IActionResult> IndexDocument(UploadDocument document)
        {
            try
            {
                var objAPIMessageModel = _service.IndexDocument(document);
                if (objAPIMessageModel == null)
                {
                    return NotFound();
                }
                return await Task.Run(() => this.Ok(objAPIMessageModel));
            }
            catch (Exception ex)
            {
                return this.Ok(new APIMessageModel() { Message = ex.Message, Type = "Error" });
            }
        }

        [HttpDelete]
        [ProducesResponseType(typeof(APIMessageModel), StatusCodes.Status200OK)]
        [Route("documents/{documentId}")]
        public async Task<IActionResult> DeleteDocument(string documentId)
        {
            try
            {
                var objAPIMessageModel = _service.DeleteDocument(documentId);
                if (objAPIMessageModel == null)
                {
                    return NotFound();
                }
                return await Task.Run(() => this.Ok(objAPIMessageModel));
            }
            catch (Exception ex)
            {
                return this.Ok(new APIMessageModel() { Message = ex.Message, Type = "Error" });
            }
        }
              
    }
}