using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblHospitalQuery
    {
        public long QueryId { get; set; }
        public long? HospitalDetailsId { get; set; }
        public string Query { get; set; }
        public string QueryResponce { get; set; }
        public DateTime? Createddate { get; set; }
        public DateTime? Updateddate { get; set; }

        public virtual TblHospitalDetails HospitalDetails { get; set; }
    }
}
