using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblClaimStatus
    {
        public long ClaimId { get; set; }
        public long? HospitalDetailsId { get; set; }
        public string ClaimNo { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }
        public DateTime? Createddate { get; set; }
        public DateTime? Updateddate { get; set; }
        public string ProviderId { get; set; }
        public int? StatusId { get; set; }
        public int? DashBoardId { get; set; }

        public virtual TblHospitalDetails HospitalDetails { get; set; }
    }
}
