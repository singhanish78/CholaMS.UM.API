using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CholaMS.Business;
using CholaMS.CrossCuttings.LogService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CholaMS.API.Controllers
{
    [Authorize]
    [Route("api/[controller]/[Action]")]
    [ApiController]    
    public class MOMController : ControllerBase
    {
        private ILoggerManager _ILoggerManager;
        private IMOMBusiness _IMOMBusiness;
        public MOMController(ILoggerManager ILoggerManager, IMOMBusiness IMOMBusiness)
        {
            _ILoggerManager = ILoggerManager;
            _IMOMBusiness = IMOMBusiness;
        }
        [HttpGet]
        [ResponseCache(Duration = 7200)]
        public async Task<IActionResult> GetRoomCategory()
        {
            try
            {
                var Details = await _IMOMBusiness.GetRoomCategory();
                var DETAILROOM = Details.First();
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetRoomCategory", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        //[ResponseCache(Duration = 7200)]
        public async Task<IActionResult> GetPed(string ped)
        {
            try
            {
            var Details = await _IMOMBusiness.GetPed(ped);
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetPed", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        //[ResponseCache(Duration = 7200)]
        public async Task<IActionResult> GetDiagnosis(string diagnosis)
        {
            try
            {
                var Details = await _IMOMBusiness.GetDiagnosis(diagnosis);
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetDiagnosis", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        [ResponseCache(Duration = 7200)]
        public async Task<IActionResult> GetTreatmentType()
        {
            try
            {
                var Details = await _IMOMBusiness.GetTreatmentType();
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetTreatmentType", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetIcd(string icd)
        {
            try
            {
            icd = icd.Replace("","");
                var Details = await _IMOMBusiness.GetIcd(icd);
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetIcd", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetCpt(string cpt)
        {

            try
            {
                var Details = await _IMOMBusiness.GetCpt(cpt);
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetCpt", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetPcs(string pcs)
        {

            try
            {
                var Details = await _IMOMBusiness.GetPcs(pcs);
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetPcs", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        [ResponseCache(Duration = 7200)]
        public async Task<IActionResult> GetQualification()
        {

            try
            {
                var Details = await _IMOMBusiness.GetQualification();
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetQualification", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        [ResponseCache(Duration = 7200)]
        public async Task<IActionResult> GetStateRegistrationCouncil()
        {

            try
            {
                var Details = await _IMOMBusiness.GetStateRegistrationCouncil();
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetStateRegistrationCouncil", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        [ResponseCache(Duration = 7200)]
        public async Task<IActionResult> GetDocumentList()
        {

            try
            {
                var Details = await _IMOMBusiness.GetDocumentList();
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetDocumentList", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetClaimSubStages(string DashBoard,string ClaimStatus)
        {

            try
            {
                var Details = await _IMOMBusiness.GetClaimSubStages(DashBoard, ClaimStatus);
                return Ok(Details);
            }
            catch (Exception e)
            {
                _ILoggerManager.LogError(e, "MOM", "GetDocumentList", Request.Headers["username"].ToString());
                return Ok(e.ToString());
            }
        }
    }
}
