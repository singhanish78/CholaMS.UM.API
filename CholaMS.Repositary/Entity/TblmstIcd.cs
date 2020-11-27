using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblmstIcd
    {
        public long Icdid { get; set; }
        public string ChapterNo { get; set; }
        public string ChapterDesc { get; set; }
        public string GroupCode { get; set; }
        public string GroupDesc { get; set; }
        public string Icd103Code { get; set; }
        public string Icd103CodeDesc { get; set; }
        public string Icd10Code { get; set; }
        public string WhoFullDesc { get; set; }
        public string ValidIcd10ClinicalUse { get; set; }
        public string ValidIcd10Primary { get; set; }
        public string ValidIcd10Asterisk { get; set; }
        public string ValidIcd10Dagger { get; set; }
        public string ValidIcd10Sequelae { get; set; }
        public string AgeRange { get; set; }
        public string Gender { get; set; }
        public string Status { get; set; }
        public string WhoStartDate { get; set; }
        public string WhoEndDate { get; set; }
        public string WhoRivisionHistory { get; set; }
        public string SaStartDate { get; set; }
        public string SaEndDate { get; set; }
        public string SaRevisionHistory { get; set; }
        public string Comment { get; set; }
    }
}
