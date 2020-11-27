using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblBilling
    {
        public long BillingId { get; set; }
        public long? HospitalDetailsId { get; set; }
        public decimal? RoomNursingCharges { get; set; }
        public decimal? Icucharges { get; set; }
        public decimal? Otcharges { get; set; }
        public decimal? MedicineConsumableCharges { get; set; }
        public decimal? ProfessionalFeeCharges { get; set; }
        public decimal? InvestigationCharges { get; set; }
        public decimal? AmbulanceCharges { get; set; }
        public decimal? MiscellaneousCharges { get; set; }
        public decimal? PackageCharges { get; set; }
        public decimal? Others { get; set; }
        public decimal? TotalCharges { get; set; }

        public virtual TblHospitalDetails HospitalDetails { get; set; }
    }
}
