using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class VmGetDashBoardDetails
    {
        public long HospitalDetailsId { get; set; }
        public string MemberId { get; set; }
        public string ClaimNo { get; set; }
        public string PatientName { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public DateTime? Dischargedate { get; set; }
        public string ClaimStatus { get; set; }
    }
}
