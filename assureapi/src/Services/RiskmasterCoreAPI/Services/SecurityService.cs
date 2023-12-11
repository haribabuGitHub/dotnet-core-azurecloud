using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ElasticSearchAPI.Models;
using Microsoft.IdentityModel.Tokens;

namespace ElasticSearchAPI.Services
{
    public class SecurityService : ISecurityService
    {
        public SecurityModel Authenticate(string securityKey, dynamic configModel)
        {
            SecurityModel securityModel = new SecurityModel();
            if (configModel.SecurityKey == securityKey)
            {
                securityModel = new SecurityModel() { SecurityKey = securityKey };
            }

            // return null if security key not found
            if (string.IsNullOrEmpty(securityModel.SecurityKey))
            {
                return null;
            }

            // authentication successful so generate jwt token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(configModel.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, "0")
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            securityModel.Token = tokenHandler.WriteToken(token);            
            return securityModel;
        }       
    }
}
