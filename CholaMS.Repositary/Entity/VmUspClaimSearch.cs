using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class VmUspClaimSearch
    {
        public string MemberId { get; set; }
        public string ClaimNo { get; set; }
        public string PatientName { get; set; }
        public DateTime? Doa { get; set; }
        public DateTime? Dod { get; set; }
        public string Status { get; set; }
    }
}
