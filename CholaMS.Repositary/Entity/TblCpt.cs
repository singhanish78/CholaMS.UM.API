using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblCpt
    {
        public long Cptid { get; set; }
        public long? DiagnosisId { get; set; }
        public string Cpt { get; set; }
        public string Value { get; set; }

        public virtual TblDiagnosis Diagnosis { get; set; }
    }
}
