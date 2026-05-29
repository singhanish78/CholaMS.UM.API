using CholaMS.Models.DashBoard;
using CholaMS.Models.HospitalDetails;
using CholaMS.Models.ServiceAPI;
using CholaMS.Repositary;
using CholaMS.Repositary.Entity;
using CholaMS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static CholaMS.Services.Models.CordysModels;

namespace CholaMS.Business
{
    public class HospitalBusiness : IHospitalBusiness
    {
        private IHospitalRepositary _IHospitalRepositary;
        private IServiceIntegration _IServiceIntegration;
        public HospitalBusiness(IHospitalRepositary IHospitalRepositary, IServiceIntegration IServiceIntegration)
        {
            _IHospitalRepositary = IHospitalRepositary;
            _IServiceIntegration = IServiceIntegration;
        }
        public IntimatePreAuthList IntimatePreAuth(IntimatePreAuth objIntimatePreAuth,string Providerid)
        {
            IntimatePreAuthList objIntimatePreAuthList = new IntimatePreAuthList();
            if (objIntimatePreAuth.ClientType == "Retail" && !string.IsNullOrEmpty(objIntimatePreAuth.PolicyNo) && string.IsNullOrEmpty(objIntimatePreAuth.CretiticateNumber))
            {
            ////added
                var PCode = objIntimatePreAuth.PolicyNo.Split('/');
                var aadharno = objIntimatePreAuth.PolicyNo.Split('/');
                var check = ValidateOCTProduct(PCode[0]);
                var Validate = ValidateOCTProduct(PCode[0]);
                if (Validate == true)
                {
                    objIntimatePreAuthList.Issucess = false;
                    objIntimatePreAuthList.Errormessage = "Certificate Number is Mandatory for OTC Products";
                    return objIntimatePreAuthList;
                }
            }
            objIntimatePreAuthList.lstIntimatePreAuthResponce = new List<IntimatePreAuthResponce>();
            GetHCMemberDetailsData data = _IHospitalRepositary.MapGetHCMemberDetailsData(objIntimatePreAuth);
            var details = _IServiceIntegration.GetHCMemberDetails(data,Providerid);
            if (details != null && details.Body.GetHCMemberDetailsResponse != null && details.Body.GetHCMemberDetailsResponse.Response.STATUS == "SUCCESS")
            {
                objIntimatePreAuthList.Issucess = true;
                foreach (var item in details.Body.GetHCMemberDetailsResponse.Response.MEMBER_DETAIL)
                {
                    IntimatePreAuthResponce objres = new IntimatePreAuthResponce();
                    objres.MemberID = item.MEMBER_ID;
                    objres.MemberName = item.MEMBER_NAME;
                    objres.PolicyNo = item.POLICY_NUMBER;
                    objres.CretiticateNumber = item.CERTIFICATE_NUMBER;
                    objres.Relationship = item.RELATIONSHIP;
                    objres.Employeeid = item.EMPLOYEE_ID;
                    objIntimatePreAuthList.lstIntimatePreAuthResponce.Add(objres);
                }
            }
            else
            {
                objIntimatePreAuthList.Errormessage = details.Body.GetHCMemberDetailsResponse.Response.ERRMESSSAGE;
            }
            return objIntimatePreAuthList;
        }
        public MemberSearchResponce IntimatePreAuthMemberSearch(IntimatePreAuthResponce objIntimatePreAuthResponce, string Providerid)
        {
            MemberSearchResponce objMemberSearchResponce = new MemberSearchResponce();
            objMemberSearchResponce.hospitalDetaills = new HospitalDetaills();
            GetHCMemberDetailsBasedonIdData data = _IHospitalRepositary.MapGetHCMemberDetailsBasedonId(objIntimatePreAuthResponce);
            var details = _IServiceIntegration.GetHCMemberDetailsBasedonId(data,Providerid);
            if (details != null && details.Body.GetHCMemberDetailsBasedonIdResponse != null && details.Body.GetHCMemberDetailsBasedonIdResponse.Response.STATUS == "SUCCESS")
            {
                objMemberSearchResponce.Issucess = true;
                var obj = details.Body.GetHCMemberDetailsBasedonIdResponse.Response;
                objMemberSearchResponce.hospitalDetaills.MemberId = obj.MEMBER_ID;
                objMemberSearchResponce.hospitalDetaills.PatientName = obj.MEMBER_NAME;
                objMemberSearchResponce.hospitalDetaills.PatientAge = obj.AGE;
                objMemberSearchResponce.hospitalDetaills.PatientRelationship = obj.RELATIONSHIP;
                objMemberSearchResponce.hospitalDetaills.PatientGender = obj.GENDER;
                objMemberSearchResponce.hospitalDetaills.PolicyNumber = obj.POLICY_NUMBER;
                objMemberSearchResponce.hospitalDetaills.DateOFBirth = obj.DATE_OF_BIRTH;
                objMemberSearchResponce.hospitalDetaills.CertificateNumber = obj.CERTIFICATE_NUMBER;
                objMemberSearchResponce.hospitalDetaills.CertificateStartDate = obj.POLICY_START_DATE;
                objMemberSearchResponce.hospitalDetaills.CertificateEndDate = obj.POLICY_END_DATE;
                objMemberSearchResponce.hospitalDetaills.CorporateName = obj.CLIENT_NAME;
                objMemberSearchResponce.hospitalDetaills.LossDateTime = objIntimatePreAuthResponce.DateOFAdmission;
                objMemberSearchResponce.hospitalDetaills.Doa = objIntimatePreAuthResponce.DateOFAdmission;
                //objMemberSearchResponce.hospitalDetaills.MemberAttachmentDate =Convert.ToDateTime(obj.MEMBER_INCLUSION_DATE);                
            }
            else
            {
                objMemberSearchResponce.Errormessage = details.Body.GetHCMemberDetailsBasedonIdResponse.Response.ERRMESSSAGE;
            }
            return objMemberSearchResponce;
        }
        public IEnumerable<MemberDetails> LoadDashBoard(string ProviderID, string DashBoardID)
        {
            return _IHospitalRepositary.LoadDashBoard(ProviderID, DashBoardID);
        }
        public IEnumerable<DashBoardCount> LoadDashBoardCount(string ProviderID)
        {
            return _IHospitalRepositary.LoadDashBoardCount(ProviderID);
        }
        public Tuple<bool, string> HCIntegrationForQCR(QueryRequest objQueryRequest, string Providerid)
        {

            var HCIntegrationForQCR = _IHospitalRepositary.MapHCIntegrationForQCR(objQueryRequest);
            var Serviceres = _IServiceIntegration.HCIntegrationForQCR(HCIntegrationForQCR,Providerid);
            if (Serviceres != null && Serviceres.Body.HPHCIntegrationForQCRResponse != null && Serviceres.Body.HPHCIntegrationForQCRResponse.Response.STATUS == "SUCCESS")
            {
                _IHospitalRepositary.UpdateClaimStatusOnline(objQueryRequest.Claimrefno, Serviceres.Body.HPHCIntegrationForQCRResponse.Response.CLAIMSTATUS, objQueryRequest);
                return new Tuple<bool, string>(true, "");
            }
            else
            {
                return new Tuple<bool, string>(false, Serviceres.Body.HPHCIntegrationForQCRResponse.Response.ERRMESSSAGE);
            }
        }
        public Tuple<bool, string> HCEnhancementRequest(QueryRequest objQueryRequest, string Providerid)
        {
            var HCIntegrationForQCR = _IHospitalRepositary.MapHCEnhancementRequest(objQueryRequest);
            var Serviceres = _IServiceIntegration.HCEnhancementRequest(HCIntegrationForQCR,Providerid);
            if (Serviceres != null && Serviceres.Body.HCEnhancementRequestResponse.Response.STATUS == "SUCCESS")
            {
                _IHospitalRepositary.UpdateClaimStatusOnline(objQueryRequest.Claimrefno, Serviceres.Body.HCEnhancementRequestResponse.Response.CLAIMSTATUS, objQueryRequest);
                return new Tuple<bool, string>(true, "");
            }
            else
            {
                return new Tuple<bool, string>(false, Serviceres.Body.HCEnhancementRequestResponse.Response.ERRMESSSAGE);
            }
        }
        public DocumnetDownloadResponce HCDocumentDownload(QueryRequest objQueryRequest, string Providerid)
        {
            DocumnetDownloadResponce objDocumnetDownloadResponce = new DocumnetDownloadResponce();
            var HCIntegrationForQCR = _IHospitalRepositary.MapHCDocumentDownload(objQueryRequest);
            var Serviceres = _IServiceIntegration.HCDocumentDownload(HCIntegrationForQCR,Providerid);
            if (Serviceres != null && Serviceres.Body.HCDocumentDownloadResponse.Response.STATUS == "SUCCESS")
            {
                objDocumnetDownloadResponce.Issucess = true;
                if (Serviceres.Body.HCDocumentDownloadResponse.Response != null)
                {
                    objDocumnetDownloadResponce.DocByteString = Serviceres.Body.HCDocumentDownloadResponse.Response.DOCUMENT.DOCUMENTCONTENT;
                    objDocumnetDownloadResponce.DocName = Serviceres.Body.HCDocumentDownloadResponse.Response.DOCUMENT.DOCUMENTNAME + ".pdf";
                    objDocumnetDownloadResponce.DocType = ".pdf";

                }
            }
            else
            {
                objDocumnetDownloadResponce.ErrorMessage = Serviceres.Body.HCDocumentDownloadResponse.Response.ERRMESSSAGE;
            }
            return objDocumnetDownloadResponce;
        }
        public Tuple<bool, string> HCDischargeRequest(QueryRequest objQueryRequest, string Providerid)
        {
            var HCIntegrationForQCR = _IHospitalRepositary.MapHCDischargeRequest(objQueryRequest);
            var Serviceres = _IServiceIntegration.HCDischargeRequest(HCIntegrationForQCR,Providerid);
            if (Serviceres != null && Serviceres.Body.HCDischargeRequestResponse.Response.STATUS == "SUCCESS")
            {
                _IHospitalRepositary.UpdateClaimStatusOnline(objQueryRequest.Claimrefno, Serviceres.Body.HCDischargeRequestResponse.Response.CLAIMSTATUS, objQueryRequest);
                return new Tuple<bool, string>(true, "");
            }
            else
            {
                return new Tuple<bool, string>(false, Serviceres.Body.HCDischargeRequestResponse.Response.ERRMESSSAGE);
            }
        }
        public List<DocumnetDownloadResponce> HCLetterGenerateandDownlaod(GenerateLetter objGenerateLetter, string Providerid)
        {
            List<DocumnetDownloadResponce> objDocumnetDownloadResponce = new List<DocumnetDownloadResponce>();
            var HCIntegrationForQCR = _IHospitalRepositary.MapHCLetterGenerateandDownlaod(objGenerateLetter);
            var Serviceres = _IServiceIntegration.HCLetterGenerateandDownlaod(HCIntegrationForQCR,Providerid);
            if (Serviceres != null && Serviceres.Body.HPHCLetterGenerateandDownlaodResponse.Response.STATUS == "SUCCESS")
            {
                if (Serviceres.Body.HPHCLetterGenerateandDownlaodResponse.Response.DOCUMENT != null && Serviceres.Body.HPHCLetterGenerateandDownlaodResponse.Response.DOCUMENT.Length > 0)
                {
                    for (int i = 0; i < Serviceres.Body.HPHCLetterGenerateandDownlaodResponse.Response.DOCUMENT.Length; i++)
                    {
                        DocumnetDownloadResponce obj = new DocumnetDownloadResponce();
                        obj.Issucess = true;
                        obj.DocByteString = Serviceres.Body.HPHCLetterGenerateandDownlaodResponse.Response.DOCUMENT[i].DOCUMENTCONTENT;
                        obj.DocName = Serviceres.Body.HPHCLetterGenerateandDownlaodResponse.Response.DOCUMENT[i].CLAIMREFNO + "_" + Serviceres.Body.HPHCLetterGenerateandDownlaodResponse.Response.DOCUMENT[i].STAGE + ".pdf";
                        obj.DocType = ".pdf";
                        objDocumnetDownloadResponce.Add(obj);
                    }

                }
            }
            else
            {
                DocumnetDownloadResponce obj = new DocumnetDownloadResponce();
                obj.Issucess = false;
                obj.ErrorMessage = Serviceres.Body.HPHCLetterGenerateandDownlaodResponse.Response.ERRMESSSAGE;
                objDocumnetDownloadResponce.Add(obj);
            }
            return objDocumnetDownloadResponce;
        }

