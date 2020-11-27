using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
//using static CholaMS.Services.Models.CordysModels;
using CholaMS.CrossCuttings;
using CholaMS.CrossCuttings.LogService;
using CholaMS.Models.ServiceAPI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using static CholaMS.Services.Models.CordysModels;

namespace CholaMS.Services
{
   public class ServiceIntegration : IServiceIntegration
    {
        private ILoggerManager _logger;
        private IConfiguration _Configuration;
        public ServiceIntegration (ILoggerManager logger, IConfiguration Config)
        {
            _logger = logger;
            _Configuration = Config;
        }
        public CholaMS.Models.ServiceAPI.HPInitiateHCNotificationResponse.Envelope InitiateHCClaimService(InitiateHCClaimData Data,string Providerid)
        {
            BaseResponse _resp = new BaseResponse();
            string baseXMLData = @"<SOAP:Envelope xmlns:SOAP='http://schemas.xmlsoap.org/soap/envelope/' xmlns:heal='http://schemas.cordys.com/healthclaims'>
                                <SOAP:Body>
                                    <heal:HPInitiateHCNotification preserveSpace='no' qAccess='0' qValues=''>  
                                    <heal:Data>{0}</heal:Data>
		                            </heal:HPInitiateHCNotification>
                                </SOAP:Body> 
                            </SOAP:Envelope>";  

            string xmlStrData = Extension.ConvertObjectToXml(Data);
            xmlStrData = xmlStrData.Replace("<InitiateHCClaimData>", "");
            xmlStrData = xmlStrData.Replace("<lstDOCUMENT>", "");
            xmlStrData = xmlStrData.Replace("</lstDOCUMENT>", "");
            xmlStrData = xmlStrData.Replace("<lstTREATING_DOCTOR_DETAILS>", "");
            xmlStrData = xmlStrData.Replace("</lstTREATING_DOCTOR_DETAILS>", "");            
            xmlStrData = xmlStrData.Replace("</InitiateHCClaimData>", "");
            string xmlData = string.Format(baseXMLData, xmlStrData);
            _resp = CallWebService(xmlData, Data.HOSPITALIZATION_DETAILS.TRANSACTION_ID, "InitiateHCClaimService", Providerid);
            CholaMS.Models.ServiceAPI.HPInitiateHCNotificationResponse.Envelope obj = new CholaMS.Models.ServiceAPI.HPInitiateHCNotificationResponse.Envelope();
            var obj1 = FromXml(_resp.ResponseData, typeof(CholaMS.Models.ServiceAPI.HPInitiateHCNotificationResponse.Envelope));
            obj = (CholaMS.Models.ServiceAPI.HPInitiateHCNotificationResponse.Envelope)obj1;
            return obj;
        }

        public CholaMS.Models.ServiceAPI.HCIntegrationForQCR.Envelope HCIntegrationForQCR(HCIntegrationForQCRData Data, string Providerid)
        {
            BaseResponse _resp = new BaseResponse();
            string baseXMLData = @"<SOAP:Envelope xmlns:SOAP='http://schemas.xmlsoap.org/soap/envelope/'>    
                                        <SOAP:Body>       
                                            <HPHCIntegrationForQCR xmlns='http://schemas.cordys.com/healthclaims' preserveSpace='no' qAccess='0' qValues=''>          
                                                <Data>{0}</Data>
                                            </HPHCIntegrationForQCR >    
                                        </SOAP:Body> 
                                    </SOAP:Envelope> ";
      

            string xmlStrData = Extension.ConvertObjectToXml(Data);
            xmlStrData = xmlStrData.Replace("<HCIntegrationForQCRData>", "");
            xmlStrData = xmlStrData.Replace("<lstDOCUMENT>", "");
            xmlStrData = xmlStrData.Replace("</lstDOCUMENT>", "");
            xmlStrData = xmlStrData.Replace("</HCIntegrationForQCRData>", "");
            string xmlData = string.Format(baseXMLData, xmlStrData);
            _resp = CallWebService(xmlData, Data.CLAIMREFNO, "HCIntegrationForQCR", Providerid);
            CholaMS.Models.ServiceAPI.HCIntegrationForQCR.Envelope obj = new CholaMS.Models.ServiceAPI.HCIntegrationForQCR.Envelope();
            var obj1 = FromXml(_resp.ResponseData, typeof(CholaMS.Models.ServiceAPI.HCIntegrationForQCR.Envelope));
            obj = (CholaMS.Models.ServiceAPI.HCIntegrationForQCR.Envelope)obj1;
            return obj;
        }

