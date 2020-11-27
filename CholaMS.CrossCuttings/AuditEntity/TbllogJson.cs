using System;
using System.Collections.Generic;

namespace CholaMS.CrossCuttings.AuditEntity
{
    public partial class TbllogJson
    {
        public decimal Logid { get; set; }
        public string UserName { get; set; }
        public string Description { get; set; }
        public string Json { get; set; }
        public DateTime? Createddate { get; set; }
        public string Ipaddress { get; set; }
    }
}