        public IEnumerable<PaymentSearchResponce> PaymentSearch(PaymentSearch objPaymentSearch)
        {
            return _IHospitalRepositary.PaymentSearch(objPaymentSearch);
        }

        public IEnumerable<ClaimSearchResponce> ClaimSearch(ClaimSearch claimSearch)
        {
            return _IHospitalRepositary.ClaimSearch(claimSearch);
        }

        public Tuple<bool, string> SaveHospitalDetaills(HospitalDetaills objHospitalDetaills)
        {
            return _IHospitalRepositary.SaveHospitalDetaills(objHospitalDetaills);
        }

        public HospitalDetaills FetchHospitalDetaills(string ClaimNo)
        {
            return _IHospitalRepositary.FetchHospitalDetaills(ClaimNo);
        }

        public Tuple<bool, string> SaveDiagnosisDetails(DiagnosisDetails objDiagnosisDetails)
        {
            return _IHospitalRepositary.SaveDiagnosisDetails(objDiagnosisDetails);
        }

        public DiagnosisDetails FetchDiagnosisDetails(string ClaimNo)
        {
            return _IHospitalRepositary.FetchDiagnosisDetails(ClaimNo);
        }

        public Tuple<bool, string> SaveDocumentDetails(Documentlist objDocumentlist)
        {
            return _IHospitalRepositary.SaveDocumentDetails(objDocumentlist);
        }

