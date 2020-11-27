using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class VmUspPaymentSearch
    {
        public string ClaimNo { get; set; }
        public string ClaimType { get; set; }
        public string PatientName { get; set; }
        public DateTime PolicyStartDate { get; set; }
        public DateTime PolicyEndDate { get; set; }
        public string Status { get; set; }
    }
}