        public cholams.models.serviceapi.HCEnhancementRequest.Envelope HCEnhancementRequest(HCEnhancementRequestData Data, string Providerid)
        {
            BaseResponse _resp = new BaseResponse();
            string baseXMLData = @"<SOAP:Envelope xmlns:SOAP='http://schemas.xmlsoap.org/soap/envelope/'>    
                                        <SOAP:Body>       
                                            <HCEnhancementRequest xmlns='http://schemas.cordys.com/healthclaims' preserveSpace='no' qAccess='0' qValues=''>          
                                                <Data>{0}</Data>
                                            </HCEnhancementRequest>    
                                        </SOAP:Body> 
                                    </SOAP:Envelope> ";         
            string xmlStrData = Extension.ConvertObjectToXml(Data);
            xmlStrData = xmlStrData.Replace("<HCEnhancementRequestData>", "");
            xmlStrData = xmlStrData.Replace("<lstDOCUMENT>", "");
            xmlStrData = xmlStrData.Replace("</lstDOCUMENT>", "");
            xmlStrData = xmlStrData.Replace("</HCEnhancementRequestData>", "");
            string xmlData = string.Format(baseXMLData, xmlStrData);
            _resp = CallWebService(xmlData, Data.CLAIMREFNO, "HCEnhancementRequest", Providerid);
            cholams.models.serviceapi.HCEnhancementRequest.Envelope obj = new cholams.models.serviceapi.HCEnhancementRequest.Envelope();
            var obj1 = FromXml(_resp.ResponseData, typeof(cholams.models.serviceapi.HCEnhancementRequest.Envelope));
            obj = (cholams.models.serviceapi.HCEnhancementRequest.Envelope)obj1;
            return obj;
        }

        public CholaMS.Models.ServiceAPI.HCDocumentDownload.Envelope HCDocumentDownload(HCDocumentDownloadData Data, string Providerid)
        {
            BaseResponse _resp = new BaseResponse();
            string baseXMLData = @"<SOAP:Envelope xmlns:SOAP='http://schemas.xmlsoap.org/soap/envelope/'>    
                                        <SOAP:Body>       
                                            <HCDocumentDownload  xmlns='http://schemas.cordys.com/healthclaims' preserveSpace='no' qAccess='0' qValues=''>          
                                                <Data>{0}</Data>
                                            </HCDocumentDownload >    
                                        </SOAP:Body> 
                                    </SOAP:Envelope> ";
          

            string xmlStrData = Extension.ConvertObjectToXml(Data);
            xmlStrData = xmlStrData.Replace("<HCDocumentDownloadData>", "");
            xmlStrData = xmlStrData.Replace("</HCDocumentDownloadData>", "");
            string xmlData = string.Format(baseXMLData, xmlStrData);
            _resp = CallWebService(xmlData, Data.PROVIDERID, "HCDocumentDownload", Providerid);
            CholaMS.Models.ServiceAPI.HCDocumentDownload.Envelope obj = new CholaMS.Models.ServiceAPI.HCDocumentDownload.Envelope();
            var obj1 = FromXml(_resp.ResponseData, typeof(CholaMS.Models.ServiceAPI.HCDocumentDownload.Envelope));
            obj = (CholaMS.Models.ServiceAPI.HCDocumentDownload.Envelope)obj1;
            return obj;
        }

        public CholaMS.Models.ServiceAPI.HCDischargeRequest.Envelope HCDischargeRequest(HCDischargeRequestData Data, string Providerid)
        {
            BaseResponse _resp = new BaseResponse();
            string baseXMLData = @"<SOAP:Envelope xmlns:SOAP='http://schemas.xmlsoap.org/soap/envelope/'>    
                                        <SOAP:Body>       
                                            <HCDischargeRequest  xmlns='http://schemas.cordys.com/healthclaims' preserveSpace='no' qAccess='0' qValues=''>          
                                                <Data>{0}</Data>
                                            </HCDischargeRequest>    
                                        </SOAP:Body> 
                                    </SOAP:Envelope> ";                

            string xmlStrData = Extension.ConvertObjectToXml(Data);
            xmlStrData = xmlStrData.Replace("<HCDischargeRequestData>", "");
            xmlStrData = xmlStrData.Replace("<lstDOCUMENT>", "");
            xmlStrData = xmlStrData.Replace("</lstDOCUMENT>", "");
            xmlStrData = xmlStrData.Replace("</HCDischargeRequestData>", "");
            string xmlData = string.Format(baseXMLData, xmlStrData);
            _resp = CallWebService(xmlData, Data.CLAIMREFNO, "HCDischargeRequest", Providerid);
            CholaMS.Models.ServiceAPI.HCDischargeRequest.Envelope obj = new CholaMS.Models.ServiceAPI.HCDischargeRequest.Envelope();
            var obj1 = FromXml(_resp.ResponseData, typeof(CholaMS.Models.ServiceAPI.HCDischargeRequest.Envelope));
            obj = (CholaMS.Models.ServiceAPI.HCDischargeRequest.Envelope)obj1;
            return obj;
        }

