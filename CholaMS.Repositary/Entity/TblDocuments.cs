using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblDocuments
    {
        public long DocumentsId { get; set; }
        public long? HospitalDetailsId { get; set; }
        public string Document { get; set; }
        public string DocumentPath { get; set; }
        public bool? IsValid { get; set; }
        public int? DocumentMasterId { get; set; }
        public string Filename { get; set; }

        public virtual TblHospitalDetails HospitalDetails { get; set; }
    }
}
