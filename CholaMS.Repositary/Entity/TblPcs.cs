using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblPcs
    {
        public long Pcsid { get; set; }
        public long? DiagnosisId { get; set; }
        public string Pcs { get; set; }
        public string Value { get; set; }

        public virtual TblDiagnosis Diagnosis { get; set; }
    }
}
