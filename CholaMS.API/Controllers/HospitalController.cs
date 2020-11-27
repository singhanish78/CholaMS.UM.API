using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CholaMS.Business;
using CholaMS.CrossCuttings.LogService;
using CholaMS.Models.HospitalDetails;
using CholaMS.Models.DashBoard;
using CholaMS.Models.ServiceAPI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Net.Http.Headers;

namespace CholaMS.API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [Authorize]
    [ApiController]
    public class HospitalController : ControllerBase
    {
        private ILoggerManager _ILoggerManager;
        private IHospitalBusiness _IHospitalBusiness;
        private IConfiguration _config;
        public HospitalController(ILoggerManager ILoggerManager, IHospitalBusiness IHospitalBusiness, IConfiguration Config)
        {
            _ILoggerManager = ILoggerManager;
            _IHospitalBusiness = IHospitalBusiness;
            _config = Config;
        }
        [HttpGet]
        public IActionResult LoadDashBoardCount()
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.LoadDashBoardCount(Username);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "LoadDashBoardCount", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpGet]
        public IActionResult LoadDashBoard(string DashBoardID)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.LoadDashBoard(Username, DashBoardID);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "LoadDashBoard", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }

        [HttpPost]
        public IActionResult IntimatePreAuth(IntimatePreAuth objIntimatePreAuth)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {   
                var details = _IHospitalBusiness.IntimatePreAuth(objIntimatePreAuth, Username);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "IntimatePreAuth", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult IntimatePreAuthMemberSearch(IntimatePreAuthResponce objIntimatePreAuth)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.IntimatePreAuthMemberSearch(objIntimatePreAuth, Username);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "IntimatePreAuthMemberSearch", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult HCIntegrationForQCR(QueryRequest objQueryRequest)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory());
                foreach (var item in objQueryRequest.lstDocList)
                {
                    foreach (var item1 in item.lstFile)
                    {
                        pathToSave = pathToSave + "\\" + item1.FilePath;
                        var mybytearray = System.IO.File.ReadAllBytes(pathToSave);
                        item1.FilePath = Convert.ToBase64String(mybytearray);
                        pathToSave = Path.Combine(Directory.GetCurrentDirectory());
                    }
                }
                var details= _IHospitalBusiness.HCIntegrationForQCR(objQueryRequest, Username);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "HCIntegrationForQCR", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult HCEnhancementRequest(QueryRequest objQueryRequest)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory());
                foreach (var item in objQueryRequest.lstDocList)
                {
                    foreach (var item1 in item.lstFile)
                    {
                        pathToSave = pathToSave + "\\" + item1.FilePath;
                        var mybytearray = System.IO.File.ReadAllBytes(pathToSave);
                        item1.FilePath = Convert.ToBase64String(mybytearray);
                        pathToSave = Path.Combine(Directory.GetCurrentDirectory());
                    }
                }
                var details= _IHospitalBusiness.HCEnhancementRequest(objQueryRequest, Username);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "HCEnhancementRequest", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpGet]
        public IActionResult HCDocumentDownload(string DocType)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = new DocumnetDownloadResponce();
                if (DocType == "SOC")
                {
                    QueryRequest objQueryRequest = new QueryRequest();
                    objQueryRequest.lstDocList = new List<Document>();
                    Document objDocList = new Document();
                    objDocList.DocumentName = "SOC";
                    objQueryRequest.lstDocList.Add(objDocList);
                    objQueryRequest.Claimrefno = Username;
                    details = _IHospitalBusiness.HCDocumentDownload(objQueryRequest, Username);
                }
                else if (DocType == "ClaimForm")
                {
                    var sFile = _config.GetSection("AppSettings:FilePath").Value + @"\ClaimForm.pdf";
                    var mybytearray = System.IO.File.ReadAllBytes(sFile);
                    details.DocByteString = Convert.ToBase64String(mybytearray);
                    details.Issucess = true;
                    details.DocName = "ClaimForm.pdf";
                    details.DocType = ".pdf";
                }
                else
                {
                    var sFile = _config.GetSection("AppSettings:FilePath").Value + @"\Pre-Auth-Form.pdf";
                    var mybytearray = System.IO.File.ReadAllBytes(sFile);
                    details.DocByteString = Convert.ToBase64String(mybytearray);
                    details.Issucess = true;
                    details.DocName = "Pre-Auth-Form.pdf";
                    details.DocType = ".pdf";
                }

                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "HCDocumentDownload", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult HCDischargeRequest(QueryRequest objQueryRequest)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory());
                foreach (var item in objQueryRequest.lstDocList)
                {
                    foreach (var item1 in item.lstFile)
                    {
                        pathToSave = pathToSave + "\\" + item1.FilePath;
                        var mybytearray = System.IO.File.ReadAllBytes(pathToSave);
                        item1.FilePath = Convert.ToBase64String(mybytearray);
                        pathToSave = Path.Combine(Directory.GetCurrentDirectory());
                    }
                }
              var details=  _IHospitalBusiness.HCDischargeRequest(objQueryRequest, Username);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "HCDischargeRequest", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult HCLetterGenerateandDownlaod(GenerateLetter objGenerateLetter)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                objGenerateLetter.ProviderID = Username;
                var details = _IHospitalBusiness.HCLetterGenerateandDownlaod(objGenerateLetter, Username);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "HCLetterGenerateandDownlaod", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult ClaimSearch(ClaimSearch objClaimSearch)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                objClaimSearch.ProviderID = Username;
                var details = _IHospitalBusiness.ClaimSearch(objClaimSearch);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "ClaimSearch", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult PaymentSearch(PaymentSearch objPaymentSearch)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                objPaymentSearch.ProviderID = Username;
                var details = _IHospitalBusiness.PaymentSearch(objPaymentSearch);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "PaymentSearch", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpGet]
        public IActionResult GetHospitalDetails(string ClaimNo)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {                
                var details = _IHospitalBusiness.FetchHospitalDetaills(ClaimNo);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "GetHospitalDetails", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult UpdateHospitalDetaills(HospitalDetaills objHospitalDetaills)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.SaveHospitalDetaills(objHospitalDetaills);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "UpdateHospitalDetaills", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpGet]
        public IActionResult GetDiagnosisDetails(string ClaimNo)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.FetchDiagnosisDetails(ClaimNo);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "GetDiagnosisDetails", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult UpdateDiagnosisDetails(DiagnosisDetails diagnosisDetails)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.SaveDiagnosisDetails(diagnosisDetails);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "UpdateDiagnosisDetails", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpGet]
        public IActionResult GetBillingInfo(string ClaimNo)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.FetchBillingDetails(ClaimNo);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "GetDiagnosisDetails", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult UpdateBillingInfo(BillingDetails billingDetails)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.SaveBillingDetails(billingDetails, Username);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "UpdateDiagnosisDetails", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost, DisableRequestSizeLimit]
        public IActionResult Upload()
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                MasterListItem obj = new MasterListItem();
                string ClaimNo = string.Empty;
                var files = Request.Form.Files;
                var folderName = Path.Combine("Resources", "UploadedFiles");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (files.Any(f => f.Length == 0))
                {
                    return BadRequest();
                }

                foreach (var file in files)
                {
                    var fileNames = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName;
                    string fileName = file.FileName;
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine(folderName, fileName); //you can add this path to a list and then return all dbPaths to the client if require

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                    obj.Name = fileName;
                    obj.Value = dbPath;
                }
                return Ok(obj);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "PaymentSearch", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpGet]
        public IActionResult FetchDocumentDetails(string ClaimNo)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.FetchDocumentDetails(ClaimNo);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "FetchDocumentDetails", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpGet]
        public IActionResult FetchExistingClaims(string ClaimNo, string Type, string DashBoard)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.FetchExistingClaims(ClaimNo, Type, DashBoard);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "FetchDocumentDetails", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult SaveDocumentDetails(Documentlist objDocumentlist)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.SaveDocumentDetails(objDocumentlist);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "SaveDocumentDetails", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult PaidPaymentSearchDownload(PaymentSearch objPaymentSearch)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                objPaymentSearch.ProviderID = Username;
                var details = _IHospitalBusiness.PaidPaymentSearch(objPaymentSearch);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "PaidPaymentSearchDownload", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult PendingPaymentSearchDownload(PaymentSearch objPaymentSearch)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                objPaymentSearch.ProviderID = Username;
                var details = _IHospitalBusiness.PendingPaymentSearch(objPaymentSearch);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "PendingPaymentSearchDownload", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult ReconcilationPaymentSearchDownload(PaymentSearch objPaymentSearch)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                objPaymentSearch.ProviderID = Username;
                var details = _IHospitalBusiness.ReconcilationPaymentSearch(objPaymentSearch);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "ReconcilationPaymentSearchDownload", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpPost]
        public IActionResult UploadDocByBytes(FileList objfile)
        {
            string Username =  User.Claims.FirstOrDefault().Value;
            try
            {
                MasterListItem obj = new MasterListItem();
                string ClaimNo = string.Empty;                
                var folderName = Path.Combine("Resources", "UploadedFiles");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);
                string filePath = pathToSave + "\\" + DateTime.Now.ToString("dd/MM/yyyy") + objfile.FileName;              
                System.IO.File.WriteAllBytes(filePath, Convert.FromBase64String(objfile.FilePath));                
                obj.Name = objfile.FileName;
                   obj.Value = filePath;
                return Ok(obj);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "UploadDocByBytes", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }
        [HttpGet]
        public IActionResult ValidateOCTProduct(string productcode)
        {
            string Username = User.Claims.FirstOrDefault().Value;
            try
            {
                var details = _IHospitalBusiness.ValidateOCTProduct(productcode);
                return Ok(details);
            }
            catch (Exception e)
            {
                string Errorcode = _ILoggerManager.LogError(e, " Hospital", "ValidateOCTProduct", Username);
                return StatusCode(StatusCodes.Status500InternalServerError, Errorcode);
            }
        }        


    }
}
