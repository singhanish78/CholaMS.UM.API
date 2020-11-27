using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class VmUspPaymentSearchpaidDownload
    {
        public long? SlNo { get; set; }
        public string ProviderName { get; set; }
        public string ClaimNo { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? SettledDate { get; set; }
        public string PolicyNumber { get; set; }
        public string PolicyHolderName { get; set; }
        public DateTime? PolicyStartDate { get; set; }
        public DateTime? PolicyEndDate { get; set; }
        public string ClaimType { get; set; }
        public string MemberId { get; set; }
        public string ClaimantName { get; set; }
        public string RelationShip { get; set; }
        public string Age { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string HospitalId { get; set; }
        public DateTime? Doa { get; set; }
        public DateTime? Dod { get; set; }
        public decimal? TotalRequestedAmount { get; set; }
        public decimal? SettledAmount { get; set; }
        public string AilmentInfo { get; set; }
        public string AilmentCode { get; set; }
        public string Utrnumber { get; set; }
        public DateTime? PaidDate { get; set; }
    }
}
