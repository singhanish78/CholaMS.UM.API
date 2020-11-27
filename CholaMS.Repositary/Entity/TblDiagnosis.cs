using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblDiagnosis
    {
        public TblDiagnosis()
        {
            TblCpt = new HashSet<TblCpt>();
            TblDoctorDetails = new HashSet<TblDoctorDetails>();
            TblIcd = new HashSet<TblIcd>();
            TblPcs = new HashSet<TblPcs>();
        }

        public long DiagnosisId { get; set; }
        public long? HospitalDetailsId { get; set; }
        public string PackageName { get; set; }
        public decimal? PackageAmount { get; set; }
        public string Ped { get; set; }
        public string DurationofIllness { get; set; }
        public string InitialDiagnosis { get; set; }
        public string MedicalConditionsKnown { get; set; }
        public string ClinicalSymptoms { get; set; }
        public string Diagnosis { get; set; }
        public string TreatmentType { get; set; }
        public string LineOfTreatment { get; set; }
        public string Remarks { get; set; }
        public string Etiology { get; set; }
        public string Gpla { get; set; }
        public string NormalLscs { get; set; }
        public bool? Isvalid { get; set; }
        public string Others { get; set; }

        public virtual TblHospitalDetails HospitalDetails { get; set; }
        public virtual ICollection<TblCpt> TblCpt { get; set; }
        public virtual ICollection<TblDoctorDetails> TblDoctorDetails { get; set; }
        public virtual ICollection<TblIcd> TblIcd { get; set; }
        public virtual ICollection<TblPcs> TblPcs { get; set; }
    }
}
