using System;
using System.Collections.Generic;

namespace CholaMS.CrossCuttings.AuditEntity
{
    public partial class TbllogException
    {
        public decimal Logid { get; set; }
        public string UserName { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Exception { get; set; }
        public DateTime? Createddate { get; set; }
        public string ClaimNo { get; set; }
        public string ErrorCode { get; set; }
    }
}
