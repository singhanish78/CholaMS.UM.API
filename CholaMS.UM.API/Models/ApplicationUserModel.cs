using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CholaMS.UM.API.Models
{
    public class ApplicationUserModel
    {        
        [Required]
        public string Email { get; set; }
        [Required]
        public string ProviderID { get; set; }
        [Required]
        public string ProviderName { get; set; }
        [Required]
        public string Status { get; set; }
        public string Password { get; set; }
    }
    public class UserDetails
    {
        // public string UserName { get; set; }
        public string UserName { get; set; }
        public string PassWord { get; set; }        
    }
    public class UserToken
    {
        // public string UserName { get; set; }
        public string Name { get; set; }
        public string Token { get; set; }
        public bool Isfirstime { get; set; }
        public bool Status { get; set; }
    }
    public class Updatepassword
    {
        public string ProviderID { get; set; }
        public string token { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

}
