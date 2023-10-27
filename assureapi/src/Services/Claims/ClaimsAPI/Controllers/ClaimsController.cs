namespace Claims.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Claims.API.ClaimsModel;
    using Claims.Application;
    using Claims.Common;
    using Claims.Infrastructure;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    /// <summary>
    /// The claims controller.
    /// </summary>
    /// <seealso cref="Claims.API.Controllers.BaseController" />
    [Route("events/{eventId:int}/claims")]
    [ApiController]
    public class ClaimsController : BaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimsController"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        /// <param name="webHostEnvironment">The web host environment.</param>
        public ClaimsController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment webHostEnvironment, ILogger<ClaimsController> logger)
        : base(configuration, connectionStringProvider, webHostEnvironment, logger)
        {
        }

        /// <summary>
        /// Gets the claims.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <returns>The list of claim.</returns>
        [HttpGet]
        [Route("", Name = "GetClaimsv2")]
        public async Task<IActionResult> GetClaims(int eventId)
        {
            return await Task.Run(() => Ok(new { Message = $"This will return claims linked with event {eventId}" }));
        }

        /// <summary>
        /// Gets the claim.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="claimId">The claim identifier.</param>
        /// <returns>The claim instance.</returns>
        [Route("{claimId:int}", Name = "GetClaim")]
        [HttpGet]
        public async Task<IActionResult> GetClaim(int eventId, int claimId, [FromQuery] ClaimsPolicyQueryString claimsPolicyQueryString, [FromQuery] int personInvolvedRowId, [FromQuery] string lob)
        {
            if (claimId > 0)
            {
                this.GetFormName(claimId);
            }
            else
            {
                this.RequestData.SysFormName = "claim" + lob;
                this.RequestData.SysSid = CommonHelper.GetSecurityId(this.RequestData.SysFormName);
            }
            this.RequestData.SysCmd = claimId > 0 ? Convert.ToInt32(EnumSystemCmd.Moveto) : Convert.ToInt32(EnumSystemCmd.Create);
            this.RequestData.SysExData.TrySetMember("EventId", eventId);
            if (personInvolvedRowId > 0)
            {
                this.RequestData.SysExData.TrySetMember("PiRowId", personInvolvedRowId);
            }

            if (claimsPolicyQueryString.Source == "policydownload")
            {
                this.RequestData.SysExData.TrySetMember("Source", claimsPolicyQueryString.Source);
                this.RequestData.SysExData.TrySetMember("DownloadedPolicyId", claimsPolicyQueryString.DownloadedPolicyId);
                this.RequestData.SysExData.TrySetMember("DateOfLoss", claimsPolicyQueryString.DateOfLoss);
                this.RequestData.SysExData.TrySetMember("PolicyCurrency", claimsPolicyQueryString.PolicyCurrency);
                this.RequestData.SysExData.TrySetMember("PolicyLobCode", claimsPolicyQueryString.PolicyLobCode);
                this.RequestData.SysExData.TrySetMember("PolicyName", claimsPolicyQueryString.PolicyName);
                this.RequestData.SysExData.TrySetMember("PolicyNumber", claimsPolicyQueryString.PolicyNumber);
                this.RequestData.SysExData.TrySetMember("isAddPolicyInsuredAsClaimant", claimsPolicyQueryString.isAddPolicyInsuredAsClaimant);
                this.RequestData.SysExData.TrySetMember("PolicyDownloadSource", claimsPolicyQueryString.PolicyDownloadSource);
            }

            this.RequestData.ViewModel = new Application.Claim();
            return await this.ProcessRequest();
        }

        /// <summary>
        /// Creates the claim.
        /// </summary>
        /// <param name="claimInstance">The claim instance.</param>
        /// <returns>The created claim instance.</returns>
        [Route("", Name = "CreateClaimv2")]
        [HttpPost]
        public async Task<IActionResult> CreateClaim(Claim claimInstance)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            this.RequestData.SysFormName = $"claim{CommonHelper.GetLobCode(claimInstance.LineOfBusCode.Id)}";
            this.RequestData.SysFormId = 0;
            this.RequestData.SysCmd = Convert.ToInt32(EnumSystemCmd.Save);
            this.RequestData.SysSid = CommonHelper.GetSecurityId(this.RequestData.SysFormName);
            if (claimInstance.SysExData is not null)
            {
                this.RequestData.SysExData = new BetterExpando(JsonConvert.DeserializeObject<IDictionary<string, object>>(claimInstance.SysExData.ToString()));
            }

            claimInstance.Links = null;
            claimInstance.AssociatedEntities = null;
            claimInstance.SysExData = null;
            this.RequestData.ViewModel = claimInstance;
            return await this.ProcessRequest();
        }

        /// <summary>
        /// Saves the claim.
        /// </summary>
        /// <param name="claimInstance">The claim instance.</param>
        /// <returns>The saved claim instance.</returns>
        [Route("{claimId:int}", Name = "SaveClaimv2")]
        [HttpPut]
        public async Task<IActionResult> SaveClaim(Claim claimInstance)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            this.RequestData.SysFormName = $"claim{CommonHelper.GetLobCode(claimInstance.LineOfBusCode.Id)}";
            this.RequestData.SysFormId = claimInstance.ClaimId;
            this.RequestData.SysCmd = Convert.ToInt32(EnumSystemCmd.Save);
            this.RequestData.SysSid = CommonHelper.GetSecurityId(this.RequestData.SysFormName);
            this.RequestData.SysExData = new BetterExpando(JsonConvert.DeserializeObject<IDictionary<string, object>>(claimInstance.SysExData.ToString()));
            claimInstance.Links = null;
            claimInstance.AssociatedEntities = null;
            this.RequestData.ViewModel = claimInstance;
            return await this.ProcessRequest();
        }

        /// <summary>
        /// Deletes the claim.
        /// </summary>
        /// <param name="claimId">The claim identifier.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <returns>The claim view model.</returns>
        [Route("{claimId:int}", Name = "DeleteClaimv2")]
        [HttpDelete]
        public async Task<IActionResult> DeleteClaim(int claimId, int eventId)
        {
            this.GetFormName(claimId);
            this.RequestData.SysFormId = claimId;
            this.RequestData.SysCmd = Convert.ToInt32(EnumSystemCmd.Delete);
            this.RequestData.SysSid = CommonHelper.GetSecurityId(this.RequestData.SysFormName);
            this.RequestData.SysExData.TrySetMember("EventId", eventId);
            this.RequestData.ViewModel = new Claim();
            return await this.ProcessRequest();
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>Test route for platform testing.</returns>
        [HttpGet]
        [Route("claimstest")]
        [AllowAnonymous]
        public IActionResult ClaimsTest()
        {
            string success = "Connected With Claims Services master";
            return new OkObjectResult(success);
        }

        /// <summary>
        /// Gets the fetch link.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="recordId">The record identifier.</param>
        /// <returns>The claim link.</returns>
        protected override string GetFetchLink(IUrlHelper url, int recordId)
        {
            if (!url.ActionContext.RouteData.Values.ContainsKey("claimId"))
            {
                url.ActionContext.RouteData.Values.Add("claimId", recordId);
            }

            return Url.Link("GetClaim", new { claimId = recordId });
        }

        /// <summary>
        /// Gets the name of the form.
        /// </summary>
        /// <param name="claimId">The claim identifier.</param>
        private void GetFormName(int claimId)
        {
            this.RequestData.ViewModel = new Application.Claim();
            (this.RequestData.ViewModel as Application.Claim).ClaimId = claimId;
            this.RequestData.Function = "FormDataAdaptor.LoadRequestData";
            this.RequestData.SysFormName = "claim";
            this.RequestData.SysFormId = claimId;
            this.GetRequestData();
        }
    }
}