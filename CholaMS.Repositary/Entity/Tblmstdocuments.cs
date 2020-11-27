using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class Tblmstdocuments
    {
        public int Id { get; set; }
        public string DocumentName { get; set; }
        public bool? Isactive { get; set; }
        public int? Isdoc { get; set; }
    }
}
