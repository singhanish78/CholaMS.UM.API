using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblHospitalDetails
    {
        public TblHospitalDetails()
        {
            TblBilling = new HashSet<TblBilling>();
            TblClaimAudittrail = new HashSet<TblClaimAudittrail>();
            TblClaimServiceResponce = new HashSet<TblClaimServiceResponce>();
            TblClaimStatus = new HashSet<TblClaimStatus>();
            TblDiagnosis = new HashSet<TblDiagnosis>();
            TblDocuments = new HashSet<TblDocuments>();
            TblHospitalPaymentDetails = new HashSet<TblHospitalPaymentDetails>();
            TblHospitalQuery = new HashSet<TblHospitalQuery>();
        }

        public long HospitalDetailsId { get; set; }
        public string DeathCase { get; set; }
        public string MemberId { get; set; }
        public string PolicyNumber { get; set; }
        public string PatientName { get; set; }
        public string PatientGender { get; set; }
        public string PatientAge { get; set; }
        public string PatientRelationship { get; set; }
        public DateTime? MemberAttachmentDate { get; set; }
        public DateTime? CertificateStartDate { get; set; }
        public DateTime? CertificateEndDate { get; set; }
        public string CorporateName { get; set; }
        public string ProviderName { get; set; }
        public string ProviderId { get; set; }
        public string Ipdnumber { get; set; }
        public string EmergencyContactName { get; set; }
        public decimal? EmergencyContactNumber { get; set; }
        public string EmergencyEmail { get; set; }
        public DateTime? FirstReportedDate { get; set; }
        public string Remarks { get; set; }
        public string Rta { get; set; }
        public string AlcoholConsumption { get; set; }
        public string Mlcradio { get; set; }
        public string MlcFirnumber { get; set; }
        public string AdmissionType { get; set; }
        public DateTime? Doa { get; set; }
        public string TimeOfAdmission { get; set; }
        public DateTime? Dod { get; set; }
        public string TimeOfDischarge { get; set; }
        public decimal? RequestAmount { get; set; }
        public string RoomCategory { get; set; }
        public string TotalLengthOfStay { get; set; }
        public string ClaimNo { get; set; }
        public string LossType { get; set; }
        public DateTime? DateOfbirth { get; set; }
        public string OldClaimNumber { get; set; }
        public DateTime? NotifyDate { get; set; }
        public string CertificateNumber { get; set; }
        public DateTime? LossDateTime { get; set; }

        public virtual ICollection<TblBilling> TblBilling { get; set; }
        public virtual ICollection<TblClaimAudittrail> TblClaimAudittrail { get; set; }
        public virtual ICollection<TblClaimServiceResponce> TblClaimServiceResponce { get; set; }
        public virtual ICollection<TblClaimStatus> TblClaimStatus { get; set; }
        public virtual ICollection<TblDiagnosis> TblDiagnosis { get; set; }
        public virtual ICollection<TblDocuments> TblDocuments { get; set; }
        public virtual ICollection<TblHospitalPaymentDetails> TblHospitalPaymentDetails { get; set; }
        public virtual ICollection<TblHospitalQuery> TblHospitalQuery { get; set; }
    }
}
