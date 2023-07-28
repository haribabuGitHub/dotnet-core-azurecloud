namespace Claims.API.Controllers
{
    using Claims.Application;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Infrastructure;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;

    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class DocumentsController : BaseController
    {
        public DocumentsController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment webHostEnvironment)
        : base(configuration, connectionStringProvider, webHostEnvironment)
        {
        }

        /// <summary>
        /// Options for the dicument resource.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>The links for the document resource.</returns>
        [HttpOptions]
        [Route("{documentsId:int}", Name = "DocumentsOptions")]
        public async Task<IActionResult> DocumentOptions(int documentId)
        {
            HalOptions halOptions = GetOptions<Document>(documentId, "Document");
            return await Task.Run(() => Ok(halOptions));
        }

        [HttpGet]
        [Route("", Name = "GetDocuments")]
        //[ModuleAuthorize(permissionType: "view", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "eventId", smsFunctionName: "event")]
        public async Task<IActionResult> GetDocuments()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            RequestData.SysFormName = "DocumentList";
            RequestData.ViewModel = new DocumentList();
            return await ProcessRequest();
        }

        [HttpGet]
        [Route("{documentId:int}", Name = "GetDocument")]
        //[ModuleAuthorize(permissionType: "view", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "eventId", smsFunctionName: "event")]
        public async Task<IActionResult> GetDocument(int documentId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            RequestData.SysFormName = "document";
            RequestData.SysFormId = documentId;
            RequestData.SysCmd = documentId > 0 ? Convert.ToInt32(EnumSystemCmd.Moveto) : Convert.ToInt32(EnumSystemCmd.Create);
            RequestData.ViewModel = new Document();
            return await ProcessRequest();
        }

        [Route("{documentId:int}", Name = "SaveDocument")]
        [HttpPut]
        //[ModuleAuthorize(permissionType: "edit", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "eventId", smsFunctionName: "event")]
        public async Task<IActionResult> SaveDocument(int documentId, Document document)
        {
            if (!ModelState.IsValid || !documentId.Equals(document.DocumentId))
            {
                return BadRequest(ModelState);
            }

            RequestData.SysFormName = "document";
            RequestData.SysFormId = document.DocumentId;
            RequestData.SysCmd = Convert.ToInt32(EnumSystemCmd.Save);
            document.Links = null;
            document.AssociatedEntities = null;
            RequestData.ViewModel = document;
            RequestData.SysExData = new BetterExpando(JsonConvert.DeserializeObject<IDictionary<string, object>>(document.SysExData.ToString()));
            return await ProcessRequest();
        }

        [Route("", Name = "CreateDocument")]
        [HttpPost]
        //[ModuleAuthorize(permissionType: "add", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "eventId", smsFunctionName: "event")]
        public async Task<IActionResult> CreateDocument(Document document)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            RequestData.SysFormName = "document";
            RequestData.SysCmd = Convert.ToInt32(EnumSystemCmd.Save);
            document.Links = null;
            document.AssociatedEntities = null;
            RequestData.ViewModel = document;
            RequestData.SysExData = new BetterExpando(JsonConvert.DeserializeObject<IDictionary<string, object>>(document.SysExData.ToString()));
            return await ProcessRequest();
        }

        /// <summary>
        /// Deletes the event.
        /// </summary>
        /// <param name="documentId">The event identifier.</param>
        /// <returns>Is the event instance deleted.</returns>
        [Route("{documentId}", Name = "DeleteDocument")]
        [HttpDelete]
        //[ModuleAuthorize(permissionType: "delete", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "eventId", smsFunctionName: "event")]
        public async Task<IActionResult> DeleteDocument(int documentId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            RequestData.SysFormName = "document";
            RequestData.SysFormId = documentId;
            RequestData.SysCmd = Convert.ToInt32(EnumSystemCmd.Delete);
            RequestData.ViewModel = new Document();
            return await ProcessRequest();
        }

        protected override void GenerateSelfLink(IUrlHelper url)
        {
            base.GenerateSelfLink(url);
            Document response = ResponseData.ViewModel as Document;
            int recordId = Math.Max(response.DocumentId, RequestData.SysFormId);
            if (recordId > 0)
            {
                GetRoute = GetFetchLink(url, recordId);
                response.AssociatedEntities.Add("self", new LinkObject(GetRoute));
            }
        }

        protected override string GetFetchLink(IUrlHelper url, int recordId)
        {
            if (!url.ActionContext.RouteData.Values.ContainsKey("documentId"))
            {
                url.ActionContext.RouteData.Values.Add("documentId", recordId);
            }

            return Url.Link("GetDocument", new { documentId = recordId });
        }

        protected override List<Link> GetResourceSpecificLinks(object routeDataValues, int resourceId)
        {
            List<Link> links = new List<Link>();
            Link link = default(Link);
            if (resourceId > 0)
            {
                if (UserLogin.IsAllowedEx(11000, FormBase.RMO_UPDATE))
                {
                    link = new Link
                    {
                        Method = HttpMethod.Put.Method,
                        Rel = "save event",
                        Href = Url.Link("SaveEvent", new { eventId = resourceId })
                    };
                    links.Add(link);
                }

                if (UserLogin.IsAllowedEx(11000, FormBase.RMO_DELETE))
                {
                    link = new Link
                    {
                        Method = HttpMethod.Delete.Method,
                        Rel = "delete event",
                        Href = Url.Link("DeleteEvent", new { eventId = resourceId })
                    };
                    links.Add(link);
                }
            }
            else
            {
                if (UserLogin.IsAllowedEx(11000, FormBase.RMO_CREATE))
                {
                    link = new Link
                    {
                        Method = HttpMethod.Post.Method,
                        Rel = "save event",
                        Href = Url.Link("CreateEvent", null)
                    };
                    links.Add(link);
                }
            }

            return links;
        }

        protected override void ProcessResponse()
        {
            Document response = ResponseData.ViewModel as Document;
            List<Link> links = response.Links ??= new List<Link>();
            Link link = new Link
            {
                Method = response.DocumentId > 0 ? HttpMethod.Put.Method : HttpMethod.Post.Method,
                Rel = "save document",
                Href = response.DocumentId > 0 ? Url.Link("SaveDocument", new { documentId = response.DocumentId }) : Url.Link("CreateDocument", null),
            };
            links.Add(link);

            if (UserLogin.IsAllowedEx(11000, FormBase.RMO_DELETE))
            {
                link = new Link
                {
                    Method = HttpMethod.Delete.Method,
                    Rel = "delete document",
                    Href = Url.Link("DeleteDocument", new { documentId = response.DocumentId })
                };
                links.Add(link);
            }
        }
    }
}