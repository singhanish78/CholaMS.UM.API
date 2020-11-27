using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblmstDiagnosis
    {
        public long DiagnosisId { get; set; }
        public string Diagnosis { get; set; }
        public string IsEtiology { get; set; }
    }
}
