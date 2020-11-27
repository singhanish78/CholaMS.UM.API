using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.Models.HospitalDetails
{
    public class HospitalDetaills
    {
        public long? HospitalDetailsID { get; set; }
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
        public string LossType { get; set; }
        public string OldClaimNumber { get; set; }
        public string CertificateNumber{ get; set; }
        public DateTime? NotifyDate { get; set; }        
        public DateTime? DateOFBirth { get; set; }
        public DateTime? LossDateTime { get; set; }        
    }
    public class DoctorDetails
    {
        public string TreatingDoctorName { get; set; }
        public string Qualification { get; set; }
        public string RegistrationNumber { get; set; }
        public string StateRegistrationCouncil { get; set; }
    }
    public class DiagnosisDetails
    {
        public string ClaimNo { get; set; }
        public string PackageName { get; set; }
        public decimal? PackageAmount { get; set; }
        public string Ped { get; set; }
        public string DurationofIllness { get; set; }
        public string InitialDiagnosis { get; set; }
        public string MedicalConditionsKnown { get; set; }
        public string ClinicalSymptoms { get; set; }
        public string Diagnosis { get; set; }
        public string TreatmentType { get; set; }
        public string LineOfTreatment { get; set; }
        public string Remarks { get; set; }
        public string Etiology { get; set; }
        public string Gpla { get; set; }
        public string NormalLscs { get; set; }
        public string Others { get; set; }
        public List<ICDDetails> lstICD { get; set; }
        public List<CPTDetails> lstCPT { get; set; }
        public List<PCSDetails> lstPCS { get; set; }
        public List<DoctorDetails> lstDoctorDetails { get; set; }
    }
    public class BillingDetails
    {
        public string ClaimNo { get; set; }
        public decimal? RoomNursingCharges { get; set; }
        public decimal? Icucharges { get; set; }
        public decimal? Otcharges { get; set; }
        public decimal? MedicineConsumableCharges { get; set; }
        public decimal? ProfessionalFeeCharges { get; set; }
        public decimal? InvestigationCharges { get; set; }
        public decimal? AmbulanceCharges { get; set; }
        public decimal? MiscellaneousCharges { get; set; }
        public decimal? PackageCharges { get; set; }
        public decimal? Others { get; set; }
        public decimal? TotalCharges { get; set; }
    }
    public class QueryDetails
    {
        public string Query { get; set; }
    }
    public class PaidDetails
    {
        public decimal? TotalRequestedAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public DateTime? ApprovdedDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal? SettledAmount { get; set; }
        public string UtrnumberChequeNumber { get; set; }
        public decimal? TDSAmount { get; set; }
    }
    public class ICDDetails
    {
        public string ICDID { get; set; }
        public string Value { get; set; }
    }
    public class CPTDetails
    {
        public string CPTID { get; set; }
        public string Value { get; set; }
    }
    public class PCSDetails
    {
        public string PCSID { get; set; }
        public string Value { get; set; }
    }
    public class Documentlist
    {
        public string ClaimNo { get; set; }
        public List<Document> lstDocument { get; set; }
    }
    public class Document
    {
        public int ID { get; set; }
        public string DocumentName { get; set; }
        public string IsRequiredFile { get; set; }
        public List<FileList> lstFile { get; set; }
    }
    public class FileList
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
    }   
}
