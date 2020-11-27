using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CholaMS.UM.API.Models
{
    public class JWT
    {
        private IConfiguration _Configuration;
        public JWT(IConfiguration Configuration)
        {
            _Configuration = Configuration;
        }
        public string GenerateJSONWebToken(string UserName)
        {
            //var Subject = new ClaimsIdentity(new[]
            // {
            //        new Claim(ClaimTypes.Email, UserName),
            //        new Claim(ClaimTypes.Name, Name)
            //    });
            //var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Configuration["Jwt:Key"]));
            //var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            //var token = new JwtSecurityToken(_Configuration["Jwt:Issuer"],
            //  _Configuration["Jwt:Issuer"], Subject,
            //  expires: DateTime.Now.AddMinutes(120),
            //  signingCredentials: credentials);
            //return new JwtSecurityTokenHandler().WriteToken(token);
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_Configuration["Jwt:Key"]);
            var Timeout = _Configuration["Jwt:TimeOut"];
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Email, UserName)
                    //new Claim(ClaimTypes.Name, Name)
                }),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(Timeout)),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);

        }
        public string GenerateJSONWebToken1(string UserName)
        {
            //        var claims = new List<Claim>
            //{
            //    new Claim(ClaimTypes.Email, UserName)      
            //};            
            //        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Configuration["Jwt:Key"]));
            //        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            //        var Timeout = _Configuration["Jwt:TimeOut"];
            //        var token = new JwtSecurityToken(_Configuration["Jwt:Issuer"],
            //          _Configuration["Jwt:Issuer"], claims,
            //          expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(Timeout)),
            //          signingCredentials: credentials);

            //        return new JwtSecurityTokenHandler().WriteToken(token);
            var claims = new List<Claim>();
            //claims.Add(new Claim(JwtRegisteredClaimNames.NameId, UserID.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, UserName));
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var Timeout = _Configuration["Jwt:TimeOut"];
            var token = new JwtSecurityToken(_Configuration["Jwt:Issuer"],
              _Configuration["Jwt:Issuer"], claims,
              expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(Timeout)),
              signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
