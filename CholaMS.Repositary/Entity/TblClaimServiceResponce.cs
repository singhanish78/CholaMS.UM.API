using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblClaimServiceResponce
    {
        public long Id { get; set; }
        public long? HospitalDetailsId { get; set; }
        public string ClaimNo { get; set; }
        public string Remarks { get; set; }
        public string Type { get; set; }
        public decimal? Amount { get; set; }
        public string Status { get; set; }
        public DateTime? Createddate { get; set; }
        public string OldStatus { get; set; }

        public virtual TblHospitalDetails HospitalDetails { get; set; }
    }
}
