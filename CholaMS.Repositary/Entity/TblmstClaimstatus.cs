using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblmstClaimstatus
    {
        public int StatusId { get; set; }
        public string Claimstatus { get; set; }
        public string CholaFinalstatus { get; set; }
        public string INubeProviderPortalStatus { get; set; }
        public string DashboardName { get; set; }
        public double? DashboardId { get; set; }
    }
}