        public CholaMS.Models.ServiceAPI.HCLetterGenerateandDownlaod.Envelope HCLetterGenerateandDownlaod(HCLetterGenerateandDownlaodData Data, string Providerid)
        {
            BaseResponse _resp = new BaseResponse();
            string baseXMLData = @"<SOAP:Envelope xmlns:SOAP='http://schemas.xmlsoap.org/soap/envelope/'>    
                                        <SOAP:Body>       
                                            <HPHCLetterGenerateandDownlaod   xmlns='http://schemas.cordys.com/healthclaims' preserveSpace='no' qAccess='0' qValues=''>          
                                                <Data>{0}</Data>
                                            </HPHCLetterGenerateandDownlaod>    
                                        </SOAP:Body> 
                                    </SOAP:Envelope> ";
            if (Data == null)
                return new CholaMS.Models.ServiceAPI.HCLetterGenerateandDownlaod.Envelope();

            string xmlStrData = Extension.ConvertObjectToXml(Data);
            xmlStrData = xmlStrData.Replace("<HCLetterGenerateandDownlaodData>", "");
            xmlStrData = xmlStrData.Replace("</HCLetterGenerateandDownlaodData>", "");
            string xmlData = string.Format(baseXMLData, xmlStrData);
            _resp = CallWebService(xmlData, Providerid, "HCLetterGenerateandDownlaod", Providerid);
            CholaMS.Models.ServiceAPI.HCLetterGenerateandDownlaod.Envelope obj = new CholaMS.Models.ServiceAPI.HCLetterGenerateandDownlaod.Envelope();
            var obj1 = FromXml(_resp.ResponseData, typeof(CholaMS.Models.ServiceAPI.HCLetterGenerateandDownlaod.Envelope));
            obj = (CholaMS.Models.ServiceAPI.HCLetterGenerateandDownlaod.Envelope)obj1;
            return obj;
        }

        public CholaMS.Services.Models.GetHCMemberDetails.Envelope GetHCMemberDetails(GetHCMemberDetailsData Data, string Providerid)
        {
            BaseResponse _resp = new BaseResponse();
            string baseXMLData = @"<SOAP:Envelope xmlns:SOAP='http://schemas.xmlsoap.org/soap/envelope/'>    
                                        <SOAP:Body>       
                                            <GetHCMemberDetails xmlns='http://schemas.cordys.com/healthclaims' preserveSpace='no' qAccess='0' qValues=''>          
                                                <Data>{0}</Data>
                                            </GetHCMemberDetails>    
                                        </SOAP:Body> 
                                    </SOAP:Envelope> ";
            //if (Data == null)
            //    return new BaseResponse() { ErrorMessage = "input Data is null." };

            string xmlStrData = Extension.ConvertObjectToXml(Data);
            xmlStrData = xmlStrData.Replace("<GetHCMemberDetailsData>", "");
            xmlStrData = xmlStrData.Replace("</GetHCMemberDetailsData>", "");
            string xmlData = string.Format(baseXMLData, xmlStrData);

            _resp = CallWebService(xmlData,Data.POLICY_NUMBER, "GetHCMemberDetails",Providerid);
            //CholaMS.Services.Models.GetHCMemberDetailsBasedonId.Envelope obj = new Models.GetHCMemberDetailsBasedonId.Envelope();
                CholaMS.Services.Models.GetHCMemberDetails.Envelope obj = new Models.GetHCMemberDetails.Envelope();
                var obj1 = FromXml(_resp.ResponseData, typeof(CholaMS.Services.Models.GetHCMemberDetails.Envelope));
                obj = (CholaMS.Services.Models.GetHCMemberDetails.Envelope)obj1;
            
          
            return obj;
        }

