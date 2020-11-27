using CholaMS.Models.DashBoard;
using CholaMS.Models.HospitalDetails;
using CholaMS.Models.ServiceAPI;
using CholaMS.Repositary.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using static CholaMS.Services.Models.CordysModels;

namespace CholaMS.Business
{
    public interface IHospitalBusiness
    {
        public IEnumerable<DashBoardCount> LoadDashBoardCount(string ProviderID);
        public IEnumerable<MemberDetails> LoadDashBoard(string ProviderID,string DashBoardID);
        public IntimatePreAuthList IntimatePreAuth(IntimatePreAuth objIntimatePreAuth, string Providerid);
        public MemberSearchResponce IntimatePreAuthMemberSearch(IntimatePreAuthResponce objIntimatePreAuthResponce, string Providerid);
        public Tuple<bool, string> HCIntegrationForQCR(QueryRequest objQueryRequest, string Providerid);
        public Tuple<bool, string> HCEnhancementRequest(QueryRequest objQueryRequest, string Providerid);
        public DocumnetDownloadResponce HCDocumentDownload(QueryRequest objQueryRequest, string Providerid);
        public Tuple<bool, string> HCDischargeRequest(QueryRequest objQueryRequest, string Providerid);
        public List<DocumnetDownloadResponce> HCLetterGenerateandDownlaod(GenerateLetter objQueryRequest, string Providerid);
        public IEnumerable<PaymentSearchResponce> PaymentSearch(PaymentSearch objPaymentSearch);
        public IEnumerable<ClaimSearchResponce> ClaimSearch(ClaimSearch claimSearch);
        public Tuple<bool, string> SaveHospitalDetaills(HospitalDetaills objHospitalDetaills);
        public HospitalDetaills FetchHospitalDetaills(string ClaimNo);
        public Tuple<bool, string> SaveDiagnosisDetails(DiagnosisDetails objDiagnosisDetails);
        public DiagnosisDetails FetchDiagnosisDetails(string ClaimNo);
        public Tuple<bool, string> SaveDocumentDetails(Documentlist objDocumentlist);
        public Documentlist FetchDocumentDetails(string ClaimNo);
        public Tuple<bool, string> SaveBillingDetails(BillingDetails objBillingDetails, string Providerid);
        public BillingDetails FetchBillingDetails(string ClaimNo);
        public QueryRequest FetchExistingClaims(string ClaimNo, string Type, string DashBoard);
        public IEnumerable<VmUspPaymentSearchpaidDownload> PaidPaymentSearch(PaymentSearch objPaymentSearch);
        public IEnumerable<VmUspPaymentSearchPendingDownload> PendingPaymentSearch(PaymentSearch objPaymentSearch);
        public IEnumerable<VmUspPaymentSearchReconciliationDownload> ReconcilationPaymentSearch(PaymentSearch objPaymentSearch);
        public bool ValidateOCTProduct(string productcode);
    }
}
