using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblIcd
    {
        public long Icdid { get; set; }
        public long? DiagnosisId { get; set; }
        public string Icd { get; set; }
        public string Value { get; set; }

        public virtual TblDiagnosis Diagnosis { get; set; }
    }
}
