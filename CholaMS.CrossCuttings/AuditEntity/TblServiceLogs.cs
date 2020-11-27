using System;
using System.Collections.Generic;

namespace CholaMS.CrossCuttings.AuditEntity
{
    public partial class TblServiceLogs
    {
        public decimal LogId { get; set; }
        public string TransactionId { get; set; }
        public string ServiceName { get; set; }
        public string LogXml { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string InputOutput { get; set; }
    }
}
