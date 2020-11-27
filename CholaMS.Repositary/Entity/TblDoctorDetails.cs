using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblDoctorDetails
    {
        public long DoctorDetailsId { get; set; }
        public long? DiagnosisId { get; set; }
        public string TreatingDoctorName { get; set; }
        public string Qualification { get; set; }
        public string RegistrationNumber { get; set; }
        public string StateRegistrationCouncil { get; set; }

        public virtual TblDiagnosis Diagnosis { get; set; }
    }
}
