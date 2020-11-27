using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace CholaMS.UM.API.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Column(TypeName = "nvarchar(150)")]  
        [Required]
        public string ProviderName { get; set; }
        [Column(TypeName = "nvarchar(150)")]
        [Required]
        public string Status { get; set; }

    }
}
