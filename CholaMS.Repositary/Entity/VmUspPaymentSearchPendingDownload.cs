using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class VmUspPaymentSearchPendingDownload
    {
        public long? SlNo { get; set; }
        public string ClaimNo { get; set; }
        public string ProviderName { get; set; }
        public DateTime? ClaimReceiptDate { get; set; }
        public string PolicyNumber { get; set; }
        public string PolicyHolderName { get; set; }
        public DateTime? PolicyStartDate { get; set; }
        public DateTime? PolicyEndDate { get; set; }
        public string ClaimType { get; set; }
        public string ClaimantName { get; set; }
        public string MemberId { get; set; }
        public string EmployeeId { get; set; }
        public DateTime? Doa { get; set; }
        public DateTime? Dod { get; set; }
        public int ClaimedAmount { get; set; }
        public string Status { get; set; }
    }
}
