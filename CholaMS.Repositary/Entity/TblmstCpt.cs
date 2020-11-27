using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblmstCpt
    {
        public long Cptid { get; set; }
        public string CptCode { get; set; }
        public string CptDescription { get; set; }
        public bool? IsValid { get; set; }
        public DateTime? CreatedDatetime { get; set; }
    }
}
