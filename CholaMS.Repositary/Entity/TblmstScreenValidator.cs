using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblmstScreenValidator
    {
        public int Id { get; set; }
        public string Stage { get; set; }
        public string DashBoard { get; set; }
        public string Items { get; set; }
        public bool? Isactive { get; set; }
        public string Path { get; set; }
    }
}
