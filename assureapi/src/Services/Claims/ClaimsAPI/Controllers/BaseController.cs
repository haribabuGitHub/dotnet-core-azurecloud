using System;

namespace Claims.API.Controllers
{
    using Claims.API.Helper;
    using Claims.Application;
    using Claims.Common;
    using Claims.Db;
    using Claims.Infrastructure;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Primitives;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Xsl;
    public abstract class BaseController : ControllerBase
    {
        /// <summary>
        /// The XSL html notation transform
        /// </summary>
        private static XslCompiledTransform xslHTMLTransform = default;

        /// <summary>
        /// The XSL html notation transform
        /// </summary>
        private static XslCompiledTransform xslHTMLTransformForPdf = default;

        /// <summary>
        /// The XSL java script object notation transform
        /// </summary>
        private static XslCompiledTransform xslJsonTransform = default;

        private readonly IConfiguration configuration;

        protected List<string> fieldByPass = new List<string>();

        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// The has sibling
        /// </summary>
        private readonly bool hasSibling = default;

        private readonly IWebHostEnvironment webHostEnvironment;
        
        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// The m_i client identifier
        /// </summary>
        private int? clientId = default;

        private string dsnName = string.Empty;

        /// <summary>
        /// The form name
        /// </summary>
        private string formname = string.Empty;

        /// <summary>
        /// The is from user interface.
        /// </summary>
        private bool? isFromUX = default;

        /// <summary>
        /// The request data
        /// </summary>
        private RequestData requestData = default;

        /// <summary>
        /// The user login
        /// </summary>
        private UserLogin userLogin = null;

        private string userName = string.Empty;

        /// <summary>
        /// The User Preference XML
        /// </summary>
        private string userprefxml = string.Empty;

        /// <summary>
        /// The view identifier
        /// </summary>
        private int? viewId = default;

        private string authToken;

        protected BaseController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment webHostEnvironment, ILogger logger)
        {
            this.configuration = configuration;
            connectionStrings = connectionStringProvider.GetConnectionStrings();
            this.webHostEnvironment = webHostEnvironment;
            this.logger = logger;
        }

