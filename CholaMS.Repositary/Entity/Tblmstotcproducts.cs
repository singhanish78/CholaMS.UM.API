using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class Tblmstotcproducts
    {
        public decimal Id { get; set; }
        public string Type { get; set; }
        public string ProductCode { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool? Status { get; set; }
        public string Value { get; set; }
    }
}
