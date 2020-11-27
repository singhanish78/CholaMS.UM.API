using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CholaMS.Business;
using CholaMS.CrossCuttings.LogService;
using CholaMS.Models.ServiceAPI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CholaMS.API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    [Authorize]
    public class ServiceController : ControllerBase
    {
        private ILoggerManager _ILoggerManager;
        private IServiceBusiness _IServiceBusiness;
        Responce responce = new Responce();
        public ServiceController(ILoggerManager ILoggerManager, IServiceBusiness IServiceBusiness)
        {
            _ILoggerManager = ILoggerManager;
            _IServiceBusiness = IServiceBusiness;
        }
        [HttpPost]
        public IActionResult OfflineClaims(Servicedetails objServicedetails)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                _ILoggerManager.CreateLog(objServicedetails.ClaimNo, "UploadOfflineClaims", JsonConvert.SerializeObject(objServicedetails), Username, "Request");
                var details = _IServiceBusiness.UploadOfflineClaims(objServicedetails);
                _ILoggerManager.CreateLog(objServicedetails.ClaimNo, "UploadOfflineClaims", JsonConvert.SerializeObject(details), Username, "Responce");
                return Ok(details);
            }
            catch (Exception e)
            {
                responce.objFault = new Fault();
                string Errorcode = _ILoggerManager.LogError(e, "Service", "UploadOfflineClaims", Username);
                responce.objFault.ErrorMessage = "Someting went Wrong. Error Code -" + Errorcode;
                return StatusCode(StatusCodes.Status500InternalServerError, responce);
            }
        }
        [HttpPost]
        public IActionResult UpdateClaimStatus(IntimationUpdate objIntimationUpdate)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                _ILoggerManager.CreateLog(objIntimationUpdate.ClaimNo, "UpdateClaimStatus", JsonConvert.SerializeObject(objIntimationUpdate), Username, "Request");
                var details = _IServiceBusiness.UpdateClaimStatus(objIntimationUpdate);
                _ILoggerManager.CreateLog(objIntimationUpdate.ClaimNo, "UpdateClaimStatus", JsonConvert.SerializeObject(details), Username, "Responce");
                return Ok(details);
            }
            catch (Exception e)
            {
                responce.objFault = new Fault();
                string Errorcode = _ILoggerManager.LogError(e, "Service", "UpdateClaimStatus", Username);
                responce.objFault.ErrorMessage = "Someting went Wrong. Error Code -" + Errorcode;
                return StatusCode(StatusCodes.Status500InternalServerError, responce);
            }


        }
    }
}
