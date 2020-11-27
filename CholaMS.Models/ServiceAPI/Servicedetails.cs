using CholaMS.Models.HospitalDetails;
using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.Models.ServiceAPI
{
    public class Servicedetails
    {
        public string ClaimNo { get; set; }
        public string ClaimStatus { get; set; }
        public HospitalDetaills objHospitalDetaills { get; set; }
        public DiagnosisDetails objDiagnosisDetails { get; set; }
        public BillingDetails objBillingDetails { get; set; }
    }
    public class IntimationUpdate
    {
        public string ClaimNo { get; set; }
        public string ClaimStatus { get; set; }
        public List<QueryDetails> lstQuery { get; set; }
        public PaidDetails objPaidDetails { get; set; }
    }
    public class Responce
    {
        public Fault objFault { get; set; }
    }
    public class Fault
    {
        public bool Status { get; set; }
        public string ErrorMessage { get; set; }
    }
    public class QueryRequest
    {  
        public string Patinetname { get; set; }
        public string Query { get; set; }
        public string ClaimStatus { get; set; }
        public DateTime? DateofAdmission { get; set; }
        public string Type { get; set; }        
        public string Claimrefno { get; set; }
        public string EnAmount { get; set; }
        public string Remarks { get; set; }         
        public List<Document> lstDocList { get; set; }

    }
    public class DocList
    {
        public string DocName { get; set; }
        public string DocByteString { get; set; }
        public string Docid { get; set; }
    }
    public class DocumnetDownloadResponce
    {
        public bool Issucess { get; set; }
        public string DocName { get; set; }
        public string ErrorMessage { get; set; }
        public string DocByteString { get; set; }
        public string DocType { get; set; }
    }
    public class GenerateLetter
    {
        public string ClaimNo { get; set; }
        public string Type { get; set; }
        public string ProviderID { get; set; }
        public string GenerateLetterClaimOrDate { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    } 
}

