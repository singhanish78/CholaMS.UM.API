using CholaMS.Models.DashBoard;
using CholaMS.Models.HospitalDetails;
using CholaMS.Models.ServiceAPI;
using CholaMS.Repositary.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using static CholaMS.Services.Models.CordysModels;

namespace CholaMS.Repositary
{
    public interface IHospitalRepositary
    {
        public Responce UploadOfflineClaims(Servicedetails objServicedetails);
        public Responce UpdateClaimStatus(IntimationUpdate objIntimationUpdate);
        public IEnumerable<DashBoardCount> LoadDashBoardCount(string ProviderID);
        public IEnumerable<MemberDetails> LoadDashBoard(string ProviderID, string DashBoardID);
        public GetHCMemberDetailsData MapGetHCMemberDetailsData(IntimatePreAuth objIntimatePreAuth);
        public GetHCMemberDetailsBasedonIdData MapGetHCMemberDetailsBasedonId(IntimatePreAuthResponce objIntimatePreAuth);
        public HCIntegrationForQCRData MapHCIntegrationForQCR(QueryRequest objQueryRequest);
        public HCDischargeRequestData MapHCDischargeRequest(QueryRequest objQueryRequest);
        public HCDocumentDownloadData MapHCDocumentDownload(QueryRequest objQueryRequest);
        public HCEnhancementRequestData MapHCEnhancementRequest(QueryRequest objQueryRequest);
        public HCLetterGenerateandDownlaodData MapHCLetterGenerateandDownlaod(GenerateLetter objGenerateLetter);
        public IEnumerable<PaymentSearchResponce> PaymentSearch(PaymentSearch objPaymentSearch);
        public IEnumerable<ClaimSearchResponce> ClaimSearch(ClaimSearch claimSearch);
        public Tuple<bool, string> SaveHospitalDetaills(HospitalDetaills objHospitalDetaills);
        public HospitalDetaills FetchHospitalDetaills(string ClaimNo);
        public Tuple<bool, string> SaveDiagnosisDetails(DiagnosisDetails objDiagnosisDetails);
        public DiagnosisDetails FetchDiagnosisDetails(string ClaimNo);
        public Tuple<bool, string> SaveDocumentDetails(Documentlist objDocumentlist);
        public Documentlist FetchDocumentDetails(string ClaimNo);
        public Tuple<bool, string> SaveBillingDetails(BillingDetails objBillingDetails, string ClaimNo, string ClaimStatus);
        public InitiateHCClaimData MapInitiateHCClaimService(BillingDetails objBillingDetails);
        public QueryRequest FetchExistingClaims(string ClaimNo, string Type, string DashBoard);
        public bool UpdateClaimStatusOnline(string Claimno, string Status, QueryRequest objQueryRequest);
        public BillingDetails FetchBillingDetails(string ClaimNo);
        public IEnumerable<VmUspPaymentSearchpaidDownload> PaidPaymentSearch(PaymentSearch objPaymentSearch);
        public IEnumerable<VmUspPaymentSearchPendingDownload> PendingPaymentSearch(PaymentSearch objPaymentSearch);
        public IEnumerable<VmUspPaymentSearchReconciliationDownload> ReconcilationPaymentSearch(PaymentSearch objPaymentSearch);
        public bool ValidateOCTProduct(string productcode);
    }
}
