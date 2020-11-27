using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblHospitalPaymentDetails
    {
        public long PaymentId { get; set; }
        public long? HospitalDetailsId { get; set; }
        public decimal? TotalRequestedAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public decimal? SettledAmount { get; set; }
        public decimal? Tdsamount { get; set; }
        public DateTime? PaidDate { get; set; }
        public DateTime? ApprovdedDate { get; set; }
        public string UtrnumberChequeNumber { get; set; }
        public DateTime? CreatedDate { get; set; }

        public virtual TblHospitalDetails HospitalDetails { get; set; }
    }
}
