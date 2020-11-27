using AutoMapper;
using CholaMS.Models.DashBoard;
using CholaMS.Repositary.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CholaMS.Repositary
{
   public class ServiceRepositary : IServiceRepositary
    {
        private CholaProviderPortalContext _db;
        private IMapper _Map;
        private IConfiguration _Configuration;
        public ServiceRepositary(CholaProviderPortalContext db, IMapper Map, IConfiguration Configuration)
        {
            _db = db;
            _Map = Map;
            _Configuration = Configuration;
        }
 
    }
}
