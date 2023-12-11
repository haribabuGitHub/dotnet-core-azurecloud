using System;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ElasticSearchAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;

namespace ElasticSearchAPI.Middlewares
{
    public class InputRequestMiddleware
    {
        private readonly RequestDelegate _next;

        public InputRequestMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {

            if(context.Request.Path.Value.Equals("/token"))
            {
                await _next(context);
            }
            else
            {
                if(context.Request.Headers.ContainsKey("Token") && !string.IsNullOrEmpty(context.Request.Headers["Token"]) && DecodeToken(context))
                {
                    await _next(context);
                }
                else
                {
                    await context.Response.WriteAsync("Invalid Token");
                }
            }
        }

        private bool DecodeToken(HttpContext context)
        {
            InputRequest inputRequest = new InputRequest();
            PropertyInfo property = null;
            string sToken = context.Request.Headers["Token"];
            try
            {
                if (ValidateToken(sToken))
                {
                    var handler = new JwtSecurityTokenHandler();
                    var securityToken = handler.ReadToken(sToken) as JwtSecurityToken;
                    var claims = securityToken.Claims;

                    foreach (var claim in claims)
                    {
                        property = inputRequest.GetType().GetProperty(claim.Type);
                        if(!object.ReferenceEquals(property, null))
                        {
                            property.SetValue(inputRequest, Convert.ChangeType(claim.Value, property.PropertyType));
                        }
                    }
                    context.Items.Add("InputRequest", inputRequest);

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private bool ValidateToken(string sToken)
        {
            string secret = "VByfyYF6cmw9jBOm532MZgBxNexKMR07ERcxWDvlWVOGj1QXbz";
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secret));

            var handler = new JwtSecurityTokenHandler();

            try
            {
                handler.ValidateToken(sToken, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateAudience = false,
                    ValidateIssuer = false,
                    IssuerSigningKey = key
                }, out SecurityToken validtoken);
            }

            catch
            {
                return false;
            }

            return true;
        }
    }
}
