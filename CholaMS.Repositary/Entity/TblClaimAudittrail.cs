using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblClaimAudittrail
    {
        public long AuditId { get; set; }
        public long? HospitalDetailsId { get; set; }
        public string ClaimNo { get; set; }
        public string Status { get; set; }
        public DateTime? Createddate { get; set; }
        public int? StatusId { get; set; }
        public int? DashBoardId { get; set; }

        public virtual TblHospitalDetails HospitalDetails { get; set; }
    }
}
