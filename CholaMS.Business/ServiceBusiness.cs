using CholaMS.Models.ServiceAPI;
using CholaMS.Repositary;
using System;
using System.Collections.Generic;
using System.Text;

namespace CholaMS.Business
{
    public class ServiceBusiness : IServiceBusiness
    {
        private IHospitalRepositary _IHospitalRepositary;
        public ServiceBusiness(IHospitalRepositary hospitalRepositary)
        {
            _IHospitalRepositary = hospitalRepositary;
        }
        public Responce UpdateClaimStatus(IntimationUpdate objIntimationUpdate)
        {
            return _IHospitalRepositary.UpdateClaimStatus(objIntimationUpdate);
        }

        public Responce UploadOfflineClaims(Servicedetails objServicedetails)
        {
            return _IHospitalRepositary.UploadOfflineClaims(objServicedetails);
        }
    }
}
