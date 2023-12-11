using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ElasticSearchAPI.Models;
using ElasticSearchAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace ElasticSearchAPI.Controllers
{
    [Route("security")]
    [ApiController]
    public class SecurityController : BaseElasticController
    {
        private ISecurityService _securityService;
        public SecurityController(IElasticSearchService service, IConfiguration configuration, ISecurityService securityService, IHostingEnvironment env) : base(service, configuration, env)
        {
            _securityService = securityService;
        }

        [AllowAnonymous]
        [HttpPost("authenticate")]
        public IActionResult Authenticate([FromBody]SecurityModel objSecurity)
        {
            var securityModel = _securityService.Authenticate(objSecurity.SecurityKey, null);

            if (securityModel == null)
                return BadRequest(new { message = "Username or password is incorrect" });

            return Ok(securityModel);
        }
    }
}