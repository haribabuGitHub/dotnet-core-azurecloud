using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ElasticSearchAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace ElasticSearchAPI.Controllers
{
    [Route("token")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly string secret = "VByfyYF6cmw9jBOm532MZgBxNexKMR07ERcxWDvlWVOGj1QXbz";

        [HttpPost]
        public async Task<IActionResult> GenerateToken(InputRequest request)
        {
            PropertyInfo[] properties = null;
            int i = 0;
            try
            {
                properties = request.GetType().GetProperties();
                Claim[] claims = new Claim[properties.Length];

                foreach(var property in properties)
                {
                    claims[i] = new Claim(property.Name, Convert.ToString(property.GetValue(request)));
                    i++;
                }

                var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secret));
                var handler = new JwtSecurityTokenHandler();
                var description = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(5),
                    SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
                };

                var token = handler.CreateToken(description);
                return await Task.Run(() => this.Ok(handler.WriteToken(token)));
            }
            catch(Exception ex)
            {
                return this.Ok(new APIMessageModel() { Message = ex.Message, Type = "Error" });
            }
        }


    }
}