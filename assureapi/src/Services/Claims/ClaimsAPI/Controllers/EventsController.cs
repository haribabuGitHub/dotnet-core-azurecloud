namespace Claims.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Claims.Application;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Infrastructure;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class EventsController : BaseController
    {
        public EventsController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment webHostEnvironment, ILogger<EventsController> logger)
        : base(configuration, connectionStringProvider, webHostEnvironment, logger)
        {
            fieldByPass = new List<string>() { "EventNumber", "TimeReported", "TimeOfEvent" };
        }

        /// <summary>
        /// Options for the event resource.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <returns>The links for the event resource.</returns>
        [HttpOptions]
        [Route("{eventId:int}", Name = "EventOptions")]
        public async Task<IActionResult> EventOptions(int eventId)
        {
            HalOptions halOptions = GetOptions<Event>(eventId, "Event");
            return await Task.Run(() => Ok(halOptions));
        }

        [HttpGet]
        [Route("{eventId:int}", Name = "GetEvent")]
        [ModuleAuthorize(permissionType: "view", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "eventId", smsFunctionName: "event")]
        public async Task<IActionResult> GetEvent(int eventId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            RequestData.SysFormName = "event";
            RequestData.SysFormId = eventId;
            RequestData.SysCmd = eventId > 0 ? Convert.ToInt32(EnumSystemCmd.Moveto) : Convert.ToInt32(EnumSystemCmd.Create);
            RequestData.ViewModel = new Event();
            return await ProcessRequest();
        }

        [Route("{eventId:int}", Name = "SaveEvent")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "edit", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "eventId", smsFunctionName: "event")]
        public async Task<IActionResult> SaveEvent(int eventId, Event eventInstance)
        {
            if (!ModelState.IsValid || !eventId.Equals(eventInstance.EventId))
            {
                return BadRequest(ModelState);
            }

            RequestData.SysFormName = "event";
            RequestData.SysFormId = eventInstance.EventId;
            RequestData.SysCmd = Convert.ToInt32(EnumSystemCmd.Save);
            eventInstance.Links = null;
            eventInstance.AssociatedEntities = null;
            RequestData.ViewModel = eventInstance;
            RequestData.SysExData = new BetterExpando(JsonConvert.DeserializeObject<IDictionary<string, object>>(eventInstance.SysExData.ToString()));
            return await ProcessRequest();
        }

        [Route("", Name = "CreateEvent")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "add", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "eventId", smsFunctionName: "event")]
        public async Task<IActionResult> CreateEvent(Event eventInstance)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            RequestData.SysFormName = "event";
            RequestData.SysFormId = eventInstance.EventId;
            RequestData.SysCmd = Convert.ToInt32(EnumSystemCmd.Save);
            eventInstance.Links = null;
            eventInstance.AssociatedEntities = null;
            RequestData.ViewModel = eventInstance;
            RequestData.SysExData = new BetterExpando(JsonConvert.DeserializeObject<IDictionary<string, object>>(eventInstance.SysExData.ToString()));
            return await ProcessRequest();
        }

        /// <summary>
        /// Deletes the event.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <returns>Is the event instance deleted.</returns>
        [Route("{eventId}", Name = "DeleteEvent")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "delete", defautlTableName: "DefaultTableName", tableName: "TableName", recordId: "eventId", smsFunctionName: "event")]
        public async Task<IActionResult> DeleteEvent(int eventId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            RequestData.SysFormName = "event";
            RequestData.SysFormId = eventId;
            RequestData.SysCmd = Convert.ToInt32(EnumSystemCmd.Delete);
            RequestData.ViewModel = new Event();
            return await ProcessRequest();
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>Test route for platform testing.</returns>
        [HttpGet]
        [Route("eventstest")]
        [AllowAnonymous]
        public IActionResult EventsTest()
        {
            string success = "Connected With Events Services master";
            return new OkObjectResult(success);
        }

        protected override void GenerateSelfLink(IUrlHelper url)
        {
            base.GenerateSelfLink(url);
            Event response = ResponseData.ViewModel as Event;
            int recordId = Math.Max(response.EventId, RequestData.SysFormId);
            if (recordId > 0)
            {
                GetRoute = GetFetchLink(url, recordId);
                response.AssociatedEntities.Add("self", new LinkObject(GetRoute));
            }
        }

        protected override string GetFetchLink(IUrlHelper url, int recordId)
        {
            if (!url.ActionContext.RouteData.Values.ContainsKey("eventId"))
            {
                url.ActionContext.RouteData.Values.Add("eventId", recordId);
            }

            return Url.Link("GetEvent", new { eventId = recordId });
        }

        protected override List<Link> GetResourceSpecificLinks(object routeDataValues, int resourceId)
        {
            List<Link> links = new();
            Link link;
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
            Event response = ResponseData.ViewModel as Event;
            List<Link> links = response.Links ??= new List<Link>();
            Link link = new()
            {
                Method = response.EventId > 0 ? HttpMethod.Put.Method : HttpMethod.Post.Method,
                Rel = "save event",
                Href = response.EventId > 0 ? Url.Link("SaveEvent", new { eventId = response.EventId }) : Url.Link("CreateEvent", null),
            };
            links.Add(link);

            if (UserLogin.IsAllowedEx(11000, FormBase.RMO_DELETE))
            {
                link = new Link
                {
                    Method = HttpMethod.Delete.Method,
                    Rel = "delete event",
                    Href = Url.Link("DeleteEvent", new { eventId = response.EventId })
                };
                links.Add(link);
            }
        }
        protected override void ProcessView(UXImpl xsltReference, XDocument view)
        {
            Event response = this.ResponseData.ViewModel as Event;
            string prefXml = this.UserPrefXML;
            xsltReference.IsImportantEvent = false;
            if (!string.IsNullOrEmpty(prefXml) && response.EventId > 0)
            {
                XDocument xmlUserPrefDocument = XDocument.Parse(prefXml);
                xsltReference.IsImportantEvent = xmlUserPrefDocument.Descendants("ImpEvent").Elements("events").Any(x => x.Attribute("eventId").Value.Equals(response.EventId.ToString()));
            }
        }
    }
}