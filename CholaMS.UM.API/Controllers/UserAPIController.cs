using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using CholaMS.UM.API.Models;
using Microsoft.Extensions.Configuration;
using System.Runtime.CompilerServices;

namespace CholaMS.UM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAPIController : ControllerBase
    {
        private UserManager<ApplicationUser> _userManager;
        private SignInManager<ApplicationUser> _singInManager;
        private IConfiguration config;

        public UserAPIController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,IConfiguration _config)
        {
            _userManager = userManager;
            _singInManager = signInManager;
            config = _config;
        }

        [HttpPost]
        [Route("Register")]
        //POST : /api/ApplicationUser/Register
        public async Task<Object> PostApplicationUser(ApplicationUserModel model)
        {
            var applicationUser = new ApplicationUser()
            {
                UserName = model.ProviderID,
                Email = model.Email,
                ProviderName = model.ProviderName,
                Status=model.Status
            };

            try
            {
                var EmailCheck = await _userManager.FindByEmailAsync(model.Email);
                if (EmailCheck == null)
                {
                    string Password = config["Jwt:DefaultPassword"];
                    var result = await _userManager.CreateAsync(applicationUser, Password);
                    var Userdetails = await _userManager.FindByNameAsync(applicationUser.UserName);
                    EmailNotification objemail = new EmailNotification(config);
                    objemail.SendEmail(Userdetails.ProviderName, Userdetails.UserName, "Registration", Userdetails.Email);
                    return Ok(result);
                }
                else
                {
                    return Ok("Email is Already Registerd.");
                }
            }
            catch (Exception ex)
            {

                return BadRequest();
            }
        }    
        [HttpPost]
        [Route("GenerateToken")]
        public async Task<Object> GenerateToken(UserDetails model)
        {
            UserToken objUserToken = new UserToken();
            try
            {

                var result = await _singInManager.PasswordSignInAsync(model.UserName, model.PassWord,false,false);
                if (result != null && result.Succeeded)
                {
                    var result1 = await _userManager.FindByNameAsync(model.UserName);
                    if (result1.EmailConfirmed)
                    {
                        JWT objJwt = new JWT(config);
                        objUserToken.Token = objJwt.GenerateJSONWebToken1(model.UserName);
                    }
                    else
                    {
                        objUserToken.Token = await _userManager.GeneratePasswordResetTokenAsync(result1);
                        objUserToken.Isfirstime = true;
                    }
                    objUserToken.Name = result1.ProviderName;
                    objUserToken.Status = true;                 
                }
                return Ok(objUserToken);
            }
            catch (Exception ex)
            {

                return Ok(ex.ToString());
            }
        }
        [HttpPost]
        [Route("UpdatePassword")]
        public async Task<Object> UpdatePassword(Updatepassword model)
        {          
            try
            {
                var result = await _userManager.FindByNameAsync(model.ProviderID);                
                if (result != null)
                {                                      
                        result.EmailConfirmed = true;
                        var result1 = await _userManager.ResetPasswordAsync(result, model.token, model.Password);                                           
                    return Ok(new Tuple<bool,string>(true,""));
                }
                return Ok(new Tuple<bool, string>(false, ""));
            }
            catch (Exception ex)
            {

                return BadRequest();
            }
        }
        [HttpPost]
        [Route("ResetPassword")]
        public async Task<Object> ResetPassword(Updatepassword model)
        {
            try
            {
                var result = await _userManager.FindByNameAsync(model.ProviderID);
                if (result != null)
                {
                   
                        var token = await _userManager.GeneratePasswordResetTokenAsync(result);
                        result.EmailConfirmed = false;
                        string Password = config["Jwt:DefaultPassword"];
                        var result1 = await _userManager.ResetPasswordAsync(result, token, Password);
                    EmailNotification objemail = new EmailNotification(config);
                    objemail.SendEmail(result.ProviderName, result.UserName, "Reset", result.Email);
                    return Ok(new Tuple<bool, string>(true, "Success"));
                }
                return Ok(new Tuple<bool, string>(false, "Failure"));
            }
            catch (Exception ex)
            {

                return BadRequest();
            }
        }
    }
}