        protected string AuthenticationToken
        {
            get
            {
                if (string.IsNullOrEmpty(this.authToken))
                {
                    this.Request.Headers.TryGetValue("Authorization", out StringValues value);
                    this.authToken = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.authToken;
            }
        }

        /// <summary>
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        public UserLogin UserLogin
        {
            get
            {
                userLogin ??= new UserLogin(UserName, DSNName, ClientId, configuration, connectionStrings, AuthenticationToken, webHostEnvironment);

                return userLogin;
            }
        }

        /// <summary>
        /// Gets or sets the child screen form name.
        /// </summary>
        /// <value>
        /// The child screen form name.
        /// </value>
        protected string ChildScreenFormname
        {
            get
            {
                if (string.IsNullOrEmpty(formname))
                {
                    return requestData.SysFormName;
                }
                else
                {
                    return formname;
                }
            }

            set => formname = value;
        }

        /// <summary>
        /// Gets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        protected virtual int ClientId
        {
            get
            {
                if (!clientId.HasValue)
                {
                    if (configuration.GetValue<bool>("CloudDeployed"))
                    {
                        clientId = Request.Headers.TryGetValue("clientId", out StringValues value) ?
                        Convert.ToInt32(RMCryptography.DecryptString(value)) : 0;
                    }
                    else
                    {
                        clientId = default(int);
                    }
                }

                return clientId.Value;
            }
        }

        protected virtual string DSNName
        {
            get
            {
                if (string.IsNullOrEmpty(dsnName))
                {
                    Request.Headers.TryGetValue("dsnName", out StringValues value);
                    dsnName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return dsnName;
            }
        }

        /// <summary>
        /// Gets or sets the get route.
        /// </summary>
        /// <value>
        /// The get route.
        /// </value>
        protected string GetRoute { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ignore is permission enabled].
        /// </summary>
        /// <value>
        /// <c>true</c> if [ignore is permission enabled]; otherwise, <c>false</c>.
        /// </value>
        protected bool IgnoreIsPermissionEnabled { get; set; }

        /// <summary>
        /// Gets a value indicating whether this instance is from user interface.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is from user interface; otherwise, <c>false</c>.
        /// </value>
        protected bool IsFromUX
        {
            get
            {
                if (!isFromUX.HasValue)
                {
                    Request.Headers.TryGetValue("IsFromUX", out StringValues value);
                    isFromUX = !string.IsNullOrEmpty(value.ToString()) && Conversion.ConvertStrToBool(value.ToString());
                }

                return isFromUX.Value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is permission enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is permission enabled; otherwise, <c>false</c>.
        /// </value>
        protected bool IsPermissionEnabled { get; set; }

        /// <summary>
        /// Gets the request data.
        /// </summary>
        /// <value>
        /// The request data.
        /// </value>
        protected RequestData RequestData
        {
            get
            {
                if (object.ReferenceEquals(requestData, default(RequestData)))
                {
                    requestData = new RequestData(IsFromUX, ClientId)
                    {
                        SysSid = 11000,
                    };
                }

                return requestData;
            }
        }

        /// <summary>
        /// Gets or sets the response data.
        /// </summary>
        /// <value>
        /// The response data.
        /// </value>
        protected RequestData ResponseData { get; set; }

        protected virtual string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(userName))
                {
                    Request.Headers.TryGetValue("userName", out StringValues value);
                    userName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return userName;
            }
        }

        /// <summary>
        /// Gets or sets the User preference XML.
        /// </summary>
        /// <value> User preference XML </value>
        protected string UserPrefXML
        {
            get
            {
                if (string.IsNullOrEmpty(userprefxml))
                {
                    userprefxml = GetUserPrefXML();
                }

                return userprefxml;
            }

            set => userprefxml = value;
        }

        protected int ViewId
        {
            get
            {
                if (!viewId.HasValue)
                {
                    Request.Headers.TryGetValue("ViewId", out StringValues value);
                    viewId = !string.IsNullOrEmpty(value.ToString()) ? Conversion.ConvertStrToInteger(value.ToString()) : default;
                }

                return viewId.Value;
            }
        }

        /// <summary>
        /// Gets the XSL html transform.
        /// </summary>
        /// <value>
        /// The XSL html transform.
        /// </value>
        protected XslCompiledTransform XslHTMLTransform
        {
            get
            {
                if (BaseController.xslHTMLTransform == default(XslCompiledTransform))
                {
#pragma warning disable S2696 // Instance members should not write to "static" fields
                    BaseController.xslHTMLTransform = new XslCompiledTransform();
#pragma warning restore S2696 // Instance members should not write to "static" fields
                }

                return BaseController.xslHTMLTransform;
            }
        }

        /// <summary>
        /// Gets the XSL html transform for pdf file.
        /// </summary>
        /// <value>
        /// The XSL html transform.
        /// </value>
        protected XslCompiledTransform XslHTMLTransformForPdf
        {
            get
            {
                if (BaseController.xslHTMLTransformForPdf == default(XslCompiledTransform))
                {
#pragma warning disable S2696 // Instance members should not write to "static" fields
                    BaseController.xslHTMLTransformForPdf = new XslCompiledTransform();
#pragma warning restore S2696 // Instance members should not write to "static" fields
                }

                return BaseController.xslHTMLTransformForPdf;
            }
        }


        /// <summary>
        /// Gets the XSL java script object transform.
        /// </summary>
        /// <value>
        /// The XSL java script object transform.
        /// </value>
        protected XslCompiledTransform XslJsonTransform
        {
            get
            {
                if (xslJsonTransform == default(XslCompiledTransform))
                {
#pragma warning disable S2696 // Instance members should not write to "static" fields
                    xslJsonTransform = new XslCompiledTransform(true);
#pragma warning restore S2696 // Instance members should not write to "static" fields
                    XsltSettings xsltSettings = new XsltSettings
                    {
                        EnableScript = true
                    };
                    XmlUrlResolver xmlUrlResolver = new XmlUrlResolver();
                    xslJsonTransform.Load(Path.Combine(webHostEnvironment.ContentRootPath, Path.Combine("App_Data", "jsonTransform.xslt")), xsltSettings, xmlUrlResolver);
                }

                return xslJsonTransform;
            }
        }

        /// <summary>
        /// Generates the self link.
        /// </summary>
        protected virtual void GenerateSelfLink(IUrlHelper url)
        {
            if (ResponseData.ViewModel.AssociatedEntities == null)
            {
                ResponseData.ViewModel.AssociatedEntities = new Dictionary<string, LinkObject>();
            }
        }

        /// <summary>
        /// Generates the sibling link.
        /// </summary>
        protected virtual void GenerateSiblingLink()
        {
            if (!string.IsNullOrEmpty(GetRoute))
            {
                List<string> removeQS = GetRoute.Split('?').ToList();
                List<string> routeValues = removeQS[0].Split('/').ToList();
                string lastElement = routeValues[routeValues.Count -1];
                Conversion.CastToType<int>(lastElement, out bool success);
                if (success)
                {
                    routeValues.Reverse();
                    routeValues.Remove(lastElement);
                    routeValues.Reverse();
                }

                string siblingHref = string.Join("/", routeValues);

                if (!string.IsNullOrEmpty(siblingHref))
                {
                    Link link = new Link
                    {
                        Method = HttpMethod.Get.Method,
                        Rel = "sibling",
                        Href = string.Format("{0}?showMore=true", siblingHref),
                    };

                    ResponseData.ViewModel.Links.Add(link);
                }
            }
        }

        protected abstract string GetFetchLink(IUrlHelper url, int recordId);

        protected HalOptions GetOptions<T>(int resourceId, string resourceTitle)
        {
            IDictionary<string, object> routeDataValues = Request.RouteValues;
            NJsonSchema.JsonSchema schema = NJsonSchema.JsonSchema.FromType<T>();
            List<Link> links = GetResourceSpecificLinks(routeDataValues, resourceId);
            if (UserLogin.IsAllowedEx(11000, FormBase.RMO_VIEW))
            {
                Link link = new Link
                {
                    Method = HttpMethod.Get.Method,
                    Rel = "fetch",
                    Href = GetFetchLink(Url, resourceId)
                };
                links.Add(link);
            }

            links.Where(x => x.Method.Equals(HttpMethod.Post.Method, StringComparison.InvariantCultureIgnoreCase) || x.Method.Equals(HttpMethod.Put.Method, StringComparison.InvariantCultureIgnoreCase)).ToList().ForEach(
                x =>
                {
                    x.Schema = new { properties = schema.ActualProperties };
                });

            HalOptions halOptions = new HalOptions(links)
            {
                Properties = schema.ActualProperties,
                Title = resourceTitle
            };
            return halOptions;
        }

        protected virtual List<Link> GetResourceSpecificLinks(object routeDataValues, int resourceId)
        {
            return new List<Link>();
        }


        /// <summary>
        /// Processes the request.
        /// </summary>
        /// <returns>
        /// The response.
        /// </returns>
        protected async Task<IActionResult> ProcessRequest()
        {
            string route = string.Empty;
            formname = RequestData.SysFormName;
            IsPermissionEnabled = true;
            ViewHelper viewHelper = new ViewHelper(this.UserLogin, ViewId, this.RequestData.SysFormName, this.RequestData.SysExData, this.webHostEnvironment);
            if (IsPermissionEnabled)
            {
                RequestData.SysSerializationConfig = viewHelper.PopulateSerializationConfig();
                RequestData.SysOptimisticLockfields = viewHelper.GetOptimisticLockFields();
                if (RequestData.SysCmd == Convert.ToInt32(EnumSystemCmd.Save))
                {
                    ValidateFields(RequestData.ViewModel, fieldByPass);
                }

                ResponseData = GetResponse();
                ResponseData.ViewModel.SysExData = ResponseData.SysExData.GetSysExData();
                if (this.ResponseData.Errors?.Count > 0)
                {
                    ApiMessage recordNotFoundError = this.ResponseData.Errors.Find(x => x.Type.Equals(MessageType.RECORDNOTFOUND));
                    ApiMessage permissionError = this.ResponseData.Errors.Find(x => x.ErrorCode.Equals(ErrorSubType.PermissionError));
                    if (permissionError is not null)
                    {
                        this.IsPermissionEnabled = false;
                    }
                    else if (recordNotFoundError is not null)
                    {
                        this.ResponseData.ViewModel = null;
                        return await Task.Run(() => this.Ok(new HttpResponseMessage(HttpStatusCode.NotFound)));
                    }
                }
    
                ProcessResponse();
            }

            GenerateSelfLink(Url);
            CommonLinkService linkService = new(UserLogin, Url);
            route = GetUpdatedRoute(formname);
            linkService.GetAssociatedLinks(ChildScreenFormname.ToLower(), route, ResponseData.KillChildNodes, ResponseData.ViewModel.AssociatedEntities);

            ResponseData.SysExData.TrySetMember("SysSid", RequestData.SysSid);
            if (IsFromUX)
            {
                ProcessRequestAndUpdate(viewHelper);
                return await Task.Run(() => Ok(ResponseData));
            }

            RequestData.SysExData.TryGetMember("IsImportTool", out object result);
            if (Conversion.ConvertObjToBool(result, ClientId))
            {
                return await Task.Run(() => Ok(ResponseData));
            }

            if (ResponseData.Errors.Count > 0)
            {
                return await Task.Run(() => this.Ok(ResponseData.Errors));
            }

            if(this.ResponseData.SysCmd == Conversion.ConvertObjToInt(EnumSystemCmd.Delete, ClientId))
            {
                this.ResponseData.ViewModel = null;
                return await Task.Run(() => this.Ok(new HttpResponseMessage(HttpStatusCode.NoContent)));
            }

            return await Task.Run(() => Ok((ResponseData.ViewModel)));
        }

        protected RequestData GetResponse()
        {
            CommonService cs = new CommonService(UserLogin);
            return cs.ProcessRequest(RequestData, logger);
        }

        protected RequestData GetRequestData()
        {
            CommonService cs = new CommonService(UserLogin);
            return cs.LoadRequestData(RequestData, logger);
        }

        /// <summary>
        /// Processes the links.
        /// </summary>
        protected virtual void ProcessResponse()
        {
        }

        /// <summary>
        /// Process view specific changes.
        /// </summary>
        /// <param name="xsltReference">The UX Implementation reference.</param>
        /// <param name="view">The view xml.</param>
        protected virtual void ProcessView(UXImpl xsltReference, XDocument view)
        {
        }

        /// <summary>
        /// Sets the permission enabled.
        /// </summary>
        protected virtual void SetPermissionEnabled()
        {
        }

        /// <summary>
        /// Use to set route parameters for right list enhanced notes
        /// </summary>
        /// <param name="routeValues">Route Name</param>
        /// <param name="attachTable">Attached Table Name</param>
        /// <param name="attachRecordId">Attached Record Id</param>
        protected void SetRouteForNotes(ref IDictionary<string, object> routeValues, string attachTable, int attachRecordId)
        {
            string displayCount = "0";
            routeValues.Add("attachtable", attachTable);
            routeValues.Add("attachrecordid", attachRecordId);
            routeValues.Add("parent", string.Empty);
            routeValues.Add("colorcode", string.Empty);
            routeValues.Add("displayCount", displayCount);
        }

        /// <summary>
        /// This method returns securityID
        /// </summary>
        /// <param name="sysFormPForm">parent form name</param>
        /// <returns>
        /// security Id
        /// </returns>
        protected string SetSecurityIDForPI(string sysFormPForm)
        {
            string sysID = string.Empty;
            switch (sysFormPForm.ToUpper())
            {
                case "EVENT":
                case "EVENTS":
                    sysID = FormBase.RMO_PERSONS_INVOLVED.ToString();
                    break;

                case "CLAIMGC":
                    sysID = FormBase.RMO_GC_PERSONINVOLVED.ToString();
                    break;

                case "CLAIMDI":
                    sysID = FormBase.RMO_DI_PERSONINVOLVED.ToString();
                    break;

                case "CLAIMPC":
                    sysID = FormBase.RMO_PC_PERSONINVOLVED.ToString();
                    break;

                case "CLAIMWC":
                    sysID = FormBase.RMO_WC_PERSONINVOLVED.ToString();
                    break;

                case "CLAIMVA":
                    sysID = FormBase.RMO_VA_PERSONINVOLVED.ToString();
                    break;

                case "CLAIMHC":
                    sysID = FormBase.RMO_HC_PERSONINVOLVED.ToString();
                    break;

                case "CLAIMLC":
                    sysID = FormBase.RMO_LC_PERSONINVOLVED.ToString();
                    break;

                case "CLAIMXPOLICY":
                    sysID = FormBase.RMO_POLICY_PERSONINVOLVED.ToString();
                    break;

                case "LITIGATIONS":
                    break;
            }

            return sysID;
        }

        private string GetUpdatedRoute(string formname)
        {
            string route = GetRoute;
            RequestData.SysExData.TryGetMember("useentityrole", out object entityroleflag);
            if (!string.IsNullOrEmpty(Conversion.ConvertObjToStr(entityroleflag)) && Conversion.ConvertObjToBool(entityroleflag, ClientId))
            {
                route = route.ToLower();
                if (route.Contains("riskmasterapi/entities/") && (formname.Equals("employee", StringComparison.InvariantCultureIgnoreCase) || formname.Equals("staff", StringComparison.InvariantCultureIgnoreCase) || formname.Equals("driver", StringComparison.InvariantCultureIgnoreCase) || formname.Equals("physician", StringComparison.InvariantCultureIgnoreCase) || formname.Equals("patient", StringComparison.InvariantCultureIgnoreCase)))
                {
                    route = string.Concat("/riskmasterapi/", route.AsSpan(route.IndexOf(formname, StringComparison.InvariantCultureIgnoreCase), route.Length - route.IndexOf(formname, StringComparison.InvariantCultureIgnoreCase)));
                }
            }

            return route;
        }

        /// <summary>
        /// Get User Preference XML.
        /// </summary>
        /// <returns>User Preference XML</returns>
        private string GetUserPrefXML()
        {
            string xml = string.Empty;
            Dictionary<string, int> objParms = new Dictionary<string, int>();
            string sql = "SELECT PREF_XML FROM  USER_PREF_XML WHERE USER_ID = ~USER_ID~";
            objParms.Add("USER_ID", UserLogin.UserId);
            object obj = DbFactory.ExecuteScalar(UserLogin.objRiskmasterDatabase.ConnectionString, sql, objParms);

            if (obj != null)
            {
                xml = Conversion.ConvertObjToStr(obj);
            }

            return xml;
        }

        private void ProcessRequestAndUpdate(ViewHelper viewHelper)
        {
            if (!IgnoreIsPermissionEnabled)
            {
                List<string> killNodes = !string.IsNullOrEmpty(ResponseData.SysKilledNodes) ? ResponseData.SysKilledNodes.Split('|').ToList() : new List<string>();
                if (hasSibling && !killNodes.Contains("lookupux"))
                {
                    GenerateSiblingLink();
                }

                viewHelper.UpdateView(IsPermissionEnabled, ResponseData, this.Request, ProcessView);
            }
        }

        private void ValidateFields(ViewModel requestData, List<string> byPassMandotoryList = null)
        {
            ViewHelper viewHelper = new ViewHelper(this.UserLogin, ViewId, this.RequestData.SysFormName, this.RequestData.SysExData, this.webHostEnvironment);
            viewHelper.ViewRequiredFieldsVaidation(requestData, byPassMandotoryList);
        }

    }
}