        public Documentlist FetchDocumentDetails(string ClaimNo)
        {
            return _IHospitalRepositary.FetchDocumentDetails(ClaimNo);
        }

        public Tuple<bool, string> SaveBillingDetails(BillingDetails objBillingDetails, string Providerid)
        {
            var Mapping = _IHospitalRepositary.MapInitiateHCClaimService(objBillingDetails);
            var Serviceresponce = _IServiceIntegration.InitiateHCClaimService(Mapping, Providerid);
            if (Serviceresponce != null && Serviceresponce.Body.HPInitiateHCNotificationResponse.Response.STATUS== "SUCCESS")
            {
                _IHospitalRepositary.SaveBillingDetails(objBillingDetails, Serviceresponce.Body.HPInitiateHCNotificationResponse.Response.CLAIMREFNO, Serviceresponce.Body.HPInitiateHCNotificationResponse.Response.CLAIMSTATUS);
                    return new Tuple<bool, string>(true, "Claim Number Generated Sucessfully. Claim No is -"+ Serviceresponce.Body.HPInitiateHCNotificationResponse.Response.CLAIMREFNO);
            }
            else
            {
                return new Tuple<bool, string>(false, Serviceresponce.Body.HPInitiateHCNotificationResponse.Response.ERRMESSSAGE);
            }
          
        }

        public QueryRequest FetchExistingClaims(string ClaimNo, string Type, string DashBoard)
        {
            return _IHospitalRepositary.FetchExistingClaims(ClaimNo, Type, DashBoard);
        }

        public BillingDetails FetchBillingDetails(string ClaimNo)
        {
            return _IHospitalRepositary.FetchBillingDetails(ClaimNo);
        }

        public IEnumerable<VmUspPaymentSearchpaidDownload> PaidPaymentSearch(PaymentSearch objPaymentSearch)
        {
            return _IHospitalRepositary.PaidPaymentSearch(objPaymentSearch);
        }

        public IEnumerable<VmUspPaymentSearchPendingDownload> PendingPaymentSearch(PaymentSearch objPaymentSearch)
        {
            return _IHospitalRepositary.PendingPaymentSearch(objPaymentSearch);
        }

        public IEnumerable<VmUspPaymentSearchReconciliationDownload> ReconcilationPaymentSearch(PaymentSearch objPaymentSearch)
        {
            return _IHospitalRepositary.ReconcilationPaymentSearch(objPaymentSearch);
        }

        public bool ValidateOCTProduct(string productcode)
        {
            return _IHospitalRepositary.ValidateOCTProduct(productcode);
        }
    }
}
