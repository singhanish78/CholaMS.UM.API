using CholaMS.Models.ServiceAPI;
using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.Business
{
    public interface IServiceBusiness
    {
        public Responce UploadOfflineClaims(Servicedetails objServicedetails);
        public Responce UpdateClaimStatus(IntimationUpdate objIntimationUpdate);
    }
}