        public CholaMS.Services.Models.GetHCMemberDetailsBasedonId.Envelope GetHCMemberDetailsBasedonId(GetHCMemberDetailsBasedonIdData Data, string Providerid)
        {
            BaseResponse _resp = new BaseResponse();
            string baseXMLData = @"<SOAP:Envelope xmlns:SOAP='http://schemas.xmlsoap.org/soap/envelope/'>    
                                        <SOAP:Body>       
                                            <GetHCMemberDetailsBasedonId xmlns='http://schemas.cordys.com/healthclaims' preserveSpace='no' qAccess='0' qValues=''>          
                                                <Data>{0}</Data>
                                            </GetHCMemberDetailsBasedonId>    
                                        </SOAP:Body> 
                                    </SOAP:Envelope> ";
            //if (Data == null)
            //    return new BaseResponse() { ErrorMessage = "input Data is null." };

            string xmlStrData = Extension.ConvertObjectToXml(Data);
            xmlStrData = xmlStrData.Replace("<GetHCMemberDetailsBasedonIdData>", "");
            xmlStrData = xmlStrData.Replace("</GetHCMemberDetailsBasedonIdData>", "");
            string xmlData = string.Format(baseXMLData, xmlStrData);            
            _resp = CallWebService(xmlData, Data.POLICY_NUMBER, "GetHCMemberDetailsBasedonId", Providerid);
            //CholaMS.Services.Models.GetHCMemberDetailsBasedonId.Envelope obj = new Models.GetHCMemberDetailsBasedonId.Envelope();
            CholaMS.Services.Models.GetHCMemberDetailsBasedonId.Envelope obj = new Models.GetHCMemberDetailsBasedonId.Envelope();
            var obj1 = FromXml(_resp.ResponseData, typeof(CholaMS.Services.Models.GetHCMemberDetailsBasedonId.Envelope));
            obj = (CholaMS.Services.Models.GetHCMemberDetailsBasedonId.Envelope)obj1;
            return obj;
        }
        private BaseResponse CallWebService(string xmlData,string Identifier=null,string ServiceName= null,string username= null)
        {
            try
            {
                string URL= _Configuration.GetSection("AppSettings:ServiceURL").Value;
                string TimeOut = _Configuration.GetSection("AppSettings:TimeOut").Value;

                BaseResponse baseResponse = new BaseResponse();
                WebRequest request = WebRequest.Create(URL);
                request.Timeout = Convert.ToInt32(TimeOut);
                request.Method = "POST"; //method.GetEnumDescription().ToUpper();

                request.ContentType = "text/xml";
                if (string.IsNullOrEmpty(xmlData) || xmlData == "{}")
                {
                    request.ContentLength = 0;
                }
                else
                {
                    using (TextWriter writer = new StreamWriter(request.GetRequestStream()))
                    {
                        writer.Write(xmlData);
                    }
                }

                string result = null;
                _logger.CreateLog(Identifier, ServiceName, xmlData, username, "Input");
                using (WebResponse response = request.GetResponse())
                {
                    if (response == null)
                        result = null;

                    using (TextReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        result = reader.ReadToEnd();
                    }
                }
                if (string.IsNullOrWhiteSpace(result))
                    baseResponse.ErrorMessage = "failed to get response from service.";

                else
                {
                    XmlDocument xmlDocResult = new XmlDocument();
                    xmlDocResult.LoadXml(result);
                    baseResponse.Status = xmlDocResult.GetElementsByTagName("STATUS")[0].InnerXml.ToString();
                   // baseResponse.ErrorMessage = xmlDocResult.GetElementsByTagName("ERROR_MESSAGE")[0].InnerXml.ToString();
                    baseResponse.ResponseData = result;
                    _logger.CreateLog(Identifier, ServiceName, result, username, "Output-"+ baseResponse.Status);
                }
                return baseResponse;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static object FromXml(string Xml, System.Type ObjType)
        {

            XmlSerializer ser;
            ser = new XmlSerializer(ObjType);
            StringReader stringReader;
            stringReader = new StringReader(Xml);
            XmlTextReader xmlReader;
            xmlReader = new XmlTextReader(stringReader);
            object obj;
            obj = ser.Deserialize(xmlReader);
            xmlReader.Close();
            stringReader.Close();
            return obj;

        }

    }
}
